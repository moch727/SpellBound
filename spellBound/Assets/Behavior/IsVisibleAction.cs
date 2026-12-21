using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "IsVisible", story: "[Agent] can see [Target] at angle [X]", category: "Action", id: "6e53cba82d349ec14b666c69fed199cb")]
public partial class IsVisibleAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> X;
    protected override Status OnStart()
    {
        // && canBeSeen(Agent, Target)
        if (inLineOfSight(Agent, Target)) return Status.Success;
        else return Status.Failure;
    }

    private bool canBeSeen(GameObject src, GameObject target) //Is the target blocked by an obstacle?
    {
        bool result = Physics.Linecast(target.transform.position, (src.transform.position + Vector3.up * 1.5f + src.transform.forward * 0.5f - src.transform.position).normalized, 
        out RaycastHit hit, ~LayerMask.GetMask("LightLayer")) && hit.collider.gameObject.Equals(target);
        Debug.Log(hit.collider.gameObject.name);
        return result;

    }

    private bool inLineOfSight(GameObject src, GameObject target) //Is the object actually facing the target?
    {
        Quaternion r = Quaternion.RotateTowards(src.transform.rotation, Quaternion.LookRotation((target.transform.position - src.transform.position).normalized), 360f);
        return Mathf.Abs(src.transform.rotation.eulerAngles.y - r.eulerAngles.y) < X;
    }
    // protected override Status OnUpdate()
    // {
    //     return Status.Success;
    // }

    protected override void OnEnd()
    {
    }
}

