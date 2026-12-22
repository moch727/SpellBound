using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsVisible", story: "[Agent] can see [Target] at angle [X]", category: "Conditions", id: "0ba463cd6bcfc4fd543294a2606b04fc")]
public partial class IsVisibleCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> X;

    public override bool IsTrue()
    {
        // && canBeSeen(Agent, Target)
        if (inLineOfSight(Agent, Target) && canBeSeen(Agent, Target)) return true;
        else return false;
    }

    
    private bool canBeSeen(GameObject src, GameObject target) //Is the target blocked by an obstacle?
    {
        bool result = Physics.Linecast(target.transform.position, (src.transform.position + Vector3.up * 1.5f + src.transform.forward * 0.5f - src.transform.position).normalized,
        out RaycastHit hit, ~LayerMask.GetMask("LightLayer")) && hit.collider.gameObject.Equals(target);
        // Debug.Log(hit.collider.gameObject.name);
        return result;

    }

    private bool inLineOfSight(GameObject src, GameObject target) //Is the object actually facing the target?
    {
        Quaternion r = Quaternion.RotateTowards(src.transform.rotation, Quaternion.LookRotation((target.transform.position - src.transform.position).normalized), 360f);
        return Mathf.Abs(src.transform.rotation.eulerAngles.y - r.eulerAngles.y) < X;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
