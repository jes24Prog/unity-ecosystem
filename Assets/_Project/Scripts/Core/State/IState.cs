namespace UnityEcosystem.Core.State
{
    /// <summary>
    /// Base interface for any State in a Finite State Machine or Hierarchical State Machine.
    /// </summary>
    public interface IState
    {
        void Enter();
        void Update();
        void FixedUpdate();
        void Exit();
    }
}
