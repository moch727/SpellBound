using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] PlayerScript player;

    [Header("Main UI")]
    public Canvas gameplayUI;
    [SerializeField] Slider healthBar;
    [SerializeField] Slider LPBar;
    [SerializeField] TextMeshProUGUI xpCOllected;

    [SerializeField] Slider[] rings;

    [Header("MagicSlots")]
    [SerializeField] MagicSlotUIManager magicSlotUIManager;
    
    [SerializeField] GameObject interactText;


    [Header("Windows/Menus")]
    [SerializeField, Tooltip("Ensure object names are properly set to enable comparison and searching")] IWindow[] windows;
    private IWindow activeWindow = NullWindow.instance;
    
    [Header("Death Screen")]
    [SerializeField] Canvas deathUI;
    [SerializeField] Button continueButton;

    [SerializeField] ScreenFXController screenFXController;
    [SerializeField] BlackFadeScript fade;
    public class AbstractWindow : IWindow
    {
        protected Canvas panel;
        private PlayerScript player;
        private UIManager uiManager;

        protected void Instantiate()
        {
            panel = GetComponent<Canvas>();
            panel.enabled = false;
        }
        public override void Display(UIManager uiManager, PlayerScript player)
        {
            Cursor.lockState = CursorLockMode.None;
            panel.enabled = true;
            this.player = player;
            this.uiManager = uiManager;

            player.setMenuState();
            uiManager.DisplayMainUI(false);
            uiManager.fade.transform.SetAsFirstSibling(); //Move it to very back
            uiManager.fade.StartFade(0.25f); 
        }

        public override void Exit()
        {
            player.disableMenuState();
            uiManager.DisplayMainUI(true);
            uiManager.fade.StartFade(0f);
            panel.enabled = false;
            Cursor.lockState = CursorLockMode.Locked;
            uiManager.activeWindow = NullWindow.instance;
        }
    }



    void Awake()
    {
        interactText.SetActive(false);
        deathUI.gameObject.SetActive(false);

        healthBar.GetComponent<RectTransform>().sizeDelta = new Vector2(10 * player.combat.healthManager.getMAXHealth(), healthBar.GetComponent<RectTransform>().sizeDelta.y);
        LPBar.GetComponent<RectTransform>().sizeDelta = new Vector2(15 * player.combat.maxLP, LPBar.GetComponent<RectTransform>().sizeDelta.y);

        foreach(Slider s in rings)
        {
            s.value = 0f;
        }
    }
    void LateUpdate()
    {
        UpdateStatBars();
        magicSlotUIManager.UpdateSpellSlots(player.combat.currentIndex(), player.inventory); //player.combat.spells

        if (player.interactable != null && player.currentAction != PlayerScript.Action.Interact)
        {
            interactText.SetActive(true);
        }
        else
        {
            interactText.SetActive(false);
        }

        if(player.currentAction == PlayerScript.Action.Dead && screenFXController.state == ScreenFXController.ScreenState.Black)
        {
            deathUI.gameObject.SetActive(true);
            UpdateDeathScreen();
        }
    }

    void UpdateStatBars()
    {
        healthBar.GetComponent<RectTransform>().sizeDelta = new Vector2(10 * player.combat.healthManager.getMAXHealth(), healthBar.GetComponent<RectTransform>().sizeDelta.y);
        LPBar.GetComponent<RectTransform>().sizeDelta = new Vector2(15 * player.combat.maxLP, LPBar.GetComponent<RectTransform>().sizeDelta.y);

        healthBar.value = Mathf.MoveTowards(healthBar.value, player.combat.healthManager.getHealthPercent(), 2f * Time.deltaTime);
        LPBar.value = Mathf.MoveTowards(LPBar.value, (float)player.combat.LP / (float)player.combat.maxLP, 2f * Time.deltaTime);

        xpCOllected.text = ((int)player.combat.XP).ToString();

        int i = 0;
        foreach(GroundLight l in player.combat.lights)
        {
            if (l == null) rings[i].value = 0;
            else
            {
                rings[i].value = l.fadePercent;
            }
            i++;
        }
    }

    public void DisplayMainUI(bool enable)
    {
        gameplayUI.enabled = enable;
    }
    
    //Is player in a state which windows can be opened?
    private bool IsInterruptable()
    {
        return !(player.currentAction == PlayerScript.Action.Dead || player.currentAction == PlayerScript.Action.CutScene);
    }
    public void DisplayWindow(Type t)
    {
        //TODO Only death screen can override other windows
        if (activeWindow.GetType().Equals(typeof(NullWindow)) && IsInterruptable())
        {
            IWindow targetWindow = Array.Find(windows, obj => obj.GetType().Equals(t));
            targetWindow.Display(this, player);
            activeWindow = targetWindow;
        }
    }
    
    public IWindow getActiveWindow()
    {
        return activeWindow;
    }
    void UpdateDeathScreen()
    {
        Cursor.lockState = CursorLockMode.None;
    }

    public void Continue()
    {
        Cursor.lockState = CursorLockMode.Locked;
        player.ResetCharacter();
        screenFXController.Fadeout();
        deathUI.gameObject.SetActive(false);
        gameplayUI.gameObject.SetActive(true);
    }


}
