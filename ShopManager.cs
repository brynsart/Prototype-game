using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{

    public Ghost worker;
    public Ghost village;
    public Ghost tree;
    public Ghost crystal;
    public Ghost trap;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnShopClick(string whatItem)
    {
        if (whatItem == "worker")
        {
            Instantiate(worker); // Instantiate spawns in an object
        }
        if (whatItem == "village")
        {
            Instantiate(village); // Instantiate spawns in an object
        }
        if (whatItem == "tree")
        {
            Instantiate(tree); // Instantiate spawns in an object
        }
        if (whatItem == "crystal")
        {
            Instantiate(crystal); // Instantiate spawns in an object
        }
        if (whatItem == "trap")
        {
            Instantiate(trap); // Instantiate spawns in an object
        }
    }
}