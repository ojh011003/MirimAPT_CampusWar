using UnityEngine;
using UnityEngine.InputSystem;

namespace Mirim.World
{
    [RequireComponent(typeof(CharacterController))]
    public sealed partial class Patrol : MonoBehaviour
    {
        static readonly Vector3[] Lifts = {
            new(-18.01f,.8f,1.75f), new(-.64f,.8f,21.356f), new(21.356f,.8f,-.36f)
        };
        static readonly Key[] Digits = {
            Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6
        };
        CharacterController motor;
        PatrolSteps steps;
        Transform eye;
        Light flashlight;
        NightShift shift;
        V4ShiftStations stations;
        ActionId? station;
        PatrolFeeds feeds;
        bool seatPrompt;
        Vector3 start;
        Quaternion facing;
        ApartmentDoor focus;
        RecyclingBin bin;
        ApartmentDoor parcelLobby;
        bool greeting, inspectKey;
        public Vector3 MoveIntent { get; private set; }
        public bool FlashlightOn => flashlight && flashlight.enabled;
        int lift = -1, floor;
        float pitch, fall, hints;
        bool selecting, released, uiLocked;
        int lockChangedFrame = -1;

        void Awake()
        {
            if (!TryGetComponent<PauseMenu>(out _)) gameObject.AddComponent<PauseMenu>();
            if (!TryGetComponent(out shift)) shift = gameObject.AddComponent<NightShift>();
            shift.DeliveryGoal = "할머니를 따라가 102동 102호 현관에 택배를 놓으세요.";
            stations = new V4ShiftStations(gameObject.scene);
            shift.SetOfficeBell(stations.Intercom);
            feeds = FindAnyObjectByType<PatrolFeeds>();
            PrepareJournal();
            foreach (var candidate in FindObjectsByType<ApartmentDoor>(FindObjectsSortMode.None))
            {
                if (candidate.gameObject.scene == gameObject.scene && candidate.kind == ApartmentDoor.Kind.Lobby && candidate.name == "Lobby 102")
                {
                    parcelLobby = candidate;
                    break;
                }
            }
            motor = GetComponent<CharacterController>();
            steps = new PatrolSteps(transform);
            if (!TryGetComponent<GuardAppearance>(out _)) gameObject.AddComponent<GuardAppearance>();
            eye = GetComponentInChildren<Camera>().transform;
            if (!eye.TryGetComponent<PatrolAmbience>(out _))
                eye.gameObject.AddComponent<PatrolAmbience>();
            eye.localPosition = new Vector3(eye.localPosition.x, 1.6f, eye.localPosition.z);
            flashlight = new GameObject("Patrol flashlight").AddComponent<Light>();
            flashlight.transform.SetParent(eye, false);
            flashlight.transform.localPosition = new Vector3(.09f, -.08f, .08f);
            flashlight.type = LightType.Spot;
            flashlight.range = 18f;
            flashlight.spotAngle = 50f;
            flashlight.innerSpotAngle = 28f;
            flashlight.intensity = 6f;
            flashlight.shadows = LightShadows.Soft;
            flashlight.enabled = false;
            start = transform.position;
            facing = transform.rotation;
            hints = Time.time + 9;
        }

        void OnEnable()
        {
            GameSignals.OnInputLock += SetInputLock;
            released = false;
            uiLocked = false;
            UpdateCursor();
        }

        void UpdateCursor()
        {
            bool capture = isActiveAndEnabled && !released && !uiLocked && !readingJournal;
            Cursor.lockState = capture ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !capture;
        }

        void SetInputLock(bool locked)
        {
            uiLocked = locked;
            if (locked && feeds) feeds.Restore();
            seatPrompt = false;
            if (!locked) released = false;
            selecting = false;
            focus = null;
            lockChangedFrame = Time.frameCount;
            UpdateCursor();
        }

