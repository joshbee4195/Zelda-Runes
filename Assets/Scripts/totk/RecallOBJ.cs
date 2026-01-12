using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class RecallOBJ : MonoBehaviour
{

    public bool isRewinding;


    public List<Vector3> positions;

    public List<PointInTime> PointsInTime;

    public Rigidbody rb;


    public totkPlayer Player;


    // Start is called before the first frame update
    void Start()
    {
        //positions = new List<Vector3>();
        PointsInTime = new List<PointInTime>();

        rb = GetComponent<Rigidbody>();


        Player = FindObjectOfType<totkPlayer>();
    }

   

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
       //     StartRewind();
        }

        if (Input.GetKeyUp(KeyCode.Return))
        {
       //     StopRewind();
        }


        //if player recalling, start
        //when player stop, stop


    }


    public void FixedUpdate()
    {
        if (isRewinding)
        {
            Rewind();
        }

        else
        {
            Record();
        }
    }

    public void StartRewind()
    {
        isRewinding = true;

        rb.isKinematic = true;
    }

    public void StopRewind()
    {
        isRewinding = false;

        rb.isKinematic = false;


        Player.recallOBJ = null;

        Player.recalled = false;

    }

    public void Record()
    {
        //positions.Insert(0, transform.position);

        if (PointsInTime.Count > Mathf.Round((1f / Time.fixedDeltaTime) * 5f))
        {
            PointsInTime.RemoveAt(PointsInTime.Count - 1);
        }

        PointsInTime.Insert(0, new PointInTime(transform.position, transform.rotation));
    }

    public void Rewind()
    {
        if (PointsInTime.Count > 0)
        {
            PointInTime point = PointsInTime[0];

            //transform.position = positions[0];
            transform.position = point.position;
            transform.rotation = point.rotation;

            // positions.RemoveAt(0);

            PointsInTime.RemoveAt(0);
        }

        else
        {
            StopRewind();
        }
    }


    public void OnMouseDown()
    {
        //recall object

        

        if (Player.usingRecall && !Player.recalled)
        {
            Player.recallOBJ = gameObject;


           // rb.isKinematic = true;

            Player.recalled = true;

            StartRewind();
        }
    }
}
