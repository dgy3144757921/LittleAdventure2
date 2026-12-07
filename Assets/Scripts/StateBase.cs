using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public abstract class StateBase 
{
    protected readonly Player Player;
    protected readonly StateMachine StateMachine;
    
    protected StateBase(Player player, StateMachine stateMachine)
    {
        Player = player;
        StateMachine = stateMachine;
    }
    public abstract void OnEnter();
    public abstract void OnUpdate(); 
    public abstract void OnExit();
}
