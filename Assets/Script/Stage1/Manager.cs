using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Manager : MonoBehaviour
{
    public GameObject howtoplay;
    public void StartBtn()
    {
        SceneManager.LoadScene(1);
    }

    public void HowToPlayBtn()
    {
        howtoplay.SetActive(true);
    }

    public void CloseBtn()
    {
        howtoplay.SetActive(false);
    }

    public void Exit()
    {
        Application.Quit();
    }
}
