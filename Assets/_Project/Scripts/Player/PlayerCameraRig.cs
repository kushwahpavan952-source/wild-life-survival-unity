using UnityEngine;

namespace WildLife.Player
{
    /// <summary>
    /// Smooth Over-the-Shoulder 3rd-Person camera (default) + 1st-Person toggle with terrain collision clamping.
    /// Driven by mobile touch drag or desktop mouse look.
    /// </summary>
    public class PlayerCameraRig : MonoBehaviour
    {
        public bool IsFirstPerson { get; private set; } = false;
        public float Yaw { get; private set; } = 0f;
        public float Pitch { get; private set; } = 12f;

        private Transform _target;
        private PlaceholderHumanoidRig _rig;
        private Terrain _terrain;
        private Vector3 _smoothPos;
        private bool _initialized;

        public void Initialize(Transform target, PlaceholderHumanoidRig rig, Terrain terrain)
        {
            _target = target;
            _rig = rig;
            _terrain = terrain;
            _rig.SetFirstPersonVisibility(IsFirstPerson);
        }

        public void AddLookDelta(float deltaX, float deltaY)
        {
            Yaw += deltaX;
            Pitch = Mathf.Clamp(Pitch - deltaY, -55f, 70f);
        }

        public void TogglePerspective()
        {
            IsFirstPerson = !IsFirstPerson;
            if (_rig != null) _rig.SetFirstPersonVisibility(IsFirstPerson);
        }

        private void LateUpdate()
        {
            if (_target == null) return;

            if (Input.GetKeyDown(KeyCode.V)) TogglePerspective();

            Quaternion rot = Quaternion.Euler(Pitch, Yaw, 0f);

            if (IsFirstPerson)
            {
                transform.position = _target.position + new Vector3(0f, 1.62f, 0f);
                transform.rotation = rot;
                return;
            }

            // Over-the-right-shoulder 3rd person framing
            Vector3 shoulderPivot = _target.position + new Vector3(0f, 1.52f, 0f) + (rot * new Vector3(0.55f, 0f, 0f));
            Vector3 desiredPos = shoulderPivot + (rot * new Vector3(0f, 0.25f, -4.2f));

            if (_terrain != null)
            {
                float groundY = _terrain.SampleHeight(desiredPos) + 0.6f;
                if (desiredPos.y < groundY) desiredPos.y = groundY;
            }

            if (!_initialized)
            {
                _smoothPos = desiredPos;
                _initialized = true;
            }
            else
            {
                _smoothPos = Vector3.Lerp(_smoothPos, desiredPos, 1f - Mathf.Exp(-12f * Time.deltaTime));
            }

            transform.position = _smoothPos;
            transform.LookAt(shoulderPivot + rot * Vector3.forward * 10f);
        }
    }
}
