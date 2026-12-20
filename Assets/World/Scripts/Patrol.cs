using UnityEngine;
using UnityEngine.InputSystem;

namespace Mirim.World
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class Patrol : MonoBehaviour
    {
        static readonly Vector3[] Lifts = {
            new(-18.01f,.8f,1.75f), new(-.64f,.8f,21.356f), new(21.356f,.8f,-.36f)
        };
        static readonly Key[] Digits = {
            Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6
        };
        CharacterController motor;
        Transform eye;
        Vector3 start;
        Quaternion facing;
        ApartmentDoor focus;
        int lift = -1, floor;
        float pitch, fall, hints;
        bool selecting;

        void Start()
        {
            motor = GetComponent<CharacterController>();
            eye = GetComponentInChildren<Camera>().transform;
            start = transform.position;
            facing = transform.rotation;
            hints = Time.time + 9;
            Cursor.lockState = CursorLockMode.Locked;
        }

        void Place(Vector3 pos, Quaternion rot)
        {
            motor.enabled = false;
            transform.SetPositionAndRotation(pos, rot);
            eye.localRotation = Quaternion.identity;
            pitch = fall = 0;
            motor.enabled = true;
            selecting = false;
            focus = null;
            lift = -1;
        }

        void LocateLift()
        {
            lift = -1;
            for (int i=0; i<Lifts.Length; i++)
            {
                Vector3 offset = transform.position - Lifts[i];
                int level = Mathf.RoundToInt(offset.y / 3);
                if (level < 0 || level > 5 || Mathf.Abs(offset.y - level*3) > .16f) continue;
                offset.y = 0;
                if (offset.sqrMagnitude > .95f) continue;
                lift = i;
                floor = level;
                return;
            }
        }

        public ApartmentDoor Target()
        {
            // The first solid surface occludes doors behind it.
            return Physics.Raycast(eye.position, eye.forward, out var hit, 2.15f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                ? hit.collider.GetComponent<ApartmentDoor>() : null;
        }

        void Update()
        {
            var keys = Keyboard.current;
            var mouse = Mouse.current;
            if (keys == null || !Application.isFocused) return;
            if (keys.escapeKey.wasPressedThisFrame)
            {
                if (selecting) selecting = false;
                else Cursor.lockState = CursorLockMode.None;
                return;
            }
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
                Cursor.lockState = CursorLockMode.Locked;
            if (keys.rKey.wasPressedThisFrame || transform.position.y < -7)
            {
                Place(start, facing);
                return;
            }
            if (Cursor.lockState != CursorLockMode.Locked) return;
            LocateLift();
            if (lift >= 0 && keys.eKey.wasPressedThisFrame) selecting = !selecting;
            if (selecting)
            {
                for (int i=0; i<6; i++)
                    if (keys[Digits[i]].wasPressedThisFrame)
                    {
                        Place(Lifts[lift]+Vector3.up*(3*i+.055f),
                              Quaternion.Euler(0,lift == 2 ? 180 : 90,0));
                        return;
                    }
                return;
            }
            if (mouse != null)
            {
                Vector2 delta = mouse.delta.ReadValue() * .1f;
                transform.Rotate(0, delta.x, 0);
                pitch = Mathf.Clamp(pitch-delta.y,-85,85);
                eye.localRotation = Quaternion.Euler(pitch,0,0);
            }
            var move = new Vector3(keys.dKey.ReadValue()-keys.aKey.ReadValue(),0,
                                   keys.wKey.ReadValue()-keys.sKey.ReadValue());
            fall = motor.isGrounded ? -3 : fall - 18*Time.deltaTime;
            float speed = keys.leftShiftKey.isPressed ? 4.6f : 2.75f;
            motor.Move((transform.TransformDirection(move.normalized)*speed + Vector3.up*fall)*Time.deltaTime);
            focus = Target();
            if (focus && keys.fKey.wasPressedThisFrame) focus.Toggle();
        }

        void OnGUI()
        {
            float x = Screen.width*.5f, y = Screen.height*.5f;
            bool locked = Cursor.lockState == CursorLockMode.Locked;
            if (locked && !selecting)
            {
                GUI.color = Color.black;
                GUI.DrawTexture(new Rect(x-2.5f,y-2.5f,5,5),Texture2D.whiteTexture);
                GUI.color = Color.white;
                GUI.DrawTexture(new Rect(x-1.5f,y-1.5f,3,3),Texture2D.whiteTexture);
            }
            string text = null;
            if (!locked) text = "Click to resume";
            else if (selecting) text = $"Lift   {lift+101}    /    {floor+1}F     [1 - 6]   Select floor     Esc   Cancel";
            else if (focus)
                text = focus.label + "     [F]  " + (focus.IsOpen ? "Close" : "Open") +
                    (focus.Blocked ? "   /   Step back" : "");
            else if (lift >= 0) text = $"{101+lift}   /   {floor+1}F      [E]  Lift";
            else if (Time.time < hints) text = "WASD  Walk    Shift  Run    F  Door    E  Lift    R  Reset    Esc  Cursor";
            if (text != null) GUI.Box(new Rect(x-213,Screen.height-78,426,32),text);
        }

        void OnDisable() => Cursor.lockState = CursorLockMode.None;
    }
}
