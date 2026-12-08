using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackState : StateBase
{
    private float timer;//计时器，判断何时结束攻击
    private float eps = 1e-6f;//浮点判断阈值
    private int comboIndex;//当前连招打到第几段
    public PlayerAttackState(Player player, StateMachine stateMachine) : base(player, stateMachine)
    {
    }

    public override void OnEnter()
    {
        timer = 0f;
        comboIndex = 1;
        Player.animator.SetTrigger("Attack");
    }

    public override void OnUpdate()
    {
        //外部触发Player.Hurt ——> Player.isHurt,进入受伤状态
        if (Player.isHurt)
        {
            StateMachine.ChangeState(Player.HurtState);
            return;
        }

        //按下翻滚键且可以翻滚时，进入翻滚状态
        if (Player.rollInput && Player.canRoll)
        {
            StateMachine.ChangeState(Player.RollState);
            return;
        }

        if(Player.attackInput && comboIndex < 3)
        {
            Player.animator.SetTrigger("Attack");
            timer = 0f;
            comboIndex++;
        }

        timer += Time.deltaTime;

        if(Player.isMove)
        {
            Quaternion targetRotate = Quaternion.LookRotation(Player.inputDirection);
            Player.transform.rotation = Quaternion.RotateTowards(Player.transform.rotation, targetRotate, Player.rotateSpeed *  Time.deltaTime);
            
            Player.Move(Player.inputDirection,Player.moveSpeed);
        }
        else
        {
            Player.Move(Vector3.zero, 0f);
        }

        if (timer > Player.attackTime + eps)
        {
            StateMachine.ChangeState(Player.isMove ? Player.RunState : Player.IdleState);
        }
    }

    public override void OnExit()
    {
        Player.CloseAttackTrigger();
        //清掉可能没被消费的攻击触发器，避免回到 Idle 后立刻又触发一次攻击
        Player.animator.ResetTrigger("Attack");
    }
}
