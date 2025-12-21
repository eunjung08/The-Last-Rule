using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndingManager : MonoBehaviour
{
    public GameObject player;
    public GameObject knight;

    public Text endingTxt;

    public int count = 0;

    void Start()
    {
        player.SetActive(true);
        knight.SetActive(false);
        count = 0;
        Dialog(count);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            count++;
            Dialog(count);
        }
    }


    void Dialog(int num)
    {
        switch (num)
        {
            case 0:
                endingTxt.text = "Congratulations \r\non clearing the stage.";
                break;
            case 1:
                endingTxt.text = "Thanks to you,\r\nthe previous player has escaped.";
                break;
            case 2:
                endingTxt.text = "Now it's your turn\r\nto wait for escape.";
                break;
            case 3:
                endingTxt.text = "You will become \r\nthe \"Silent Knight\"";
                player.SetActive(false);
                knight.SetActive(true);
                break;
            case 4:
                endingTxt.text = "and wait for the next player\r\nto clear the game.";
                break;
            case 5:
                endingTxt.text = "Of course, you cannot speak or move\r\nanything at all";
                break;
            case 6:
                endingTxt.text = "All you can do is pass on the note\r\nyou received to the next player.";
                break;
            case 7:
                endingTxt.text = "With that, \r\nI wish you good fortune.";
                break;
            case 8:
                SceneManager.LoadScene(0);
                break;

        }
    }
}
