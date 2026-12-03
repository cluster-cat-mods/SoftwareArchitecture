using System;
using Enemy;
using EventBus;
using FSM;
using Player;
using UnityEngine;
using UnityEngine.AI;

namespace Player
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class PlayerFSMController : FSM.Controller
    {
        private void OnEnable()
        {
            fsm = new PlayerFSM(blackboard, GetComponent<NavMeshAgent>());
            EventBus<RequestEnemyTargetEvent>.OnEvent += SendTransform;
        }

        private void OnDisable()
        {
            EventBus<RequestEnemyTargetEvent>.OnEvent -= SendTransform;
        }

        private void SendTransform(RequestEnemyTargetEvent data)
        {
            EventBus<SetEnemyTargetEvent>.Publish(new(transform));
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
    
    
}

