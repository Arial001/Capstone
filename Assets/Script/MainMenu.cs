using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "MainControl";

    public void PlayGame()
    {
        Debug.Log("Loading scene: " + gameSceneName);
        SceneManager.LoadScene(gameSceneName);
    }

    public void ExitApp()
    {
        Debug.Log("Exiting application...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}