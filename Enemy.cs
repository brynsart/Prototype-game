using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{

    public float speed;

    public float minX, maxX, minY, maxY;

    Vector3 currentTarget;

    public GameObject blood;

    // Start is called before the first frame update
    void Start()
    {
        currentTarget = GetRandomPosition();
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(transform.position, currentTarget) > 0.5f)
        {
            transform.position = Vector3.MoveTowards(transform.position, currentTarget, speed * Time.deltaTime); // Speed is * by deltaTime so that the movement is framerate independent so it is fair with all pc's
        } else
        {
            currentTarget = GetRandomPosition();
        }
        
    }


    Vector3 GetRandomPosition() // Type so has to return the vector3 type
    {
        Vector3 randomPosition = new Vector3(Random.Range(minX,maxX), Random.Range(minY,maxY), 0);
        return randomPosition;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Altar")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        if(collision.tag == "Trap")
        {
            Destroy(collision.gameObject);
            Instantiate(blood, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }

        if(collision.tag == "Human")
        {
            Destroy(collision.gameObject);
            Instantiate(blood, transform.position, Quaternion.identity);
        }
    }
}