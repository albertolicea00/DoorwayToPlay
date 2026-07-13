using DoorwayToPlay.Core;
using UnityEngine;

namespace DoorwayToPlay
{
    /// <summary>First-person WASD + mouse-look controller (spec 2.2).</summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public SteamConfig config;
        public Transform cameraTransform;
        public AudioSource footstepSource;

        public float moveSpeed = 4f;
        public float mouseSensitivity = 2f;

        const float Gravity = 9.81f;
        const float PitchLimit = 85f;

        CharacterController controller;
        float pitch;
        float verticalVelocity;

        void Start()
        {
            controller = GetComponent<CharacterController>();
            if (config != null)
            {
                moveSpeed = config.moveSpeed;
                mouseSensitivity = config.mouseSensitivity;
            }
            LockCursor(true);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                LockCursor(false);
            if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
                LockCursor(true);

            if (Cursor.lockState == CursorLockMode.Locked)
            {
                transform.Rotate(0f, Input.GetAxis("Mouse X") * mouseSensitivity, 0f);
                pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * mouseSensitivity, -PitchLimit, PitchLimit);
                if (cameraTransform != null)
                    cameraTransform.localEulerAngles = new Vector3(pitch, 0f, 0f);
            }

            Vector3 move = transform.right * Input.GetAxis("Horizontal")
                         + transform.forward * Input.GetAxis("Vertical");
            if (move.sqrMagnitude > 1f)
                move.Normalize();

            verticalVelocity = controller.isGrounded ? -1f : verticalVelocity - Gravity * Time.deltaTime;
            controller.Move((move * moveSpeed + Vector3.up * verticalVelocity) * Time.deltaTime);

            UpdateFootsteps(move);
        }

        void UpdateFootsteps(Vector3 move)
        {
            if (footstepSource == null || footstepSource.clip == null)
                return;
            bool moving = controller.isGrounded && move.sqrMagnitude > 0.01f;
            if (moving && !footstepSource.isPlaying)
                footstepSource.Play();
            else if (!moving && footstepSource.isPlaying)
                footstepSource.Stop();
        }

        static void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
