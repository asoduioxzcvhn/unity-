using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] GameObject jiance1;
    public Rigidbody2D rb;
    public Animator anim;
    public Transform player;
    private Vector2 spawnPos;
    public PlayerHealth playerHealth;
    public GameObject enemyhitbox;
    public EnemyHealth enemyHealth;
    private float attackrange = 1.5f;
    private float damage = 8;
    private float chaserange = 7;
    private float patrolrange = 10;
    private float idlerange = 15;
    private float patrolwidth = 2.5f;
    private float patrolspeed = 1;
    private int patroldir = 1;
    private float chasespeed = 3;
    public float attacktime = 3f;
    public float currentattacktime;
    void Start()
    {
        rb =  GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spawnPos = transform.position;
        currentattacktime = attacktime;
    }
    public enum EnemyState
    {
        idle,//发呆
        patrol,//巡逻
        Chase,//追逐玩家
        Attack,//攻击
        Hurt,//受伤
        Dead,//死亡
    }
    public EnemyState currentState;
    void Update()
    {
        if(currentattacktime > 0)
        {
            currentattacktime -= Time.deltaTime;
        }
        float distToPlayer = Vector2.Distance(transform.position,player.transform.position);
        if(currentState != EnemyState.Dead && currentState !=EnemyState.Hurt)
        if(distToPlayer <= attackrange && currentattacktime <= 0)//攻击范围
        {
            currentState = EnemyState.Attack;
        }
        else if(distToPlayer <= chaserange )//追逐范围
        {
            currentState = EnemyState.Chase;
        }
        else if(distToPlayer <= patrolrange)//巡逻范围
        {
            currentState = EnemyState.patrol;
        }
        else if(distToPlayer > idlerange)//待机范围
        {
            currentState = EnemyState.idle;
        }





        switch(currentState)
        {
            case EnemyState.idle:
            idleUpdate();
            break;
            case EnemyState.patrol:
            patrolUpdate();
            break;
            case EnemyState.Chase:
            ChaseUpdate();
            break;
            case EnemyState.Attack:
            AttackUpdate();
            break;
            case EnemyState.Hurt:
            HurtUpdate();
            break;
            case EnemyState.Dead:
            DeadUpdate();
            break;
        }
    }
    void idleUpdate()
    {
        anim.SetBool("iswalk",false);
        rb.velocity = new Vector2(rb.velocity.x * 0,rb.velocity.y);
    }
    void patrolUpdate()
    {
        Vector2 targetPos = spawnPos + new Vector2(patroldir * patrolwidth,0);
        Vector2 dir = (targetPos - (Vector2)transform.position).normalized;
        rb.velocity =  new Vector2(dir.x * patrolspeed,rb.velocity.y);
        float DistanceToEdge = Mathf.Abs(transform.position.x - targetPos.x);
        if(DistanceToEdge < 0.15f)
        {
            patroldir *= -1;
        }
        if(dir.x > 0)
        {
            transform.localScale = new Vector3(1,1,1);
        }
        else
        {
            transform.localScale = new Vector3(-1,1,1);
        }
        anim.SetBool("iswalk",true);
    }
    void ChaseUpdate()
    {
        Vector2 dir = (player.position - transform.position).normalized;
        rb.velocity = new Vector2(dir.x * chasespeed,rb.velocity.y);
        if(dir.x > 0)
        {
            transform.localScale = new Vector3(1,1,1);
        }
        else
        {
            transform.localScale = new Vector3(-1,1,1);
        }
        anim.SetBool("iswalk",true);
        anim.SetBool("isattack",false);
    }
    void AttackUpdate()
    {
        rb.velocity = new Vector2(0,rb.velocity.y);
        anim.SetBool("isattack",true);
        anim.SetBool("iswalk",false);
    }
    void HurtUpdate()
    {
        rb.velocity = new Vector2(0, rb.velocity.y);
    }
    void DeadUpdate()
    {
        rb.velocity = new Vector2(0, rb.velocity.y);
    }
    public void gongjikaiqi1()
    {
        enemyhitbox.GetComponent<Collider2D>().enabled = true;
    }
    public void gongjiguanbi()
    {
        enemyhitbox.GetComponent<Collider2D>().enabled = false;
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("player") && currentattacktime <= 0)
        {
            Debug.Log("攻击到玩家了");
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if(playerHealth != null)
            {
                playerHealth.takedamge(damage);
                currentattacktime = attacktime;

            }
        }
    }

}
