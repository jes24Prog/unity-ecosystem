using System;
using System.Collections.Generic;

namespace UnityEcosystem.Gameplay.AI
{
    public enum NodeState
    {
        Running,
        Success,
        Failure
    }

    /// <summary>
    /// Base class for all nodes in the Behavior Tree.
    /// </summary>
    public abstract class BTNode
    {
        public NodeState State { get; protected set; }
        public abstract NodeState Evaluate();
    }

    /// <summary>
    /// Selector composite node: Evaluates children in order.
    /// Succeeds immediately if any child succeeds.
    /// Returns running if any child is running.
    /// Fails if all children fail.
    /// </summary>
    public class BTSelector : BTNode
    {
        protected List<BTNode> children;

        public BTSelector(List<BTNode> nodes)
        {
            children = nodes;
        }

        public override NodeState Evaluate()
        {
            foreach (var child in children)
            {
                switch (child.Evaluate())
                {
                    case NodeState.Running:
                        State = NodeState.Running;
                        return State;
                    case NodeState.Success:
                        State = NodeState.Success;
                        return State;
                    case NodeState.Failure:
                        continue;
                }
            }

            State = NodeState.Failure;
            return State;
        }
    }

    /// <summary>
    /// Sequence composite node: Evaluates children in order.
    /// Fails immediately if any child fails.
    /// Returns running if any child is running.
    /// Succeeds if all children succeed.
    /// </summary>
    public class BTSequence : BTNode
    {
        protected List<BTNode> children;

        public BTSequence(List<BTNode> nodes)
        {
            children = nodes;
        }

        public override NodeState Evaluate()
        {
            bool isAnyChildRunning = false;

            foreach (var child in children)
            {
                switch (child.Evaluate())
                {
                    case NodeState.Running:
                        isAnyChildRunning = true;
                        continue;
                    case NodeState.Success:
                        continue;
                    case NodeState.Failure:
                        State = NodeState.Failure;
                        return State;
                }
            }

            State = isAnyChildRunning ? NodeState.Running : NodeState.Success;
            return State;
        }
    }

    /// <summary>
    /// Action node: Wraps a custom delegate function to trigger work.
    /// </summary>
    public class BTAction : BTNode
    {
        private readonly Func<NodeState> _action;

        public BTAction(Func<NodeState> action)
        {
            _action = action;
        }

        public override NodeState Evaluate()
        {
            if (_action == null)
            {
                State = NodeState.Failure;
                return State;
            }
            State = _action.Invoke();
            return State;
        }
    }

    /// <summary>
    /// Decorator node: Wraps a single child and intercepts/modifies its return status.
    /// </summary>
    public abstract class BTDecorator : BTNode
    {
        protected BTNode child;

        protected BTDecorator(BTNode childNode)
        {
            child = childNode;
        }
    }

    /// <summary>
    /// Inverter decorator: Inverts child success/failure outcomes.
    /// </summary>
    public class BTInverter : BTDecorator
    {
        public BTInverter(BTNode childNode) : base(childNode) { }

        public override NodeState Evaluate()
        {
            switch (child.Evaluate())
            {
                case NodeState.Running:
                    State = NodeState.Running;
                    break;
                case NodeState.Success:
                    State = NodeState.Failure;
                    break;
                case NodeState.Failure:
                    State = NodeState.Success;
                    break;
            }
            return State;
        }
    }
}
