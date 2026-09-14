using System;
using System.Collections.Generic;
using NUnit.Framework;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using static UnityEngine.GameObject;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Find WayPoints for Patrol", story: "Find [Waypoints] for Patrol", category: "Action", id: "78bdbeafe526ee4276d1310c457c9583")]
public partial class FindWayPointsForPatrolAction : Action
{
    [SerializeReference] public BlackboardVariable<List<GameObject>> Waypoints;

    protected override Status OnStart()
    {
        UnityEngine.GameObject[] waypoints = FindGameObjectsWithTag("Waypoint");
        Waypoints.Value.AddRange(waypoints);
        return Status.Running;
    }

}

