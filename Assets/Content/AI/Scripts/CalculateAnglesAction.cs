using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CalculateAngle", story: "[Angle] between [Object1] and [Object2]", category: "Action", id: "74b79ddb418bf011f02cba5abe9a1e00")]
public partial class CalculateAnglesAction : Action
{
    [SerializeReference] public BlackboardVariable<float> Angle;
    [SerializeReference] public BlackboardVariable<GameObject> Object1;
    [SerializeReference] public BlackboardVariable<GameObject> Object2;

    /// <summary>
    /// Berechnet den Winkel zwischen der Vorwärtsrichtung des ersten Objekts und der Richtung
    /// vom ersten zum zweiten Objekt. Der berechnete Winkel wird in <see cref="Angle"/> gespeichert.
    /// </summary>
    /// <returns>
    /// <see cref="Status.Success"/>, wenn der Winkel erfolgreich berechnet wurde;
    /// andernfalls <see cref="Status.Failure"/>.
    /// </returns>
    protected override Status OnStart()
    {
        Vector3 watchedPerson = (Object2.Value.transform.position - Object1.Value.transform.position);
        Angle.Value = Vector3.Angle(watchedPerson, Object1.Value.transform.forward);
        return Status.Success;
    }

}

