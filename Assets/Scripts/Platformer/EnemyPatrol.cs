using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 4;
    public Transform pointLeft;
    public Transform pointRight;
    public bool takingDamage = false;
    public bool isDead = false;
    public GameObject enemySfx;


    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Transform currentPoint;
    private Animator animator;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        currentPoint = pointRight.transform;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        Vector2 point = currentPoint.position - transform.position;
        if(!takingDamage){
            if(currentPoint == pointRight) rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
            else rb.linearVelocity = new Vector2(-speed, rb.linearVelocity.y);
        }
        else{
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
        if(isDead){
            Destroy(gameObject);
        }

        if(Mathf.Abs(transform.position.x - currentPoint.position.x) < 0.5f)
        {
            if(currentPoint == pointRight) 
            {
                currentPoint = pointLeft;
                sprite.flipX = true;
            }
            else 
            {
                currentPoint = pointRight;
                sprite.flipX = false;
            }
        }
    }

    public void GotHit()
    {
        animator.Play("EnemyDeath");
        GameObject temp = Instantiate(enemySfx, transform.position, Quaternion.identity);
        Destroy(temp, 2.0f);
        //Destroy(collision.gameObject);
    }
}
