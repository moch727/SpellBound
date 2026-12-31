using UnityEngine;
using UnityEngine.UI;

public class ActionSelectScript : MonoBehaviour
{
    [SerializeField] InventoryUIManager inventoryUI;
    private Image image;
    private GameObject selected;
    public bool enableSelection = true;
    void Start()
    {
        image = GetComponent<Image>();
        image.enabled = false;
    }

    public void Hide()
    {
        image.enabled = false;
    }

    //For the box
    public void SetHovered(RectTransform position)
    {
        if (enableSelection)
        {
            image.enabled = true;
            selected = position.gameObject;
            transform.position = position.position;
        }
    }

    public void OnClick(GameObject selected)
    {
        if (enableSelection)
        {
            inventoryUI.Select(selected);
        }
    }
}
