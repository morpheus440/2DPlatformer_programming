using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float coyoteTime = 0.2f;
    private float coyoteTimeCounter;
    public LayerMask groundLayer;
    public float fallingSpeed = 10f;
    public float gravity = 1f;
    public float jumpAmount = 1f;
    public float jumpTime = 1f;
    public Transform touchingGround;
    public float touchingGroundRadius = 0.5f;
    public float movementSpeed = 5f;
    private Rigidbody2D rigidBodyGet;
    public int whichWay = 1;

    public enum FacingDirection
    {
        left, right
    }

    void Start()
    {
        
        rigidBodyGet = GetComponent<Rigidbody2D>();
        rigidBodyGet.gravityScale = 0;
    }

    void Update()
    {

        Vector2 playerInput = new Vector2();

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            playerInput.x = -1;
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            playerInput.x = 1;
        }

        if (IsGrounded())
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && coyoteTimeCounter > 0)
        {
            Jump();
            coyoteTimeCounter = 0;
        }

        if(!IsGrounded())
        {

            float fallDown = rigidBodyGet.linearVelocity.y - gravity * Time.deltaTime;

            rigidBodyGet.linearVelocity = new Vector2(rigidBodyGet.linearVelocity.x, Mathf.Max(fallDown, -fallingSpeed));
        }

        MovementUpdate(playerInput);
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        if (playerInput.x == -1)
        {
            rigidBodyGet.linearVelocity = new Vector2(-movementSpeed, rigidBodyGet.linearVelocity.y);
            whichWay = 1;
        }

        if (playerInput.x == 1)
        {
            rigidBodyGet.linearVelocity = new Vector2(movementSpeed, rigidBodyGet.linearVelocity.y);
            whichWay = 2;
        }

        if (playerInput.x == 0)
        {
            rigidBodyGet.linearVelocity = new Vector2(0, rigidBodyGet.linearVelocity.y);
        }
    }

    public bool IsWalking()
    {
        if(rigidBodyGet.linearVelocity.x != 0)
        {
            return true;
        }

        else
        {
            return false;
        }
    }
    public bool IsGrounded()
    {
        return Physics2D.OverlapCircle(touchingGround.position, touchingGroundRadius, groundLayer);
    }

    public FacingDirection GetFacingDirection()
    {
        if (whichWay == 1)
        {
            return FacingDirection.left;
        }
        if (whichWay == 2)
        {
            return FacingDirection.right;
        }
        else
        {
            return FacingDirection.right;
        }
    }

    private void Jump()
    {
        float jump = jumpAmount / jumpTime;

        rigidBodyGet.linearVelocity = new Vector2(rigidBodyGet.linearVelocity.x, jump);
    }
}
