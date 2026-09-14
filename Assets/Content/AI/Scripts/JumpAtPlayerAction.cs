using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Jump at Player", story: "[Self] jumps at [Player]", category: "Action", id: "8e8f543ad5f62d7840a1081632148d37")]
public partial class JumpAtPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Player;

    /// <summary>
    /// Aktiviert die physikbasierte Bewegung des aktuellen Objekts und wendet einen Impuls
    /// in Richtung weg vom Spieler an.
    /// </summary>
    /// <returns>
    /// <see cref="Status.Success"/>, wenn der Impuls erfolgreich auf das Objekt angewendet wurde;
    /// andernfalls <see cref="Status.Failure"/>.
    /// </returns>
    protected override Status OnStart()
    {
        Vector3 playerDirection = Self.Value.transform.position - Player.Value.transform.position;
        Rigidbody rigi = Self.Value.GetComponent<Rigidbody>();
        rigi.isKinematic = false;
        rigi.AddForce(playerDirection, ForceMode.Impulse);
        return Status.Running;
    }

}

