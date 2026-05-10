using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [Header("地面检测设置")]
    public Transform groundCheck;
    public LayerMask groundLayer;
    public Rigidbody2D rb;
    public Animator anim;
    private float jumpspeed = 7f;
    public float groundRadius = 0.2f;
    private bool wantjump;
    private bool isground;
    private bool jumplock;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }
    
    void Update()
    {
        if(isground) jumplock = false;
        // 使用空格键作为跳跃键（更符合常规）
        if (Input.GetKeyDown(KeyCode.K) && isground && !jumplock)
        {
            Debug.Log("shibietiaoyue");
            wantjump = true;
        }
    }
    
    void FixedUpdate()
    {
        isground = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
        
        if(wantjump && isground)
        {
            Debug.Log("tiaoyue");

            rb.velocity = new Vector2(rb.velocity.x, jumpspeed);
            wantjump = false; // 跳跃后重置跳跃标志
        }
        float yvel = rb.velocity.y;
        anim.SetBool("isground",isground);
        anim.SetFloat("YVelocity",yvel);
    }
}