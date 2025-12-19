using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public Player player;       // 플레이어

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
    
    void Awake()
    {
        instance = this;
        UI.SetActive(true);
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
    }

}
