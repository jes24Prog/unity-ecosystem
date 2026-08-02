using UnityEngine;

namespace UnityEcosystem.Gameplay.Templates
{
    /// <summary>
    /// Component managing the Pause Menu UI screen behavior and state transitions.
    /// </summary>
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GameObject pauseMenuUI;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (GameManager.Instance != null)
                {
                    if (GameManager.Instance.CurrentState == GameState.Paused)
                    {
                        Resume();
                    }
                    else if (GameManager.Instance.CurrentState == GameState.Gameplay)
                    {
                        Pause();
                    }
                }
            }
        }

        public void Resume()
        {
            if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
            GameManager.Instance?.SetState(GameState.Gameplay);
        }

        public void Pause()
        {
            if (pauseMenuUI != null) pauseMenuUI.SetActive(true);
            GameManager.Instance?.SetState(GameState.Paused);
        }

        public void QuitToMainMenu()
        {
            GameManager.Instance?.SetState(GameState.MainMenu);
            SceneLoader.Instance?.LoadSceneAsync("MainMenuScene");
        }
    }
}
