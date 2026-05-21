using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalSceern : MonoBehaviour
{

    public void GotoHome()
    {
        SceneManager.LoadScene("Lobby");
    }

    public void GotoLevelselection() 
    {

        SceneManager.LoadScene("Levels");
    }

    public void PlayLevel(int Levelno)
    {
        GAmeplayLevels.LevelNum = Levelno;
        SceneManager.LoadScene("SinglePlayer");
    }
}
