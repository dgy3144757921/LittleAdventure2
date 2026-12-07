using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Bullet : MonoBehaviour
{
    public float damage;
    public float velocity = 7f;
    public Vector3 direction;
    public float disappearTimer = 0f;
    public float disappearTime = 4f;
    public float eps = 1e-6f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(direction * velocity * Time.deltaTime,Space.World);
        disappearTimer += Time.deltaTime;
        if(disappearTimer > disappearTime - eps)
        {
            Destroy(gameObject);    
        }
    }

    public void SetDamage(float d)
    {
        damage = d;
    }

    public void init(float d1,Vector3 d2)
    {
        SetDamage(d1);
        direction = d2;
        //transform.rotation = Quaternion.LookRotation(direction);
        //transform.Rotate(90f,0,0);
        transform.rotation = Quaternion.FromToRotation(transform.up, direction);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);
            Player.Instance.Hurt(damage);
        }
    }
}
