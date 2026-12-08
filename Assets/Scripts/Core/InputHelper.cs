using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace BrickChill
{
    public static class InputHelper
    {
        public static Vector3 MousePosition
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                return Mouse.current != null ? (Vector3)Mouse.current.position.ReadValue() : Vector3.zero;
#else
                return Input.mousePosition;
#endif
            }
        }

        public static float ScrollDeltaY
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                if (Mouse.current == null) return 0f;
                return Mouse.current.scroll.ReadValue().y / 120f;
#else
                return Input.mouseScrollDelta.y;
#endif
            }
        }

        public static Vector2 MouseDelta
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                if (Mouse.current == null) return Vector2.zero;
                return Mouse.current.delta.ReadValue() * 0.15f;
#else
                return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 3f;
#endif
            }
        }

        public static bool GetMouseButtonDown(int button)
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current == null) return false;
            return button switch
            {
                0 => Mouse.current.leftButton.wasPressedThisFrame,
                1 => Mouse.current.rightButton.wasPressedThisFrame,
                2 => Mouse.current.middleButton.wasPressedThisFrame,
                _ => false
            };
#else
            return Input.GetMouseButtonDown(button);
#endif
        }

        public static bool GetMouseButton(int button)
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current == null) return false;
            return button switch
            {
                0 => Mouse.current.leftButton.isPressed,
                1 => Mouse.current.rightButton.isPressed,
                2 => Mouse.current.middleButton.isPressed,
                _ => false
            };
#else
            return Input.GetMouseButton(button);
#endif
        }

        public static bool GetMouseButtonUp(int button)
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current == null) return false;
            return button switch
            {
                0 => Mouse.current.leftButton.wasReleasedThisFrame,
                1 => Mouse.current.rightButton.wasReleasedThisFrame,
                2 => Mouse.current.middleButton.wasReleasedThisFrame,
                _ => false
            };
#else
            return Input.GetMouseButtonUp(button);
#endif
        }

        public static bool GetShiftHeld()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current == null) return false;
            return Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed;
#else
            return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
#endif
        }

        public static bool GetRotateCwDown() => GetKeyDown(KeyCode.E) || GetKeyDown(KeyCode.R);
        public static bool GetRotateCcwDown() => GetKeyDown(KeyCode.Q);
        public static bool GetDetachKeyDown() => GetKeyDown(KeyCode.X) || GetKeyDown(KeyCode.Backspace);
        public static bool GetNextPageDown() => GetKeyDown(KeyCode.RightArrow) || GetKeyDown(KeyCode.D);
        public static bool GetPrevPageDown() => GetKeyDown(KeyCode.LeftArrow) || GetKeyDown(KeyCode.A);
        public static bool GetRecenterDown() => GetKeyDown(KeyCode.Space);

        private static bool GetKeyDown(KeyCode key)
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current == null) return false;
            return key switch
            {
                KeyCode.E => Keyboard.current.eKey.wasPressedThisFrame,
                KeyCode.R => Keyboard.current.rKey.wasPressedThisFrame,
                KeyCode.Q => Keyboard.current.qKey.wasPressedThisFrame,
                KeyCode.X => Keyboard.current.xKey.wasPressedThisFrame,
                KeyCode.Backspace => Keyboard.current.backspaceKey.wasPressedThisFrame,
                KeyCode.RightArrow => Keyboard.current.rightArrowKey.wasPressedThisFrame,
                KeyCode.LeftArrow => Keyboard.current.leftArrowKey.wasPressedThisFrame,
                KeyCode.D => Keyboard.current.dKey.wasPressedThisFrame,
                KeyCode.A => Keyboard.current.aKey.wasPressedThisFrame,
                KeyCode.Space => Keyboard.current.spaceKey.wasPressedThisFrame,
                _ => false
            };
#else
            return Input.GetKeyDown(key);
#endif
        }
    }
}
