using Outpost.Core;
using Outpost.Input;
using UnityEngine;

namespace Outpost.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        private CharacterController controller;
        private PlayerConfig config;
        private DodgeClock dodge;
        private Vector3 dashDirection;
        public float DodgeRemaining => (float)dodge.Remaining(Time.timeAsDouble);

        public void Initialize(PlayerConfig settings)
        {
            config = settings;
            controller = GetComponent<CharacterController>();
            dodge = new DodgeClock(config.DodgeCooldown, config.DodgeDuration);
        }

        public bool IsDodging(double now) => dodge.IsActive(now);
        public float MovementMultiplier { get; set; } = 1;
        public float AimSensitivity { get; set; } = 1;
        public void Simulate(PlayerCommand command, float deltaTime, double now)
        {
            var direction = new Vector3(command.Move.x, 0, command.Move.y);
            if (command.Dodge && dodge.TryStart(now, direction.sqrMagnitude > 0.001f))
                dashDirection = direction.normalized;
            var dashSeconds = (float)dodge.ActiveSeconds(now, deltaTime);
            var displacement = dashDirection * (config.DodgeDistance / config.DodgeDuration) * dashSeconds
                + direction * config.MoveSpeed * MovementMultiplier * (deltaTime - dashSeconds);
            // CharacterController sweeps against arena geometry during both walking and dodge.
            controller.Move(displacement + Vector3.down * (2 * deltaTime));
            var aim = command.AimPoint - transform.position;
            aim.y = 0;
            if (aim.sqrMagnitude > 0.01f) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(aim), 2400f * AimSensitivity * deltaTime);
        }
    }
}
