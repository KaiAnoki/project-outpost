using UnityEngine;

namespace Outpost.Input
{
    public readonly struct PlayerCommand
    {
        public readonly Vector2 Move;
        public readonly Vector3 AimPoint;
        public readonly bool Dodge;
        public readonly bool Pause;

        public PlayerCommand(Vector2 move, Vector3 aimPoint, bool dodge, bool pause)
        {
            Move = Vector2.ClampMagnitude(move, 1);
            AimPoint = aimPoint;
            Dodge = dodge;
            Pause = pause;
        }
    }

    public interface IInputSource : System.IDisposable
    {
        PlayerCommand Read(Camera camera, Vector3 playerPosition);
        void Suspend(bool suspended);
    }
}
