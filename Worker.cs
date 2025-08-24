using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Worker : MonoBehaviour
{

    bool isSelected;

    public LayerMask resourceLayer;

    public float collectDistance;

    Resource currentResource; // A variable of the resource script type and will store the type of resource being collected

    public float timeBetweenCollect;
    float nextCollectTime;
    public int collectAmount;

    GameObject bloodAltar;

    public float distanceToAltar;

    public GameObject resourcePopUp;

    public float TimeForPopUp;
    float nextPopUpTime;

    private AudioSource source;

    public GameObject deathSound;

    // Start is called before the first frame update
    void Start()
    {
        source = GetComponent<AudioSource>();
        bloodAltar = GameObject.FindGameObjectWithTag("Altar");
    }

    // Update is called once per frame
    void Update()
    {
       if (isSelected == true)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;

            transform.position = mousePos;
        } else
        {
            
            if(Vector3.Distance(transform.position, bloodAltar.transform.position) <= distanceToAltar)
            {
              Instantiate(deathSound);
              ResourceManager.instance.AddSacrificedWorker();
              Destroy(gameObject);
            }

            Collider2D col = Physics2D.OverlapCircle(transform.position, collectDistance, resourceLayer); // Creates an invisible circle and detects if the circle touches a game object with the resource layer and stores the collider components within col
            if (col != null && currentResource == null)
            {
                currentResource = col.GetComponent<Resource>(); // col a Collider2D so have to get the Resource component from the collision
            } else
            {
                currentResource = null;
            }

            if (currentResource != null)
            {
                if(Time.time > nextCollectTime) // Time.time is in game time
                {
                    nextCollectTime = timeBetweenCollect + Time.time;
                    currentResource.resourceAmount -= collectAmount; // minusing the total resource amount of resource using the amount collected
                    ResourceManager.instance.AddResource(currentResource.resourceType, collectAmount); // ResourceManager.instance gains access to resource manager script and current resource. resource type is the current resource the worker is mining
                    Instantiate(resourcePopUp, transform.position, Quaternion.identity);

                    /*if (Time.time > nextPopUpTime)
                    {
                        Destroy(resourcePopUp);
                        nextPopUpTime = TimeForPopUp + Time.time;
                    }*/
                }
            }
        }
    }

    private void OnMouseDown()
    {
        source.Play();
        isSelected = true;
    }

    void OnMouseUp()
    {
        isSelected = false;
    }
}