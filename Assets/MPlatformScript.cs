using UnityEngine;

public class MPlatformScript : MonoBehaviour
{
    public GameObject player;
    public BoxCollider2D hitbox;
    public bool goLeft;
    public GameObject rider;

    public Vector3 prevPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (transform.position.x < -6)
        {
            goLeft = false;
        }

        if (transform.position.x > 6)
        {
            goLeft = true;
        }

        if (goLeft)
        {
            transform.position = new Vector2(transform.position.x - 0.05f, transform.position.y);
        }
        else
        {
            transform.position = new Vector2(transform.position.x + 0.05f, transform.position.y);
        }

        if (player.transform.position.y >= transform.position.y)
        {
            hitbox.enabled = true;
        }
        else
        {
            hitbox.enabled = false;
        }

        if (rider != null)
        {
            Vector3 positionDifference = transform.position - prevPos;
            rider.transform.position += positionDifference;
        }

        prevPos = transform.position;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        rider = collision.gameObject;
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        rider = null;
    }
}
