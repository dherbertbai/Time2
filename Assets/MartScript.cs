using UnityEngine;

public class MartScript : MonoBehaviour
{
    public GameObject player;
    public float speed;
    public float distance;
    public float y;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = 3;
    }

    // Update is called once per frame
    void Update()
    {
		
        y = transform.position.y;
		
		
        distance = Vector2.Distance(transform.position, player.transform.position);
        transform.position = Vector2.MoveTowards(this.transform.position, player.transform.position, speed * Time.deltaTime);
    }
}
