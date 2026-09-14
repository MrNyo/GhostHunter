using System;
using Unity.Behavior;
using UnityEditor;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Looking At Self", story: "[Player] is Rotated towards [Self]", category: "Conditions", id: "ce3b2914dfa3849a97d723bd8bf67067")]
public partial class LookingAtSelfCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    /// <summary>
    /// Prüft, ob sich der Spieler innerhalb des horizontalen Sichtfelds
    /// vor dem aktuellen Objekt befindet.
    /// </summary>
    /// <returns>
    /// <c>true</c>, wenn der Spieler innerhalb eines Sichtfelds von 100 Grad liegt;
    /// andernfalls <c>false</c>.
    /// </returns>
    public override bool IsTrue()
    {
        Vector3 playerDirection = Player.Value.transform.position;
        Vector3 enemyDirection = (playerDirection - Self.Value.transform.position);
        float skalar = Vector3.Dot(playerDirection, enemyDirection);
        float angle = skalar / (enemyDirection.magnitude * playerDirection.magnitude);
        angle = Mathf.Acos(angle) * Mathf.Rad2Deg;
        if (angle < 50 || angle > -50)
        {
            return true;
        }
        return false;
    }

}
