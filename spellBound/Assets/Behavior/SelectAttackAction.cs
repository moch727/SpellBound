using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SelectAttack", story: "[Agent] selects attack", category: "Action", id: "00f335d9edbedf3d72b1a14f47c36b8f")]
public partial class SelectAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        AIScript ai = Agent.Value.GetComponent<AIScript>();

        ai.selectAttack();
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

