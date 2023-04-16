using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fish : MonoBehaviour
{
    GameSession gameSession;

    void Start()
    {
        gameSession = FindObjectOfType<GameSession>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Mouth")
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
        gameSession.AddScore(1);
    }
}
