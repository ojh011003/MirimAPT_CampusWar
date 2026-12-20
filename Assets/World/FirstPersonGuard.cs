using UnityEngine;
using UnityEngine.InputSystem;

namespace MirimAPT.World
{
    [RequireComponent(typeof(CharacterController))]
    [DisallowMultipleComponent]
    public sealed class FirstPersonGuard : MonoBehaviour
    {
        [SerializeField] private float walkSpeed = 3.5f;
        [SerializeField] private float runSpeed = 5.5f;
        [SerializeField] private float degreesPerPixel = .12f;
        private CharacterController body;
        private Transform eye;
        private Light flashlight;
        private float pitch;
        private float fallSpeed;
        private bool uiLocked;
        private bool released;
        private int lockChangedFrame = -1;
        private WorldInteraction target;
        private NightShift shift;
        private bool greeting;
        private Font promptFont;
        private GUIStyle promptStyle;
        private bool korean;

        private void Awake()
        {
            body = GetComponent<CharacterController>();
            if (!TryGetComponent<PauseMenu>(out _)) gameObject.AddComponent<PauseMenu>();
            if (!TryGetComponent<GuardAppearance>(out _)) gameObject.AddComponent<GuardAppearance>();
            if (!TryGetComponent(out shift)) shift=gameObject.AddComponent<NightShift>();
            eye = GetComponentInChildren<Camera>().transform;
            flashlight = new GameObject("Guard flashlight").AddComponent<Light>();
            flashlight.transform.SetParent(eye, false);
            flashlight.transform.localPosition = new Vector3(.09f, -.08f, .08f);
            flashlight.type = LightType.Spot;
            flashlight.range = 18f;
            flashlight.spotAngle = 50f;
            flashlight.innerSpotAngle = 28f;
            flashlight.intensity = 6f;
            flashlight.shadows = LightShadows.Soft;
            flashlight.enabled = false;
            promptFont = Font.CreateDynamicFontFromOSFont("Malgun Gothic", 18);
            korean = promptFont && promptFont.HasCharacter('택');
        }

        private void OnEnable()
        {
            GameSignals.OnInputLock += SetInputLock;
            SetCursor(true);
        }

        private void OnDisable()
        {
            GameSignals.OnInputLock -= SetInputLock;
            target = null;
            uiLocked = false;
            released = false;
            SetCursor(false);
        }

        private void OnDestroy()
        {
            if (promptFont) Destroy(promptFont);
        }

        private static void SetCursor(bool capture)
        {
            Cursor.lockState = capture ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !capture;
        }

        private void SetInputLock(bool locked)
        {
            uiLocked = locked;
            if (!locked) released = false;
            lockChangedFrame = Time.frameCount;
            target = null;
            SetCursor(!locked && !released);
        }

        private void OnApplicationFocus(bool focused)
        {
            if (focused || !isActiveAndEnabled) return;
            released = true;
            target = null;
            SetCursor(false);
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                PauseMenu.Toggle();
                return;
            }
            if (PauseMenu.IsPaused || shift.InScare) return;
            if (uiLocked || lockChangedFrame == Time.frameCount) return;
            if (released)
            {
                target = null;
                if (mouse != null && mouse.leftButton.wasPressedThisFrame)
                {
                    released = false;
                    SetCursor(true);
                }
                return;
            }

            if (keyboard != null) shift.ReadVisitorKeys(keyboard);
            if (mouse != null)
            {
                Vector2 delta = mouse.delta.ReadValue() * PlayerPrefs.GetFloat("MouseSensitivity", degreesPerPixel);
                transform.Rotate(0f, delta.x, 0f);
                pitch = Mathf.Clamp(pitch - delta.y, -85f, 85f);
                eye.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }

            Vector2 direction = Vector2.zero;
            bool running = false;
            if (keyboard != null)
            {
                direction.x = keyboard.dKey.ReadValue() - keyboard.aKey.ReadValue();
                direction.y = keyboard.wKey.ReadValue() - keyboard.sKey.ReadValue();
                running = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
            }
            bool jump = keyboard != null && keyboard.spaceKey.wasPressedThisFrame;
            Move(direction, running, jump, Time.deltaTime);
            greeting = shift.CanGreet(eye);
            target = greeting ? null : FindTarget();
            if (keyboard == null) return;
            if (greeting && keyboard.eKey.wasPressedThisFrame) { shift.Greet(eye); return; }
            if (target && keyboard.eKey.wasPressedThisFrame) GameSignals.Send(target.action);
            if (uiLocked || lockChangedFrame == Time.frameCount) return;
            if (keyboard.fKey.wasPressedThisFrame) flashlight.enabled = !flashlight.enabled;
            if (keyboard.rKey.wasPressedThisFrame) GameSignals.Send(ActionId.UseCharm);
        }

        private void Move(Vector2 direction, bool running, bool jump, float dt)
        {
            direction = Vector2.ClampMagnitude(direction, 1f);
            Vector3 velocity = (transform.right * direction.x + transform.forward * direction.y)
                * (running ? runSpeed : walkSpeed) * .8f;
            if (body.isGrounded) fallSpeed = jump ? Mathf.Sqrt(-2f * Physics.gravity.y) : -2f;
            fallSpeed += Physics.gravity.y * dt;
            velocity.y = fallSpeed;
            var collisions = body.Move(velocity * dt);
            if ((collisions & CollisionFlags.Above) != 0 && fallSpeed > 0f) fallSpeed = 0f;
        }

        private WorldInteraction FindTarget()
        {
            if (Physics.Raycast(eye.position, eye.forward, out var hit, 2.5f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
                hit.collider.TryGetComponent<WorldInteraction>(out var interaction) && interaction.isActiveAndEnabled)
                return interaction;
            return null;
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || uiLocked || released || shift.InScare) return;
            float x = Screen.width * .5f;
            float y = Screen.height * .5f;
            GUI.DrawTexture(new Rect(x - 2, y - 2, 4, 4), Texture2D.whiteTexture);
            if (!target && !greeting) return;
            if (promptStyle == null)
                promptStyle = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter, fontSize = 18, font = promptFont
                };
            var rect = new Rect(x - 115, y + 12, 230, 32);
            GUI.DrawTexture(rect, Texture2D.blackTexture);
            GUI.Label(rect, greeting ? (korean ? "[E] 대화" : "[E] Talk") : target.Prompt(korean), promptStyle);
        }
    }
}
