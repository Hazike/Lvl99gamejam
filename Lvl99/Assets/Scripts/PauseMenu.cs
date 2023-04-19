using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenuCanvas;
    void Start()
    {
        pauseMenuCanvas.SetActive(false);   
    }

    void Update()
    {
        
    }

    void PauseGame()
    {
        Time.timeScale = 0f;
        pauseMenuCanvas.SetActive(true);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        pauseMenuCanvas.SetActive(false);
    }

    void OnPause()
    { 
        PauseGame();
    }
}
