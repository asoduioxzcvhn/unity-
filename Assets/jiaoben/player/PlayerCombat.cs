using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public EnemyHealth enemyHealth;
    public PlayerAttack pk;
    private float damage1 = 10f;
    private float damage2 = 20f;
    private float damage3 = 10f;
    public void gongjili(Collider2D other)
    {
        EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
        if(enemyHealth != null)
        {
            enemyHealth.playerdamage(damage1);
        }
    }
    public void gongjili2(Collider2D other)
    {
        EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
        if(enemyHealth != null)
        {
            enemyHealth.playerdamage(damage2);
        }
    }
    public void gongjili3(Collider2D other)
    {
        EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
        if(enemyHealth != null)
        {
            enemyHealth.playerdamage(damage3);
        }
    }
}
