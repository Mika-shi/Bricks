using UnityEngine;

namespace BrickChill
{
    public class BrickPiece : MonoBehaviour
    {
        public BrickSpec Spec { get; private set; }
        public bool IsPlaced { get; private set; }
        public Vector3Int GridPos { get; private set; }
        public int RotationSteps { get; private set; }

        public Rigidbody Body { get; private set; }
        public BoxCollider MainCollider { get; private set; }

        private float _lastClackTime;

        public static BrickPiece Create(BrickSpec spec, Transform parent, bool withPhysics)
        {
            GameObject go = new GameObject($"Brick_{spec.color}_{spec.shape}_{spec.sizeX}x{spec.sizeZ}");
            go.transform.SetParent(parent, false);

            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = BrickMeshGenerator.GetOrCreateBrickMesh(spec);

            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = MaterialHelper.GetBrickMaterial(spec.color);

            if (spec.shape == BrickShape.EyeBrick)
            {
                AddEyeDecal(go.transform, spec);
            }

            var col = go.AddComponent<BoxCollider>();
            float w = spec.sizeX * BrickConstants.StudSize - BrickConstants.SeamGap * 2f;
            float d = spec.sizeZ * BrickConstants.StudSize - BrickConstants.SeamGap * 2f;
            float h = spec.heightPlates * BrickConstants.PlateHeight;
            col.center = new Vector3(0f, h * 0.5f, 0f);
            col.size = new Vector3(w, h, d);

            var piece = go.AddComponent<BrickPiece>();
            piece.Spec = spec;
            piece.MainCollider = col;

            if (withPhysics)
            {
                var rb = go.AddComponent<Rigidbody>();
                rb.mass = Mathf.Max(0.2f, spec.sizeX * spec.sizeZ * spec.heightPlates * 0.12f);
                rb.linearDamping = 0.55f;
                rb.angularDamping = 0.7f;
                rb.sleepThreshold = 0.08f;
                rb.collisionDetectionMode = CollisionDetectionMode.Discrete;
                piece.Body = rb;
            }

            return piece;
        }

        private static void AddEyeDecal(Transform parent, BrickSpec spec)
        {
            GameObject eye = GameObject.CreatePrimitive(PrimitiveType.Quad);
            eye.name = "EyeDecal";
            Destroy(eye.GetComponent<Collider>());
            eye.transform.SetParent(parent, false);

            float d = spec.sizeZ * BrickConstants.StudSize * 0.5f - BrickConstants.SeamGap;
            float h = spec.heightPlates * BrickConstants.PlateHeight;
            eye.transform.localPosition = new Vector3(0f, h * 0.52f, d + 0.004f);
            eye.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            float decalSize = BrickConstants.StudSize * 0.68f;
            eye.transform.localScale = new Vector3(decalSize, decalSize, 1f);

            var mr = eye.GetComponent<MeshRenderer>();
            mr.sharedMaterial = MaterialHelper.GetEyeDecalMaterial();
        }

        public void SetHeldState(bool held)
        {
            if (Body != null)
            {
                Body.isKinematic = held;
                if (!held)
                {
                    Body.linearVelocity = Vector3.zero;
                    Body.angularVelocity = Vector3.zero;
                }
            }

            if (MainCollider != null)
            {
                MainCollider.enabled = !held;
            }
        }

        public void SetPlacedState(Transform assemblyRoot, Vector3Int gridPos, int rotationSteps)
        {
            IsPlaced = true;
            GridPos = gridPos;
            RotationSteps = ((rotationSteps % 4) + 4) % 4;

            if (Body != null)
            {
                Destroy(Body);
                Body = null;
            }

            if (MainCollider != null)
            {
                MainCollider.enabled = true;
            }

            transform.SetParent(assemblyRoot, false);
            ApplyGridTransform();
            enabled = false; // Stop FixedUpdate checks once brick is snapped onto the model
        }

        public void DetachToTable(Transform looseRoot)
        {
            IsPlaced = false;
            enabled = true;
            transform.SetParent(looseRoot, true);

            if (Body == null)
            {
                Body = gameObject.AddComponent<Rigidbody>();
                Body.mass = Mathf.Max(0.2f, Spec.sizeX * Spec.sizeZ * Spec.heightPlates * 0.12f);
                Body.linearDamping = 0.55f;
                Body.angularDamping = 0.7f;
                Body.sleepThreshold = 0.08f;
                Body.collisionDetectionMode = CollisionDetectionMode.Discrete;
            }

            Body.isKinematic = false;
            if (MainCollider != null)
                MainCollider.enabled = true;
        }

        public void ApplyGridTransform()
        {
            BrickConstants.GetRotatedSize(Spec.sizeX, Spec.sizeZ, RotationSteps, out int rotX, out int rotZ);
            float lx = (GridPos.x + rotX * 0.5f) * BrickConstants.StudSize;
            float ly = GridPos.y * BrickConstants.PlateHeight;
            float lz = (GridPos.z + rotZ * 0.5f) * BrickConstants.StudSize;

            transform.localPosition = new Vector3(lx, ly, lz);
            transform.localRotation = Quaternion.Euler(0f, RotationSteps * 90f, 0f);
        }

        private void FixedUpdate()
        {
            if (!IsPlaced && Body != null && !Body.isKinematic && transform.position.y < -1.5f)
            {
                Body.linearVelocity = Vector3.zero;
                Body.angularVelocity = Vector3.zero;
                transform.position = new Vector3(4.5f, 2.0f, 0f);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (IsPlaced) return;
            float impact = collision.relativeVelocity.magnitude;
            if (impact > 0.7f && Time.time - _lastClackTime > 0.06f)
            {
                _lastClackTime = Time.time;
                float vol = Mathf.Clamp01((impact - 0.5f) / 6f);
                LoFiAudioEngine.Instance?.PlayBrickClack(vol);
            }
        }
    }
}
