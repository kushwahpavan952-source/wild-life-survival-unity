using UnityEngine;

namespace WildLife.Player
{
    /// <summary>
    /// Handles walking, running/sprinting, jumping, gravity, and smooth character rotation
    /// from both Mobile Virtual Joystick and Keyboard input.
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        public float WalkSpeed = 4.6f;
        public float SprintSpeed = 8.2f;
        public float JumpHeight = 1.6f;
        public float Gravity = -20f;

        private CharacterController _cc;
        private PlayerCameraRig _camRig;
        private PlaceholderHumanoidRig _rig;
        private SurvivalStats _stats;

        private Vector2 _mobileMoveInput;
        private bool _mobileSprintHeld;
        private bool _jumpRequested;
        private float _verticalVelocity;

        public void Initialize(CharacterController cc, PlayerCameraRig camRig, PlaceholderHumanoidRig rig, SurvivalStats stats)
        {
            _cc = cc;
            _camRig = camRig;
            _rig = rig;
            _stats = stats;
        }

        public void SetMobileMove(Vector2 input) => _mobileMoveInput = Vector2.ClampMagnitude(input, 1f);
        public void SetMobileSprint(bool active) => _mobileSprintHeld = active;
        public void RequestJump() => _jumpRequested = true;

        private void Update()
        {
            if (_cc == null || _camRig == null || _stats == null) return;

            float kx = Input.GetAxisRaw("Horizontal");
            float kz = Input.GetAxisRaw("Vertical");
            Vector2 move = _mobileMoveInput.sqrMagnitude > 0.01f ? _mobileMoveInput : new Vector2(kx, kz);
            if (move.sqrMagnitude > 1f) move.Normalize();

            bool wantsSprint = (_mobileSprintHeld || Input.GetKey(KeyCode.LeftShift)) && move.sqrMagnitude > 0.1f && _stats.Stamina > 5f;
            float speed = wantsSprint ? SprintSpeed : WalkSpeed;

            Quaternion yawRot = Quaternion.Euler(0f, _camRig.Yaw, 0f);
            Vector3 worldMove = (yawRot * new Vector3(move.x, 0f, move.y)) * speed;

            if (_cc.isGrounded)
            {
                if (_verticalVelocity < 0f) _verticalVelocity = -2f;
                if ((_jumpRequested || Input.GetKeyDown(KeyCode.Space)) && _stats.TryConsumeJumpStamina(10f))
                {
                    _verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);
                }
            }
            _jumpRequested = false;
            _verticalVelocity += Gravity * Time.deltaTime;

            Vector3 finalVelocity = worldMove + Vector3.up * _verticalVelocity;
            _cc.Move(finalVelocity * Time.deltaTime);

            // Smooth character rotation toward movement direction (3rd person) or camera forward (1st person)
            if (_camRig.IsFirstPerson)
            {
                transform.rotation = yawRot;
            }
            else if (worldMove.sqrMagnitude > 0.05f)
            {
                Quaternion targetRot = Quaternion.LookRotation(new Vector3(worldMove.x, 0f, worldMove.z));
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 10f * Time.deltaTime);
            }

            _stats.TickStats(Time.deltaTime, wantsSprint);
            _rig.Animate(move.magnitude, wantsSprint, _cc.isGrounded, Time.deltaTime);
        }
    }
}
