using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class totkPlayer : MonoBehaviour
{
   
    public float score = 0f;         // The player's score
    public float scoreMultiplier = 1f; // Base multiplier, you can tweak

    public GameObject ray;

    private Vector3 accelBaseline;
    private Vector3 accelBaseline2;

    private Vector3 tiltBaseline;
    private Vector3 tiltBaseline2;

    public float deadZone;

   
    public float tiltThresh;

    public float jumpThresh;
    public float jumpForce;
    public bool jumped;
    public bool isGrounded;

    public Rigidbody rb;

    public float accelMagnitude;

    public GameObject cam;

   // public bool usingRune;

    public GameObject ascendObj;

    public Camera fpsCam;


    public Vector3 rayOrigin1; // = transform.position + new Vector3(0, 1, 0); //fpsCam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0.0f));    // fpsCam.transform.position; //
    public Vector3 rayOrigin2; //

    public RaycastHit hit1;

    public bool usingRune;


    public bool usingAscend;
    public bool usingRecall;
    public bool usingStasis;


    public GameObject stasisOBJ;

    public float stasisTime;
    public float origStasisTime;
    public bool stasissed;

    public Material stasisMat;

    public float stasisLaunchMultiplier;

    public Vector3 launchDir;


    public float recallTime;
    public float OrigRecallTime;
    public bool recalled;


    public Vector3[] recallPos;

    public Collider pickaxe;

    public float launchAmount;


    public GameObject recallOBJ;

    public GameObject[] abilityUsing;

    public GameObject stasisArrowPrefab;
    public GameObject stasisArrow;


    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // Prevent falling over

        stasisTime = origStasisTime;
        recallTime = OrigRecallTime;

        pickaxe.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
       
        //runes

        Ascend();

        Recall();

        Stasis();

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            //simulate pickaxe swing to break build in front of player

            pickaxe.enabled = true;

            // gen.pickaxing = true;
        }

        if (Input.GetKeyUp(KeyCode.Mouse0))
        {
            pickaxe.enabled = false;
        }

        if (usingAscend)
        {
            abilityUsing[0].SetActive(true);

            abilityUsing[1].SetActive(false);
            abilityUsing[2].SetActive(false);
        }

        else if (usingStasis)
        {
            abilityUsing[1].SetActive(true);

            abilityUsing[0].SetActive(false);
            abilityUsing[2].SetActive(false);
        }

        else if (usingRecall)
        {
            abilityUsing[2].SetActive(true);

            abilityUsing[1].SetActive(false);
            abilityUsing[0].SetActive(false);
        }

        else
        {
            abilityUsing[0].SetActive(false);
            abilityUsing[1].SetActive(false);
            abilityUsing[2].SetActive(false);
        }


        if (transform.position.y < -5)
        {
            //reload scene

            string currentSceneName = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(currentSceneName);
        }
    }

    public void Ascend()
    {


        //if start ascend check, move cam up and check possible areas
        if (Input.GetKeyDown(KeyCode.Alpha1) && !usingAscend)
        {

            //move cam up - change to over time so smooth


            //need to change cam rotation with new 3rd person cam movement

            cam.transform.rotation = Quaternion.Euler(new Vector3(-30, 0, 0));

            usingAscend = true;

            Debug.Log("Ascend mode");


            usingStasis = false;
            usingRecall = false;


        }


        //if under valid area - raycast up?

        //    Vector3 rayOrigin1 = transform.position + new Vector3(0, 1, 0); //fpsCam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0.0f));    // fpsCam.transform.position; //

        //   RaycastHit hit1;

        rayOrigin1 = transform.position + new Vector3(0, 1, 0); //fpsCam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0.0f));    // fpsCam.transform.position; //

        RaycastHit hit1;

        if (Physics.Raycast(rayOrigin1, transform.up, out hit1, 4)) //change height to needed
        {
            if (hit1.collider.CompareTag("surface"))  // || hit1.collider.CompareTag("gibs") || hit1.collider.CompareTag("boss") || hit1.collider.CompareTag("portals1"))
            {
                ascendObj = hit1.collider.gameObject;
            }

            else
            {
                ascendObj = null;
            }
        }

        else
        {
            ascendObj = null;
        }



        if (ascendObj != null)
        {
            //if press use buttons
            if (Input.GetKeyDown(KeyCode.Mouse0) && usingAscend)
            {

                //move player up

                //get object
                //player move above object

                transform.position = ascendObj.transform.position + new Vector3(0, 0.5f, 0);



                cam.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));



                usingAscend = false;

            }
        }



        //cancel
        if (Input.GetKeyDown(KeyCode.Escape) && usingAscend)
        {
            cam.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));



            usingAscend = false;
        }

    }


    public void Recall()
    {
        //button to activate
        if (Input.GetKeyDown(KeyCode.Alpha2) && !usingRecall)
        {

            //freeze player but allow cam to move



            usingRecall = true;

            Debug.Log("Recall mode");

            usingAscend = false;
            usingStasis = false;

            //when object highlighted

            //when press button
            //object reverses time for x seconds

            //record data eg position and then reverse
        }

        //main recall function here:

        if (usingRecall)
        {
            //find object, activate



            //recalled = true;
        }

        /*
        if (recalled)
        {
            recallTime--;

            if (recallTime <= 0)
            {
               // recalled = false;
                recallTime = OrigRecallTime;
            }
        }
        */

        //recalling object

        //record data eg position and then reverse?

        //eg array of pos every second for 5 seconds
        //then when recall, move in reverse order of the array to old positions
        //if stop recall midway, stop moving through array + enable normal movement
        //then reset array?

        //^so new array of movement for next recall

        //or add cooldown?



        //need way to track every object
        //maybe array is in own object script - so each object tracks own movement then this script uses the array of the chosen object



        //cancel
        if (Input.GetKeyDown(KeyCode.Escape) && usingRecall)
        {
           // cam.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));

            usingRecall = false;
        }

    }


    public void Stasis()
    {
        if (Input.GetKeyDown(KeyCode.Alpha3) && !usingStasis)
        {
            usingStasis = true;

            Debug.Log("Stasis mode");

            usingAscend = false;
            usingRecall = false;
        }


        //cancel
        if (Input.GetKeyDown(KeyCode.Escape) && usingStasis)
        {
            //cam.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));

            usingStasis = false;
        }


        if (stasissed)
        {
            stasisTime--;

            if (stasisTime <= 0)
            {
                stasissed = false;

                stasisTime = origStasisTime;
            }

            //display arrow

            //arrow prefab, come out object, rotate and extend based on power
        }


        //while stasissed, momentum build

        //as hit, build up momentum value

        //last place hit decides launch direction

        if (stasissed)
        {

            if (Input.GetKeyDown(KeyCode.L))
            {
               // stasisLaunchMultiplier += 1;
            }

            //change to clicking when nearby
            //check nearby with distance or trigger area


            //change to be actual direction

             //launchDir = transform.forward;


            //opposite of direction hit from?

            
        }

        if (!stasissed)
        {
            if (stasisLaunchMultiplier > 0)
            {
                //apply launch

                if (stasisOBJ != null)
                {
                    Rigidbody rbody = stasisOBJ.GetComponent<Rigidbody>();
                    rbody.isKinematic = false;
                    rbody.AddForce(launchDir * stasisLaunchMultiplier, ForceMode.Impulse);

                    //add small up force
                    rbody.AddForce(transform.up * stasisLaunchMultiplier/2, ForceMode.Impulse);

                    stasisLaunchMultiplier = 0;
                    stasisOBJ = null;


                    usingStasis = false;

                    if (stasisArrow != null)
                    {
                        Destroy(stasisArrow);
                    }
                }
            }

            if (stasisOBJ != null)
            {
               
                stasisLaunchMultiplier = 0;
                stasisOBJ = null;
            }
        }


       

        if (usingStasis)
        {
            //main stasis function


            //if point at object + click, freeze object

            //use raycast out to object + canvas image to show where aiming - like crosshair

            rayOrigin2 = transform.position + new Vector3(0, -0.3f, 0.5f); //fpsCam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0.0f));    // fpsCam.transform.position; //

            RaycastHit hit1;

            //raycast or mouse click obj

            //change raycast to transform.forward of where looking / point looking

            //stasisOBJ = FindObjectOfType<StasisObject>().gameObject;

            
            /*
            if (Physics.Raycast(rayOrigin2, ray.transform.forward, out hit1, 20)) // Color.yellow 
            {
                Debug.Log(hit1.collider.tag);

                Debug.DrawRay(transform.position, ray.transform.forward * hit1.distance, Color.yellow);

                if (hit1.collider.CompareTag("object")) 
                {
                    stasisOBJ = hit1.collider.gameObject;


                 //   Renderer rend = stasisOBJ.GetComponent<Renderer>();

                 //   rend.material = stasisMat;
                    
                }

                else
                {
                    //
                    stasisOBJ = null;
                }
            }

            else
            {
                Debug.DrawRay(transform.position, ray.transform.forward * 1000, Color.red);
                //
                stasisOBJ = null;
            }
            */

            if (stasisOBJ != null)
            {
                //if press use buttons
                if (Input.GetKeyDown(KeyCode.Mouse0) && usingStasis && !stasissed)
                {

                    //freeze stasis object, set timer to unfreeze

                    //and allow momentum build up

                    Rigidbody rbody = stasisOBJ.GetComponent<Rigidbody>();

                    rbody.isKinematic = true;

                    stasissed = true;
                    //usingAscend = false;

                }
            }

        }

    }


    void OnCollisionEnter(Collision collision)
    {
        isGrounded = true;
        jumped = false;
    }

    void OnCollisionExit(Collision collision)
    {
        isGrounded = false;

        cam.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));

        usingAscend = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == stasisOBJ)
        {
            if (stasissed)
            {
                stasisLaunchMultiplier += launchAmount;

                //set launch direction to opposite where player is

                //direction from player to object


                launchDir = (stasisOBJ.transform.position - transform.position).normalized;

                launchDir = new Vector3(launchDir.x, 1, launchDir.z);

                if (stasisLaunchMultiplier != 0)
                {
                    //spawn + scale arrow and rotate to face launch direction

                    if (stasisArrow == null)
                    {

                        stasisArrow = Instantiate(stasisArrowPrefab, stasisOBJ.transform.position, Quaternion.identity);
                    }

                    stasisArrow.transform.localScale = new Vector3(1, 1, (stasisLaunchMultiplier/2));

                   // stasisArrow.transform.rotation = Quaternion.Euler(launchDir);    //new Quaternion(launchDir,4f);


                   // stasisArrow.transform.eulerAngles = (launchDir);    //new Quaternion(launchDir,4f);



                    // rotate arrow to point along the (normalized) launch direction
                  //  if (launchDir.sqrMagnitude > 0.0001f)
                    {
                        Quaternion targetRot = Quaternion.LookRotation(launchDir.normalized, Vector3.up);
                        stasisArrow.transform.rotation = targetRot;
                    }
                }

                //directionVector = (targetPosition - currentPosition).normalized;
            }
        }
    }


    //movement + cam look (3rd player)

    //move

    /*

    if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
    {
        transform.position = transform.position + (transform.forward * scoreMultiplier);
    }

    if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
    {
        transform.position = transform.position + (-transform.forward * scoreMultiplier);
    }

    //rotate

    if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
    {

        transform.position = transform.position + (-transform.right * scoreMultiplier);
        // transform.eulerAngles += new Vector3(0, -1, 0);
    }

    if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
    {

        transform.position = transform.position + (transform.right * scoreMultiplier);
        // transform.eulerAngles += new Vector3(0, 1, 0);
    }



    //jump
    if (Input.GetKeyDown(KeyCode.Space))
    {
        if (!jumped)
        {
            rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);

            Debug.Log("jump");

            jumped = true;
        }
    }

    //mouse look

    */


}
