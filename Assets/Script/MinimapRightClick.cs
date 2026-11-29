using UnityEngine;

public class MiniMapRightClick : MonoBehaviour
{
    [Header("MiniMap Reference")]
    [Tooltip("Drag objek MiniMap ke sini (biarkan kosong jika script dipasang di parent, jangan pasang langsung di objek MiniMap yang dinonaktifkan)")]
    public GameObject miniMapObject;

    [Header("Mode")]
    [Tooltip("Centang = tahan klik kanan untuk melihat, lepas untuk menutup. Tidak dicentang = klik kanan untuk buka/tutup.")]
    public bool holdToShow = true;

    void Start()
    {
        if (miniMapObject != null)
            miniMapObject.SetActive(false);
    }

    void Update()
    {
        if (miniMapObject == null) return;

        if (holdToShow)
        {
            if (Input.GetMouseButtonDown(1))
                miniMapObject.SetActive(true);
            else if (Input.GetMouseButtonUp(1))
                miniMapObject.SetActive(false);
        }
        else
        {
            if (Input.GetMouseButtonDown(1))
                miniMapObject.SetActive(!miniMapObject.activeSelf);
        }
    }
}