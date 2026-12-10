using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Pause : MonoBehaviour
{
    public static bool GameIsPaused = false;
    public Button pauseButton;


    private void OnEnable()
    {
        AudioCreater.Instance.PlayClick();
    }
    private void Start()
    {
        foreach (Transform menu in transform)
        {
            foreach(Transform butt in menu)
            {
                butt.GetComponent<Button>().onClick.AddListener(() => { ClickSound(); });
            }
        }
    }
    public void PauseGame()
    {
        if (GameIsPaused == false)
        {
            pauseButton.interactable = false;
            AudioCreater.Instance.PauseTheme2();
            Time.timeScale = 0f;
            GameIsPaused = true;
        }
    }
    
    public void ClickSound()
    {
        AudioCreater.Instance.PlayClick();
    }

    public void Resume()
    {
        if (GameIsPaused)
        {
            pauseButton.interactable = true;
            AudioCreater.Instance.ResumeTheme2();
            Time.timeScale = 1f;
            GameIsPaused = false;
        }
        
    }

    public void BackToMenu()
    {
        AudioCreater.Instance.PlayClick();
        Resume();
        AudioCreater.Instance.ResumeTheme();
        SceneManager.LoadScene(SceneIndex.Menu);
    }
    public void BackToAllLevels()
    {
        AudioCreater.Instance.PlayClick();
        Resume();
        AudioCreater.Instance.ResumeTheme();
        SceneManager.LoadScene(SceneIndex.AllLevels);
    }

}
