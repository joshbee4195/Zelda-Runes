using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StasisObject : MonoBehaviour
{

    public Rigidbody rb;

    public List<Vector3> positions;

    public int timeThresh;

    public totkPlayer Player;

    public float speed;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        Player = FindObjectOfType<totkPlayer>();
    }

    // Update is called once per frame
    void Update()
    {
        //every second, update position list

        //when have 5, remove last and add new


        if (transform.position.y < -5)
        {
            Destroy(gameObject);
        }


        if (Input.GetKey(KeyCode.Return))
        {
          //  Recall();
        }

        if (Input.GetKeyUp(KeyCode.Return))
        {
            //     StopRewind();
        }


    }


    public void Recall() //not used
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            Player.recalled = !Player.recalled;
        }

        if (!Player.recalled)
        {
            if (Time.frameCount % timeThresh == 0)
            {
                positions.Add(transform.position);
            }

            if (positions.Count > 5)
            {
                positions.RemoveAt(0);
            }
        }

        else if (Player.recalled)
        {
            //move position backwards through list

            if (positions.Count > 1)
            {
                for (int i = positions.Count - 1; i > 0; i--)
                {
                    //move to positions[i]

                    if (transform.position != positions[i])
                    {
                        transform.LookAt(positions[i]);

                        transform.position = transform.position + transform.forward * speed;
                    }

                    //else if(transform.position == positions[i])
                    if (Vector3.Distance(transform.position, positions[i]) < 1)
                    {
                        //remove item from list

                        //  positions.Remove(positions[i]);

                        positions.RemoveAt(i);
                    }
                }

            }

            else
            {
                //check that at least 1 has been added
                if (Time.frameCount > timeThresh)
                {
                    Player.recalled = false;

                }
            }

        }

    }

    //as hit, build momentum value

    public void OnMouseDown()
    {
        //stasis object

        totkPlayer Player = FindObjectOfType<totkPlayer>();


        if (Player.usingStasis && !Player.stasissed)
        {
            Player.stasisOBJ = gameObject;


            rb.isKinematic = true;

            Player.stasissed = true;
        }
    }

}
