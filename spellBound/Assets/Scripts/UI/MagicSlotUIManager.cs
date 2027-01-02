using UnityEngine;
using UnityEngine.UI;

public class MagicSlotUIManager : MonoBehaviour
{
    [SerializeField] Image currentSpell;

    [SerializeField] Image[] spellList;
    [SerializeField] Image[] slotList;

    [SerializeField] Sprite defaultSlot;
    [SerializeField] Sprite selectedSlot;
    public void UpdateSpellSlots(int current, InventoryManager inventory) //GameObject[] spells
    {
        for (int i = 0; i < inventory.getSpellCap(); i++)
        {
            inventory.getSpell(i, out GameObject spell);
            if (spell != null)
            {
                spellList[i].sprite = spell.GetComponent<SpellScript>().spellIcon;
                Color transparency = Color.white;
                if (i == current)
                {
                    currentSpell.sprite = spellList[i].sprite;
                    slotList[i].sprite = selectedSlot;
                    transparency.a = 1f;
                }
                else
                {
                    slotList[i].sprite = defaultSlot;
                    transparency.a = 0.2f;
                }

                spellList[i].color = transparency;
            }
            else
            {
                spellList[i].sprite = null;
            }
        }
        //currentSpell.sprite = spells[current].GetComponent<SpellScript>().spellIcon;
        // for (int i = 0; i < spells.Length; i++)
        // {
        //     if(spells[i] != null)
        //     {
        //         spellList[i].sprite = spells[i].GetComponent<SpellScript>().spellIcon;
        //         Color transparency = Color.white;
        //         if (i == current)
        //         {
        //             slotList[i].sprite = selectedSlot;
        //             transparency.a = 1f;
        //         }
        //         else
        //         {
        //             slotList[i].sprite = defaultSlot;
        //             transparency.a = 0.2f;
        //         }

        //         spellList[i].color = transparency;
        //     }
        //     else
        //     {
        //         spellList[i].sprite = null;
        //     }
        // }
    }
}
