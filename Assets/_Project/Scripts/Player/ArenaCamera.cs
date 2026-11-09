using UnityEngine;
using Outpost.Persistence;

namespace Outpost.Player
{
    [RequireComponent(typeof(Camera))]
    public sealed class ArenaCamera : MonoBehaviour
    {
        private Transform target;
        private PlayerConfig config;
        private Vector3 velocity;
        private Camera view;
        private float shake;

        public void Initialize(Transform player, PlayerConfig settings)
        {
            target = player;
            config = settings;
            view = GetComponent<Camera>();
            view.orthographic = true;
            view.orthographicSize = settings.CameraSize;
            view.nearClipPlane = 0.1f;
            view.farClipPlane = 100;
            transform.rotation = Quaternion.Euler(settings.CameraTilt, 0, 0);
            transform.position = DesiredPosition();
        }

        private Vector3 DesiredPosition()
        {
            var tilt = config.CameraTilt * Mathf.Deg2Rad;
            var xLimit = Mathf.Max(0, config.ArenaHalfExtent - view.orthographicSize * view.aspect);
            var zLimit = Mathf.Max(0, config.ArenaHalfExtent - view.orthographicSize / Mathf.Sin(tilt));
            var focus = new Vector3(Mathf.Clamp(target.position.x, -xLimit, xLimit), 0,
                Mathf.Clamp(target.position.z, -zLimit, zLimit));
            return focus - transform.forward * 27;
        }

        public void HitShake(float intensity)
        {
            if(ProfileStore.Current.Profile.Settings.ReduceShake)return;
            shake=Mathf.Max(shake,Mathf.Min(0.3f,intensity));
        }
        private void LateUpdate()
        {
            if (target != null && Time.timeScale > 0)
            {
                transform.position = Vector3.SmoothDamp(transform.position, DesiredPosition(), ref velocity,
                    config.CameraSmoothing);
                if(shake>0)
                {
                    var intensity=ProfileStore.Current.Profile.Settings.ReduceEffects?0.2f:1f;
                    transform.position += Random.insideUnitSphere*shake*intensity;
                    shake=Mathf.Max(0,shake-Time.deltaTime*1.5f);
                }
            }
        }
    }
}
