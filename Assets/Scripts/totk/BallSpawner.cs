using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallSpawner : MonoBehaviour
{

    public GameObject ball;

    public float spawnInterval;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.frameCount %  spawnInterval == 0)
        {
            Instantiate(ball, transform.position, Quaternion.identity);
        }
    }
}
