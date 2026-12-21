using UnityEngine;
using UnityEngine.InputSystem;

namespace Mirim.World
{
    internal sealed class PatrolMovement
    {
        readonly Transform transform, eye;
        readonly CharacterController motor;
        readonly PatrolSteps steps;
        float pitch, fall;

        public PatrolMovement(Transform transform, Transform eye)
        {
            this.transform = transform;
            this.eye = eye;
            motor = transform.GetComponent<CharacterController>();
            steps = new PatrolSteps(transform);
        }

        public void SetPitch(float value)
        {
            pitch = value;
            eye.localRotation = Quaternion.Euler(pitch, 0, 0);
        }

        public void Place(Vector3 pos, Quaternion rot)
        {
            motor.enabled = false;
            steps.Reset();
            transform.SetPositionAndRotation(pos, rot);
            eye.localRotation = Quaternion.identity;
            pitch = fall = 0;
            motor.enabled = true;
        }

        public Vector3 Tick(Keyboard keys, Mouse mouse)
        {
            if (mouse != null)
            {
                Vector2 delta = mouse.delta.ReadValue() * PlayerPrefs.GetFloat("MouseSensitivity", .12f);
                transform.Rotate(0, delta.x, 0);
                SetPitch(Mathf.Clamp(pitch - delta.y, -85, 85));
            }
            var move = new Vector3(keys.dKey.ReadValue()-keys.aKey.ReadValue(),0,
                                   keys.wKey.ReadValue()-keys.sKey.ReadValue());
            if (motor.isGrounded)
                fall = keys.spaceKey.wasPressedThisFrame ? 6f : -3f;
            fall -= 18f * Time.deltaTime;
            float speed = keys.leftShiftKey.isPressed || keys.rightShiftKey.isPressed ? 4.4f : 2.8f;
            Vector3 beforeMove = transform.position;
            var direction = transform.TransformDirection(move.normalized);
            var collisions = motor.Move((direction*speed + Vector3.up*fall)*Time.deltaTime);
            if ((collisions & CollisionFlags.Above) != 0 && fall > 0) fall = 0;
            if (move.sqrMagnitude > 0) steps.Move(transform.position-beforeMove, transform.position.y,
                (collisions & CollisionFlags.Below) != 0, keys.leftShiftKey.isPressed || keys.rightShiftKey.isPressed, speed);
            return direction;
        }
    }
}
