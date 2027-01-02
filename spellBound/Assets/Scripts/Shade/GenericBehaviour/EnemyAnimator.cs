using System;
using Unity.Behavior;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    private AIScript aiScript;
    private EnemyCombat enemyCombat;
    private Animator animator;
    [SerializeField] GameObject attachPointEffect;
    private GameObject trailEffect;
    public virtual void Awake()
    {
        aiScript = GetComponent<AIScript>();
        enemyCombat = GetComponent<EnemyCombat>();
        animator = GetComponent<Animator>();        
    }


    public void animateSpawn()
    {
        if (!animator.GetBool("Spawned")) animator.SetBool("Spawned", true);
    }

    public void animateWalk(bool enable)
    {
        animator.SetBool("Walk", enable);
    }

    public void setWalkType(int type)
    {
        animator.SetInteger("WalkNum", type);
    }

    public void animateAttack()
    {
        animator.SetBool("Walk", false);
        animator.SetInteger("AttackNum", enemyCombat.getCurrentAttack().animID);
        animator.SetTrigger("Attack");
    }

    public void animateDeath()
    {
        animator.SetBool("Walk", false);
        animator.ResetTrigger("Attack");
        animator.SetBool("Death", true);
    }

    //Animation Events
    public virtual void ResetState()
    {
        aiScript.canMove = true;
        aiScript.canRotate = true;
        //GetComponent<BehaviorGraphAgent>().SetVariableValue("canRotate", false);
        aiScript.state = AIScript.AIState.None;
        animator.ResetTrigger("Attack");
        // if (attachPoint != null) attachPoint.rotation = Quaternion.identity;
        enemyCombat.SetCurrentAttack(null);
        aiScript.agent.enabled = true;
    }
    public void PlayImpactEffect(GameObject effect)
    {
        GameObject.Instantiate(effect, enemyCombat.getCurrentAttack().meleeDamageBox.transform.position - Vector3.up * 1f, Quaternion.identity);
    }
    public void ChainAttack(int animID)
    {
        aiScript.ChainAttack(animID);
    }
    public void StartMoving()
    {
        aiScript.canMove = true;
    }
    public void StopTracking()
    {
        aiScript.canRotate = false;
        //aiScript.canMove = false;
    }
    public virtual void PrepareAttack(AnimationEvent aEvent)
    {
        aiScript.canMove = false;
        //aiScript.canRotate = false;

        aiScript.agent.ResetPath();
        if (aEvent.objectReferenceParameter != null)
        {
            enemyCombat.CreateSpell((GameObject) aEvent.objectReferenceParameter);
            if(attachPointEffect != null)
            {
                ParticleSystem comp = GameObject.Instantiate(attachPointEffect, enemyCombat.getAttachPoint()).GetComponent<ParticleSystem>();
                ParticleSystem.MainModule mod = comp.main;
                mod.startLifetime = aEvent.animatorClipInfo.clip.averageDuration;            
            }
        }
    }
    public void Fire()
    {
        enemyCombat.FireSpell();
    }
    public void EnableDamagebox(AnimationEvent aEvent)
    {
        enemyCombat.SetAttackDamageBox(true);
        if(aEvent.objectReferenceParameter != null)
        {
            GameObject pTrail = (GameObject) aEvent.objectReferenceParameter;
            trailEffect = GameObject.Instantiate(pTrail, enemyCombat.getCurrentAttack().meleeDamageBox.transform);
        }
    }
    public void DisableDamagebox()
    {
        enemyCombat.SetAttackDamageBox(false);
        if(trailEffect != null)
        {
            Destroy(trailEffect);
            trailEffect = null;
        }
    }
    public void Terminate()
    {
        aiScript.animateMud();
        if (!aiScript.hasMud())
        {
            aiScript.target.GetComponent<PlayerCombatComponent>().XP += enemyCombat.baseXP; //Multiply by level to scale
            Destroy(gameObject);
        }
    }
}
