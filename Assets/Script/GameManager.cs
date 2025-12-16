using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public bool readStory1 = false;
    public bool gameOver = false;
    
    void Awake()
    {
        instance = this;
    }

    void Update()
    {
    }

}
