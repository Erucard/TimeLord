using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public Canvas controlsCanvas;
    public Canvas mainMenuCanvas;

    public void PlayGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void OpenControlsCanvas()
    {
        controlsCanvas.enabled = true;
        mainMenuCanvas.enabled = false;
    }
    
    public void GoBack()
    {
        controlsCanvas.enabled = false;
        mainMenuCanvas.enabled = true;
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void GoMainMenu()
    {
        SceneManager.LoadScene("UI");
    }
}