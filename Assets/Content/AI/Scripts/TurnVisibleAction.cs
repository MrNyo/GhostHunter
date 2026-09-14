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

    /// <summary>
    /// Macht alle Renderer des aktuellen Objekts und seiner Kindobjekte vollständig sichtbar.
    /// </summary>
    /// <returns>
    /// <see cref="Status.Success"/>, wenn mindestens ein Renderer gefunden wurde;
    /// andernfalls <see cref="Status.Failure"/>.
    /// </returns>
    protected override Status OnStart()
    {
        Renderer[] renderers = Self.Value.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
        {
            return Status.Failure;
        }

        foreach (var renderer in renderers)
        {
            foreach (var material in renderer.materials)
            {
                Color materialColor = material.color;
                materialColor.a = 1f;
                material.color = materialColor;
            }
        }
        return Status.Running;
    }

}

