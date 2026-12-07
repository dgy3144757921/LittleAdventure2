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
        //按下翻滚键且可以翻滚时，优先进入翻滚状态
        if (Player.rollInput && Player.canRoll && Player.canMove)
        {
            StateMachine.ChangeState(Player.RollState);
            return;
        }

        //输入消失、或处于不能移动的状态（受击、死亡）时，回到待机
        if (!Player.isMove || !Player.canMove)
        {
            StateMachine.ChangeState(Player.IdleState);
            return;
        }

        //角色转向：朝输入方向平滑旋转（原本写在 Player.Update 里）
        Quaternion targetRot = Quaternion.LookRotation(Player.inputDirection);
        Player.transform.rotation = Quaternion.RotateTowards(Player.transform.rotation, targetRot, Player.rotateSpeed * Time.deltaTime);

        //移动：沿输入方向推动角色控制器（原本写在 Player.FixedUpdate 里）
        Player.Move(Player.inputDirection, Player.moveSpeed);
    }

    public override void OnExit()
    {
        
    }
}
