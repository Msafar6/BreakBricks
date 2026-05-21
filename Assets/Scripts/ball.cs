using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using UnityEngine.SceneManagement;

public class ball : MonoBehaviour
{
    
    public Text playerAScore;
    public Text playerBScore;

    static int PlayerA;
    static int PlayerB;

  //  float maxBounceAngle = 65;
    public float speed=500f;

    Rigidbody2D rg;

    public GameObject Winning;
    public GameObject StartButton;
    public GameObject FadedImage;
    
    private void Awake()
    {
        rg = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Invoke("waitToStart",4);
    }

    public void waitToStart() 
    {
        FadedImage.SetActive(false);
        StartButton.SetActive(false);

        Vector2 force = Vector2.zero;
        force.x = Random.Range(-1f, 1f);
        force.y = -1f;

        rg.AddForce(force.normalized * speed);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if(collision.collider.tag=="block")
        {
            GAmeplayLevels.LevelsBlocks--;
            Debug.Log("Remaing Blocks"+GAmeplayLevels.LevelsBlocks);
            if (GAmeplayLevels.LevelsBlocks==0)
            {
                rg.AddForce(Vector2.zero);
                int currentLevel = PlayerPrefs.GetInt("Levelscompleted")+1;
                PlayerPrefs.SetInt("Levelscompleted",currentLevel);
                Debug.Log("Level Completed Scene should be Changed");
                Winning.SetActive(true);
                Winning.GetComponent<Text>().text = "You did it";
                Invoke("WaitToLoadScene",1);
            }
        }

        if (collision.collider.tag == "bottom")
        {
            Destroy(this.gameObject);
            //Winning.SetActive(true);
            //Winning.GetComponent<Text>().text = "Failed";
            SceneManager.LoadScene("FinnalScreenFail");
            //.....................For Multi player line of code.............//

            //PlayerB++;
            //playerBScore.text = " P2 Score : " + PlayerB.ToString();
            //Invoke("waitToStart", 2);
            //if (PlayerB == 5)
            //{
            //    Winning.SetActive(true);
            //    Winning.GetComponent<Text>().text = "Player B Won";
            //  Invoke("WaitToLoadScene", 3);
        }
            //}
            //if (collision.collider.tag == "top")
            //{
            //    PlayerA++;
            //    playerAScore.text = " P1 Score : " + PlayerA.ToString();
            //    Invoke("waitToStart", 2);
            //    if (PlayerA == 5)
            //    {
            //        Winning.SetActive(true);
            //        Winning.GetComponent<Text>().text = "Player A Won";
            //        Invoke("WaitToLoadScene", 3);
            //    }
            //}



    }

    void ResetBallPosition()
    {
        this.GetComponent<Transform>().position = new Vector2(0, 0);
    }

    void WaitToLoadScene() 
    {
        SceneManager.LoadScene("FinnalScreenCompleted");
        // PhotonNetwork.LoadLevel("Lobby");
    }


}
