using System;
using Unity.VisualScripting;
using UnityEngine;

namespace FSM
{
    [RequireComponent(typeof(Blackboard))]
    public abstract class Controller : MonoBehaviour
    {
        public FSM fsm;
        public Blackboard blackboard ;

        protected virtual void Update()
        {
            fsm.Step();
        }
    }
    
    
}
