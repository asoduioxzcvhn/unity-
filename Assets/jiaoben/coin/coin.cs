using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using UnityEngine;

public class coin : MonoBehaviour
{
    [SerializeField] public GameObject player;
    PlayerMovement pm;
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("player"))
        {
            Destroy(gameObject);
        }
    }
}
