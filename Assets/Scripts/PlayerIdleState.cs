using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerIdleState : StateBase
{
    public PlayerIdleState(Player player,StateMachine stateMachine):base(player,stateMachine)
    {

    }

    //进入待机：通知动画状态机切到 Idle（Idle -> Run 的过渡条件是 IsMove == true）
    public override void OnEnter()
    {
        Player.animator.SetBool("IsMove", false);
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

        //有移动输入时，切换到跑步状态
        if (Player.isMove)
        {
            StateMachine.ChangeState(Player.RunState);
            return;
        }

        //待机：水平方向不动，只处理重力（CharacterController 没有惯性，不会滑步）
        Player.Move(Vector3.zero, 0f);
    }

    public override void OnExit()
    {
        
    }
}
