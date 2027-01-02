using System;
using UnityEngine;
using static EnemyCombat;

public class MovesetList : MonoBehaviour
{
    [SerializeField] AttackData[] attackList;
    [SerializeField] SpellAttackData[] spellAttackList;
    [SerializeField] AttackData specialAttack;

    void Start()
    {
        Array.Sort(attackList, (atk1, atk2) => atk1.attackRange - atk2.attackRange);
    }

    public AttackData getSpecialAttack()
    {
        return specialAttack;
    }
}
