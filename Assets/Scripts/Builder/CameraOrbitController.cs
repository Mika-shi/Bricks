using UnityEngine;

namespace BrickChill
{
    public class CameraOrbitController : MonoBehaviour
    {
        private Vector3 _targetFocus;
        private Vector3 _defaultFocus;
        private float _yaw = 28f;
        private float _pitch = 38f;
        private float _distance = 16.5f;

        private const float DefaultYaw = 28f;
        private const float DefaultPitch = 38f;
        private const float DefaultDistance = 16.5f;

        public void Initialize(Vector3 focusPoint)
        {
            _defaultFocus = focusPoint;
            _targetFocus = focusPoint;
            ApplyCameraTransform();
        }

        public void ResetView()
        {
            _targetFocus = _defaultFocus;
            _yaw = DefaultYaw;
            _pitch = DefaultPitch;
            _distance = DefaultDistance;
        }

        public void SetBuildFocus(Vector3 focusPoint)
        {
            _defaultFocus = focusPoint;
            _targetFocus = focusPoint;
        }

        public void HandleOrbitAndZoom(bool holdingBrick, bool pointerOverUi)
        {
            if (InputHelper.GetRecenterDown())
            {
                ResetView();
            }

            if (InputHelper.GetMouseButton(1) && !pointerOverUi)
            {
                Vector2 delta = InputHelper.MouseDelta;
                _yaw += delta.x * 1.4f;
                _pitch = Mathf.Clamp(_pitch - delta.y * 1.1f, 16f, 78f);
            }

            if (InputHelper.GetMouseButton(2) && !pointerOverUi)
            {
                Vector2 delta = InputHelper.MouseDelta;
                Vector3 right = transform.right;
                Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
                _targetFocus -= (right * delta.x + forward * delta.y) * 0.08f;
                _targetFocus.x = Mathf.Clamp(_targetFocus.x, -8f, 8f);
                _targetFocus.z = Mathf.Clamp(_targetFocus.z, -5f, 5f);
            }

            if (!holdingBrick && !pointerOverUi)
            {
                float scroll = InputHelper.ScrollDeltaY;
                if (Mathf.Abs(scroll) > 0.01f)
                {
                    _distance = Mathf.Clamp(_distance - scroll * 1.4f, 6.5f, 17.5f);
                }
            }

            ApplyCameraTransform();
        }

        private void ApplyCameraTransform()
        {
            Quaternion rot = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 offset = rot * new Vector3(0f, 0f, -_distance);
            transform.position = Vector3.Lerp(transform.position, _targetFocus + offset, Time.deltaTime * 18f);
            transform.LookAt(_targetFocus);
        }
    }
}
