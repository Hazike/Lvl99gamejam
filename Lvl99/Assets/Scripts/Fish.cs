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
    [SerializeField] int points = 1;
    float nextTime = 0f;
    [SerializeField] DolphinDetection dolphinDetection;
    [SerializeField] AudioClip fishDieSound;
    AudioSource audioSource;
    bool isOnDanger;
    Transform dolphinTransform;

    void Start()
    {
        myRigidBody = GetComponentInParent<Rigidbody2D>();
        gameSession = FindObjectOfType<GameSession>();
        dolphinTransform = FindObjectOfType<Dolphing>().transform;
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        isOnDanger = dolphinDetection.GetIsOnDanger();
        if (isOnDanger)
        {
            Vector2 direction = new Vector2(transform.position.x - dolphinTransform.position.x, transform.position.y - dolphinTransform.position.y);
            direction = direction.normalized;
            myRigidBody.AddForce(direction * Time.deltaTime * fleeForce);
            if(myRigidBody.velocity.magnitude > maxMoveSpeed)
            {
                myRigidBody.velocity = myRigidBody.velocity.normalized * maxMoveSpeed;
            }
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
        RotateToDirection();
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
            myRigidBody.velocity = -myRigidBody.velocity * 0.6f;
        }
    }

    void Die()
    {
        Destroy(transform.parent.gameObject);
        gameSession.AddScore(points);
        AudioSource.PlayClipAtPoint(fishDieSound, Camera.main.transform.position);
    }

    void AddRandomForce()
    {
        Vector2 force = new Vector2(Random.Range(-moveForce, moveForce), Random.Range(-moveForce, moveForce)); 
        myRigidBody.AddForce(force);
    }

    void RotateToDirection()
    {
        Vector2 direction = myRigidBody.velocity;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        if (transform.rotation.eulerAngles.z > 90 && transform.rotation.eulerAngles.z < 270)
        {
            transform.localScale = new Vector3(1, -1, 1);
        }
        else
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
    }
}
