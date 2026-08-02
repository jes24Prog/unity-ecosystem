using System.Collections.Generic;

namespace UnityEcosystem.Gameplay.AI
{
    /// <summary>
    /// Struct representing the state of the world in GOAP planning.
    /// Uses key-value structures.
    /// </summary>
    [System.Serializable]
    public class GOAPState
    {
        public Dictionary<string, bool> States = new();

        public void Set(string key, bool value)
        {
            States[key] = value;
        }

        public bool Get(string key, bool defaultValue = false)
        {
            if (States.TryGetValue(key, out var val))
            {
                return val;
            }
            return defaultValue;
        }

        public bool Matches(GOAPState targetState)
        {
            foreach (var kvp in targetState.States)
            {
                if (!States.TryGetValue(kvp.Key, out var val) || val != kvp.Value)
                {
                    return false;
                }
            }
            return true;
        }
    }

    /// <summary>
    /// Base class for actions available to a GOAP Agent.
    /// </summary>
    public abstract class GOAPAction
    {
        public string ActionName { get; }
        public float Cost { get; protected set; } = 1.0f;

        public GOAPState Preconditions { get; } = new();
        public GOAPState Effects { get; } = new();

        protected GOAPAction(string name)
        {
            ActionName = name;
        }

        /// <summary>
        /// Check if the action is contextually executable (other than state-based preconditions).
        /// </summary>
        public abstract bool IsValid(UnityEngine.GameObject agent);

        /// <summary>
        /// Perform the actual action. Return true if complete.
        /// </summary>
        public abstract bool Perform(UnityEngine.GameObject agent);
    }

    /// <summary>
    /// Planner engine that generates the lowest-cost action plan to satisfy goal state.
    /// </summary>
    public class GOAPPlanner
    {
        private class Node
        {
            public Node parent;
            public float cost;
            public GOAPState state;
            public GOAPAction action;

            public Node(Node parent, float cost, GOAPState state, GOAPAction action)
            {
                this.parent = parent;
                this.cost = cost;
                this.state = state;
                this.action = action;
            }
        }

        public Queue<GOAPAction> Plan(GameObject agent, HashSet<GOAPAction> availableActions, GOAPState startState, GOAPState goalState)
        {
            // Reset actions context validation
            HashSet<GOAPAction> usableActions = new();
            foreach (var action in availableActions)
            {
                if (action.IsValid(agent))
                {
                    usableActions.Add(action);
                }
            }

            List<Node> leaves = new();
            Node startNode = new Node(null, 0, startState, null);

            if (BuildGraph(startNode, leaves, usableActions, goalState))
            {
                // Find cheapest path
                Node cheapest = null;
                foreach (var leaf in leaves)
                {
                    if (cheapest == null || leaf.cost < cheapest.cost)
                    {
                        cheapest = leaf;
                    }
                }

                // Compile plan queue
                List<GOAPAction> result = new();
                Node current = cheapest;
                while (current != null)
                {
                    if (current.action != null)
                    {
                        result.Insert(0, current.action);
                    }
                    current = current.parent;
                }

                return new Queue<GOAPAction>(result);
            }

            return null;
        }

        private bool BuildGraph(Node parent, List<Node> leaves, HashSet<GOAPAction> actions, GOAPState goalState)
        {
            bool foundPath = false;

            foreach (var action in actions)
            {
                if (parent.state.Matches(action.Preconditions))
                {
                    // Apply effects to construct new state
                    GOAPState nextState = ApplyEffects(parent.state, action.Effects);
                    Node node = new Node(parent, parent.cost + action.Cost, nextState, action);

                    if (nextState.Matches(goalState))
                    {
                        leaves.Add(node);
                        foundPath = true;
                    }
                    else
                    {
                        // Recursively search deeper
                        HashSet<GOAPAction> subset = new(actions);
                        subset.Remove(action);
                        if (BuildGraph(node, leaves, subset, goalState))
                        {
                            foundPath = true;
                        }
                    }
                }
            }

            return foundPath;
        }

        private GOAPState ApplyEffects(GOAPState current, GOAPState effects)
        {
            GOAPState next = new GOAPState();
            foreach (var kvp in current.States)
            {
                next.Set(kvp.Key, kvp.Value);
            }
            foreach (var kvp in effects.States)
            {
                next.Set(kvp.Key, kvp.Value);
            }
            return next;
        }
    }
}
