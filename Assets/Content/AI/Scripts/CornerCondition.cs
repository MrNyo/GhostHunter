using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CornerCondition", story: "If [Player] is behind [Self] change Side", category: "Conditions", id: "faa9d0a5ed3bccb94cd5417c9ba53d95")]
public partial class CornerCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    public override bool IsTrue()
    {
        Vector3 playerDirection = Player.Value.transform.position;
        Vector3 enemyDirection = (playerDirection - Self.Value.transform.position);
        float skalar = Vector3.Dot(playerDirection, enemyDirection);
        float angle = skalar / (enemyDirection.magnitude * playerDirection.magnitude);
        angle = Mathf.Acos(angle) * Mathf.Rad2Deg;
        if (angle > 130 || angle < -180)
        {
            return true;
        }
        return false;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
