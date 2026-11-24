using System;
using FSM;
using Player;
using UnityEngine;
using UnityEngine.AI;

public class PlayerFSMController : FSM.Controller
{
    private void Start()
    {
        fsm = new PlayerFSM(GetComponent<NavMeshAgent>(), this.blackboard);
    }

    public void SetTargetPosition(Vector3 targetPosition)
    {
        this.blackboard.target = null;
        this.blackboard.targetPosition = targetPosition;
        this.blackboard.setTarget = true;
    }

    public void SetTarget(Transform target)
    {
        this.blackboard.target = target;
        this.blackboard.targetPosition = target.position;
        this.blackboard.setTarget = true;
    }
}
