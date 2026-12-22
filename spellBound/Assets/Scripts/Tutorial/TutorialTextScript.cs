using System;
using System.Collections;
using TMPro;
using Unity.AppUI.UI;
using UnityEngine;

public class TutorialTextScript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textBox;
    [SerializeField] String[] tutorialMessages;
    private int index = -1;
    [SerializeField] float fadeDuration;
    private float fadeSpeed;
    private bool fading = false;
    private float targetValue;
    void Start()
    {
        textBox.alpha = 0;
        fadeSpeed = 1 / fadeDuration;
    }

    public void switchText(int index)
    {
        this.index = index;
        textBox.text = "Tips:\n" + tutorialMessages[index];
    }

    public void fadeText(float target)
    {
        targetValue = target;
        fading = true;
        // StartCoroutine(fadeUpdate(target));
    }

    void Update()
    {
        if (fading)
        {
            Color c = textBox.color;
            c.a = Mathf.MoveTowards(c.a, targetValue, fadeSpeed * Time.deltaTime);
            textBox.color = c;
            fading = Mathf.Abs(c.a - targetValue) > 0.01f;
        }
    }

    // IEnumerator fadeUpdate(float target)
    // {
    //     // Color c = textBox.color;
    //     while(Mathf.Abs(textBox.alpha - target) > 0.1f)
    //     {
    //         textBox.alpha = Mathf.MoveTowards(textBox.alpha, target, fadeSpeed * Time.deltaTime);
    //         // textBox.color = c;
    //         yield return null;
    //     }
    //     Debug.Log("terminate");
    //     yield break;

    // }

}
