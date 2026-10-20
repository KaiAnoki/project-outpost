using UnityEngine;
using UnityEngine.InputSystem;

namespace Outpost.Input
{
    public sealed class DesktopInput : IInputSource
    {
        private readonly InputActionMap map;
        private readonly InputAction move;
        private readonly InputAction pointer;
        private readonly InputAction dodge;
        private readonly InputAction pause;
        private bool suspended;
        private bool waitForDodgeRelease = true;

        public DesktopInput()
        {
            map = new InputActionMap("Desktop");
            move = map.AddAction("Move", InputActionType.Value);
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            pointer = map.AddAction("Aim", InputActionType.Value, "<Pointer>/position");
            dodge = map.AddAction("Dodge", InputActionType.Button, "<Keyboard>/space");
            pause = map.AddAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            map.Enable();
        }

        public PlayerCommand Read(Camera camera, Vector3 playerPosition)
        {
            if (!Application.isFocused) return default;
            var pausePressed = pause.WasPressedThisFrame();
            if (suspended) return new PlayerCommand(Vector2.zero, playerPosition, false, pausePressed);
            if (!dodge.IsPressed()) waitForDodgeRelease = false;
            var screen = pointer.ReadValue<Vector2>();
            if (screen.x < 0 || screen.x > Screen.width || screen.y < 0 || screen.y > Screen.height)
                return new PlayerCommand(Vector2.zero, playerPosition, false, pausePressed);
            var ray = camera.ScreenPointToRay(screen);
            var floor = new Plane(Vector3.up, playerPosition);
            var aim = floor.Raycast(ray, out var distance) ? ray.GetPoint(distance) : playerPosition;
            return new PlayerCommand(move.ReadValue<Vector2>(), aim,
                !waitForDodgeRelease && dodge.WasPressedThisFrame(), pausePressed);
        }

        public void Suspend(bool value)
        {
            suspended = value;
            waitForDodgeRelease = true;
        }

        public void Dispose() => map.Dispose();
    }
}
