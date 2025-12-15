using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool stage1_1;
    
    void Awake()
    {
        Instance = this;
    }

}
