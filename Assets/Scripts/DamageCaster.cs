using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageCaster : MonoBehaviour
{
    public BoxCollider box;
    public Enemy1 enemy1;

    private void Awake()
    {
        box = GetComponent<BoxCollider>();
        box.enabled = false;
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
      if (other.CompareTag("Player"))
      {
          Player.Instance.Hurt(enemy1.attackPower);
      }
    }
}
