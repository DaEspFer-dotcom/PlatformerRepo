using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PlatformerMovement : MonoBehaviour
{

    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float moveDir = 0;
    public Transform groundCheck;
    public float groundCheckRadius = .2f;
    public LayerMask groundLayer;
    public GameObject sfxPlayer;
    public GameObject jumpSfx;
    public float knockbackForce = 10f;
    public LayerMask platformLayer;
    public int lifeCount = 3;
    public Image[] lives;
    public TextMeshProUGUI textbox;


    private Rigidbody2D rb;
    private bool isGrounded = false;
    private Animator animator;
    private SpriteRenderer sprite;
    private Vector3 spawnLocation;
    private bool gettingKnockback = false;
    private bool onPlatform = false;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        spawnLocation = transform.position;

    }

    void Update()
    {
        if(Input.GetKey(KeyCode.A)) moveDir = -1; //player moves left

        if(Input.GetKey(KeyCode.D)) moveDir = 1; //player moves right
        if(
            (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) || //pressing neither
            (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D))      //Pressing Both
        ) moveDir = 0;                                                //No Movement

        if(!gettingKnockback) rb.linearVelocity = new Vector2(moveDir*moveSpeed, rb.linearVelocity.y);

        if(rb.linearVelocity.x < 0) sprite.flipX = true;
        else if(rb.linearVelocity.x > 0) sprite.flipX = false;

        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        if(isGrounded || onPlatform) animator.SetBool("IsJumping", false);
        else animator.SetBool("IsJumping", true);


        if(Input.GetKeyDown(KeyCode.Space) && (isGrounded || onPlatform))
        {
            GameObject temp = Instantiate(jumpSfx, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            
        }

        if(transform.position.y < -7)
        {
            transform.position = spawnLocation;
        }

    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        onPlatform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);

        Collider2D platform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);
        if(onPlatform) transform.SetParent(platform.transform);
        else transform.SetParent(null);

        if(isGrounded) gettingKnockback = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Coin"))
        {
            GameObject temp = Instantiate(sfxPlayer, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            Destroy(collision.gameObject);
        }

        else if(collision.gameObject.CompareTag("Enemy") && (isGrounded || onPlatform))
        {
            // GameObject temp = Instantiate(enemySfx, transform.position, Quaternion.identity);
            // Destroy(temp, 2.0f);
            // Destroy(collision.gameObject);

            gettingKnockback = true;
            if(collision.transform.position.x < transform.position.x)
            {
                rb.linearVelocity = new Vector2(knockbackForce, knockbackForce);
            }
            else
            {
                rb.linearVelocity = new Vector2(-knockbackForce, knockbackForce);                
            }
        }

        else if(collision.gameObject.CompareTag("Fireball"))
        {
            lifeCount -= 1;

            if(lifeCount <= 0)
            {
                lifeCount = 0;
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }

            lives[lifeCount].enabled = false;
        }

        else if(collision.gameObject.CompareTag("win"))
        {
            textbox.text = "You Won!!!";
        }
    }
}
