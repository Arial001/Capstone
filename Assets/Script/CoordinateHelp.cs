using UnityEngine;
using TMPro;

public class CoordinateHelper : MonoBehaviour
{
    [Header("Map Origin (Bottom-Left Tile)")]
    [Tooltip("Drag objek kotak/tile paling kiri-bawah di Real Map ke sini agar koordinat mulai dari (0, 0)")]
    public Transform mapOriginTile;

    [Header("UI Display")]
    public TMP_Text playerCoordText; // drag TMP_Text untuk menampilkan posisi player, misal "Pos: (4, 7)"

    [Header("Debug: Print Objective Coordinates")]
    public ObjectiveMapDisplay objectiveDisplay;

    private Vector2Int originOffset;
    private float tileSize = 0.0935f;

    void Start()
    {
        if (PlayerMover.Instance != null)
            tileSize = PlayerMover.Instance.tileSize;

        if (mapOriginTile != null)
        {
            originOffset = new Vector2Int(
                Mathf.RoundToInt(mapOriginTile.position.x / tileSize),
                Mathf.RoundToInt(mapOriginTile.position.y / tileSize)
            );
        }

        PrintObjectiveCoordinates();
    }

    void Update()
    {
        if (PlayerMover.Instance == null || playerCoordText == null) return;

        Vector2Int rawGrid = PlayerMover.Instance.GetGridPos();
        Vector2Int mapCoord = rawGrid - originOffset;
        playerCoordText.text = $"Coord: ({mapCoord.x}, {mapCoord.y})";
    }

    // Otomatis mencetak koordinat ke-7 kotak kuning di Console saat Play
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