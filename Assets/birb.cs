using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class birb : MonoBehaviour
{
    public Rigidbody2D myrigidbody;
    public LogicScript Logic;
    public bool Birbisded = true;

    void Start()
    {
        Logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && Birbisded)
        {
            myrigidbody.velocity = Vector2.up * 10;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Logic.ShowGameOverScreen();
        Birbisded = false;
    }
}
