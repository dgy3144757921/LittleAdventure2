using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRunState : StateBase
{
    public PlayerRunState(Player player, StateMachine stateMachine) : base(player, stateMachine)
    {

    }

    //进入跑步：通知动画状态机切到 Run（Run -> Idle 的过渡条件是 IsMove == false）
    public override void OnEnter()
    {
        Player.animator.SetBool("IsMove", true);
    }

    public override void OnUpdate()
    {
        //外部触发Player.Hurt ——> Player.isHurt,进入受伤状态
        if (Player.isHurt)
        {
            StateMachine.ChangeState(Player.HurtState);
            return;
        }

        //检测到攻击键输入，进入攻击状态
        if (Player.attackInput)
        {
            StateMachine.ChangeState(Player.AttackState);
            return;
        }

        //按下翻滚键且可以翻滚时，进入翻滚状态
        if (Player.rollInput && Player.canRoll)
        {
            StateMachine.ChangeState(Player.RollState);
            return;
        }

        //Player没有移动，回到待机
        if (!Player.isMove)
        {
            StateMachine.ChangeState(Player.IdleState);
            return;
        }

        //角色转向：朝输入方向平滑旋转（原本写在 Player.Update 里）
        Quaternion targetRot = Quaternion.LookRotation(Player.inputDirection);
        Player.transform.rotation = Quaternion.RotateTowards(Player.transform.rotation, targetRot, Player.rotateSpeed * Time.deltaTime);

        //移动：沿输入方向推动角色控制器
        Player.Move(Player.inputDirection, Player.moveSpeed);
    }

    public override void OnExit()
    {
        
    }
}
