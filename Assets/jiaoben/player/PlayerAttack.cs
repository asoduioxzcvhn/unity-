using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics.Tracing;
using System.Net.NetworkInformation;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] GameObject jiance1;
    [SerializeField] GameObject jiance2;
    [SerializeField] GameObject jiance3;
    public Rigidbody2D rb;
    public PlayerCombat pac;
    public Animator anim;
    public GameObject hitBox;
    public GameObject hitBox1;
    public GameObject hitBox2;
    public bool isAttacking;
    private float comboTimer;
    private int attackCount;
    private float comboWindow = 0.6f;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        pac = GetComponent<PlayerCombat>();
    }
    void Update()
    {
        if(comboTimer > 0)
        {
            comboTimer -= Time.deltaTime;
        }
        if(comboTimer <= 0 && !isAttacking)
        {
            attackCount = 0;
        }
        if(Input.GetKeyDown(KeyCode.J))
        {
            Debug.Log("attack");
            DoAttack();
        }
        anim.SetInteger("AttackCount",attackCount);
        anim.SetBool("IsAttacking",isAttacking);
        void DoAttack()
        {
            Debug.Log("123");
            isAttacking = true;
            if(attackCount == 0)
            {
                attackCount = 1;
                Debug.Log("345");
            }
            else if(attackCount == 1)
            {
                attackCount = 2;
                Debug.Log("321312");
            }
            else if(attackCount == 2)
            {
                attackCount = 3;
            }
            else if(attackCount == 3)
            {
                attackCount = 1;
            }
            comboTimer = comboWindow;

        }

    }
    public void attackEnd()
    {
        Debug.Log("shijiachufa");
        isAttacking = false;
    }




    public void boxkaiqi()
    {
        hitBox.GetComponent<Collider2D>().enabled = true;
    }
    public void boxguanbi()
    {
       hitBox.GetComponent<Collider2D>().enabled = false;
    }
        public void boxkaiqi1()
    {
        hitBox1.GetComponent <Collider2D>().enabled = true;
    }
    public void boxguanbi1()
    {
       hitBox1.GetComponent<Collider2D>().enabled = false;
    }
        public void boxkaiq2()
    {
        hitBox2.GetComponent <Collider2D>().enabled = true;
    }
    public void boxguanbi2()
    {
       hitBox2.GetComponent<Collider2D>().enabled = false;
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if(hitBox.GetComponent<Collider2D>().enabled)
        {
            pac.gongjili(other);
        }
        else if (hitBox1.GetComponent<Collider2D>().enabled)
        {
            pac.gongjili2(other);
        }
        else if (hitBox2.GetComponent<Collider2D>().enabled)
        {
            pac.gongjili3(other);
        }
    }

}
