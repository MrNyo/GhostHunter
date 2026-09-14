using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Change Tag", story: "Change [Tag] of [Object]", category: "Action", id: "ab83d77f75a946c87b34ca12c83ebb40")]
public partial class ChangeTagAction : Action
{
    [SerializeReference] public BlackboardVariable<string> Tag;
    [SerializeReference] public BlackboardVariable<GameObject> Object;

    /// <summary>
    /// Weist dem angegebenen GameObject einen Tag zu.
    /// Der Tag kann anschließend beispielsweise für Erkennungs-, Filter- oder Kollisionsprüfungen verwendet werden.
    /// </summary>
    /// <returns>
    /// <see cref="Status.Success"/>, wenn dem Objekt der Tag erfolgreich zugewiesen wurde;
    /// andernfalls <see cref="Status.Failure"/>.
    /// </returns>
    protected override Status OnStart()
    {
        Object.Value.tag = Tag;
        return Status.Running;
    }
    
}

