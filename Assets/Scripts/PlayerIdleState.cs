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
        //按下翻滚键且可以翻滚时，优先进入翻滚状态
        if (Player.rollInput && Player.canRoll && Player.canMove)
        {
            StateMachine.ChangeState(Player.RollState);
            return;
        }

        //有移动输入且当前允许移动时，切换到跑步状态
        if (Player.isMove && Player.canMove)
        {
            StateMachine.ChangeState(Player.RunState);
            return;
        }

        //TODO: 翻滚、受伤、死亡各自做成状态后，在这里补充对应的切换条件

        //待机：水平方向不动，只处理重力（CharacterController 没有惯性，不会滑步）
        Player.Move(Vector3.zero, 0f);
    }

    public override void OnExit()
    {
        
    }
}
