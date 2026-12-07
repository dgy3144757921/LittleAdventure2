using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 挂在 Player 的三个攻击状态上：离开攻击状态时强制关闭攻击盒。
/// 解决 ATTACK_02 / ATTACK_03 的 CloseAttackTrigger 事件在 clip 末尾、
/// 被连招或状态切换打断后不执行，导致攻击盒一直 enabled 的问题。
/// </summary>
public class AttackStateExitBehaviour : StateMachineBehaviour
{
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (Player.Instance != null)
        {
            Player.Instance.CloseAttackTrigger();
        }
    }
}
