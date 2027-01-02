using System;
using UnityEngine;

public class KeeperAnimator : EnemyAnimator
{
    [SerializeField] GameObject solidLamp;
    [SerializeField] GameObject chainIKLamp;
    public override void Awake()
    {
        base.Awake();
        SetChainIKVisibility(chainIKLamp, false);
    }

    private void SetChainIKVisibility(GameObject parent, bool enable)
    {
        Array.ForEach(parent.GetComponentsInChildren<MeshRenderer>(), comp => comp.enabled = enable);
    }
    public override void ResetState()
    {
        solidLamp.SetActive(true);
        SetChainIKVisibility(chainIKLamp, false);
        base.ResetState();
    }
    public override void PrepareAttack(AnimationEvent aEvent)
    {
        if(aEvent.intParameter != 0)
        {
            solidLamp.SetActive(false);
            SetChainIKVisibility(chainIKLamp, true);
        }
        base.PrepareAttack(aEvent);
    }
}
