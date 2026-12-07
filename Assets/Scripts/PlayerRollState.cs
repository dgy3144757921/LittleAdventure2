using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRollState : StateBase
{
    private float timer;//计时器
    private float eps = 1e-6f;//浮点判断阈值
    public PlayerRollState(Player player, StateMachine stateMachine) : base(player, stateMachine)
    {
    }

    public override void OnEnter()
    {
        timer = 0f;//每次进入重置计时器
        Player.canRoll = false;//进入翻滚后开始冷却，冷却计时由 Player.Update 统一推进
        Player.animator.SetTrigger("Roll");
    }

    public override void OnUpdate()
    {
        if (!Player.canMove)
        {
            StateMachine.ChangeState(Player.IdleState);
            return;
        }

        timer += Time.deltaTime;

        if (Player.inputDirection.sqrMagnitude > eps)
        {
            Quaternion targetRot = Quaternion.LookRotation(Player.inputDirection);
            Player.transform.rotation = Quaternion.RotateTowards(Player.transform.rotation, targetRot, Player.rotateSpeed * Time.deltaTime);
        }
        Player.Move(Player.transform.forward, Player.rollSpeed);
       
        
        if (timer > Player.rollingTime + eps)
        {
            StateMachine.ChangeState(Player.IdleState);
        }
    }

    public override void OnExit()
    {
        
    }

 
}
