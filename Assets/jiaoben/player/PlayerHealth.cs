using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public Animator anim;
    public Rigidbody2D rb;
    public float maxHealth = 1f;
    private float currentHealth;
    private bool isDead = false;
    
    void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }
    
    public void takedamge(float damage)
    {
        if(isDead) return;  // 如果已经死亡，不再受伤害
        
        currentHealth -= damage;
        
        // 播放受伤动画
        anim.SetTrigger("gethurt");
        
        if(currentHealth <= 0)
        {
            Die();
        }
    }
    
    void Die()
    {
        isDead = true;
        Debug.Log("玩家死亡");
        
        // 停止移动
        rb.velocity = Vector2.zero;
        
        // 播放死亡动画
        anim.SetBool("dead",true);
        
    }
    
    // 动画事件：死亡动画播放完毕时调用
    public void OnDeathAnimationEnd()
    {
        Debug.Log("玩家死亡动画播放完毕");
        Destroy(gameObject);
    }
}