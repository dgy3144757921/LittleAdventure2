using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    //移动
    public float eyeshot = 6f;//敌人视野范围
    public float speed = 3.5f;//敌人移动速度
    public float stoppingDis = 2f;//停止距离
    public float rotateSpeed = 720f;//敌人每秒旋转的最大角度
    protected Vector3 dir;//目标方向
    protected float eps = 1e-6f;//浮点数判断阈值
    public bool isMoving = false;//是否正在移动

    //攻击
    public float attackTimer = 0f;//攻击计时器
    public float attackInterval = 2f;//攻击间隔cd
    public float attackConsumerTime = 2.3f;//单次攻击耗时
    public bool isAttacking = false;//是否正在攻击
    public bool canAttack = true;//是否可以攻击
    public float attackPower;//攻击力

    //受伤
    public float HurtTimer = 0f;
    public float HurtTime = 1.3f;//受伤 时长为1.3秒，期间不能移动或转向
    public bool isHurt = false;

    //生命值
    public float hp = 100;
    public bool  isDead = false;

    public Animator animator;//动画控制器

    public int enemyValue;//击败敌人可以获得的金币数

    private void Awake()
    {

    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Hurt(float damage , int enemyValue)
    {
        HurtTimer = 0f;
        isHurt = true;
        if (isDead)
        {
            return;
        }
        hp = Mathf.Max(0, hp - damage);
        animator.SetTrigger("Hurt");

        if (hp <= eps)
        {
            Dead(enemyValue);
        }

    }

    //死亡
    public void Dead(int enemyValue)
    {
        isDead = true;
        animator.SetTrigger("Dead");

        Spawner.Instance.remainEnemies -= 1;
        Player.Instance.coins += enemyValue;
        GameManager.Instance.UpdateCoins();
    }

}
