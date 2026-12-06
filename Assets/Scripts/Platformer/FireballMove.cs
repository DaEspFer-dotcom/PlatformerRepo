using UnityEngine;

public class FireballMove : MonoBehaviour
{

    
    public float speed = 6;
    public int points = 100;
    
    
    void Update()
    {
        transform.Translate(-transform.right * speed * Time.deltaTime);
        if(transform.position.x < 31)
        {
            Destroy(gameObject);
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("PlatformerPlayer"))
        {
            Destroy(gameObject);
        }
    }
    
}