using Outpost.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Outpost.Core
{
    public sealed class SceneEntry : MonoBehaviour
    {
        public enum SceneKind { Bootstrap, Home, Arena }
        public SceneKind Kind;

        // Called by the Web template when the browser hides or loses focus.
        public void PauseFromBrowser()
        {
            if (Kind == SceneKind.Arena) GetComponent<GameSession>()?.SetPaused(true);
        }

        private void Start()
        {
            Time.timeScale = 1;
            switch (Kind)
            {
                case SceneKind.Bootstrap:
                    SceneManager.LoadScene("Home");
                    break;
                case SceneKind.Home:
                    gameObject.AddComponent<HomeScreen>();
                    break;
                case SceneKind.Arena:
                    gameObject.AddComponent<GameSession>();
                    break;
            }
        }
    }
}
