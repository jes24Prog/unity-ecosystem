using System.Collections.Generic;
using UnityEngine;

namespace UnityEcosystem.Gameplay.Narrative
{
    /// <summary>
    /// ScriptableObject mapping a structured node flow of conversations.
    /// </summary>
    [CreateAssetMenu(fileName = "NewDialogueTree", menuName = "Ecosystem/Narrative/Dialogue Tree")]
    public class DialogueTree : ScriptableObject
    {
        public string EntryNodeId;
        public List<DialogueNode> Nodes = new();

        private Dictionary<string, DialogueNode> _nodeCache;

        public void InitializeCache()
        {
            _nodeCache = new Dictionary<string, DialogueNode>();
            foreach (var node in Nodes)
            {
                if (node != null && !string.IsNullOrEmpty(node.NodeId))
                {
                    _nodeCache[node.NodeId] = node;
                }
            }
        }

        public DialogueNode GetNode(string nodeId)
        {
            if (_nodeCache == null) InitializeCache();

            if (_nodeCache.TryGetValue(nodeId, out var node))
            {
                return node;
            }
            return null;
        }

        public DialogueNode GetEntryNode()
        {
            return GetNode(EntryNodeId);
        }
    }
}
