using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEditor;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public static Spawner Instance;

    public GameObject enemy1;//敌人1预制体
    public GameObject enemy2;//敌人2预制体

    public List<Transform> spawnPosList1 = new List<Transform>();//位置列表
    public List<Transform> spawnPosList2 = new List<Transform>();
    public List<Transform> spawnPosList3 = new List<Transform>();

    public int remainEnemies = 8;//剩余敌人数量
    public bool closeSpawnList1 =false;//生成器状态
    public bool closeSpawnList2 =false;

    private void Awake()
    {
        Instance = this;
        enemy1 = Resources.Load<GameObject>("Prefab/Enemy1");
        enemy2 = Resources.Load<GameObject>("Prefab/Enemy2");
    }

    // Start is called before the first frame update
    void Start()
    {
        SpawnEnemy(spawnPosList1, enemy1);
    }

    // Update is called once per frame
    void Update()
    {
        if(!closeSpawnList1 && remainEnemies == 6)
        {
            Gate.Instance.OpenGate();
            SpawnEnemy(spawnPosList2,enemy1);
            closeSpawnList1 = true;
        }

        if (!closeSpawnList2&& remainEnemies == 3)
        {
            Gate.Instance.OpenGate();
            SpawnEnemy(spawnPosList3,enemy2);
            closeSpawnList2=true;
        }

        if (remainEnemies == 0 && !GameManager.Instance.isWin)
        {
            print("游戏胜利");
            GameManager.Instance.Win();
        }
    }

    public void SpawnEnemy(List<Transform> spawnList,GameObject enemyType)
    {
        foreach (var pos in spawnList)
        {
            Instantiate(enemyType , pos);
        }
    }
}
