using UnityEngine;
using UnityEcosystem.Core.State;
using UnityEcosystem.Core.DI;

namespace UnityEcosystem.Gameplay.Templates
{
    public enum GameState
    {
        MainMenu,
        Gameplay,
        Paused,
        GameOver
    }

    /// <summary>
    /// Global Game Manager that controls high-level application states.
    /// Acts as an installer and service registry.
    /// </summary>
    public class GameManager : MonoInstaller
    {
        public static GameManager Instance { get; private set; }

        private StateMachine _gameStateMachine;

        public GameState CurrentState { get; private set; }

        protected override void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                base.Awake();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        protected override void InstallBindings()
        {
            Bind<GameManager>(this);
            _gameStateMachine = new StateMachine();
            SetState(GameState.MainMenu);
        }

        public void SetState(GameState newState)
        {
            CurrentState = newState;
            switch (newState)
            {
                case GameState.MainMenu:
                    _gameStateMachine.ChangeState(new MainMenuState());
                    break;
                case GameState.Gameplay:
                    _gameStateMachine.ChangeState(new GameplayState());
                    break;
                case GameState.Paused:
                    _gameStateMachine.ChangeState(new PausedState());
                    break;
                case GameState.GameOver:
                    _gameStateMachine.ChangeState(new GameOverState());
                    break;
            }
            Debug.Log($"[GameManager] Game State changed to: {newState}");
        }

        private void Update()
        {
            _gameStateMachine?.Update();
        }

        private void FixedUpdate()
        {
            _gameStateMachine?.FixedUpdate();
        }
    }

    #region Game State Classes

    public class MainMenuState : IState
    {
        public void Enter() { Time.timeScale = 1f; }
        public void Update() { }
        public void FixedUpdate() { }
        public void Exit() { }
    }

    public class GameplayState : IState
    {
        public void Enter() { Time.timeScale = 1f; }
        public void Update() { }
        public void FixedUpdate() { }
        public void Exit() { }
    }

    public class PausedState : IState
    {
        public void Enter() { Time.timeScale = 0f; }
        public void Update() { }
        public void FixedUpdate() { }
        public void Exit() { }
    }

    public class GameOverState : IState
    {
        public void Enter() { Time.timeScale = 0f; }
        public void Update() { }
        public void FixedUpdate() { }
        public void Exit() { }
    }

    #endregion
}
