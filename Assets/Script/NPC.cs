using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NPC : MonoBehaviour
{
    bool isNPCNote = false;
    public GameObject NPCNote;
    public Button closeNPCNote;

    void Awake()
    {
        isNPCNote = false;
        NPCNote.SetActive(false);
    }
    private void Update()
    {
        if (isNPCNote)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }
        if (isNPCNote && Input.GetKeyDown(KeyCode.E)) 
        {
            NPCNote.SetActive(true);
        }
        if (isNPCNote && Input.GetKeyDown(KeyCode.Escape))
        {
            NPCNote.SetActive(false);
            isNPCNote = false;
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
}