        void OnApplicationFocus(bool focused)
        {
            if (focused || !isActiveAndEnabled) return;
            if (feeds) feeds.Restore();
            seatPrompt = false;
            released = true;
            selecting = false;
            focus = null;
            UpdateCursor();
        }

        void Place(Vector3 pos, Quaternion rot)
        {
            motor.enabled = false;
            steps.Reset();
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

        bool Aim(out RaycastHit hit) => Physics.Raycast(eye.position, eye.forward, out hit, 2.5f,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        public ApartmentDoor Target()
        {
            // The first solid surface occludes doors behind it.
            return Aim(out var hit)
                ? hit.collider.GetComponent<ApartmentDoor>() : null;
        }

        void Update()
        {
            MoveIntent=Vector3.zero;
            var grandmother = shift.Grandmother;
            if (parcelLobby && !parcelLobby.IsOpen && grandmother &&
                Vector3.Distance(grandmother.transform.position + Vector3.up, parcelLobby.transform.position) < 2.2f)
                parcelLobby.Toggle();
            var keys = Keyboard.current;
            var mouse = Mouse.current;
            if (readingJournal) { JournalInput(keys, mouse); return; }
            if (keys != null && keys.escapeKey.wasPressedThisFrame)
            {
                if (selecting && !PauseMenu.IsPaused) selecting = false;
                else PauseMenu.Toggle();
                return;
            }
            if (PauseMenu.IsPaused || shift.InScare) return;
            if (keys == null || uiLocked || lockChangedFrame == Time.frameCount) return;
            if (feeds && feeds.Watching)
            {
                feeds.Controls(keys, mouse);
                return;
            }
            if (released)
            {
                if (mouse != null && mouse.leftButton.wasPressedThisFrame)
                {
                    released = false;
                    UpdateCursor();
                }
                return;
            }
            if (transform.position.y < -7)
            {
                Place(start, facing);
                return;
            }
            if (selecting)
            {
                if (keys.eKey.wasPressedThisFrame) { selecting = false; return; }
                for (int i=0; i<6; i++)
                    if (keys[Digits[i]].wasPressedThisFrame)
                    {
                        Place(Lifts[lift]+Vector3.up*(3*i+.055f),
                              Quaternion.Euler(0,lift == 2 ? 180 : 90,0));
                        return;
                    }
                return;
            }
            if (OpeningInput(keys)) return;
            if (mouse != null)
            {
                Vector2 delta = mouse.delta.ReadValue() * PlayerPrefs.GetFloat("MouseSensitivity", .12f);
                transform.Rotate(0, delta.x, 0);
                pitch = Mathf.Clamp(pitch-delta.y,-85,85);
                eye.localRotation = Quaternion.Euler(pitch,0,0);
            }
            var move = new Vector3(keys.dKey.ReadValue()-keys.aKey.ReadValue(),0,
                                   keys.wKey.ReadValue()-keys.sKey.ReadValue());
            if (motor.isGrounded)
                fall = keys.spaceKey.wasPressedThisFrame ? 6f : -3f;
            fall -= 18f * Time.deltaTime;
            float speed = keys.leftShiftKey.isPressed || keys.rightShiftKey.isPressed ? 4.4f : 2.8f;
            Vector3 beforeMove = transform.position;
            MoveIntent=transform.TransformDirection(move.normalized);
            var collisions = motor.Move((transform.TransformDirection(move.normalized)*speed + Vector3.up*fall)*Time.deltaTime);
            if ((collisions & CollisionFlags.Above) != 0 && fall > 0) fall = 0;
            if (move.sqrMagnitude > 0) steps.Move(transform.position-beforeMove, transform.position.y,
                (collisions & CollisionFlags.Below) != 0, keys.leftShiftKey.isPressed || keys.rightShiftKey.isPressed, speed);
            if (opening != null) return;
            shift.ReadVisitorKeys(keys);
            focus = Aim(out var hit) ? hit.collider.GetComponent<ApartmentDoor>() : null;
            journalTarget = deskJournal && hit.collider == deskJournal && shift.CanOpen;
            if (journalTarget && keys.eKey.wasPressedThisFrame) { OpenJournal(); return; }
            bin = hit.collider ? hit.collider.GetComponentInParent<RecyclingBin>() : null;
            greeting = shift.CanGreet(eye);
            inspectKey=shift.CanInspectKey;
            station = bin ? null : stations.Identify(hit, focus, shift.State.Stage);
            seatPrompt = !station.HasValue && feeds && feeds.isActiveAndEnabled && feeds.CanSit(eye);
            LocateLift();
            if (keys.eKey.wasPressedThisFrame)
            {
                if (inspectKey) { shift.InspectKey(); return; }
                if (greeting) { shift.Greet(eye); return; }
                if (bin)
                {
                    bin.Toggle();
                    if (shift.State.Stage == ShiftStage.CheckResidentDoor) GameSignals.Send(ActionId.CheckDoor);
                }
                else if (station.HasValue) GameSignals.Send(station.Value);
                else if (seatPrompt) { feeds.Sit(eye); return; }

                else if (focus) focus.Toggle();
                else if (lift >= 0) { selecting = true; return; }
            }
            if (keys.fKey.wasPressedThisFrame) flashlight.enabled = !flashlight.enabled;
            if (keys.rKey.wasPressedThisFrame) GameSignals.Send(ActionId.UseCharm);
        }

        void OnGUI()
        {
            float x = Screen.width*.5f, y = Screen.height*.5f;
            if (readingJournal) { DrawJournal(); return; }
            if (uiLocked || shift.InScare) return;
            if (opening != null) { DrawOpening(); return; }
            if (feeds && feeds.Watching) { feeds.Draw(true); return; }
            bool locked = !released;
            if (locked && !selecting)
            {
                GUI.color = Color.black;
                GUI.DrawTexture(new Rect(x-2.5f,y-2.5f,5,5),Texture2D.whiteTexture);
                GUI.color = Color.white;
                GUI.DrawTexture(new Rect(x-1.5f,y-1.5f,3,3),Texture2D.whiteTexture);
            }
            string text = null;
            if (!locked) text = "클릭하여 계속";
            else if (selecting) text = $"{lift+101}동  {floor+1}층     [1 – 6]  층 선택     [Esc]  취소";
            else if (journalTarget) text = "[E]  전직자의 일지 읽기";
            else if (inspectKey) text = "[E] 차 키 확인";
            else if (greeting) text = "[E] 대화";
            else if (bin) { bin.Prompt(feeds ? feeds.LabelFont : null); return; }
            else if (seatPrompt && feeds) { feeds.Draw(false); return; }
            else if (station.HasValue)
                text = station.Value switch
                {
                    ActionId.Intercom => "[E]  인터폰 받기",
                    ActionId.PickupParcel => "[E]  택배 수령",
                    ActionId.Deliver => "[E]  택배 전달",
                    ActionId.Shop or ActionId.DeskPurchase => "[E]  부적 구매  ·  100코인",
                    _ => "[E]  분리수거장 확인"
                };
            else if (focus)
                text = focus.label + "     [E]  " + (focus.IsOpen ? "닫기" : "열기") +
                    (focus.Blocked ? "     한 걸음 물러나세요" : "");
            else if (lift >= 0) text = $"{101+lift}동  {floor+1}층      [E]  승강기";
            else if (Time.time < hints) text = "WASD  이동     Shift  달리기     Space  점프     E  사용     F  손전등     R  부적     Esc  일시정지";
            if (text != null) JournalCaption(text,null,.91f,.8f);
        }

        void OnDestroy()
        {
            stations?.Dispose();
            if (deskJournal) Destroy(deskJournal.gameObject);
        }

        void OnDisable()
        {
            if (feeds) feeds.Restore();
            CloseJournal();
            EndOpening();
            GameSignals.OnInputLock -= SetInputLock;
            selecting = false;
            released = true;
            UpdateCursor();
        }
    }
}
