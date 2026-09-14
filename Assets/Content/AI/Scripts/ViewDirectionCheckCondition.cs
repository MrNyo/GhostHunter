using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "ViewDirectionCheck", story: "Is [Hider] in [Angle] Direction of [Searcher]", category: "Conditions", id: "c1d089512ad65ae38218e1d7d47da9e8")]
public partial class ViewDirectionCheckCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Hider;
    [SerializeReference] public BlackboardVariable<float> Angle;
    [SerializeReference] public BlackboardVariable<GameObject> Searcher;

    /// <summary>
    /// Prüft, ob sich das versteckte Objekt innerhalb des Sichtfelds
    /// des suchenden Objekts befindet.
    /// </summary>
    /// <returns>
    /// <c>true</c>, wenn sich der Hider innerhalb des konfigurierten Sichtwinkels
    /// des Searchers befindet; andernfalls <c>false</c>.
    /// </returns>
    public override bool IsTrue()
    {
        Vector3 playerDirection = Searcher.Value.transform.position;
        Vector3 enemyDirection = (playerDirection - Hider.Value.transform.position);
        float skalar = Vector3.Dot(playerDirection, enemyDirection);
        float angle = skalar / (enemyDirection.magnitude * playerDirection.magnitude);
        angle = Mathf.Acos(angle) * Mathf.Rad2Deg;
        if (angle < Angle || angle > -(Angle))
        {
            return true;
        }
        return false;
    }
    
}
