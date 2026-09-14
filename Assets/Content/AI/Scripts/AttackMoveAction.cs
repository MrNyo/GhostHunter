using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AttackMove", story: "[Self] attacks [Player] with [Damage] with [Cooldown] at [Range]", category: "Action", id: "4db490caf1b41a28bd534fd5f2f5cf51")]
public partial class AttackMoveAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<int> Damage;
    [SerializeReference] public BlackboardVariable<float> Cooldown;
    [SerializeReference] public BlackboardVariable<float> Range;
    private Health _targetHealth;
    float _cooldownTimer;

    /// <summary>
    /// Initialisiert den Angriffs-Node beim Start.
    /// Setzt den Angriffscooldown zurück und lädt die Health-Komponente des Zielspielers.
    /// </summary>
    /// <returns>
    /// <see cref="Status.Running"/>, damit der Node im Behavior Graph weiter ausgeführt wird.
    /// </returns>
    protected override Status OnStart()
    {
        _cooldownTimer = 0f;
        _targetHealth =  Player.Value.GetComponent<Health>();
        return Status.Running;
    }
    /// <summary>
    /// Prüft den Abstand zum Spieler und fügt diesem in festen Zeitabständen Schaden zu,
    /// solange er sich innerhalb der Angriffsreichweite befindet.
    /// </summary>
    /// <returns>
    /// <see cref="Status.Running"/>, solange sich das Ziel in Reichweite befindet;
    /// andernfalls <see cref="Status.Failure"/>.
    /// </returns>
    protected override Status OnUpdate()
    {
        float dist = Vector3.Distance(Self.Value.transform.position, Player.Value.transform.position);
        if (dist > Range.Value)
            return Status.Failure; 
 
        _cooldownTimer -= Time.deltaTime;
        if (_cooldownTimer <= 0f)
        {
            _targetHealth.TakeDamage(Damage.Value);
            _cooldownTimer = Cooldown.Value;
        }
 
        return Status.Running;
    }

}

