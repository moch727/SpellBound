using System;
using Unity.Behavior;
using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    private AIScript aiScript;
    private EnemyAnimator enemyAnimator;

    [System.Serializable]
    public class Data
    {
        public string attackName;
        public int animID;
    }

    [System.Serializable]
    public class AttackData
    {
        public string attackName;
        public int animID;
        public int attackRange;
        public int attackDamage;

        public MeleeHitbox meleeDamageBox;
    }

    [System.Serializable]
    public class SpellAttackData : Data
    {
        public GameObject attachPoint;
    }
    [SerializeField] SpellAttackData[] test2;



    [SerializeField] AttackData[] attackList;
    //[HideInInspector] 
    private AttackData currentAttack = null;

    //For ranged enemies
    [HideInInspector] public GameObject spellObject;
    [SerializeField] Transform attachPoint; //Where the spell is generated
    private float maxAttackRange;

    public float baseXP;
    public float combatWalkSpeed;

    void Awake()
    {
        aiScript = GetComponent<AIScript>();
        enemyAnimator = GetComponent<EnemyAnimator>();

        //Sort attacklist by attack range
        //Array.Sort(attackList, (attack1, attack2) => attack1.attackRange - attack2.attackRange);
        maxAttackRange = attackList[attackList.Length - 1].attackRange;
//        GetComponent<BehaviorGraphAgent>().SetVariableValue("AttackDistance", (int) maxAttackRange);
    }
    public Transform getAttachPoint()
    {
        return attachPoint;
    }
    public float getCombatWalkSpeed()
    {
        return combatWalkSpeed;
    }
    public float getMaxAttackRange()
    {
        return maxAttackRange;
    }
    public void setCurrentAttack(AttackData ad)
    {
        currentAttack = ad;
    }
    public AttackData getCurrentAttack()
    {
        return currentAttack;
    }
    public AttackData selectAttack(float distanceToTarget, AIScript.AIBehaviour type)
    {
        int validAttack = 0;
        int shortestAttack = 0;

        if (attackList.Length == 1) currentAttack = attackList[0];
        else
        {
            while (validAttack < attackList.Length) //check each attack, find the longest one thats less than distance to target
            {
                if (attackList[validAttack].attackRange > distanceToTarget) break;
                validAttack++;
            }


            if (type == AIScript.AIBehaviour.Ranged) //If distance to target is higher than "melee range" ignore them
            {
                if(distanceToTarget >= 4f)
                {
                    while (attackList[shortestAttack].attackRange <= 4f)
                    {
                        shortestAttack++;
                    }
                }
                else
                {
                    validAttack = 0;
                    while(attackList[validAttack].attackRange <= 4f)
                    {
                        validAttack++;
                    }
                }

            }
            else if(type == AIScript.AIBehaviour.Boss)
            {
                //Do attacks based off closest range to the current distance
            }
            currentAttack = attackList[UnityEngine.Random.Range(shortestAttack, validAttack)]; //select ones from the shortest to the longest
        }
        return currentAttack;
    }

    public void SetAttackDamageBox(bool enable)
    {
        Debug.Log(currentAttack);
        currentAttack.meleeDamageBox.setDamageBox(enable);
    }
    public GameObject getSpell()
    {
        return spellObject;
    }
    public void CreateSpell(GameObject o)
    {
        if(attachPoint != null) attachPoint.rotation = Quaternion.identity;
        spellObject = GameObject.Instantiate(o, attachPoint.position, Quaternion.identity, attachPoint);
        spellObject.GetComponent<SpellScript>().SetOwner(gameObject);

        if (o.GetComponent<SpellLocomotionScript>() != null)
        {
            attachPoint.rotation = Quaternion.LookRotation((aiScript.target.transform.position - transform.position).normalized);
            spellObject.GetComponent<SpellScript>().SetOwner(attachPoint.gameObject);
        }
    }
    public void FireSpell()
    {
        if (spellObject != null) 
        {
            spellObject.GetComponent<SpellScript>().shoot();
        }
    }

    public void dropXP()
    {
        aiScript.target.GetComponent<PlayerCombatComponent>().XP += baseXP; //Multiply by level to scale
    }
}
