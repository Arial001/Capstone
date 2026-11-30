using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string TutorialSceneName = "Tutorial";

    public void PlayGame()
    {
        Debug.Log("Loading scene: " + TutorialSceneName);
        SceneManager.LoadScene(TutorialSceneName);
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