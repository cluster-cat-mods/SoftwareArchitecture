using UnityEngine;
using UnityEngine.AI;

namespace FSM.States
{
    public class MoveToWayPointState : State
    {
        protected  NavMeshAgent navMeshAgent;
        
        public MoveToWayPointState(NavMeshAgent pNavMeshAgent, Blackboard pBlackboard)
        {
            navMeshAgent = pNavMeshAgent;
            blackboard = pBlackboard;
        }
        
        public override void Enter()
        {
            Debug.Log("Entering MoveToWayPoint State");
            base.Enter();
            navMeshAgent.speed = blackboard.statblock.speed;
        }

        public override void Exit()
        {
            base.Exit();
        }

        public override void Step()
        {
            navMeshAgent.SetDestination(blackboard.wayPoints[blackboard.currentWayPoint].position);
            base.Step();
        }
        
        public bool TargetReached()
        {
            if (Vector3.Distance(navMeshAgent.transform.position, blackboard.wayPoints[blackboard.currentWayPoint].position) < blackboard.distanceThreshold)
            {
                if (blackboard.currentWayPoint < blackboard.wayPoints.Count - 1)
                {
                    blackboard.currentWayPoint++;
                }
                else
                {
                    blackboard.currentWayPoint = 0;
                }
                Debug.Log("Target reached");
                return true;
            }

            return false;
        }
        
    }
    
    
}