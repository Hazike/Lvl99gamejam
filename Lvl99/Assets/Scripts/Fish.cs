using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fish : MonoBehaviour
{
    GameSession gameSession;
    Rigidbody2D myRigidBody;
    [SerializeField] float moveForce = 1f;
    [SerializeField] float delay = 1f;
    [SerializeField] float fleeForce = 1f;
    [SerializeField] float maxMoveSpeed = 5f;
    float nextTime = 0f;
    DolphinDetection dolphinDetection;
    bool isOnDanger;
    [SerializeField] Transform dolphinTransform;

    void Start()
    {
        myRigidBody = GetComponentInParent<Rigidbody2D>();
        gameSession = FindObjectOfType<GameSession>();
        dolphinDetection = FindObjectOfType<DolphinDetection>();
    }

    void Update()
    {
        isOnDanger = dolphinDetection.GetIsOnDanger();
        if (isOnDanger)
        {
            Vector2 direction = new Vector2(transform.position.x - dolphinTransform.position.x, transform.position.y - dolphinTransform.position.y);
            direction = direction.normalized;
            myRigidBody.AddForce(direction * Time.deltaTime * fleeForce);
            Debug.Log(direction);
            if(myRigidBody.velocity.magnitude > maxMoveSpeed)
            {
                myRigidBody.velocity = myRigidBody.velocity.normalized * maxMoveSpeed;
            }
            Debug.Log(myRigidBody.velocity.magnitude);
        }
        else
        {
            nextTime += Time.deltaTime;
            if (nextTime > delay)
            {
                nextTime = 0f;
                AddRandomForce();
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Mouth")
        {
            Die();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.tag == "Water")
        {
            Destroy(transform.parent.gameObject);
        }
    }

    void Die()
    {
        Destroy(transform.parent.gameObject);
        gameSession.AddScore(1);
    }

    void AddRandomForce()
    {
        Vector2 force = new Vector2(Random.Range(-moveForce, moveForce), Random.Range(-moveForce, moveForce)); 
        myRigidBody.AddForce(force);
    }
}
