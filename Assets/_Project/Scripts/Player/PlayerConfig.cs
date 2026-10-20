using UnityEngine;

namespace Outpost.Player
{
    [CreateAssetMenu(menuName = "Outpost/Player Config")]
    public sealed class PlayerConfig : ScriptableObject
    {
        [Min(1)] public float MaxHealth = 100;
        [Min(0.1f)] public float MoveSpeed = 5;
        [Min(0.1f)] public float DodgeDistance = 4.5f;
        [Min(0.1f)] public float DodgeCooldown = 4;
        [Min(0.01f)] public float DodgeDuration = 0.18f;
        [Min(0.1f)] public float ArenaHalfExtent = 17;
        [Range(1, 89)] public float CameraTilt = 55;
        [Min(1)] public float CameraSize = 11;
        [Min(0.01f)] public float CameraSmoothing = 0.16f;
    }
}
