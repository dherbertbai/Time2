using System;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public GameScript game;
    
    public Rigidbody2D rb;
    public float speed;
    public float timer;
    public bool canJump;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        speed = 500;
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.W))
        {
            timer = 1.7f;
        }

        if (canJump)
        {
            if (Input.GetKey(KeyCode.W))
            {
                if (timer <= 2.5)
                {
                    timer += Time.deltaTime*2;
                }
            }

            if (Input.GetKeyUp(KeyCode.W))
            {
                Jump(speed*timer);
            }
        }
        
    }

    void FixedUpdate()
    {
        Vector3 input = Vector3.zero;

        if (Input.GetKey(KeyCode.A))
        {
            input = input + Vector3.left;
        }
        
        if (Input.GetKey(KeyCode.D))
        {
            input = input + Vector3.right;
        }
        
        input = new Vector3(input.x * speed * Time.fixedDeltaTime, rb.linearVelocity.y, 0f);
        rb.linearVelocity = input;
    }

    void Jump(float jumpForce)
    {
        Vector3 jump = new  Vector3(0f, jumpForce, 0f);
        rb.AddForce(jump);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        
        canJump = true;
        //throw new NotImplementedException();
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        canJump = false;
        //throw new NotImplementedException();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger Entered " + other.gameObject.tag);
        if (other.CompareTag("Ouch"))
        {
            Debug.Log("Hurt Sent");
            game.Hurt();
        }
        if (other.CompareTag("Yum"))
        {
            Debug.Log("Heal Sent");
            game.Heal();
            Destroy(other.gameObject);
        }
        //throw new NotImplementedException();
    }
}
