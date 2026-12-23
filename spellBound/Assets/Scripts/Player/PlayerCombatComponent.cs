using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.XR;

public class PlayerCombatComponent : MonoBehaviour
{
    private PlayerScript playerScript;
    public EntityHealthScript healthManager;

    [SerializeField] GameObject defaultProjectile;
    public GameObject[] spells;
    [SerializeField] int numOfSpells;
    public int index = 0;
    private GameObject equippedSpell;


    [SerializeField] Transform attachPointL;
    public Transform attachPointR;

    private GameObject spellObject;
    [SerializeField] GameObject lightDependantObject;

    private bool spellActive = false;

    // public int maxHealth;
    public int maxLP;

    private float atkMultiplier = 1;

    public Queue<GroundLight> lights = new Queue<GroundLight>();
    private const int MAXLIGHTS = 3;
    public int lightNums;
    private float timeElapsed;
    public int LP;

    [Header("Stats")]
    public float XP;
    public float requiredXP;

    public int level;
    public int Vitality = 1; //stat for health
    public int Clarity = 1;  //stat for lp
    public int Potency = 1; //stat for attack power
    public int Resistance = 1; //stat for defense

    public int Persistence = 1; //stat for light duration

    void Awake()
    {
        playerScript = GetComponent<PlayerScript>();
        healthManager = GetComponent<EntityHealthScript>();
        LP = maxLP;
        equippedSpell = spells[0];
    }
    void FixedUpdate()
    {
        if(healthManager.getHealth() <= 0) handleDeath();
    }
    private void Update()
    {
        if(playerScript.currentAction != PlayerScript.Action.Dead && playerScript.currentAction != PlayerScript.Action.CutScene)
        {
            UpdateLightTick();
            incrementLights(); //Constantly check if any lights are removed
        }
    }
    public GameObject currentSpell()
    {
        return equippedSpell;
    }

    public int currentIndex()
    {
        return index;
    }

    public void spellChange(int index)
    {
        if (index < numOfSpells) this.index = index;
    }

    public void addSpell(GameObject spell)
    {
        if(numOfSpells < spells.Length)
        {
            spells[numOfSpells] = spell;
            numOfSpells++;
        }
        else
        {
            //TODO: Do something if too many spells
        }

    }
    public bool getSpellActive()
    {
        spellActive = spellObject != null;
        return spellActive;
    }
    public void cast(bool isDefault)
    {
        GameObject projectile;
        if (isDefault) projectile = defaultProjectile;
        else projectile = spells[index];
        equippedSpell = projectile;

        if (healthManager.getHealth() >= projectile.GetComponent<SpellScript>().lightcost)
        {
            if (playerScript.environmentLight != null && projectile.CompareTag("Projectile")) projectile = playerScript.environmentLight.replacedSpell;
            Transform pivot;

            switch (projectile.GetComponent<SpellScript>().spellType)
            {
                case SpellScript.SpellType.LightDependant:
                    if (lightNums > 0 && (spellObject == null || (spellObject != null && projectile.GetComponent<SpellScript>().spellName != spellObject.GetComponent<SpellScript>().spellName))) //To prevent spamming of spikes while one is active
                    {
                        Transform[] lightTransforms = new Transform[lightNums];
                        int i = 0;
                        foreach(GroundLight l in lights)
                        {
                            if(l != null) 
                            {
                                lightTransforms[i] = l.transform;
                                l.clear();
                                i++;
                            }
                        }

                        spellObject = GameObject.Instantiate(lightDependantObject);
                        spellObject.GetComponent<LightDependentSpellScript>().CreateSpells(gameObject, projectile, lightTransforms, projectile.GetComponent<SpellScript>().damage * atkMultiplier);

                        reduceLP(projectile);
                    }
                    break;

                default:

                    if (projectile.GetComponent<SpellLocomotionScript>() != null)
                    {
                        if (projectile.GetComponent<SpellLocomotionScript>().pivot.CompareTo("MagicPivotL") == 0) pivot = attachPointL;
                        else pivot = attachPointR;

                        spellObject = GameObject.Instantiate(projectile, pivot.transform.position, playerScript.cam.transform.rotation, pivot);
                    }
                    else spellObject = GameObject.Instantiate(projectile);

                    spellObject.GetComponent<SpellScript>().SetOwner(gameObject);
                    spellObject.GetComponent<SpellScript>().damage *= atkMultiplier;

                    reduceLP(projectile);

                    break;
            }

        }
    }

    public void attack()
    {
        if (spellObject != null && spellObject.GetComponent<SpellScript>() != null)
        {
            spellObject.GetComponent<SpellScript>().shoot();
            if (spellObject.GetComponent<SphereCollider>() != null) spellObject.GetComponent<SphereCollider>().enabled = true;
        }
    }

    private void handleDeath()
    {
        // playerScript.currentAction = PlayerScript.Action.Dead;
        playerScript.animator.animateDeath();
        playerScript.SetDeathCamSettings();
    }

    public void ResetStats()
    {
        healthManager.initialize();
        LP = maxLP;
        XP = 0;
    }
    public void reduceHealth(int damage)
    {
        healthManager.reduceHealth(damage);
    }
    private void reduceLP(GameObject projectile)
    {
        if (healthManager.getHealth() > 0)
        {
            LP -= projectile.GetComponent<SpellScript>().lightcost;
            if (LP < 0)
            {
                healthManager.reduceHealth(Mathf.Abs(LP));
                // health += LP;
                LP = 0;
            }

            // if (health <= 0)
            // {
            //     handleDeath();
            //     health = 0;
            // }
        }

    }

    public void addLight(GameObject o)
    {
        if (lightNums >= MAXLIGHTS)
        {
            removeLight();
        }
        lights.Enqueue(o.GetComponent<GroundLight>());
        lightNums++;
    }

    private void removeLight()
    {
        GroundLight light = lights.Dequeue();
        if(light != null) light.clear();
        lightNums--;
    }

    private void UpdateLightTick()
    {
        if (playerScript.inLight)
        {
            timeElapsed += Time.deltaTime;
            if (timeElapsed >= 1) //1 is lp recovery interval
            {
                if (healthManager.getHealthPercent() < 1) healthManager.increaseHealth(1);
                else if (LP < maxLP) LP += 1; //combat.maxExtraLP
                timeElapsed = 0f;
            }
        }
    }
    private void incrementLights()
    {
        while(lightNums > 0 && lights.Peek() == null)
        {
            removeLight();
        }
    }

    public void LevelUP()
    {
        if (XP <= requiredXP)
        {
            level++;
            Vitality++;
            Potency++;
            Resistance++;

            XP -= requiredXP;

            float newMaxHealth = (float) healthManager.getMAXHealth() * Mathf.Pow(1f + (float)(Vitality / 10f), 2f);
            healthManager.setMaxHealth((int) newMaxHealth);
            healthManager.initialize();

            atkMultiplier = Mathf.Log(Potency) + 1f;

            requiredXP *= Mathf.Pow(1f + (float)(level / 10f), 3f);
            //requiredXP *= (1 + (level / 10));
            //change required xp for next level
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("FallDamageBox"))
        {
            playerScript.currentAction = PlayerScript.Action.Dead;
            healthManager.reduceHealth(int.MaxValue);
            playerScript.animator.DeathFadeIn();
        }
    }
}
