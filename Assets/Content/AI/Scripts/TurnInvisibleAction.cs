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

    /// <summary>
    /// Macht alle Renderer des aktuellen Objekts und seiner Kindobjekte vollständig transparent.
    /// </summary>
    /// <returns>
    /// <see cref="Status.Success"/>, wenn mindestens ein Renderer gefunden und angepasst wurde;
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
                materialColor.a = 0f;
                material.color = materialColor;
            }
        }
        return Status.Running;
    }

}

