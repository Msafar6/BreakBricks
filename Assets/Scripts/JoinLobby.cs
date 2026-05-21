using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using UnityEngine.SceneManagement;

public class JoinLobby : MonoBehaviourPunCallbacks
{
    public static int sideChange;
    public InputField CreatName;
    public InputField JoinName;

    public void CreatRoom() 
    {
        PhotonNetwork.CreateRoom(CreatName.text);
    
    }

    public void JoinRoom()
    {
        sideChange = 1;

        PhotonNetwork.JoinRoom(JoinName.text);
    
    }

    public override void OnJoinedRoom()
    {
  
            PhotonNetwork.LoadLevel("Gameplay");
    
    }

    public void GoToGameplay() 
    {
        SceneManager.LoadScene("Levels");
    
    }

}
