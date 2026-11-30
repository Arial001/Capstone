using UnityEngine;
using UnityEngine.SceneManagement;

public class Guide : MonoBehaviour
{
    [Header("Pengaturan")]
    public bool iniTutorialTerakhir = false;
    public string namaSceneGameplay = "MainControl";

    // Dipanggil dari tombol UI "Before"
    public void KembaliKeSebelumnya()
    {
        int indexSekarang = SceneManager.GetActiveScene().buildIndex;
        if (indexSekarang > 0)
        {
            SceneManager.LoadScene(indexSekarang - 1);
        }
    }

    // Dipanggil dari tombol UI "Next"
    public void LanjutKeBerikutnya()
    {
        int indexSekarang = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(indexSekarang + 1);
    }

    void Update()
    {
        // Keypad Enter di tutorial terakhir -> masuk gameplay
        if (iniTutorialTerakhir && Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Return))
        {
            SceneManager.LoadScene("MainControl");
        }
    }
}