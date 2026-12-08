using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BrickChill
{
    public class DeskInteractionController : MonoBehaviour
    {
        public event Action OnAssemblyChanged;

        private Camera _cam;
        private CameraOrbitController _orbit;
        private BuildGrid _buildGrid;
        private BagSpawner _bagSpawner;
        private LegoSetDefinition _currentSet;

        private BrickPiece _heldPiece;
        private int _heldRotationSteps;
        private bool _hasValidSnap;
        private Vector3Int _pendingSnapGridPos;

        private Vector3 _lastMouseWorld;
        private Vector3 _mouseThrowVelocity;
        private float _rightClickDownTime;
        private Vector3 _rightClickDownPos;

        public BrickPiece HeldPiece => _heldPiece;

        public void Initialize(Camera cam, CameraOrbitController orbit, BuildGrid buildGrid, BagSpawner bagSpawner)
        {
            _cam = cam;
            _orbit = orbit;
            _buildGrid = buildGrid;
            _bagSpawner = bagSpawner;
        }

        public void SetActiveSet(LegoSetDefinition set)
        {
            _heldPiece = null;
            _hasValidSnap = false;
            _currentSet = set;
        }

        private void Update()
        {
            if (_cam == null || _buildGrid == null) return;

            bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            _orbit?.HandleOrbitAndZoom(_heldPiece != null, overUi);

            HandleRightClickQuickDetach(overUi);

            if (_heldPiece == null)
            {
                if (!overUi && InputHelper.GetMouseButtonDown(0))
                {
                    TryPickUpOrOpenBag();
                }

                if (!overUi && InputHelper.GetDetachKeyDown())
                {
                    TryDetachUnderCursor(dropToTable: true);
                }
            }
            else
            {
                UpdateHeldPiece();
            }
        }

        private void HandleRightClickQuickDetach(bool overUi)
        {
            if (overUi) return;

            if (InputHelper.GetMouseButtonDown(1))
            {
                _rightClickDownTime = Time.time;
                _rightClickDownPos = InputHelper.MousePosition;
            }
            else if (InputHelper.GetMouseButtonUp(1))
            {
                float duration = Time.time - _rightClickDownTime;
                float moved = Vector3.Distance(InputHelper.MousePosition, _rightClickDownPos);
                if (duration < 0.25f && moved < 8f && _heldPiece == null)
                {
                    TryDetachUnderCursor(dropToTable: false);
                }
            }
        }

        private void TryPickUpOrOpenBag()
        {
            Ray ray = _cam.ScreenPointToRay(InputHelper.MousePosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, 100f)) return;

            if (_bagSpawner != null && !_bagSpawner.IsBagOpened && hit.collider == _bagSpawner.BagCollider)
            {
                _bagSpawner.OpenBag(_currentSet);
                return;
            }

            BrickPiece piece = hit.collider.GetComponentInParent<BrickPiece>();
            if (piece == null) return;

            if (piece.IsPlaced)
            {
                if (InputHelper.GetShiftHeld())
                {
                    PickUpPlacedPiece(piece);
                }
                return;
            }

            PickUpLoosePiece(piece);
        }

        private void TryDetachUnderCursor(bool dropToTable)
        {
            Ray ray = _cam.ScreenPointToRay(InputHelper.MousePosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, 100f)) return;

            BrickPiece piece = hit.collider.GetComponentInParent<BrickPiece>();
            if (piece == null || !piece.IsPlaced) return;

            if (dropToTable)
            {
                _buildGrid.RemoveBrick(piece);
                piece.DetachToTable(_bagSpawner.LooseRoot);
                if (piece.Body != null)
                {
                    piece.Body.linearVelocity = new Vector3(
                        UnityEngine.Random.Range(-1f, 1f), 2.5f, UnityEngine.Random.Range(-1f, 1f));
                }
                LoFiAudioEngine.Instance?.PlayBrickDetach();
                OnAssemblyChanged?.Invoke();
            }
            else
            {
                PickUpPlacedPiece(piece);
            }
        }

        private void PickUpPlacedPiece(BrickPiece piece)
        {
            _heldRotationSteps = piece.RotationSteps;
            _buildGrid.RemoveBrick(piece);
            piece.DetachToTable(_bagSpawner.LooseRoot);
            _heldPiece = piece;
            _heldPiece.SetHeldState(true);
            _hasValidSnap = false;
            _lastMouseWorld = _heldPiece.transform.position;
            LoFiAudioEngine.Instance?.PlayBrickDetach();
            OnAssemblyChanged?.Invoke();
        }

        private void PickUpLoosePiece(BrickPiece piece)
        {
            _heldPiece = piece;
            // Snap held rotation to nearest 90 degrees around Y so it sits cleanly in hand
            float currentYaw = piece.transform.eulerAngles.y;
            _heldRotationSteps = ((Mathf.RoundToInt(currentYaw / 90f) % 4) + 4) % 4;
            _heldPiece.SetHeldState(true);
            _hasValidSnap = false;
            _lastMouseWorld = _heldPiece.transform.position;
            LoFiAudioEngine.Instance?.PlayBrickClack(0.28f);
        }

        private void UpdateHeldPiece()
        {
            if (InputHelper.GetRotateCwDown())
                _heldRotationSteps = (_heldRotationSteps + 1) % 4;
            if (InputHelper.GetRotateCcwDown())
                _heldRotationSteps = (_heldRotationSteps + 3) % 4;

            float scroll = InputHelper.ScrollDeltaY;
            if (scroll > 0.05f)
                _heldRotationSteps = (_heldRotationSteps + 1) % 4;
            else if (scroll < -0.05f)
                _heldRotationSteps = (_heldRotationSteps + 3) % 4;

            Ray ray = _cam.ScreenPointToRay(InputHelper.MousePosition);
            _hasValidSnap = false;

            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                bool hitAssembly = hit.collider == _buildGrid.BaseplateCollider ||
                                   (hit.collider.GetComponentInParent<BrickPiece>() is BrickPiece p && p.IsPlaced);

                if (hitAssembly && _buildGrid.TryFindSnapPosition(
                    _heldPiece.Spec, hit.point, hit.normal, _heldRotationSteps, out Vector3Int snapPos))
                {
                    _hasValidSnap = true;
                    _pendingSnapGridPos = snapPos;

                    BrickConstants.GetRotatedSize(_heldPiece.Spec.sizeX, _heldPiece.Spec.sizeZ,
                        _heldRotationSteps, out int rotX, out int rotZ);
                    Vector3 localTarget = new Vector3(
                        (snapPos.x + rotX * 0.5f) * BrickConstants.StudSize,
                        snapPos.y * BrickConstants.PlateHeight,
                        (snapPos.z + rotZ * 0.5f) * BrickConstants.StudSize);

                    Vector3 worldTarget = _buildGrid.AssemblyRoot.TransformPoint(localTarget);
                    Quaternion rotTarget = _buildGrid.AssemblyRoot.rotation *
                                           Quaternion.Euler(0f, _heldRotationSteps * 90f, 0f);

                    _heldPiece.transform.position = Vector3.Lerp(_heldPiece.transform.position, worldTarget, Time.deltaTime * 28f);
                    _heldPiece.transform.rotation = Quaternion.Slerp(_heldPiece.transform.rotation, rotTarget, Time.deltaTime * 28f);
                }
            }

            if (!_hasValidSnap)
            {
                Plane hoverPlane = new Plane(Vector3.up, new Vector3(0f, 1.35f, 0f));
                if (hoverPlane.Raycast(ray, out float enter))
                {
                    Vector3 targetPos = ray.GetPoint(enter);
                    targetPos.x = Mathf.Clamp(targetPos.x, -9.5f, 9.5f);
                    targetPos.z = Mathf.Clamp(targetPos.z, -6.5f, 6.5f);

                    _mouseThrowVelocity = Vector3.Lerp(_mouseThrowVelocity,
                        (targetPos - _lastMouseWorld) / Mathf.Max(Time.deltaTime, 0.001f), 0.35f);
                    _lastMouseWorld = targetPos;

                    _heldPiece.transform.position = Vector3.Lerp(_heldPiece.transform.position, targetPos, Time.deltaTime * 22f);
                    Quaternion targetRot = Quaternion.Euler(0f, _heldRotationSteps * 90f, 0f);
                    _heldPiece.transform.rotation = Quaternion.Slerp(_heldPiece.transform.rotation, targetRot, Time.deltaTime * 18f);
                }
            }

            if (InputHelper.GetMouseButtonUp(0))
            {
                ReleaseHeldPiece();
            }
        }

        private void ReleaseHeldPiece()
        {
            BrickPiece piece = _heldPiece;
            _heldPiece = null;

            if (_hasValidSnap && _buildGrid.CanPlace(piece.Spec, _pendingSnapGridPos, _heldRotationSteps))
            {
                _buildGrid.PlaceBrick(piece, _pendingSnapGridPos, _heldRotationSteps);
                LoFiAudioEngine.Instance?.PlayBrickSnap();
                StartCoroutine(PlaySnapBounce(piece.transform));
                OnAssemblyChanged?.Invoke();
            }
            else
            {
                piece.SetHeldState(false);
                if (piece.Body != null)
                {
                    Vector3 clampedThrow = Vector3.ClampMagnitude(_mouseThrowVelocity * 0.3f, 5.5f);
                    clampedThrow.y = -0.6f;
                    piece.Body.linearVelocity = clampedThrow;
                }
            }

            _hasValidSnap = false;
            _mouseThrowVelocity = Vector3.zero;
        }

        private IEnumerator PlaySnapBounce(Transform target)
        {
            if (target == null) yield break;
            float t = 0f;
            while (t < 0.11f && target != null)
            {
                t += Time.deltaTime;
                float s = 1f + Mathf.Sin((t / 0.11f) * Mathf.PI) * 0.055f;
                target.localScale = new Vector3(s, 2f - s, s);
                yield return null;
            }
            if (target != null)
                target.localScale = Vector3.one;
        }
    }
}
