using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class PlayerVFXManager : MonoBehaviour
{
    public VisualEffect footStep;//移动特效
    public VisualEffect heal;//回血特效
    public ParticleSystem blade01;//攻击特效1
    public ParticleSystem blade02;//攻击特效2
    public ParticleSystem blade03;//攻击特效3
    public bool isPlayingFoot = false;//是否正在播放移动特效

    // Start is called before the first frame update
    void Start()
    {
        footStep.Stop();
        heal.Stop();
    }

    // Update is called once per frame
    void Update()
    {
        //异或 相同为假，不同为真
        //1.没移动，二者都为false，if不执行
        //2.开始移动，isMove为true,isPlayingFoot为false,if执行，播放特效
        //3.正在移动，二者都为true,if不执行，不重复播放
        //4.停止移动，isMove为false，isPlayingFoot为true,if执行，停止特效
        //5.停止移动后，二者都为false，if不执行
        if(isPlayingFoot ^ Player.Instance.isMove)
        {
            Update_FootStep(Player.Instance.isMove);
            isPlayingFoot = !isPlayingFoot;
        }
    }

    //脚步特效
    private void Update_FootStep(bool state)
    {
        if (state)
        {
            footStep.Play();
        }
        else
        {
            footStep.Stop();
        }
    }

    //攻击1特效 
    public void PlayAttackVFX01()
    {
        blade01.Play();
    }

    //攻击2特效 
    public void PlayAttackVFX02()
    {
        blade02.Play();
    }

    //攻击3特效 
    public void PlayAttackVFX03()
    {
        blade03.Play();
    }
}
