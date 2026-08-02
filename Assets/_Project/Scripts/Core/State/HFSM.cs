using System.Collections.Generic;

namespace UnityEcosystem.Core.State
{
    /// <summary>
    /// Base class for a state that contains its own sub-states (Hierarchical State).
    /// </summary>
    public abstract class HierarchicalState : IState
    {
        protected StateMachine subStateMachine;
        protected IState defaultSubState;

        protected HierarchicalState()
        {
            subStateMachine = new StateMachine();
        }

        public virtual void Enter()
        {
            if (defaultSubState != null)
            {
                subStateMachine.Initialize(defaultSubState);
            }
        }

        public virtual void Update()
        {
            subStateMachine.Update();
        }

        public virtual void FixedUpdate()
        {
            subStateMachine.FixedUpdate();
        }

        public virtual void Exit()
        {
            subStateMachine.CurrentState?.Exit();
        }

        /// <summary>
        /// Transition the internal sub-state.
        /// </summary>
        protected void ChangeSubState(IState newSubState)
        {
            subStateMachine.ChangeState(newSubState);
        }
    }
}
