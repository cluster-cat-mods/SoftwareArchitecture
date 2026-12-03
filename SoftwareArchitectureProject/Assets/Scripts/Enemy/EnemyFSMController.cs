using System;
using EventBus;
using Unity.VisualScripting;
using UnityEngine;
using FSM;
using FSM.States;
using Player;
using UnityEngine.AI;

namespace Enemy
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyFSMController : FSM.Controller
    {
        private void Start()
        {
            Debug.Log(blackboard.name);
            fsm = new EnemyFSM(blackboard, GetComponent<NavMeshAgent>());
        }

        protected override void Update()
        {
            if (!blackboard.target)
            {
                EventBus<SetEnemyTargetEvent>.OnEvent += SetTarget;
                EventBus<RequestEnemyTargetEvent>.Publish(new(this));
            }
            base.Update();
        }

        private void SetTarget(SetEnemyTargetEvent data)
        {
            blackboard.target = data.target;
            EventBus<SetEnemyTargetEvent>.OnEvent -= SetTarget;
        }

        private void OnDrawGizmos()
        {
            if (blackboard.target)
            {            
                Gizmos.color = Color.lightBlue;
                Gizmos.DrawWireSphere(transform.position, blackboard.followRange);
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(transform.position, blackboard.statblock.range);  
            }
        }
    }
    
    
}


