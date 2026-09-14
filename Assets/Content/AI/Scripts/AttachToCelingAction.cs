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

    /// <summary>
    /// Startet den Node und setzt den Rigidbody des aktuellen Objekts auf kinematisch.
    /// Dadurch wird das Objekt nicht mehr durch die Unity-Physik beeinflusst.
    /// </summary>
    /// <returns>
    /// <see cref="Status.Running"/>, damit der Node im Behavior Graph weiter ausgeführt wird.
    /// </returns>
    protected override Status OnStart()
    {
        Rigidbody rigi = Self.Value.GetComponent<Rigidbody>();
        rigi.isKinematic = true;
        return Status.Running;
    }
}

