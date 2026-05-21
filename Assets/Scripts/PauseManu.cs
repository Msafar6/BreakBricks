using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class PauseManu : MonoBehaviour
{
    // Start is called before the first frame update

    public GameObject PauseSuperParent;
    public Transform  PauseChild;

    public void PauseGame()
    {
        PauseSuperParent.SetActive(true);
        PauseChild.DOScale(4, 1).SetEase(Ease.OutBack);

        Invoke("waitForTimeScale", .3f);
    }

    public void Resume() 
    {
        Time.timeScale = 1;
      
        PauseChild.DOScale(0, .1f).SetEase(Ease.InBack);
        StartCoroutine(waitToClose());
    }

   IEnumerator  waitToClose()
    {
        yield return new WaitForSeconds(.2f);
        PauseSuperParent.SetActive(false);
    }

    void waitForTimeScale()
    {

        Time.timeScale = 0;
    } 

    public void GoToHome() 
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Levels");
    }
}
