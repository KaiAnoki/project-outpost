using Outpost.Input;
using Outpost.Player;
using Outpost.UI;
using UnityEngine;

namespace Outpost.Core
{
    public sealed class FoundationSession : MonoBehaviour
    {
        private IInputSource input;
        private PlayerController player;
        private Camera view;
        public bool IsPaused { get; private set; }
        public PlayerController Player => player;

        private void Start()
        {
            var config = Resources.Load<PlayerConfig>("PlayerConfig");
            if (config == null) throw new System.InvalidOperationException("PlayerConfig asset is missing.");
            player = gameObject.AddComponent<ArenaFactory>().Create(config);
            view = new GameObject("Arena camera").AddComponent<Camera>();
            view.tag = "MainCamera";
            view.transform.SetParent(transform);
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color(0.018f, 0.035f, 0.06f);
            view.gameObject.AddComponent<AudioListener>();
            view.gameObject.AddComponent<ArenaCamera>().Initialize(player.transform, config);
            input = new DesktopInput();
            gameObject.AddComponent<FoundationHud>().Initialize(this);
            SetPaused(!Application.isFocused);
        }

        private void Update()
        {
            var command = input.Read(view, player.transform.position);
            if (command.Pause) SetPaused(!IsPaused);
            if (!IsPaused) player.Simulate(command, Time.deltaTime, Time.timeAsDouble);
        }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
            Time.timeScale = paused ? 0 : 1;
            input?.Suspend(paused);
        }

        private void OnApplicationFocus(bool focus)
        {
            if (!focus) SetPaused(true);
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) SetPaused(true);
        }

        private void OnDestroy()
        {
            input?.Dispose();
            Time.timeScale = 1;
        }
    }
}
