using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player Instance;//创建单例
    public Rigidbody rb;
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
    public bool canRoll = true;//是否可以翻滚
    public bool isRolling = false;//是否正在翻滚
    public float rollingTimer = 0;//翻滚计时器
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
    public bool isGrounded = true;
    public float gravity = -3.5f;

    //攻击
    public float attackPower = 30f;//攻击力

    //金币
    public int coins = 0;

    // 攻击判定窗口
    public float maxHitWindow = 0.6f;      // 窗口最长持续时间（兜底）
    private Coroutine hitWindowRoutine;    // 当前窗口的协程句柄
    private readonly HashSet<EnemyBase> hitTargetsThisSwing = new HashSet<EnemyBase>();


    private void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        rb.freezeRotation = true;
        rb.useGravity = false;
        attackBox = GetComponentInChildren<BoxCollider>();
        attackBox.enabled = false;
    }

    // Start is called before the first frame update
    void Start()
    {
        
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
        animator.SetBool("IsMove", isMove);//将 isMove 传入动画控制器里对应bool值

        inputDirection = Quaternion.Euler(0, -45f, 0) * inputDirection;//方向向量y轴转 -45 度，与游戏角色正方向保持一致

        //角色转向 
        if (inputDirection != Vector3.zero && canMove)
        {
            Quaternion targetRot = Quaternion.LookRotation(inputDirection);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);
        }

        //监听空格键
        if(Input.GetKeyDown(KeyCode.Space) && canRoll && canMove)//当空格按下且可以翻滚，开始翻滚
        {
            isRolling = true;
            canRoll = false;
            animator.SetTrigger("Roll");//动画控制器触发动画
        }

        //监听鼠标左键
        if(Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("Attack");
        }

        //判断是否正在翻滚
        if (isRolling)
        {
            rollingTimer += Time.deltaTime;
            if(rollingTimer > rollingTime + eps)
            {
                isRolling = false;
                rollingTimer = 0;//重置计时器
            } 
        }

        //判断是否可以翻滚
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
    }

    private void FixedUpdate()
    {
        //下落
        if (!isGrounded)
        {
            transform.Translate(0, gravity * Time.fixedDeltaTime, 0);
        }

        //判断能否移动
        if (!canMove)
        {
            rb.velocity = Vector3.zero;
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }
        else
        {
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }

        //翻滚
        if (isRolling)
        {
            rb.velocity = transform.forward * rollSpeed;
            return;//退出FixedUpdate，不执行后续移动部分（即翻滚过程中不能通过WASD控制移动）
        }

        //移动
        rb.velocity = inputDirection * moveSpeed;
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

    //碰撞
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Floor"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.collider.CompareTag("Floor"))
        {
            isGrounded = false;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.collider.CompareTag("Floor"))
        {
            isGrounded = true;
        }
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
    ////激活攻击触发器（动画事件：命中帧）
    //public void OpenAttackTrigger()
    //{
    //    Vector3 center = attackBox.transform.TransformPoint(attackBox.center);
    //    Vector3 halfExtents = Vector3.Scale(attackBox.size, attackBox.transform.lossyScale) * 0.5f;

    //    Collider[] hits = Physics.OverlapBox(center, halfExtents, attackBox.transform.rotation);

    //    HashSet<EnemyBase> hitTargets = new HashSet<EnemyBase>();//同一刀对同一敌人只结算一次
    //    foreach (Collider hit in hits)
    //    {
    //        if (!hit.CompareTag("Enemy")) continue;

    //        EnemyBase target = hit.GetComponent<EnemyBase>();
    //        if (target == null) continue;
    //        if (!hitTargets.Add(target)) continue;

    //        target.Hurt(attackPower, target.enemyValue);
    //    }
    //}

    ////关闭攻击触发器（一次性检测不需要，保留空实现让旧事件不报错）
    //public void CloseAttackTrigger()
    //{

    //}
}
