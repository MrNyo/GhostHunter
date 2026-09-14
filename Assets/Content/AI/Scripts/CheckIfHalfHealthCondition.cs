using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Check if half health", story: "Check if [Self] is half Health", category: "Conditions", id: "29f17153790a6f88a7dfe7b7fb128807")]
public partial class CheckIfHalfHealthCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    /// <summary>
    /// Prüft, ob die aktuelle Lebensenergie des eigenen Objekts höchstens
    /// die Hälfte seiner maximalen Lebensenergie beträgt.
    /// </summary>
    /// <returns>
    /// <c>true</c>, wenn die Lebensenergie bei 50 Prozent oder darunter liegt;
    /// andernfalls <c>false</c>.
    /// </returns>
    public override bool IsTrue()
    {
        Health currentHealth = Self.Value.GetComponent<Health>();
        if (currentHealth.CurrentHealth <= (currentHealth.MaxHealth / 2))
        {
            return true;
        }

        return false;
    }

}
