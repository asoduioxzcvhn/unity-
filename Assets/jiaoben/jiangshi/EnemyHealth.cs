using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public Rigidbody2D rb;
    public Animator anim;
    public Transform player;
    public float maxhealth = 30;
    public float dangqianshengming;
    public float knockbackforce = 5f;
    
    void Start()
    {
        dangqianshengming = maxhealth;
        rb = GetComponent<Rigidbody2D>();
    }
    
    void Update()
    {
        if(dangqianshengming <= 0)
        {
            // 只触发一次死亡
            dangqianshengming = -1;  // 防止重复触发
            Die();
        }
    }
    
    public void playerdamage(float damage)
    {
        dangqianshengming -= damage;
        anim.SetBool("ishurt", true);
        
        // 设置受伤状态
        EnemyMovement enemyMovement = GetComponent<EnemyMovement>();
        if(enemyMovement != null)
        {
            enemyMovement.currentState = EnemyMovement.EnemyState.Hurt;
        }
        
        if(player != null)
        {
            Vector2 knockbackdir = (transform.position - player.position).normalized;
            rb.velocity = new Vector2(knockbackdir.x * knockbackforce, rb.velocity.y);
        }
        
        StartCoroutine(ResetHurtState());
    }
    
    void Die()
    {
        // 停止移动
        rb.velocity = Vector2.zero;
        
        // 设置死亡状态
        EnemyMovement enemyMovement = GetComponent<EnemyMovement>();
        if(enemyMovement != null)
        {
            enemyMovement.currentState = EnemyMovement.EnemyState.Dead;
        }
        
        // 播放死亡动画
        anim.SetBool("dead", true);
        
        // 禁用碰撞器（可选，防止死亡后还能被攻击）
        GetComponent<Collider2D>().enabled = false;
    }
    
    // 动画事件：死亡动画播放完毕时调用
    public void OnDeathAnimationEnd()
    {
        Debug.Log("死亡动画播放完毕，销毁敌人");
        Destroy(gameObject);
    }
    
    IEnumerator ResetHurtState()
    {
        yield return new WaitForSeconds(0.3f);
        
        EnemyMovement enemyMovement = GetComponent<EnemyMovement>();
        if(enemyMovement != null)
        {
            enemyMovement.currentState = EnemyMovement.EnemyState.idle;
        }
        
        anim.SetBool("ishurt", false);
    }
}