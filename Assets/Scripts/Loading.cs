using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Loading : MonoBehaviour
{
    public Image bar;
    // Start is called before the first frame update
    void Start()
    {
        bar.DOFillAmount(1,3);
        Invoke("ChangeScene",3.3f);
    }
    void ChangeScene() 
    {
        SceneManager.LoadScene("Lobby");
    
    }
}
