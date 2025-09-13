using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseGame : MonoBehaviour
{
    public Canvas pauseCanvas;
    public Canvas controlCanvas;
    public bool isPaused;
    public TimerSystem timer;
    
    void Start()
    {
        pauseCanvas.enabled = false;
        isPaused = false;
        Time.timeScale = 1f; // Ensure game is running at start
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        } 
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        pauseCanvas.enabled = isPaused;
        Time.timeScale = isPaused ? 0f : 1f; // Pause/unpause game time
        
        // Update timer visual state if needed
        if (timer != null)
        {
            timer.SetTimerImageState(!isPaused);
        }
    }

    public void PauseControl()
    {
        controlCanvas.enabled = true;
    }
    public void ResumeGame()
    {
        isPaused = false;
        pauseCanvas.enabled = false;
        Time.timeScale = 1f;
        
        // Update timer visual state if needed
        if (timer != null)
        {
            timer.SetTimerImageState(true);
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
