using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class StateMachine 
{
    public Player Player {  get; private set; }
    public StateBase CurrentState {  get; private set; }

    public StateMachine(Player player)
    {
        Player = player;
    }

    //切换状态
    public void ChangeState(StateBase newState)
    {
        CurrentState?.OnExit();
        CurrentState = newState;
        CurrentState?.OnEnter();
    }

    //这个不是生命周期函数（没有继承MonoBehaviour），通过Player里的Update驱动
    public void Update()
    {
        CurrentState?.OnUpdate();
    }
}
