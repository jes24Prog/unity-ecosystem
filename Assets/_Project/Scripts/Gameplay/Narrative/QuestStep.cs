using UnityEngine;

namespace UnityEcosystem.Gameplay.Narrative
{
    /// <summary>
    /// Base class for a single objective/step within a quest.
    /// Example: "Kill 10 goblins" or "Talk to the blacksmith".
    /// </summary>
    public abstract class QuestStep : MonoBehaviour
    {
        public bool IsFinished { get; protected set; }

        protected string questId;

        public void Initialize(string questId)
        {
            this.questId = questId;
            IsFinished = false;
            OnStepInitialized();
        }

        protected abstract void OnStepInitialized();

        /// <summary>
        /// Signal that this step is complete.
        /// </summary>
        protected void FinishQuestStep()
        {
            if (IsFinished) return;
            IsFinished = true;
            OnStepFinished();
            SendMessageUpwards("OnStepCompleted", this, SendMessageOptions.DontRequireReceiver);
        }

        protected virtual void OnStepFinished() { }
    }
}
