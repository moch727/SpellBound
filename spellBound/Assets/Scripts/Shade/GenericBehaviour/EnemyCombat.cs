using System;
using System.Runtime.InteropServices;
using Unity.Behavior;
using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    private AIScript aiScript;
    private EnemyAnimator enemyAnimator;

    public class Data
    {
        public string attackName;
        public int animID;
        public int attackRange;

        public override string ToString()
        {
            return attackName;
        }
    }

    [System.Serializable]
    public class AttackData : Data
    {
        public int attackDamage;

        public MeleeHitbox meleeDamageBox;
    }
    [System.Serializable]
    public class SpellAttackData : Data
    {
        public GameObject attachPoint;
    }

    [SerializeField] AttackData[] attackList;
    [SerializeField] SpellAttackData[] spellAttackList;
    //[HideInInspector] 
    private AttackData currentAttack = null;
    private AttackSelection atkSelection;

    //For ranged enemies
    [HideInInspector] public GameObject spellObject;
    [SerializeField] Transform attachPoint; //Where the spell is generated
    private float maxAttackRange;

    public float baseXP;
    public float combatWalkSpeed;

    void Start()
    {
        aiScript = GetComponent<AIScript>();
        enemyAnimator = GetComponent<EnemyAnimator>();

        //Sort attacklist by attack range
        Array.Sort(attackList, (attack1, attack2) => attack1.attackRange - attack2.attackRange);
        //Array.ForEach(attackList, s => Debug.Log(s));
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
    public void SetCurrentAttack(AttackData ad)
    {
        currentAttack = ad;
    }
    public Data SetCurrentAttack(int pAnimID)
    {
        currentAttack = attackList[pAnimID];
        return currentAttack;
    }
    public AttackData getCurrentAttack()
    {
        return currentAttack;
    }
    public AttackData selectAttack(float distanceToTarget, AIScript.AIBehaviour type)
    {
        if (attackList.Length == 1) currentAttack = attackList[0];
        else
        {
            switch(type)
            {
                case AIScript.AIBehaviour.Balanced:
                    currentAttack = AttackSelection.SelectUpToLongest(distanceToTarget, attackList);
                    break;
                case AIScript.AIBehaviour.Ranged:
                    currentAttack = AttackSelection.SelectByMeleeAndRanged(distanceToTarget, attackList);
                    break;
                case AIScript.AIBehaviour.Boss:
                    currentAttack = AttackSelection.selectByClosest(distanceToTarget, attackList);
                    break;
                default:
                    currentAttack = null;
                    break;
            }
            Debug.Log(currentAttack);
        }
        return currentAttack;
    }

    public void SetAttackDamageBox(bool enable)
    {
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
