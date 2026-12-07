using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class EnemyVFXManager : MonoBehaviour
{
    EnemyBase enemyBase;//敌人基类
    public VisualEffect footStepVFX;//脚步特效
    public VisualEffect attackVFX;//攻击特效

    private void Awake()
    {
        enemyBase = GetComponent<EnemyBase>();
        footStepVFX.Stop();
        attackVFX.Stop();
    }
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //播放脚步特效
    public void FootStepVFX()
    {
        footStepVFX.Play();
    }

    //播放攻击特效
    public void AttackVFX()
    {
        attackVFX.Play();
    }
}
