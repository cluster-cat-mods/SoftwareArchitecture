using UnityEngine;
using UnityEngine.AI;
using System;

namespace FSM.States
{
    public class EnemyAttackState : State
    {
        private float startTime;
        public static event Action<int> OnDamagePlayer;
        public EnemyAttackState(Blackboard blackboard)
        {
            this.blackboard = blackboard;
        }
        public override void Enter()
        {
            Debug.Log("Entering Attack State");
            base.Enter();
            startTime = Time.time;
            OnDamagePlayer?.Invoke(blackboard.statblock.damage);
            Debug.Log("Attack");
        }

        public override void Exit()
        {
            base.Exit();
        }

        public override void Step()
        {
            base.Step();
        }

        public bool AttackIntervalReached()
        {
            return Time.time > startTime + blackboard.attackInterval;
        }
        
    }
    
    
}