using UnityEngine;
using UnityEngine.EventSystems;

public class ItemSlotScript : MonoBehaviour
{
    private ActionSelectScript selectBox;
    public void Instantiate(ActionSelectScript pSelectBox)
    {
        selectBox = pSelectBox;
    }
    public void OnClick()
    {
        if(selectBox != null)
        {
            selectBox.OnClick(gameObject);
        }
    }
    public void OnHover()
    {
        if(selectBox != null) selectBox.SetHovered(GetComponent<RectTransform>());
    }
}
