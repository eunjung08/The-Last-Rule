using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public bool readStory1 = false;
    public bool gameOver = false;

    public GameObject fog1;
    
    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (readStory1)
        {
            fog1.SetActive(false);
        }
        else
        {
            fog1.SetActive(true);
        }
    }

}
