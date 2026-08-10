using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Turn Invisible", story: "Turn [Self] invisible", category: "Action", id: "f62ec43f7f2f9ec3d544f47a5924e094")]
public partial class TurnInvisibleAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    private Material _selfMaterial;

    protected override Status OnStart()
    {
        _selfMaterial = Self.Value.GetComponent<Material>();
        Color color = _selfMaterial.color;
        color.a = 0;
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

