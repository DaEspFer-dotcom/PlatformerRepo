using UnityEngine;

public class MovingPlat : MonoBehaviour
{

    public Vector2 pos1;
    public Vector2 pos2;
    public Vector3 currentPos;
    public float speed = 2f;

    private Vector3 pos1_vec, pos2_vec;



    void Start()
    {
        pos1_vec = new Vector3(pos1.x, pos1.y,0);
        pos2_vec = new Vector3(pos2.x, pos2.y,0);
        currentPos = pos1_vec;
    }

    void Update()
    {
        transform.position = Vector2.Lerp(transform.position, currentPos, speed * Time.deltaTime);
        if(Vector3.Distance(transform.position,currentPos) < .5f)
        {
            if(currentPos == pos1_vec) currentPos = pos2_vec;
            else currentPos = pos1_vec;
        }
    }
}
