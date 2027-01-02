using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Unity.VisualScripting;

public class FurnaceScreenManager : UIManager.AbstractWindow
{
    private PlayerCombatComponent playerCombat;

    [Header("Windows")]
    [SerializeField] GameObject optionBox;
    [SerializeField] GameObject levelUpBox;
    private Stack<GameObject> panelStack = new Stack<GameObject>();

    [Header("Level UI")]
    [SerializeField] Button levelUP;
    [SerializeField] TextMeshProUGUI XPText;
    [SerializeField] TextMeshProUGUI recoverPercentText;
    [SerializeField] GameObject levelUpEffect;

    void Awake()
    {
        base.Instantiate();
        levelUpBox.SetActive(false);
    }

    public override void Display(UIManager uiManager, PlayerScript player)
    {
        base.Display(uiManager, player);
        playerCombat = player.combat;
        optionBox.SetActive(true);
        panelStack.Push(optionBox);
    }

    public void InitiateLevelScreen()
    {
        optionBox.SetActive(false);
        levelUpBox.SetActive(true);
        panelStack.Push(levelUpBox);
        UpdateLevelScreen();
    }

    public void ExitBox()
    {
        panelStack.Pop().SetActive(false);
        if(panelStack.Count <= 0)
        {
            Exit();
        }
        else
        {
            panelStack.Peek().SetActive(true);
        }
    }

    void UpdateLevelScreen()
    {
        levelUP.interactable = playerCombat.XP >= playerCombat.requiredXP;
        XPText.text = ((int)playerCombat.XP).ToString() + "/" + ((int)playerCombat.requiredXP).ToString();
        recoverPercentText.text = playerCombat.level.ToString();
    }

    public void LevelUP()
    {
        playerCombat.LevelUP();
        UpdateLevelScreen();
        GameObject.Instantiate(levelUpEffect, playerCombat.transform.position, Quaternion.identity);
    }
}


