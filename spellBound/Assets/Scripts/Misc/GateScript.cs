using System;
using System.Collections;
using System.Linq;
using UnityEngine;

public class GateScript : MonoBehaviour
{
    public GameObject[] objectives;
    [SerializeField] GameObject[] extraEffects;
    private Animator animator;

    [Header("CutScene")]
    [SerializeField] Camera cam;
    [SerializeField] BlackFadeScript blackFade;
    [SerializeField] PlayerScript player;
    private bool startFade;
    private bool cutSceneComplete;

    [HideInInspector]
    public bool objectivesComplete = false;

    private void Awake()
    {
        Array.ForEach(extraEffects, obj => obj.SetActive(false));
        animator = GetComponent<Animator>();
        animator.enabled = false;
        if(cam != null) cam.enabled = false;
        
    }
    void FixedUpdate()
    {
        if (objectives.Length > 0)
        {
            bool iteration = true;
            for (int i = 0; i < objectives.Length; i++)
            {
                if (objectives[i] != null)
                {
                    iteration = false;
                }
            }
            objectivesComplete = iteration;
        }

        if (objectivesComplete && !cutSceneComplete)
        {
            if(cam == null) //No cutscene set for this gate
            {
                animator.enabled = true;
                cutSceneComplete = true;
            }
            else
            {
                StartCoroutine(GateCutscene());
                cutSceneComplete = true;
            }
        }   
    }

    IEnumerator GateCutscene()
    {
        //Initial fade in and out
        startFade = true;
        yield return new WaitForSeconds(blackFade.StartFade(0.5f));
        cam.enabled = true;
        player.setCutSceneState();
        yield return new WaitForSeconds(blackFade.StartFade(0));
        animator.enabled = true;

        //wait for callback
        while (startFade)
        {
            yield return null;
        }

        //Return fade in and out
        yield return new WaitForSeconds(blackFade.StartFade(0.5f));
        player.disableCutSceneState();
        cam.enabled = false;
        yield return new WaitForSeconds(blackFade.StartFade(0));
        yield break;


    }

    public void TriggerExtra()
    {
        if (extraEffects.Length > 0) Array.ForEach(extraEffects, obj => obj.SetActive(true));
    }
    public void TriggerFade()
    {
        startFade = false;
    }
}
