using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    public string nextLevelName; 

    private bool isPlayerAtDoor = false;

    void Update()
    {
        if (isPlayerAtDoor == true)
        {
            // Load the next level!
            SceneManager.LoadScene(nextLevelName);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            isPlayerAtDoor = true; // The player has arrived
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            isPlayerAtDoor = false;
        }
    }
}