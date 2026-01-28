using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void LoadSinglePlayerGame()
    {
        Debug.Log("Single Player Game Loading...");
        SceneManager.LoadScene(1);
    }

    public void LoadMultiPlayerGame()
    {
        Debug.Log("Multiplayer Game Loading...");
        SceneManager.LoadScene(2);
    }
}
