using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GAmeplayLevels : MonoBehaviour
{
    public List<GameObject> Levels;
    public List<int> blocks;
    public static int LevelsBlocks;
    public static int LevelNum;

   // public AudioSource BgSound;

    void Start()
    {
        
        for (int i = 0; i < Levels.Count; i++)
        {
            if (i == LevelNum)
            {
                Levels[i].SetActive(true);
                LevelsBlocks = blocks[i];
                

            }
            else
            {
                Levels[i].SetActive(false);
            }

        }
        Debug.Log("Level Number of Blocks "+LevelsBlocks);

    }

    
}
