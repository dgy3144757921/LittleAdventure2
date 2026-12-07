using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gate : MonoBehaviour
{
    public static Gate Instance;
    public float targetY = -2.5f;//开门下降的高度
    public float duration = 2f;//开门用时
    protected float eps = 1e-6f;

    private void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenGate()
    {
        StartCoroutine(OpenGateAnim());
    }

    IEnumerator OpenGateAnim()
    {
        float currentDuartion = 0f;
        Vector3 startPos = transform.position;
        Vector3 targetPos  = transform.position + Vector3.up * targetY;

        while(currentDuartion < duration - eps)
        {
            currentDuartion += Time.deltaTime;
            transform.position = Vector3.Lerp(startPos, targetPos, currentDuartion/duration);
            yield return null;
        }
    }

}
