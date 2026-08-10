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

    
    protected override Status OnStart()
    {
        _cooldownTimer = 0f;
        _targetHealth =  Player.Value.GetComponent<Health>();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        float dist = Vector3.Distance(Self.Value.transform.position, Player.Value.transform.position);
        if (dist > Range.Value)
            return Status.Failure; // faellt an Parent zurueck, z.B. zurueck zu Stalk
 
        _cooldownTimer -= Time.deltaTime;
        if (_cooldownTimer <= 0f)
        {
            //_animator?.SetTrigger("Attack");
            _targetHealth.TakeDamage(Damage.Value);
            _cooldownTimer = Cooldown.Value;
        }
 
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

