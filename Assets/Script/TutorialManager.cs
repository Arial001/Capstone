using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject tutorialPanel;
    public Image tutorialImage;      // Drag UI Image di sini untuk menampilkan gambar panduan tiap step
    public TMP_Text tutorialText;

    [Header("Alert Warning Popup (4/7 Objectives)")]
    public GameObject alertWarningPanel;
    public TMP_Text alertWarningText;
    [TextArea(2, 3)]
    public string alertWarningMessage = "WARNING: 4 objectives claimed! System entering ALERT state.";

    [Header("Tutorial Step Sprites (Optional)")]
    public Sprite spriteStep1_LeftClick;
    public Sprite spriteStep2_RightClickMap;
    public Sprite spriteStep3_RadarAndCoords;
    public Sprite spriteStep4_HoverAndScan;
    public Sprite spriteCompleted;

    [Header("Tutorial Messages")]
    [TextArea(2, 4)]
    public string step1_LeftClick = "Step 1: Left-click the D-Pad buttons to move and interact.";
    [TextArea(2, 4)]
    public string step2_RightClickMap = "Step 2: Hold Right-Click to open your Map and view target coordinates.";
    [TextArea(2, 4)]
    public string step3_RadarAndCoords = "Step 3: Watch the green Radar for walls and match your (X, Y) coordinates to the map.";
    [TextArea(2, 4)]
    public string step4_HoverAndScan = "Step 4: Hover over the transition zone to enter the Retriever and click Scan at an objective.";
    [TextArea(2, 4)]
    public string completedMessage = "Tutorial Complete! Good luck retrieving the remaining objectives.";

    [Header("Settings")]
    public int alertThreshold = 4;
    public float autoAdvanceRadarStepDelay = 6f; // otomatis lanjut dari step 3 setelah dibaca

    private static int savedStep = 0; // bertahan saat pindah scene ke Retriever dan kembali
    private static bool alertWarningShown = false;
    private static bool tutorialDismissed = false;

    private float stepTimer = 0f;
    private string startingScene;

    void Start()
    {
        startingScene = SceneManager.GetActiveScene().name;

        if (alertWarningPanel != null)
            alertWarningPanel.SetActive(false);

        if (tutorialDismissed)
        {
            if (tutorialPanel != null) tutorialPanel.SetActive(false);
            return;
        }

        if (tutorialPanel != null)
            tutorialPanel.SetActive(true);

        UpdateTutorialUI();
    }

    void Update()
    {
        if (tutorialDismissed) return;

        int claimed = GameManager.Instance != null ? GameManager.Instance.ClaimedCount() : 0;

        // Cek peringatan saat mencapai 4/7 objective
        if (!alertWarningShown && claimed >= alertThreshold)
        {
            alertWarningShown = true;
            if (alertWarningPanel != null)
            {
                alertWarningPanel.SetActive(true);
                if (alertWarningText != null)
                    alertWarningText.text = alertWarningMessage;
            }
        }

        switch (savedStep)
        {
            case 0: // Left-click D-Pad / interact
                if (Input.GetMouseButtonDown(0))
                    AdvanceStep(1);
                break;

            case 1: // Right-click map
                if (Input.GetMouseButtonDown(1))
                    AdvanceStep(2);
                break;

            case 2: // Radar & Coordinates explanation
                stepTimer += Time.deltaTime;
                if (stepTimer >= autoAdvanceRadarStepDelay)
                    AdvanceStep(3);
                break;

            case 3: // Hover to switch scene & claim at least 1 objective -> Tutorial Complete
                if (SceneManager.GetActiveScene().name != startingScene || claimed >= 1)
                    AdvanceStep(4);
                break;
        }
    }

    void AdvanceStep(int nextStep)
    {
        savedStep = nextStep;
        stepTimer = 0f;
        UpdateTutorialUI();
    }

    void UpdateTutorialUI()
    {
        Sprite activeSprite = null;

        switch (savedStep)
        {
            case 0:
                if (tutorialText != null) tutorialText.text = step1_LeftClick;
                activeSprite = spriteStep1_LeftClick;
                break;
            case 1:
                if (tutorialText != null) tutorialText.text = step2_RightClickMap;
                activeSprite = spriteStep2_RightClickMap;
                break;
            case 2:
                if (tutorialText != null) tutorialText.text = step3_RadarAndCoords;
                activeSprite = spriteStep3_RadarAndCoords;
                break;
            case 3:
                if (tutorialText != null) tutorialText.text = step4_HoverAndScan;
                activeSprite = spriteStep4_HoverAndScan;
                break;
            case 4:
                if (tutorialText != null) tutorialText.text = completedMessage;
                activeSprite = spriteCompleted;
                break;
        }

        if (tutorialImage != null)
        {
            tutorialImage.sprite = activeSprite;
            tutorialImage.enabled = (activeSprite != null);
        }
    }

    // Hubungkan ke tombol "Skip Tutorial" -> OnClick()
    public void SkipTutorial()
    {
        tutorialDismissed = true;
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
    }

    // Hubungkan ke tombol "OK / Close" pada panel Alert Warning -> OnClick()
    public void CloseAlertWarning()
    {
        if (alertWarningPanel != null)
            alertWarningPanel.SetActive(false);
    }

    // Panggil saat mulai New Game dari MainMenu agar tutorial reset
    public static void ResetTutorialProgress()
    {
        savedStep = 0;
        alertWarningShown = false;
        tutorialDismissed = false;
    }
}