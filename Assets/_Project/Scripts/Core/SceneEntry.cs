using Outpost.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Outpost.Core
{
    public sealed class SceneEntry : MonoBehaviour
    {
        public enum SceneKind { Bootstrap, Home, Arena }
        public SceneKind Kind;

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
                    gameObject.AddComponent<FoundationSession>();
                    break;
            }
        }
    }
}
