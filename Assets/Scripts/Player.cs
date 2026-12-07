using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player Instance;//创建单例
    public CharacterController controller;//角色控制器，负责碰撞与位移
    public Animator animator;
    public BoxCollider attackBox;//攻击触发器
    private float eps = 1e-6f;//浮点数判断阈值

    //移动
    public float moveSpeed = 5f;//移动速度
    public float horizontalInput;//水平输入
    public float verticalInput;//垂直输入
    public Vector3 inputDirection;//输入方向
    public bool isMove = false;//是否移动的bool值
    public float rotateSpeed = 1440f;//每秒最大旋转角度
    public bool canMove = true;//是否可以移动（受击或死亡无法移动）

    //翻滚
    public bool rollInput = false;//本帧是否按下了翻滚键，由当前状态决定要不要进入翻滚
    public bool canRoll = true;//是否可以翻滚
    public float rollingTime = 0.4f;//一次翻滚动画的持续时间
    public float rollCollingTimer = 0;//翻滚冷却计时器
    public float rollCollingTime = 1f;//冷却时间
    public float rollSpeed = 12.5f;//翻滚速度

    //受伤
    public bool isHurt = false;
    public float dontHurtTimer = 0f;
    public float dontHurtTime = 1f;//受到攻击后1秒内不会受到第二次攻击
    public float hp = 100f;//生命值
    public float maxHp = 100f;//最大生命值

    //死亡
    public bool isDead = false;

    //下落
    public float gravity = -3.5f;//下落速度（负值表示向下）
    private float verticalVelocity;//垂直方向速度，贴地判定和下落都在 Player.Move 里处理

    //攻击
    public float attackPower = 30f;//攻击力

    //金币
    public int coins = 0;

    // 攻击判定窗口
    public float maxHitWindow = 0.6f;      // 窗口最长持续时间（兜底）
    private Coroutine hitWindowRoutine;    // 当前窗口的协程句柄
    private readonly HashSet<EnemyBase> hitTargetsThisSwing = new HashSet<EnemyBase>();

    //状态机
    public StateMachine StateMachine { get; private set; }
    public PlayerIdleState IdleState { get; private set; }
    public PlayerRunState RunState { get; private set; }
    public PlayerRollState RollState { get; private set; }


    private void Awake()
    {
        Instance = this;
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        attackBox = GetComponentInChildren<BoxCollider>();
        attackBox.enabled = false;
        StateMachine = new StateMachine(this);
        IdleState = new PlayerIdleState(this,StateMachine);
        RunState = new PlayerRunState(this, StateMachine);
        RollState = new PlayerRollState(this, StateMachine);
    }

    // Start is called before the first frame update
    void Start()
    {
        StateMachine.ChangeState(IdleState);
    }

    // Update is called once per frame
    void Update()
    {
        //获取输入
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        inputDirection.Set(horizontalInput, 0, verticalInput);
        inputDirection.Normalize();//方向向量归一化

        //通过判断模长是否为0，判断是否存在输入（即角色是否正在移动）
        if(inputDirection.magnitude != 0)
        {
            isMove = true;
        }
        else
        {
            isMove = false;
        }
        //isMove 只是对输入结果的记录，给状态机和脚步特效使用
        //动画机里的 IsMove 参数、角色转向和移动，都交给 Idle / Run 状态机处理

        inputDirection = Quaternion.Euler(0, -45f, 0) * inputDirection;//方向向量y轴转 -45 度，与游戏角色正方向保持一致

        //监听空格键
        rollInput = Input.GetKeyDown(KeyCode.Space);

        //监听鼠标左键
        if(Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("Attack");
        }

        //翻滚冷却计时
        if (!canRoll)
        {
            rollCollingTimer += Time.deltaTime;
            if(rollCollingTimer > rollingTime + rollCollingTime + eps)//翻滚动画结束且冷却时间结束 
            {
                canRoll = true;
                rollCollingTimer = 0;//重置计时器
            }
        }

        //判断是否正在受伤
        if (isHurt)
        {
            dontHurtTimer += Time.deltaTime;
            canMove = false;
            if (dontHurtTimer > dontHurtTime + eps)
            {
                dontHurtTimer = 0f;//重置计时器
                isHurt = false;
                canMove = true;
            }
        }

        if (isDead)
        {
            canMove = false;
        }

        //更新状态机
        StateMachine.Update();//状态内部做切换判断，并通过 Player.Move 处理位移
    }

    //角色位移：direction 为水平方向（已归一化），speed 为水平速度
    //重力和水平位移合并成一次 Move，一帧只调用一次
    public void Move(Vector3 direction, float speed)
    {
        //贴地时给一个向下的常量速度-2f，保证 isGrounded 在斜坡和台阶上保持稳定
        verticalVelocity = controller.isGrounded ? -2f : gravity;

        Vector3 motion = direction * speed * Time.deltaTime + Vector3.up * verticalVelocity * Time.deltaTime;
        controller.Move(motion);
    }

    //受伤
    public void Hurt( float damage)
    {
        if (isHurt || isDead)
        {
            return;
        }

        isHurt = true;
        hp = Mathf.Max(0, hp - damage);
        animator.SetTrigger("Hurt");
        GameManager.Instance.UpdateHp(); 

        if(hp <= eps)
        {
            Dead();
        }

    }

    //死亡
    public void Dead()
    {
        isDead = true;
        animator.SetTrigger("Dead");
        GameManager.Instance.GameOver();
    }

    //动画事件：特效生效开始
    public void OpenAttackTrigger()
    {
        hitTargetsThisSwing.Clear();//新的一刀，清空已命中记录

        if (hitWindowRoutine != null)//防止连招重入时起两个协程
        {
            StopCoroutine(hitWindowRoutine);
            hitWindowRoutine = null;
        }
        hitWindowRoutine = StartCoroutine(HitWindowRoutine());
    }

    //动画事件：特效结束（或状态退出）
    public void CloseAttackTrigger()
    {
        if (hitWindowRoutine != null)
        {
            StopCoroutine(hitWindowRoutine);
            hitWindowRoutine = null;
        }
    }


    //只在窗口开启期间运行：每个物理帧查一次攻击盒碰到的碰撞体
    private IEnumerator HitWindowRoutine()
    {
        float timer = 0f;

        while (timer < maxHitWindow)
        {
            timer += Time.fixedDeltaTime;
            DoHitQuery();
            yield return new WaitForFixedUpdate();//每个物理帧恢复一次
        }

        hitWindowRoutine = null;//超时兜底自动结束
    }

    private void DoHitQuery()
    {
        Vector3 center = attackBox.transform.TransformPoint(attackBox.center);
        Vector3 halfExtents = Vector3.Scale(attackBox.size, attackBox.transform.lossyScale) * 0.5f;
        Collider[] hits = Physics.OverlapBox(center, halfExtents, attackBox.transform.rotation);//检测攻击盒碰到的碰撞体

        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("Enemy")) continue;

            EnemyBase target = hit.GetComponent<EnemyBase>();
            if (target == null) continue;
            if (!hitTargetsThisSwing.Add(target)) continue;//这一刀已经打过它

            target.Hurt(attackPower, target.enemyValue);
        }
    }
   
}
