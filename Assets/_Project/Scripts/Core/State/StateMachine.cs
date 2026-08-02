using UnityEngine;

namespace UnityEcosystem.Core.State
{
    /// <summary>
    /// A robust Finite State Machine (FSM) manager.
    /// </summary>
    public class StateMachine
    {
        public IState CurrentState { get; private set; }

        /// <summary>
        /// Initialise the state machine with a starting state.
        /// </summary>
        public void Initialize(IState initialState)
        {
            CurrentState = initialState;
            CurrentState?.Enter();
        }

        /// <summary>
        /// Transition to a new state.
        /// </summary>
        public void ChangeState(IState newState)
        {
            if (newState == null)
            {
                Debug.LogWarning("[StateMachine] Attempted to change to a null state.");
                return;
            }

            CurrentState?.Exit();
            CurrentState = newState;
            CurrentState?.Enter();
        }

        /// <summary>
        /// Update loop execution. Call this inside MonoBehaviour.Update().
        /// </summary>
        public void Update()
        {
            CurrentState?.Update();
        }

        /// <summary>
        /// Physics update loop execution. Call this inside MonoBehaviour.FixedUpdate().
        /// </summary>
        public void FixedUpdate()
        {
            CurrentState?.FixedUpdate();
        }
    }
}
