#if DEBUG
using System;
using System.Reflection;
using OutwardBasicChatCommands.Utility.Enums;
using UnityEngine;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public sealed class CameraTraceListener : MonoBehaviour
    {
        private const string LogPrefix = "[camDiag]";

        private const float PositionThreshold = 0.005f;
        private const float AngleThreshold = 0.05f;

        private Character _character;
        private CharacterCamera _camera;
        private CameraShaker _shaker;
        private Transform _holder;
        private float _startTime;
        private float _duration;
        private bool _wasDialogue;
        private bool _shiftLockedLogged;
        private bool _pinBackLogged;

        private bool _hasPrevious;
        private Vector3 _previousRootPos;
        private Vector3 _previousRootEuler;
        private float _previousHolderPitch;
        private float _previousHolderYaw;
        private float _previousCharYaw;
        private Vector3 _previousChildLocal;
        private Vector3 _previousCharPos;

        public void Configure(Character character, float duration)
        {
            _character = character;
            _camera = character?.CharacterCamera;
            _shaker = _camera?.CameraScript?.GetComponent<CameraShaker>();
            _holder = NoClipCameraRig.FindVerticalHolder(_camera);
            _startTime = Time.time;
            _duration = duration;

            CaptureBaseline();
            _wasDialogue = IsDialogueInProgress();
            _shiftLockedLogged = false;

            OBCC.LogMessage(Line("trace start"));
            LogSnapshot();
        }

        private void Update()
        {
            try
            {
                if (_character == null || _camera == null || _camera.CameraScript == null)
                {
                    OBCC.LogMessage(Line("trace aborted: character or camera missing"));
                    UnityEngine.Object.Destroy(this);
                    return;
                }

                bool dialogue = IsDialogueInProgress();

                if (dialogue != _wasDialogue)
                {
                    OBCC.LogMessage(Line(dialogue ? "dialogue started" : "dialogue ended"));
                    LogSnapshot();
                    _wasDialogue = dialogue;
                    _pinBackLogged = false;
                }

                LogFrameIfMoving(dialogue);

                if (Time.time - _startTime >= _duration)
                {
                    OBCC.LogMessage(Line("trace end"));
                    UnityEngine.Object.Destroy(this);
                }
            }
            catch (Exception ex)
            {
                OBCC.LogMessage(Line($"trace aborted: {ex.Message}"));
                UnityEngine.Object.Destroy(this);
            }
        }

        private void LateUpdate()
        {
            try
            {
                if (_camera == null || _camera.CameraScript == null || !_hasPrevious)
                {
                    return;
                }

                if (!IsDialogueInProgress() || DialogueOffset().magnitude <= 0.5f)
                {
                    return;
                }

                Vector3 current = _camera.CameraScript.transform.localPosition;
                Vector3 delta = current - _previousChildLocal;

                if (MaxAbs(delta) > 0.001f && !_pinBackLogged)
                {
                    _pinBackLogged = true;
                    OBCC.LogMessage(Line(
                        $"PIN-BACK: childLocal in LateUpdate=({current.x:F3},{current.y:F3},{current.z:F3}) " +
                        $"vs Update sample=({_previousChildLocal.x:F3},{_previousChildLocal.y:F3},{_previousChildLocal.z:F3}) " +
                        $"delta=({delta.x:F3},{delta.y:F3},{delta.z:F3})"));
                }
            }
            catch (Exception ex)
            {
                OBCC.LogMessage(Line($"pin-back probe aborted: {ex.Message}"));
            }
        }

        private bool IsDialogueInProgress()
        {
            CharacterUI ui = _character?.CharacterUI;
            return ui != null && ui.IsDialogueInProgress;
        }

        private float HolderPitch()
        {
            return _holder == null ? _camera.transform.eulerAngles.x : _holder.localEulerAngles.x;
        }

        private float HolderYaw()
        {
            return _holder == null ? _camera.transform.eulerAngles.y : _holder.localEulerAngles.y;
        }

        private Vector3 DialogueOffset()
        {
            return ReflectionHelpers.ReadVector3(_camera, CharacterCameraFields.DialogueOffset);
        }

        private Vector3 ShakerOffset()
        {
            return ReflectionHelpers.ReadVector3(_shaker, "m_offsetPos");
        }

        private Vector3 ShakerRealPosition()
        {
            return _shaker == null ? Vector3.zero : _shaker.RealPosition;
        }

        private Vector2 SmoothCameraInput()
        {
            return ReflectionHelpers.ReadVector2(_camera, CharacterCameraFields.SmoothCameraInput);
        }

        private Vector2 CameraSmoothInput()
        {
            return ReflectionHelpers.ReadVector2(_camera, CharacterCameraFields.CameraSmoothInput);
        }

        private Vector2 CameraSmoothAutoInput()
        {
            return ReflectionHelpers.ReadVector2(_camera, CharacterCameraFields.CameraSmoothAutoInput);
        }

        private int PlayerId()
        {
            return _character != null && _character.OwnerPlayerSys != null
                ? _character.OwnerPlayerSys.PlayerID
                : 0;
        }

        private bool GamePaused()
        {
            return Global.GamePaused;
        }

        private bool ShakerBound()
        {
            return _shaker != null;
        }

        private bool ShakerEnabled()
        {
            return _shaker != null && _shaker.enabled;
        }

        private bool CameraShakerBound()
        {
            if (_camera == null)
            {
                return false;
            }

            FieldInfo field = ReflectionHelpers.GetField(_camera.GetType(), CharacterCameraFields.Shaker);

            if (field == null)
            {
                return false;
            }

            return field.GetValue(_camera) as UnityEngine.Object != null;
        }

        private string ChildParentName()
        {
            if (_camera == null || _camera.CameraScript == null)
            {
                return "-";
            }

            Transform parent = _camera.CameraScript.transform.parent;
            return parent == null ? "-" : parent.name;
        }

        private bool LoadingDone()
        {
            return NetworkLevelLoader.Instance != null && NetworkLevelLoader.Instance.IsOverallLoadingDone;
        }

        private string CameraTail()
        {
            return
                $"shOff=({ShakerOffset().x:F3},{ShakerOffset().y:F3},{ShakerOffset().z:F3}) " +
                $"shRealPos=({ShakerRealPosition().x:F3},{ShakerRealPosition().y:F3},{ShakerRealPosition().z:F3}) " +
                $"shaker={(ShakerBound() ? 1 : 0)} " +
                $"ccShaker={(CameraShakerBound() ? 1 : 0)} shakerEn={(ShakerEnabled() ? 1 : 0)} " +
                $"childParent={ChildParentName()} loadingDone={(LoadingDone() ? 1 : 0)} ";
        }

        private Vector3 DesiredChildLocal()
        {
            Vector3 desired = _camera.Offset + _camera.DebugAddOffset + DialogueOffset();

            if (!_camera.InNormalMode || _camera.OverrideTransform != null)
            {
                desired = Vector3.zero;
            }

            if (_camera.InZoomMode)
            {
                desired += _camera.ZoomOffsetSplitScreenH;
            }
            else if (_camera.InDeployBuildingMode)
            {
                desired += _camera.DeployBuildingCameraOffset;
            }

            return desired;
        }

        private void LogShiftClampProbe(Vector3 desired)
        {
            if (_character == null || _camera == null)
            {
                return;
            }

            Vector3 origin = _character.transform.position + Vector3.up * 1.5f;
            Transform castSpace = _holder != null ? _holder : _camera.transform;
            Vector3 direction = castSpace.TransformPoint(desired) - origin;
            float distance = direction.magnitude;
            RaycastHit hit;
            bool clampHit = Physics.SphereCast(new Ray(origin, direction), 0.2f, out hit, distance, Global.LargeEnvironmentMask);
            Vector3 clamped = clampHit
                ? castSpace.InverseTransformPoint(hit.point + hit.normal * 0.2f)
                : desired;

            OBCC.LogMessage(Line(
                $"clampProbe hit={(clampHit ? 1 : 0)} clampDist={(clampHit ? hit.distance : 0f):F2} " +
                $"clamped=({clamped.x:F3},{clamped.y:F3},{clamped.z:F3}) desired=({desired.x:F3},{desired.y:F3},{desired.z:F3})"));
        }

        private float RawLookHorizontal()
        {
            return ControlsInput.RotateCameraHorizontal(PlayerId());
        }

        private float RawLookVertical()
        {
            return ControlsInput.RotateCameraVertical(PlayerId());
        }

        private bool LastActionGamepad()
        {
            return ControlsInput.IsLastActionGamepad(PlayerId());
        }

        private string LockNames()
        {
            Transform look = _camera.LookAtTransform;
            Transform over = _camera.OverrideTransform;

            string lookName = look == null ? "-" : look.name;
            string overName = over == null ? "-" : over.name;

            return $"lookT={lookName} ovT={overName}";
        }

        private float PosSpeed()
        {
            if (_camera == null)
            {
                return 0f;
            }

            PropertyInfo property = ReflectionHelpers.GetProperty(_camera.GetType(), "PosSpeed");

            if (property != null && property.GetGetMethod(true) is MethodInfo getter)
            {
                object value = getter.Invoke(_camera, null);
                return value is float speed ? speed : 0f;
            }

            return 0f;
        }

        private string ViewName()
        {
            return _camera.InZoomMode ? "Zoom" : (_camera.InDeployBuildingMode ? "Deploy" : "Normal");
        }

        private void LogSnapshot()
        {
            Camera cam = _camera.CameraScript;
            Vector3 root = _camera.transform.position;
            Vector3 rootEuler = _camera.transform.eulerAngles;
            Vector3 child = cam.transform.localPosition;
            string view = ViewName();
            Vector3 vel = cam.velocity;
            Vector3 desired = DesiredChildLocal();

            OBCC.LogMessage(Line(
                $"dlg={(IsDialogueInProgress() ? 1 : 0)} " +
                $"paused={(GamePaused() ? 1 : 0)} " +
                $"lockLook={(_camera.LookAtTransform != null ? 1 : 0)} lockOv={(_camera.OverrideTransform != null ? 1 : 0)} {LockNames()} " +
                $"view={view} " +
                $"root=({root.x:F2},{root.y:F2},{root.z:F2}) rootEul=({rootEuler.x:F1},{rootEuler.y:F1},{rootEuler.z:F1}) " +
                $"holderPitch={HolderPitch():F1} holderYaw={HolderYaw():F1} charYaw={_character.transform.eulerAngles.y:F1} childLocal=({child.x:F3},{child.y:F3},{child.z:F3}) " +
                $"desired=({desired.x:F3},{desired.y:F3},{desired.z:F3}) " +
                $"dOff=({DialogueOffset().x:F2},{DialogueOffset().y:F2},{DialogueOffset().z:F2}) " +
                $"sIn=({SmoothCameraInput().x:F2},{SmoothCameraInput().y:F2}) " +
                $"cIn=({CameraSmoothInput().x:F2},{CameraSmoothInput().y:F2}) " +
                $"cAuto=({CameraSmoothAutoInput().x:F2},{CameraSmoothAutoInput().y:F2}) " +
                $"rawLook=({RawLookHorizontal():F2},{RawLookVertical():F2}) " +
                $"lastPad={(LastActionGamepad() ? 1 : 0)} cursorLock={Cursor.lockState} " +
                CameraTail() +
                $"vel=({vel.x:F1},{vel.y:F1},{vel.z:F1})"));
        }

        private void LogFrameIfMoving(bool dialogue)
        {
            Camera cam = _camera.CameraScript;
            Vector3 rootPos = _camera.transform.position;
            Vector3 rootEuler = _camera.transform.eulerAngles;
            float holderPitch = HolderPitch();
            float holderYaw = HolderYaw();
            float charYaw = _character.transform.eulerAngles.y;
            Vector3 childLocal = cam.transform.localPosition;
            Vector3 charPos = _character.transform.position;
            float deltaTime = Time.deltaTime;

            if (_hasPrevious)
            {
                float yawDelta = Mathf.DeltaAngle(_previousRootEuler.y, rootEuler.y);
                float pitchDelta = Mathf.DeltaAngle(_previousHolderPitch, holderPitch);
                float charYawDelta = Mathf.DeltaAngle(_previousCharYaw, charYaw);
                Vector3 rootDelta = rootPos - _previousRootPos;
                Vector3 childDelta = childLocal - _previousChildLocal;
                Vector3 charDelta = charPos - _previousCharPos;
                float childDeltaAbs = MaxAbs(childDelta);
                float dialogueMagnitude = DialogueOffset().magnitude;

                bool moving = dialogue
                    || MaxAbs(rootDelta) > PositionThreshold
                    || MaxAbs(childDelta) > PositionThreshold
                    || MaxAbs(charDelta) > PositionThreshold
                    || Mathf.Abs(yawDelta) > AngleThreshold
                    || Mathf.Abs(pitchDelta) > AngleThreshold
                    || Mathf.Abs(charYawDelta) > AngleThreshold
                    || deltaTime > 0.05f;

                if (dialogue && dialogueMagnitude > 0.5f && childDeltaAbs < 0.0005f && !_shiftLockedLogged)
                {
                    _shiftLockedLogged = true;
                    OBCC.LogMessage(Line("SHIFT-LOCKED"));
                    LogShiftClampProbe(DesiredChildLocal());
                }

                if (moving)
                {
                    Vector3 vel = cam.velocity;
                    Vector2 sIn = SmoothCameraInput();
                    Vector2 cIn = CameraSmoothInput();
                    Vector2 cAuto = CameraSmoothAutoInput();
                    Vector3 desired = DesiredChildLocal();

                    OBCC.LogMessage(Line(
                        $"t={Time.time - _startTime:F1} dlg={(dialogue ? 1 : 0)} dt={deltaTime:F3} " +
                        $"paused={(GamePaused() ? 1 : 0)} " +
                        $"lockLook={(_camera.LookAtTransform != null ? 1 : 0)} lockOv={(_camera.OverrideTransform != null ? 1 : 0)} {LockNames()} " +
                        $"view={ViewName()} posSpeed={PosSpeed():F0} " +
                        $"root={MaxAbs(rootDelta):F3} yaw={yawDelta:F2} pitch={pitchDelta:F2} " +
                        $"absYaw={rootEuler.y:F1} charYaw={charYaw:F1} charΔyaw={charYawDelta:F2} " +
                        $"holdYaw={holderYaw:F1} holdPitch={holderPitch:F1} " +
                        $"sIn=({sIn.x:F2},{sIn.y:F2}) cIn=({cIn.x:F2},{cIn.y:F2}) cAuto=({cAuto.x:F2},{cAuto.y:F2}) " +
                        $"rawLook=({RawLookHorizontal():F2},{RawLookVertical():F2}) " +
                        $"lastPad={(LastActionGamepad() ? 1 : 0)} cursorLock={Cursor.lockState} " +
                        $"childΔ=({childDelta.x:F3},{childDelta.y:F3},{childDelta.z:F3}) " +
                        $"desired=({desired.x:F3},{desired.y:F3},{desired.z:F3}) " +
                        $"charΔ=({charDelta.x:F3},{charDelta.y:F3},{charDelta.z:F3}) " +
                        $"vel=({vel.x:F1},{vel.y:F1},{vel.z:F1}) " +
                        $"dOff=({DialogueOffset().x:F2},{DialogueOffset().y:F2},{DialogueOffset().z:F2}) " +
                        CameraTail()));
                }
            }

            _previousRootPos = rootPos;
            _previousRootEuler = rootEuler;
            _previousHolderPitch = holderPitch;
            _previousHolderYaw = holderYaw;
            _previousCharYaw = charYaw;
            _previousChildLocal = childLocal;
            _previousCharPos = charPos;
            _hasPrevious = true;
        }

        private void CaptureBaseline()
        {
            _previousRootPos = _camera.transform.position;
            _previousRootEuler = _camera.transform.eulerAngles;
            _previousHolderPitch = HolderPitch();
            _previousHolderYaw = HolderYaw();
            _previousCharYaw = _character.transform.eulerAngles.y;
            _previousChildLocal = _camera.CameraScript.transform.localPosition;
            _previousCharPos = _character.transform.position;
        }

        private static float MaxAbs(Vector3 value)
        {
            return Mathf.Max(Mathf.Abs(value.x), Mathf.Abs(value.y), Mathf.Abs(value.z));
        }

        private static string Line(string message)
        {
            return $"{LogPrefix} {message}";
        }
    }
}
#endif