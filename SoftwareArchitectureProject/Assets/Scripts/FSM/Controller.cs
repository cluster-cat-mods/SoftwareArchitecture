using System;
using UnityEngine;

namespace FSM
{
    public abstract class Controller : MonoBehaviour
    {
        public FSM fsm;
        public Blackboard blackboard = new();

        private void Update()
        {
            fsm.Step();
        }
    }
}
