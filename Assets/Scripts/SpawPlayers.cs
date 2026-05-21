using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
public class SpawPlayers : MonoBehaviour
{
    public GameObject playprefab;

   
    public float minX;
    public float maxX;


    private void Start()
    { 
       
        
        if (JoinLobby.sideChange != 1)
        {
            Vector2 rondomPosition = new Vector2(Random.Range(minX, maxX), -3.4f);
            PhotonNetwork.Instantiate(playprefab.name, rondomPosition, Quaternion.identity);
        }
        else if(JoinLobby.sideChange == 1) 
        { 
            Vector2 rondomPosition = new Vector2(Random.Range(minX, maxX), 3.73f);
            PhotonNetwork.Instantiate(playprefab.name, rondomPosition, Quaternion.identity);
        }
        
    }
}
