using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{

    public GameObject pauseUI;
    private bool isPause = false;

    public void Pause()
    {
        pauseUI.SetActive(true);
        Time.timeScale = 0;
        isPause = true;
    }

    public void Resume()
    {
        pauseUI.SetActive(false);
        Time.timeScale = 1;
        isPause = false;
    }
    public void Exit()
    {
        Application.Quit();
    }
    public void LoadScene()
    {
       SceneManager.LoadScene("Scane1");
    }
    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPause)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }
}
