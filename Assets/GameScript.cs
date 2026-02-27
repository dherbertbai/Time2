using TMPro;
using UnityEngine;
using OnCollisionEnter2D = Unity.VisualScripting.OnCollisionEnter2D;
using static UnityEngine.Random;

public class GameScript : MonoBehaviour
{
    public GameObject heal;
    public GameObject mart;
    public GameObject player;
    public float health;
    public float clock;
    public float count;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = 30f;
        clock = 0;
        count = 30;
    }

    // Update is called once per frame
    void Update()
    {
        if (count < 30)
        {
            clock += Time.fixedDeltaTime;
        }
        if (clock >= 10)
        {
            Instantiate(heal, transform.position = new Vector3(Random.Range(-8f, 8f), Random.Range(-2.9f, 1.5f), 0f), Quaternion.identity);
            count += 1;
            clock = 0;
        }

        if (health <= 0)
        {
            Destroy(player);
        }
    }

    public void Hurt()
    {
        Debug.Log("Hurt Found");
        mart.transform.position += new Vector3(Random.Range(-8f, 8f), 20f, 0f);
        health -= 5f;
        count -= 5;
    }
    public void Heal()
    {
        if (health < 30)
        {
            health += 1f;
        }
    }
}
