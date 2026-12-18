using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FullHealthPickup : MonoBehaviour
{
    public GameObject fullHealthEffect;

    private void Start()
    {
        if (fullHealthEffect == null)
            Debug.Log("Full Health Effect is null");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Heal up the player to players maximum health if colliding with the player
        if (collision.CompareTag("Player"))
        {
            Health playerHealth = collision.gameObject.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.ReceiveHealing(playerHealth.maximumHealth);
                if(fullHealthEffect != null)
                {
                    Instantiate(fullHealthEffect, transform.position, Quaternion.identity, null);
                }
            }
            else
            {
                Debug.Log("Health component on player is null");
            }

            Destroy(this.gameObject);
        
        }
    }
}
