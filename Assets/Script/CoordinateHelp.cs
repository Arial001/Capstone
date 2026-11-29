using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class CoordinateHelper : MonoBehaviour
{
    [Header("Map Origin (Bottom-Left Tile)")]
    public Transform mapOriginTile;
    public string mapOriginObjectName = "MapOrigin";

    [Header("UI Display")]
    public TMP_Text playerCoordText;
    public string coordTextObjectName = "Coordinates";

    [Header("Debug: Print Objective Coordinates")]
    public ObjectiveMapDisplay objectiveDisplay;

    private Vector2Int originOffset;
    private float tileSize = 0.0935f;

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        RebindSceneReferences();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RebindSceneReferences();
    }

    void RebindSceneReferences()
    {
        if (PlayerMover.Instance != null)
            tileSize = PlayerMover.Instance.tileSize;

        if (mapOriginTile == null && !string.IsNullOrEmpty(mapOriginObjectName))
        {
            GameObject originObj = GameObject.Find(mapOriginObjectName);
            if (originObj != null) mapOriginTile = originObj.transform;
        }

        if (playerCoordText == null && !string.IsNullOrEmpty(coordTextObjectName))
        {
            GameObject textObj = GameObject.Find(coordTextObjectName);
            if (textObj != null) playerCoordText = textObj.GetComponent<TMP_Text>();
        }

        if (objectiveDisplay == null)
            objectiveDisplay = FindFirstObjectByType<ObjectiveMapDisplay>();

        if (mapOriginTile != null)
        {
            originOffset = new Vector2Int(
                Mathf.RoundToInt(mapOriginTile.position.x / tileSize),
                Mathf.RoundToInt(mapOriginTile.position.y / tileSize)
            );
        }

        PrintObjectiveCoordinates();
    }

    void LateUpdate()
    {
        if (playerCoordText == null) return;

        if (PlayerMover.Instance == null)
        {
            playerCoordText.text = "X: 0, Y: 0";
            return;
        }

        Vector2Int rawGrid = PlayerMover.Instance.GetGridPos();
        Vector2Int mapCoord = rawGrid - originOffset;
        playerCoordText.text = $"X: {mapCoord.x}, Y: {mapCoord.y}";
    }

    public void PrintObjectiveCoordinates()
    {
        if (objectiveDisplay == null || objectiveDisplay.uncollectedMarkers == null) return;

        for (int i = 0; i < objectiveDisplay.uncollectedMarkers.Length; i++)
        {
            GameObject marker = objectiveDisplay.uncollectedMarkers[i];
            if (marker == null) continue;

            Vector2Int rawGrid = new Vector2Int(
                Mathf.RoundToInt(marker.transform.position.x / tileSize),
                Mathf.RoundToInt(marker.transform.position.y / tileSize)
            );
            Vector2Int mapCoord = rawGrid - originOffset;

            Debug.Log($"Item {i + 1} ({marker.name}) -> Koordinat Map: ({mapCoord.x}, {mapCoord.y}) | Raw Grid: {rawGrid}");
        }
    }
}