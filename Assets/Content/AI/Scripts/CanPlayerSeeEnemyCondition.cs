using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Can Player See Enemy", story: "If [Player] Sees [Self]", category: "Conditions", id: "ba543251022b4a0e4fcf449f292826ac")]
public partial class CanPlayerSeeEnemyCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    public override bool IsTrue()
    {
        Vector3 playerViewDirec = Self.Value.transform.position - Player.Value.transform.position;
        Physics.Raycast(Player.Value.transform.position, playerViewDirec, out var hit);
        if (Self.Value.CompareTag(hit.transform.tag))
        {
            return true;
        }

        return false;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
