using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelsUnlock : MonoBehaviour
{
    public List<Button> buttons;
    public List<GameObject> Locks;
    void Start()
    {
        for (int i = 0; i < buttons.Count; i++) 
        {
            Debug.Log("Levels played are "+PlayerPrefs.GetInt("Levelscompleted", 1));
            if (i <PlayerPrefs.GetInt("Levelscompleted")+1)
            {
                buttons[i].interactable = true;
                Locks[i].SetActive(false);
            }

        }
    }

    
}
