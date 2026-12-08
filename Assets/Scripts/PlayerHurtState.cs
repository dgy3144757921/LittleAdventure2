using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHurtState : StateBase
{
    private float timer;//计时器，判断何时结束受伤
    private float eps = 1e-6f;//浮点判断阈值
    public PlayerHurtState(Player player, StateMachine stateMachine) : base(player, stateMachine)
    {
    }

    public override void OnEnter()
    {
        timer = 0f;
        Player.isHurt = true;
        Player.animator.SetTrigger("Hurt");
    }
    public override void OnUpdate()
    {
        if(Player.hp < eps)
        {
            StateMachine.ChangeState(Player.DeadState);
            return;
        }

        timer += Time.deltaTime;

        Player.Move(Vector3.zero, 0f);

        if (timer > Player.dontHurtTime + eps)
        {
            StateMachine.ChangeState(Player.IdleState);
        }
    }
    public override void OnExit()
    {
        Player.isHurt = false;
    }
}
