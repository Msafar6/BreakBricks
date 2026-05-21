using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class objDestroy : MonoBehaviour
{
    public int totalbricks;
    int bricksbroken;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "ball")
        {
            bricksbroken++;
            if (bricksbroken==totalbricks) 
            {
                Debug.Log("Level 1 completed");

            }
           // Debug.Log(gameObject.name);

            Destroy(gameObject);
        }

    }
}
