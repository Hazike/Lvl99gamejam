using UnityEngine;
using UnityEngine.InputSystem;

public class Dolphing : MonoBehaviour
{
    Rigidbody2D myRigidbody;
    [SerializeField] float moveForce = 1f;
    [SerializeField] float turnForce = 1f;
    [SerializeField] float maxMoveSpeed = 10f;
    [SerializeField] float maxTurnSpeed = 10f;
    [SerializeField] float boostForce = 1f;
    [SerializeField] float maxBoostSpeed = 10f;
    Animator animator;
    float totalMoveForce;
    float totalMaxMoveSpeed;
    bool isFacingRight = true;
    bool isBoosting = false;
    Vector2 moveInput;
    WaterDetection waterDetection;
    float oxygenLevel;
    bool isOnWater;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        waterDetection = FindObjectOfType<WaterDetection>().GetComponent<WaterDetection>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        Move();
        oxygenLevel = waterDetection.GetOxygenLevel();
        isOnWater = waterDetection.GetIsOnWater();
        isBoosting = oxygenLevel > 0 && isOnWater ? isBoosting : false;
        if (isBoosting)
        {

            animator.SetFloat("Speed", 0.8f);

        }
        else
        {
            animator.SetFloat("Speed", 0.5f);
        }
        if (!isOnWater)
        {
            animator.SetFloat("Speed", 0f);
        }
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void OnBoost(InputValue value)
    {
            isBoosting = value.isPressed;
    }

    void Move()
    {
        totalMoveForce = isBoosting ? boostForce : moveForce;
        totalMoveForce *= Time.deltaTime;
        totalMaxMoveSpeed = isBoosting ? maxBoostSpeed : maxMoveSpeed;
        if (!waterDetection.GetIsOnWater())
        {
            return;
        }
        if (isFacingRight)
        {
            if(moveInput.x == 0)
            {
                if(moveInput.y > 0)
                {
                    myRigidbody.AddRelativeForce(new Vector2(moveInput.y * totalMoveForce, 0));
                }
                else
                {
                    myRigidbody.AddRelativeForce(new Vector2(-moveInput.y * totalMoveForce, 0));
                }
            }
            else if(moveInput.x > 0)
            {
                myRigidbody.AddRelativeForce(new Vector2(moveInput.x * totalMoveForce, 0));
            }
            myRigidbody.AddTorque(moveInput.y * turnForce);
        }
        else if (!isFacingRight)
        {
            if(moveInput.x == 0)
            {
                if(moveInput.y > 0)
                {
                    myRigidbody.AddRelativeForce(new Vector2(moveInput.y * totalMoveForce, 0));
                }
                else
                {
                    myRigidbody.AddRelativeForce(new Vector2(-moveInput.y * totalMoveForce, 0));
                }
            }
            else if(moveInput.x < 0)
            {
                myRigidbody.AddRelativeForce(new Vector2(-moveInput.x * totalMoveForce, 0));
            }
            myRigidbody.AddTorque(-moveInput.y * turnForce);
        }
        if (myRigidbody.velocity.magnitude > totalMaxMoveSpeed)
        {
            myRigidbody.velocity = myRigidbody.velocity.normalized * totalMaxMoveSpeed;
        }
        if (myRigidbody.angularVelocity > maxTurnSpeed)
        {
            myRigidbody.angularVelocity = maxTurnSpeed;
        }
        else if (myRigidbody.angularVelocity < -maxTurnSpeed)
        {
            myRigidbody.angularVelocity = -maxTurnSpeed;
        }
        if(moveInput.x > 0 && !isFacingRight && (transform.localEulerAngles.z >= 270 || transform.localEulerAngles.z <= 90))
        {
            Flip();
        }
        else if(moveInput.x < 0 && isFacingRight && (transform.localEulerAngles.z <= 270 && transform.localEulerAngles.z >= 90))
        {
            Flip();
        }
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        transform.localScale = new Vector3(transform.localScale.x, -transform.localScale.y, transform.localScale.z);
    }

    public bool GetIsBoosting()
    {
        return isBoosting;
    }

}
