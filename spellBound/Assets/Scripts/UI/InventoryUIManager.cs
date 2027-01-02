using UnityEngine.UI;
using UnityEngine;
using Unity.VisualScripting;
using System;
using System.Reflection;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class InventoryUIManager : UIManager.AbstractWindow
{
    [SerializeField] PlayerCombatComponent combat;
    [SerializeField] InventoryManager inventory;

    [Header("Inventory")]
    [SerializeField] Image[] equippedSpells;
    [SerializeField] Transform inventoryItems;
    //Stores the image and the corresponding index for the actual item in Inventory
    private Dictionary<GameObject, int> itemList = new Dictionary<GameObject, int>();
    [SerializeField] GameObject templateIcon;

    [Header("Keys")]
    [SerializeField] Image[] keys;
    private int keyCount;

    [Header("Interaction elements")]
    [SerializeField] ActionSelectScript selectionBox;
    [SerializeField] ActionSelectScript equipSelection;
    [SerializeField] GameObject optionBox;
    private GameObject selected;
    private bool equipping;

    void Awake()
    {
        base.Instantiate();
        //Hide all keys
        Array.ForEach(keys, i => i.enabled = false);
        optionBox.SetActive(false);
        equipSelection.enableSelection = false;
    }

    public override void Display(UIManager uiManager, PlayerScript player)
    {
        base.Display(uiManager, player);
        //UpdateEquipped(player.combat.spells);
        UpdateEquipped();
        combat = player.combat;
    }
    
    public void SwitchSpells(int equipIndex, int inventoryItem)
    {
        inventory.getItem(inventoryItem, out GameObject obj);
        equippedSpells[equipIndex].sprite = obj.GetComponent<SpellScript>().spellIcon;
    }
    public void DisplayKey()
    {
        keys[keyCount].enabled = true;
        keyCount++;
    }
    public void UpdateEquipped() //GameObject[] spells
    {
        int i = 0;
        while (inventory.getSpellCap() > i)
        {
            inventory.getSpell(i, out GameObject obj);
            if (obj == null) equippedSpells[i].enabled = false;
            else
            {
                equippedSpells[i].enabled = true;
                equippedSpells[i].GetComponent<ItemSlotScript>().Instantiate(equipSelection);
                equippedSpells[i].sprite = obj.GetComponent<SpellScript>().spellIcon;

            }
            i++;
        }
    }
    public void AddItemIcon(int index, Sprite icon)
    {
        GameObject itemImage = GameObject.Instantiate(templateIcon, inventoryItems);
        itemImage.GetComponent<ItemSlotScript>().Instantiate(selectionBox);
        itemImage.GetComponent<Image>().sprite = icon;

        itemList[itemImage] = index;
    }

    //For handling spell options
    public void HideOptions()
    {
        optionBox.SetActive(false);
    }
    public void Select(GameObject selectedIcon)
    {
        if (!equipping)
        {
            optionBox.SetActive(true);
            optionBox.transform.position = Mouse.current.position.ReadValue();
            selected = selectedIcon;
        }
        else
        {
            inventory.equipSpell(itemList[selected], Array.IndexOf(equippedSpells, selectedIcon.GetComponent<Image>()));
            UpdateEquipped();
            equipping = false;
            selected = null;
            selectionBox.enableSelection = true;
            equipSelection.enableSelection = false;
            equipSelection.Hide();
        }
    }

    public void Equip()
    {
        equipping = true;
        selectionBox.enableSelection = false;
        equipSelection.enableSelection = true;
        HideOptions();
    }
}
