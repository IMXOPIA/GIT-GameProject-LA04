using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    AudioManager audioManager;

    private void Awake()
    {
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null)
        {
            audioManager = audioObj.GetComponent<AudioManager>();
        }
        else
        {
            Debug.LogError("No GameObject with tag 'Audio' found in the scene.");
        }
    }

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 15f;
    public float footstepInterval = 0.5f;
    private float footstepTimer;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;

    private bool IsGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float move = Input.GetAxisRaw("Horizontal");

        // GERAK
        rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);

        // ANIMASI
        anim.SetBool("IsRunning", move != 0);

        // FOOTSTEP TIMER
        if (move != 0 && IsGrounded)
        {
            footstepTimer -= Time.deltaTime;

            if (footstepTimer <= 0)
            {
                audioManager.playSFX(audioManager.walk);
                footstepTimer = footstepInterval;
            }
        }
        else
        {
            footstepTimer = 0;
        }

        // FLIP
        if (move != 0)
        {
            sr.flipX = move < 0;
        }

        // GROUND CHECK
        IsGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        anim.SetBool("IsGrounded", IsGrounded);

        // JUMP
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            anim.SetTrigger("Jump");
            audioManager.playSFX(audioManager.jump);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}