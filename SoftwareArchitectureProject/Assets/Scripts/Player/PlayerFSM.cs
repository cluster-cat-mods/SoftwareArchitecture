using FSM;
using FSM.States;
using UnityEngine.AI;

namespace Player
{
    public class PlayerFSM : FSM.FSM
    {
        private MoveToState moveToPositionState;
        private MoveToState moveToTargetState;
        private IdleState idleState;
        
        public PlayerFSM(Blackboard blackboard, NavMeshAgent navMeshAgent)
        {
            this.blackboard = blackboard;
            
            moveToPositionState = new MoveToState(navMeshAgent,  blackboard, false);
            moveToTargetState = new MoveToState(navMeshAgent, blackboard, true);
            idleState = new IdleState(blackboard);
            
            moveToPositionState.transitions.Add(new Transition(() => this.blackboard.setTarget && this.blackboard.target == null, moveToPositionState));
            moveToPositionState.transitions.Add(new Transition(() => this.blackboard.setTarget &&  this.blackboard.target != null, moveToTargetState));
            moveToPositionState.transitions.Add(new Transition(() => moveToPositionState.TargetReached(), idleState));
            moveToTargetState.transitions.Add(new Transition(() => this.blackboard.setTarget && this.blackboard.target == null, moveToPositionState));
            moveToTargetState.transitions.Add(new Transition(() => this.blackboard.setTarget &&  this.blackboard.target != null, moveToTargetState));
            moveToTargetState.transitions.Add(new Transition(() => moveToPositionState.TargetReached(), idleState));
            idleState.transitions.Add(new Transition(() => this.blackboard.setTarget && this.blackboard.target == null, moveToPositionState));
            idleState.transitions.Add(new Transition(() => this.blackboard.setTarget && this.blackboard.target != null, moveToTargetState));
            
            currentState = idleState;
            currentState.Enter();
        }
    }
    
    
}
