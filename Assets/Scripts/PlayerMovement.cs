using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float flySpeed = 7f;
    [SerializeField] bool canFly = true;

    Rigidbody2D rb;
    float horizontalInput;
    bool isFlying;
    bool isKnockedBack;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        horizontalInput = 0f;
        isFlying = false;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed ||
                Keyboard.current.leftArrowKey.isPressed)
            {
                horizontalInput = -1f;
            }

            if (Keyboard.current.dKey.isPressed ||
                Keyboard.current.rightArrowKey.isPressed)
            {
                horizontalInput = 1f;
            }

            if (canFly)
            {
                isFlying = Keyboard.current.spaceKey.isPressed;
            }
        }
    }

    void FixedUpdate()
    {
        if (isKnockedBack)
        {
            return;
        }

        float verticalVelocity = rb.linearVelocity.y;

        if (canFly && isFlying)
        {
            verticalVelocity = flySpeed;
        }
        else if (canFly && verticalVelocity > 0)
        {
            verticalVelocity = 0;
        }

        rb.linearVelocity = new Vector2(
            horizontalInput * moveSpeed,
            verticalVelocity
        );
    }

    public void StartKnockback()
    {
        isKnockedBack = true;
        Invoke(nameof(EndKnockback), 0.3f);
    }

    void EndKnockback()
    {
        isKnockedBack = false;
    }
}