using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "TurnVisible", story: "[Self] turn visible", category: "Action", id: "374d6f71b96c4722b2c74f7fb17a3e72")]
public partial class TurnVisibleAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    private Material _selfMaterial;

    protected override Status OnStart()
    {
        _selfMaterial = Self.Value.GetComponent<Material>();
        Color color = _selfMaterial.color;
        color.a = 100;
        _selfMaterial.color = color;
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

