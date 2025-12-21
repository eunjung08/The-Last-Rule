using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public Player player;       // 플레이어
    public GameObject playerObj;

    // 안개
    public bool readStory1 = false;
    public bool gameOver = false;
    public GameObject fog1;
    public GameObject fog2;
    public bool isfog2 = true;

    // UI
    public GameObject UI;
    public Slider hpBar;
    public Slider expBar;
    public Text lvTxt;
    public GameObject GameOverUI;
    public GameObject GameClearUI;

    // 타겟팅
    public bool startTargeting = false;

    // 클리어 조건
    public int killEnemy = 0;

    // 탈출문
    public GameObject exitDoor;


    public bool GameOver = false;
    public bool GameClear = false;
    void Awake()
    {
        instance = this;
        UI.SetActive(true);
        GameOverUI.SetActive(false);
        GameClearUI.SetActive(false);
        GameOver = false;
        GameClear = false;
        Time.timeScale = 1;
    }

    void Update()
    {
        if (readStory1) {   fog1.SetActive(false);  }
        else {   fog1.SetActive(true); }
        if (isfog2) { fog2.SetActive(true); }
        else { fog2.SetActive(false); }

        hpBar.value = player.hp;
        expBar.value = player.currentExp;
        lvTxt.text = "Lv." + player.level;

        if (GameOver)
        {
            GameOverUI.SetActive(true);
        }
        if (GameClear)
        {
            GameClearUI.SetActive(true);
        }

        if (GameManager.instance.killEnemy >= 3)
        {
            exitDoor.SetActive(true);
        }
    }

    // 버튼 함수
    public void Home()
    {
        SceneManager.LoadScene(0);
    }

    public void Exit()
    {
        Application.Quit();
    }

    public void Retry()
    {
        SceneManager.LoadScene(1);
    }

    public void Ending()
    {
        SceneManager.LoadScene(2);
    }

}
