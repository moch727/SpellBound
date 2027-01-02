using UnityEngine;

public class GolemHealthScript : EntityHealthScript
{
    public override void reduceHealth(int damage)
    {
        base.reduceHealth(damage);
        if(health > 0 && getHealthPercent() < 0.7f)
        {
            //Do wave attack
        }
    }

}
