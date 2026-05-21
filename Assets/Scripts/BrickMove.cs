using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
public class BrickMove : MonoBehaviour
{
   

    public GameObject Brick;
    Touch touchsc;
    Vector2 force;
    float maxBounceAngle=75;
     float spead=35;
    
    PhotonView view;
    private void Start()
    {
        view = GetComponent<PhotonView>();
    }

    private void FixedUpdate()
    {
        //if (view.IsMine)
        //{
        //    if (Input.GetKey("a"))
        //    {
        //        force = new Vector2(-1, 0);
        //        this.GetComponent<Rigidbody2D>().AddForce(force * spead);
        //    }
        //    else if (Input.GetKey("d"))
        //    {
        //        force = new Vector2(1, 0);
        //        this.GetComponent<Rigidbody2D>().AddForce(force * spead);

        //    }

        //    if (Input.touchCount > 0)
        //    {

        //        touchsc = Input.GetTouch(0);
        //        if (touchsc.phase == TouchPhase.Moved)
        //        {
        //            // Ball.GetComponent<Transform>().transform.position = new Vector3(transform.position.x + touchsc.deltaPosition.x, transform.position.y, transform.position.z+ touchsc.deltaPosition.y);
        //            Vector2 force = new Vector2(touchsc.deltaPosition.x*Time.fixedDeltaTime, 0);
        //            Brick.GetComponent<Rigidbody2D>().AddForce(force * spead);

        //            //Debug.Log("New Position of Ball : " + Brick.transform.position);
        //        }

        //    }
        //}
        if (Input.GetKey("a"))
        {
            force = new Vector2(-1, 0);
            this.GetComponent<Rigidbody2D>().AddForce(force * spead);
        }
        else if (Input.GetKey("d"))
        {
            force = new Vector2(1, 0);
            this.GetComponent<Rigidbody2D>().AddForce(force * spead);

        }
        if (Input.touchCount > 0)
        { 
           

            touchsc = Input.GetTouch(0);
            if (touchsc.phase == TouchPhase.Moved)
            {
                // Ball.GetComponent<Transform>().transform.position = new Vector3(transform.position.x + touchsc.deltaPosition.x, transform.position.y, transform.position.z+ touchsc.deltaPosition.y);
                Vector2 force = new Vector2(touchsc.deltaPosition.x * Time.fixedDeltaTime, 0);
                Brick.GetComponent<Rigidbody2D>().AddForce(force * spead);

                //Debug.Log("New Position of Ball : " + Brick.transform.position);
            }

        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        ball thisball = collision.gameObject.GetComponent<ball>();
        if (thisball != null)
        {

            Vector3 brick = this.transform.position;
            Vector2 ContactPoint = collision.GetContact(0).point;

            float offset = brick.x - ContactPoint.x;
            float width = collision.otherCollider.bounds.size.x / 2;

            float currentAngle = Vector2.SignedAngle(Vector2.up, thisball.GetComponent<Rigidbody2D>().velocity);
            float BounceAngle = (offset / width) * this.maxBounceAngle;
            float NewAngle = Mathf.Clamp(currentAngle + BounceAngle, -this.maxBounceAngle, this.maxBounceAngle);

            Quaternion rotation = Quaternion.AngleAxis(NewAngle, Vector3.forward);
            thisball.GetComponent<Rigidbody2D>().velocity = rotation * Vector2.up * thisball.GetComponent<Rigidbody2D>().velocity.magnitude;

        }
    }

}
