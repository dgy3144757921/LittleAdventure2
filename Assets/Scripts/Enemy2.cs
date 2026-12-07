using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class Enemy2 : EnemyBase
{
    public Transform targetPlayer;//目标玩家transform
    public NavMeshAgent agent;//导航代理

    public GameObject bullet;//子弹预制体
    public Transform bulletPos;//子弹生成位置
    


    private void Awake()
    {
        eyeshot = 8f;
        stoppingDis = 6f;
        enemyValue = 100;
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        bullet = Resources.Load<GameObject>("Prefab/Bullet");
        attackPower = 60f;//初始化单次攻击伤害为60
    }

    // Start is called before the first frame update
    void Start()
    {
        targetPlayer = Player.Instance.transform;
    }

    // Update is called once per frame
    void Update()
    {
        CalculateEnemyMovement();

        if (agent.speed > eps)
        {
            isMoving = true;
        }
        else
        {
            isMoving = false;
        }

        if (isAttacking)
        {
            attackTimer += Time.deltaTime;
            if (attackTimer >= attackConsumerTime + eps)
            {
                isAttacking = false;
            }
        }

        if (!canAttack && !isAttacking)
        {
            attackTimer += Time.deltaTime;
            if (attackTimer >= attackConsumerTime + attackInterval + eps)
            {
                attackTimer = 0f;
                canAttack = true;
            }
        }

        if (isHurt)
        {
            HurtTimer += Time.deltaTime;
            if (HurtTimer > HurtTime - eps)
            {
                isHurt = false;
            }
        }

    }

    //计算敌人的移动
    private void CalculateEnemyMovement()
    {
        if (isDead || isHurt)
        {
            //退出攻击状态
            isAttacking = false;
            attackTimer = 0f;
            canAttack = true;
            //attackBox.enabled = false;
            return;
        }
        //计算与玩家之间距离
        float distance = Vector3.Distance(targetPlayer.position, transform.position);

        //计算看向玩家的方向
        dir = targetPlayer.position - transform.position;//计算看向玩家的方向
        Quaternion targetRot = Quaternion.LookRotation(dir);//计算敌人正向看向玩家方向的四元数

        //超出视野范围
        if (distance > eyeshot + eps)
        {
            //停止追逐
            agent.speed = 0f;//设置速度为0
            animator.SetFloat("Speed", agent.speed);//将速度传入动画控制器 
            return;
        }

        //发现玩家(攻击状态下禁止追击）
        if (distance >= stoppingDis + eps && !isAttacking)
        {
            //敌人看向玩家
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);

            //追赶玩家
            agent.speed = speed;//设置速度
            agent.SetDestination(targetPlayer.position);//设置目标
            animator.SetFloat("Speed", agent.speed);//将速度传入动画控制器 
        }
        //进入攻击范围
        else
        {
            //停止追逐
            agent.SetDestination(targetPlayer.position);//设置目标
            agent.speed = 0f;//设置速度为0
            animator.SetFloat("Speed", agent.speed);//将速度传入动画控制器 

            //远程敌人正方向始终跟随玩家
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);

            if (canAttack)
            {
                Attack();
            }
        }
    }

    private void Attack()
    {
        isAttacking = true;
        canAttack = false;
        attackTimer += Time.deltaTime;//计时器开始计时

        animator.SetTrigger("Attack");
    }

    public void Shoot()
    {
        GameObject go =Instantiate(bullet, bulletPos.position,Quaternion.identity);
        Vector3 shootDir = targetPlayer.position-bulletPos.position;   
        shootDir.y = 0;
        if(shootDir.sqrMagnitude > eps)
        {
            shootDir.Normalize();
        }
        else
        {
            shootDir = Vector3.zero;
        }
        go.GetComponent<Bullet>().init(attackPower, shootDir);
    }
}
