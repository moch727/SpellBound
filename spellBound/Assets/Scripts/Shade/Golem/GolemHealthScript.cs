using UnityEngine;
using UnityEngine.AI;

public class GolemHealthScript : EntityHealthScript
{
    public override void reduceHealth(int damage)
    {
        float initialPercent = getHealthPercent();
        base.reduceHealth(damage);
        if (health > 0 && initialPercent >= 0.7f && getHealthPercent() <= 0.7f)
        {
            //Do wave attack
            Debug.Log("Do wave attack");
            GetComponent<EnemyCombat>().SetCurrentAttack(GetComponent<MovesetList>().getSpecialAttack());
            GetComponent<NavMeshAgent>().stoppingDistance = GetComponent<EnemyCombat>().getCurrentAttack().attackRange;
        }
    }

}
