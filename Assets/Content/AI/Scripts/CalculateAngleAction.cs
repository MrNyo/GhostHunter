using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CalculateAngle", story: "[Angle] between [Self] and [Player] into [Float]", category: "Action", id: "97a0e053cc8e17e6b7173a5130776fb2")]
public partial class CalculateAngleAction : Action
{
    [SerializeReference] public BlackboardVariable<float> Angle;
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<float> Float;

    protected override Status OnStart()
    {
         Vector3 watchedPerson = (Player.Value.transform.position - Self.Value.transform.position);
        Float.Value = Vector3.Angle(watchedPerson, Self.Value.transform.forward);
        return Status.Success;
    }

}

