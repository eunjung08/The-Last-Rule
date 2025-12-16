using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NPC : MonoBehaviour
{
    bool isNPCNote = false;
    public GameObject NPCNote;
    public Text text1;
    public Text text2;
    int text = 0;

    void Awake()
    {
        isNPCNote = false;
        NPCNote.SetActive(false);

        text1.text = "10 years trapped in this place... \r\nThis is everything \r\nI learned during that time.\r\nI failed to escape.\r\nMaybe you can.";
    }
    private void Update()
    {
        if (isNPCNote && Input.GetKeyDown(KeyCode.F)) 
        {
            NPCNote.SetActive(true);
            text += 1;
            Time.timeScale = 0;
        }
        if(isNPCNote && Input.GetKeyDown(KeyCode.Space) && text < 4)
        {
            Next(text);
            text += 1;
        }
        if (isNPCNote && Input.GetKeyDown(KeyCode.Escape))
        {
            NPCNote.SetActive(false);
            isNPCNote = false;
            text = 0;
            Next(text);
            Time.timeScale = 1;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") && isNPCNote==false)
        {
            isNPCNote = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && isNPCNote == true)
        {
            isNPCNote = false;
        }
    }

    public void Next(int a)
    {
        switch (a)
        {
            case 0:
                text1.text = "10 years trapped in this place... \r\nThis is everything \r\nI learned during that time.\r\nI failed to escape.\r\nMaybe you can.";
                text2.text = "> PRASS THE SPACE";
                break;
            case 1:
                text1.text = "1. Red Water\r\n the wrong path.\r\n Trun back the way you came.\r\n\r\n2. Green Water\r\n the right path.\r\n It will lead you to \r\n  the exit.";
                break;
            case 2:
                text1.text = "3. Blue Water\r\n monsters ahead.\r\n Prepare yourself.\r\n Death can come in an\r\n instant.\r\n\r\n4. False Walls\r\n some are passable.";
                break;
            case 3:
                text1.text = "That is all I know.\r\n\r\nIf you seek more?\r\nDiscover it yourself.\r\n\r\nI wish you escape.";
                text2.text = "> PRASS THE ESCAPE";
                GameManager.instance.readStory1 = true;
                break;
        }
    }
}
