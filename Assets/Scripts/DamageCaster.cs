using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum e_CampType//阵营枚举
{
    Player,
    Enemy
}

public class DamageCaster : MonoBehaviour
{
    public BoxCollider box;
    public Enemy1 enemy1;
    public e_CampType currentCamp;//当前阵营

    private void Awake()
    {
        box = GetComponent<BoxCollider>();
        box.enabled = false;

        if (currentCamp == e_CampType.Enemy)
            enemy1 = transform.parent.GetComponent<Enemy1>();//获取父物体上的脚本
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(currentCamp == e_CampType.Player)//如果为玩家阵营，检测对敌人伤害
        {
            if (other.CompareTag("Enemy"))
            {
                EnemyBase target = other.GetComponent<EnemyBase>();
                target.Hurt(Player.Instance.attackPower,target.enemyValue);
            }
            //else if (other.CompareTag("Enemy2"))
            //{
            //    Enemy2 target = other.GetComponent<Enemy2>();
            //    target.Hurt(Player.Instance.attackPower, target.enemyValue);

            //}
        }
        else if (currentCamp == e_CampType.Enemy)//如果为敌人阵营，检测对玩家伤害
        {
            if (other.CompareTag("Player"))
            {
                Player.Instance.Hurt(enemy1.attackPower);
            }

        }

    }
}
