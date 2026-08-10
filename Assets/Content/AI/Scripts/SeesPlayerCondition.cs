using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Sees Player", story: "Does [Self] see [Player]", category: "Conditions", id: "8505ff73fb7c2343c28232b75915f4e3")]
public partial class SeesPlayerCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Player;

    public override bool IsTrue()
    {
        
        return true;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
