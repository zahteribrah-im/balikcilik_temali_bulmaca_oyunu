using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(BoxCollider2D))]
public class DukkanTetikleyici : MonoBehaviour, IPointerClickHandler
{
    public DukkanUI dukkanUI;

    void Awake()
    {
        if (dukkanUI == null)
            dukkanUI = FindFirstObjectByType<DukkanUI>();

        Camera anaKamera = Camera.main;
        if (anaKamera != null && anaKamera.GetComponent<Physics2DRaycaster>() == null)
        {
            anaKamera.gameObject.AddComponent<Physics2DRaycaster>();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (dukkanUI != null)
            dukkanUI.Ac();
    }
}
