using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.Mathematics;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public Animator anim;
    public PlayerAttack playerattack;
    private float speed = 7f;
    private float runinput;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        playerattack = GetComponent<PlayerAttack>();
    }
    void FixedUpdate()
    {
        if(playerattack != null && playerattack.isAttacking)
        {
            rb.velocity = new Vector2(0,rb.velocity.y);
            return;
        }
        rb.velocity = new Vector2(runinput * speed, rb.velocity.y);
        
    }
    void Update()
    {
        runinput = Input.GetAxis("Horizontal");
        anim.SetFloat("Run",Mathf.Abs(runinput));




            if(runinput > 0.1f)
        {
            transform.localScale = new Vector2(1,1);
        }
        else if(runinput < -0.1f)
        {
            transform.localScale = new Vector2(-1,1);
        }
    }
}
