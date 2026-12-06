// SceneChanger.cs
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class SceneChanger : MonoBehaviour, IPointerEnterHandler
{
    public string sceneName;
    public bool changeOnHover = false;
    public float hoverCooldown = 0.5f;

    private static float lastHoverTime = -999f;

    public void ChangeScene()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SaveCurrentPlayerPosition();
        }

        Debug.Log("Changing scene to: " + sceneName);
        SceneManager.LoadScene(sceneName);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!changeOnHover) return;

        if (Time.unscaledTime - lastHoverTime < hoverCooldown)
        {
            return;
        }

        lastHoverTime = Time.unscaledTime;
        Debug.Log("Mouse hovered over: " + gameObject.name);
        ChangeScene();
    }
}