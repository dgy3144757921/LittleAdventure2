using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDeadState : StateBase
{
    public PlayerDeadState(Player player, StateMachine stateMachine) : base(player, stateMachine)
    {
    }

    public override void OnEnter()
    {
        Player.animator.SetTrigger("Dead");
        GameManager.Instance.GameOver();
    }

    public override void OnUpdate()
    {
        Player.Move(Vector3.zero, 0f);
    }

    public override void OnExit()
    {
        
    }
}
