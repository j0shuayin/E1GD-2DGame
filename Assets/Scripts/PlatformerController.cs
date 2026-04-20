using UnityEngine;
using UnityEngine.InputSystem;

public class PlatformerController : MonoBehaviour
{
    public float speed;
    public float jumpForce;
    private Rigidbody2D rb;
    private bool dj;
    
    bool onGround = false;
    bool isFacingRight = true;
    
    private Animator playerAnim;
    private SpriteRenderer playerSR;
    
    public int coinsCollected = 0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerAnim = GetComponent<Animator>();
        playerSR = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        playerAnim.SetBool("isRunning", rb.linearVelocity.x != 0);
        playerAnim.SetBool("isGrounded", onGround);
    }
    
    void OnMove(InputValue value)
    {
        Vector2 v = value.Get<Vector2>();
        Debug.Log(v);
        
        rb.linearVelocity = new Vector2(v.x * speed, rb.linearVelocity.y);
        if (v.x < 0 && isFacingRight)
        {
            playerSR.flipX = true;
            isFacingRight = false;
        }
        if (v.x > 0 && !isFacingRight)
        {
            playerSR.flipX = false;
            isFacingRight = true;
        }
    }
    
    void OnJump()
    {
        if (onGround)
        {
            rb.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
            dj = true;
        }
    }
    
    void OnDoubleJump()
    {
        if (dj)
        {
            dj = false;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, (rb.linearVelocity.y > 0) ? rb.linearVelocity.y : 0);
            rb.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
        }
    }
    
    void OnTeleport()
    {
        rb.MovePosition(new Vector2(rb.position.x, rb.position.y + 5f));
    }
    
    void OnTriggerEnter2D()
    {
        onGround = true;
    }
    
    void OnTriggerExit2D()
    {
        onGround = false;
    }
}
