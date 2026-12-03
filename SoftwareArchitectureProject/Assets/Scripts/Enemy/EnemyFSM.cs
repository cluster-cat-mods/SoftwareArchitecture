using EventBus;
using UnityEngine;
using FSM;
using FSM.States;
using Unity.VisualScripting;
using UnityEngine.AI;

namespace Enemy
{
    public class EnemyFSM : FSM.FSM
    {
        private MoveToWayPointState moveToWayPointState;
        private IdleState idleState;
        private MoveToState moveToTargetState;
        private EnemyAttackState enemyAttackState;

        public EnemyFSM(Blackboard blackboard, NavMeshAgent navMesAgent)
        {
            this.blackboard = blackboard;
            
            moveToWayPointState = new MoveToWayPointState(navMesAgent, blackboard);
            idleState = new IdleState(blackboard);
            moveToTargetState = new MoveToState(navMesAgent, blackboard, true);
            enemyAttackState = new EnemyAttackState(blackboard);
            
            idleState.transitions.Add(new Transition(() => moveToTargetState.TargetInFollowRange(), moveToTargetState));
            idleState.transitions.Add(new Transition(() => idleState.IdleTimeReached(), moveToWayPointState));
            moveToWayPointState.transitions.Add(new Transition(() => moveToTargetState.TargetInFollowRange(), moveToTargetState));
            moveToWayPointState.transitions.Add(new Transition(() => moveToWayPointState.TargetReached(), idleState));
            moveToTargetState.transitions.Add(new Transition(() => moveToTargetState.TargetInAttackRange(), enemyAttackState));
            moveToTargetState.transitions.Add(new Transition(() => !moveToTargetState.TargetInFollowRange(), moveToWayPointState));
            enemyAttackState.transitions.Add(new Transition(() => enemyAttackState.AttackIntervalReached() && moveToTargetState.TargetInAttackRange(), enemyAttackState));
            enemyAttackState.transitions.Add(new Transition(() => !moveToTargetState.TargetInAttackRange(), moveToTargetState));
            
            currentState = idleState;
            currentState.Enter();
        }
    }
    
    
}

