using UnityEngine;
using TMPro;

public class ObjectiveMapDisplay : MonoBehaviour
{
    [Header("Objective Squares")]
    public GameObject[] uncollectedMarkers; // 7 kotak kuning
    public GameObject[] collectedMarkers;   // 7 kotak jingga, urutan sama dengan kuning

    [Header("Backgrounds")]
    public GameObject normalBackground;     // background biru
    public GameObject alertBackground;      // background merah
    public GameObject endingBackground;     // background ending
    public int collectedNeededForAlert = 4;
    [Tooltip("Jika <= 0, otomatis memakai jumlah total Uncollected Markers (misal 7)")]
    public int collectedNeededForEnding = 7;

    [Header("Counter & Return Objective UI")]
    public TMP_Text objectiveCounterText;
    public string counterPrefix = "Items: ";
    public string returnToStartMessage = "All items collected! Return to start (0, 0)";

    void Start()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("GameManager tidak ditemukan di scene.");
            return;
        }

        var areas = new Rect[uncollectedMarkers.Length];
        for (int i = 0; i < uncollectedMarkers.Length; i++)
            areas[i] = GetWorldRect(uncollectedMarkers[i]);

        GameManager.Instance.RegisterObjectiveAreas(areas);
        Refresh();
    }

    public void Refresh()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        for (int i = 0; i < uncollectedMarkers.Length; i++)
        {
            bool claimed = gm.IsClaimed(i);
            if (uncollectedMarkers[i] != null) uncollectedMarkers[i].SetActive(!claimed);
            if (i < collectedMarkers.Length && collectedMarkers[i] != null)
                collectedMarkers[i].SetActive(claimed);
        }

        int claimedCount = gm.ClaimedCount();
        int totalCount = uncollectedMarkers.Length;

        int endingThreshold = collectedNeededForEnding > 0 ? collectedNeededForEnding : totalCount;
        bool isEnding = totalCount > 0 && claimedCount >= endingThreshold;
        bool isAlert = !isEnding && claimedCount >= collectedNeededForAlert;
        bool isNormal = !isEnding && !isAlert;

        if (objectiveCounterText != null)
        {
            objectiveCounterText.text = isEnding
                ? returnToStartMessage
                : $"{counterPrefix}{claimedCount}/{totalCount}";
        }

        if (normalBackground != null) normalBackground.SetActive(isNormal);
        if (alertBackground != null) alertBackground.SetActive(isAlert);
        if (endingBackground != null) endingBackground.SetActive(isEnding);
    }

    Rect GetWorldRect(GameObject go)
    {
        if (go == null) return new Rect();

        Bounds b;
        var r = go.GetComponent<Renderer>();
        var c = go.GetComponent<Collider2D>();

        if (r != null) b = r.bounds;
        else if (c != null) b = c.bounds;
        else b = new Bounds(go.transform.position, Vector3.one * 0.1f);

        return new Rect(b.min.x, b.min.y, b.size.x, b.size.y);
    }
}