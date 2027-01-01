using System;
using System.Linq;
using UnityEngine;
using static EnemyCombat;
/// <summary>
/// Selects a single attack from a given array of type Data, based off certain conditions
/// <remarks>
/// All code assumes the arrays are sorted beforehand, "Melee range" is considered a distance of 4 or less
/// otherwise it is "ranged"
/// </summary>
public class AttackSelection
{
    public static T SelectUpToLongest<T>(float distanceToTarget, T[] attackList) where T : Data
    {
        int validAttack = 0;
        while (validAttack < attackList.Length) //check each attack, find the longest one thats less than distance to target
        {
            if (attackList[validAttack].attackRange > distanceToTarget) break;
            validAttack++;
        }
        return attackList[UnityEngine.Random.Range(0, validAttack)]; //select ones from the shortest to the longest
    }

    public static T SelectByMeleeAndRanged<T>(float distanceToTarget, T[] attackList) where T : Data
    {
        int firstRanged = Array.IndexOf(attackList, attackList.First(atk => atk.attackRange > 4f));
        if (distanceToTarget <= 4f) //In melee range, choose from any close range attacks
        {
            return attackList[UnityEngine.Random.Range(0, firstRanged)];
        }
        else //Ranged, choose out of the valid ones
        {
            int validAttack = firstRanged;
            while (validAttack < attackList.Length) //check each attack, find the longest one thats less than distance to target
            {
                if (attackList[validAttack].attackRange > distanceToTarget) break;
                validAttack++;
            }
            return attackList[UnityEngine.Random.Range(firstRanged, validAttack)];
        }
    }

    /// <summary>
    /// Do attacks based off closest range to the current distance
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="distanceToTarget"></param>
    /// <param name="attackList"></param>
    /// <returns></returns>
    public static T selectByClosest<T>(float distanceToTarget, T[] attackList) where T : Data
    {
        int validAttack = 0;
        int shortestAttack = 0;
        for (int i = 0; i < attackList.Length; i++)
        {
            if (Mathf.Abs(distanceToTarget - attackList[i].attackRange) < Mathf.Abs(distanceToTarget - attackList[shortestAttack].attackRange))
            {
                shortestAttack = i;
            }
        }

        //Check for other attacks with the same range
        while (attackList[validAttack].attackRange == attackList[shortestAttack].attackRange) 
        {
            validAttack++;
        }
        validAttack++; //add one bc exclusive
        return attackList[UnityEngine.Random.Range(shortestAttack, validAttack)];
    }
}
