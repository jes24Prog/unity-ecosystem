using System;
using System.Collections.Generic;

namespace UnityEcosystem.Gameplay.Narrative
{
    [Serializable]
    public class DialogueOption
    {
        public string Text;
        public string TargetNodeId;
        public string QuestTriggerId; // Optional quest to trigger or advance
    }

    /// <summary>
    /// Represents a single speaker node in a branching dialogue sequence.
    /// </summary>
    [Serializable]
    public class DialogueNode
    {
        public string NodeId;
        public string SpeakerName;
        public string DialogueText;
        public List<DialogueOption> Options = new();
    }
}
