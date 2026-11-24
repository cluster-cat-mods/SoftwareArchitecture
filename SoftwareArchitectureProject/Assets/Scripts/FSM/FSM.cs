using System;
using UnityEngine;

namespace FSM
{
    /// <summary>
    /// Abstract base class for building finite state machines (FSMs).
    /// Inherits from State, allowing FSMs to be used as state themselves to build
    /// sub-state machines.
    /// </summary>
    [Serializable]
    public abstract class FSM : State
    {
        [HideInInspector] protected State currentState;

        public override void Step()
        {
            base.Step();
            currentState.Step();
            State nextState = currentState.NextState();
            if (nextState != null)
            {
                //Cache the next state, because after currentState.Exit, calling
                //currentState.NextState again might return null because of change
                //of context.
                currentState.Exit();
                currentState = nextState;
                currentState.Enter();
            }
        }
    }
}
