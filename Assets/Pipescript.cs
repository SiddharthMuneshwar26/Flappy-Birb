using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pipescript : MonoBehaviour
{
    public float Movespeed = 7;
    public float deadZone = -69;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + (Vector3.left * Movespeed) * Time.deltaTime;
       if (transform.position.x < deadZone)
       {
        Debug.Log("pipe deleted");
        Destroy(gameObject);
       } 
    }
}
