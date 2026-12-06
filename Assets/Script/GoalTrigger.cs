using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalTrigger : MonoBehaviour
{
    [Header("Goal Square Reference")]
    [Tooltip("Drag objek kotak sprite Goal (yang ada di Real Map) ke sini")]
    public GameObject goalSquareObject;

    [Header("End Condition Settings")]
    public int requiredObjectives = 7;
    public string endingSceneName = "EndingScene";

    private Rect goalWorldRect;
    private bool isGoalActive = false;
    private bool hasTriggered = false;

    void Start()
    {
        if (goalSquareObject == null)
        {
            Debug.LogWarning("Goal Square Object belum diisi di Inspector!");
            return;
        }

        // Ambil area/bounds kotak goal sebelum dinonaktifkan
        goalWorldRect = GetWorldRect(goalSquareObject);

        int claimed = GameManager.Instance != null ? GameManager.Instance.ClaimedCount() : 0;
        isGoalActive = claimed >= requiredObjectives;

        // Nonaktif sebelum 7 objective terkumpul, aktif setelah 7 objective terkumpul
        goalSquareObject.SetActive(isGoalActive);
    }

    void LateUpdate()
    {
        if (!isGoalActive || hasTriggered || PlayerMover.Instance == null) return;

        // Cek apakah posisi player menyentuh / masuk ke kotak goal
        Vector2 playerPos = PlayerMover.Instance.transform.position;
        if (goalWorldRect.Contains(playerPos))
        {
            hasTriggered = true;
            Debug.Log("Player menyentuh Goal! Memuat scene: " + endingSceneName);
            SceneManager.LoadScene(endingSceneName);
        }
    }

    Rect GetWorldRect(GameObject go)
    {
        Bounds b;
        var r = go.GetComponent<Renderer>();
        var c = go.GetComponent<Collider2D>();

        if (r != null) b = r.bounds;
        else if (c != null) b = c.bounds;
        else b = new Bounds(go.transform.position, Vector3.one * 0.0935f);

        return new Rect(b.min.x, b.min.y, b.size.x, b.size.y);
    }
}