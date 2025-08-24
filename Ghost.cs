using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ghost : MonoBehaviour
{

    public GameObject objectToSpawn;

    public GameObject buildEffect;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        transform.position = mousePos;

        if(Input.GetMouseButtonDown(0))
        {
            Instantiate(buildEffect, transform.position, Quaternion.identity);
            Instantiate(objectToSpawn,transform.position, Quaternion.identity); // Rotation doesnt matter so default rotation applied after final comma
            Destroy(gameObject);
        }
    }
}