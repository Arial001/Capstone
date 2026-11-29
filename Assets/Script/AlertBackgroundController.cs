using UnityEngine;

public class AlertBackgroundController : MonoBehaviour
{
    public GameObject normalBackground; // background biru
    public GameObject alertBackground;  // background merah
    public GameObject endingBackground; // background ending (semua item terkumpul)

    public int collectedNeededForAlert = 4;
    public int collectedNeededForEnding = 7;

    void Start()
    {
        RefreshBackground();
    }

    public void RefreshBackground()
    {
        if (GameManager.Instance == null) return;

        int claimed = GameManager.Instance.ClaimedCount();
        bool isEnding = claimed >= collectedNeededForEnding;
        bool isAlert = !isEnding && claimed >= collectedNeededForAlert;
        bool isNormal = !isEnding && !isAlert;

        if (normalBackground != null) normalBackground.SetActive(isNormal);
        if (alertBackground != null) alertBackground.SetActive(isAlert);
        if (endingBackground != null) endingBackground.SetActive(isEnding);
    }
}