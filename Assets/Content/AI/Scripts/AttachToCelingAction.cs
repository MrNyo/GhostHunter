using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Attach to Celing", story: "[Self] attach to Celing", category: "Action", id: "8cc3cea603d5ac28f43e20c0a477dc67")]
public partial class AttachToCelingAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    
    protected override Status OnStart()
    {
        Rigidbody rigi = Self.Value.GetComponent<Rigidbody>();
        rigi.isKinematic = true;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

