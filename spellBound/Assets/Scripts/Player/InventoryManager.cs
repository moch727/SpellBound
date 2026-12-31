using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] List<GameObject> equippedSpells;
    [SerializeField] int spellCap;
    private List<GameObject> items = new List<GameObject>();
    [SerializeField] InventoryUIManager UIManager;
    [SerializeField] int keyCount;
    void Start()
    {
        equippedSpells.ForEach(item => addItem(item));
    }

    public int GetKeys()
    {
        return keyCount;
    }
    public void addKey()
    {
        keyCount++;
        UIManager.DisplayKey();
    }
    public int equippedSize()
    {
        return equippedSpells.Count;
    }
    public int getSpellCap()
    {
        return spellCap;
    }
    public GameObject getSpell(int index, out GameObject item)
    {
        if(index < equippedSize()) {
            item = equippedSpells[index];
            return item;
        }
        item = null;
        return null;
    }
    public void getItem(int index, out GameObject item)
    {
        item = items[index];
    }
    public void addItem(GameObject pItem)
    {
        //if(equippedSpells.Count < spellCap) equippedSpells.Add(pItem);
        items.Add(pItem);
        UIManager.AddItemIcon(items.IndexOf(pItem), pItem.GetComponent<SpellScript>().spellIcon);
    }

    public void equipSpell(int equipping, int replaced)
    {
        if (equippedSpells.Contains(items[equipping])) //if it already is equipped, simply swap the order
        {
            int equipIndex = equippedSpells.IndexOf(items[equipping]);
            (equippedSpells[equipIndex], equippedSpells[replaced]) = (equippedSpells[replaced], equippedSpells[equipIndex]);
        }
        else equippedSpells[replaced] = items[equipping];
    }
}
