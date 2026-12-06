using UnityEngine;

public class GreenEnemyShooter : MonoBehaviour
{

    public GameObject fireball;
    public GameObject enemySfx;

    private float fireballWait = 1;
    private float fireballTimer = 0;


    void Start()
    {
        
    }

    void Update()
    {

        fireballTimer += Time.deltaTime;

        if(fireballTimer > fireballWait)
        {
            Instantiate(fireball, transform.position, Quaternion.identity);
            fireballTimer = 0;
            fireballWait = Random.Range(2f, 3f);
        }
        
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("PlatformerPlayer"))
        {
            Destroy(gameObject);
        }
    } 
    
    public void GotHit()
    {
        
        GameObject temp = Instantiate(enemySfx, transform.position, Quaternion.identity);
        Destroy(temp, 2.0f);
        //Destroy(collision.gameObject);
    }
}
