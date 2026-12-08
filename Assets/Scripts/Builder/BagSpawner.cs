using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BrickChill
{
    public class BagSpawner : MonoBehaviour
    {
        public event Action<bool> OnBagStateChanged;

        public bool IsBagOpened { get; private set; }
        public Collider BagCollider { get; private set; }
        public Transform LooseRoot => _looseRoot;

        private GameObject _bagVisual;
        private Transform _looseRoot;
        private Transform _bagAnchor;
        private readonly List<BrickPiece> _spawnedPieces = new List<BrickPiece>();

        public void Initialize(Transform deskRoot, Transform looseRoot)
        {
            _looseRoot = looseRoot;
            var anchor = new GameObject("BagAnchor");
            anchor.transform.SetParent(deskRoot, false);
            anchor.transform.localPosition = new Vector3(4.2f, 1.35f, 0.2f);
            _bagAnchor = anchor.transform;
        }

        public void PrepareBagForSet()
        {
            StopAllCoroutines();
            ClearLoosePieces();
            IsBagOpened = false;
            OnBagStateChanged?.Invoke(false);

            if (_bagVisual != null)
                Destroy(_bagVisual);

            _bagVisual = BuildPlasticBagMeshObject();
            _bagVisual.transform.SetParent(_bagAnchor, false);
            _bagVisual.transform.localPosition = Vector3.zero;
            _bagVisual.transform.localRotation = Quaternion.Euler(14f, -18f, 6f);
        }

        public void ClearLoosePieces()
        {
            for (int i = _spawnedPieces.Count - 1; i >= 0; i--)
            {
                if (_spawnedPieces[i] != null)
                    Destroy(_spawnedPieces[i].gameObject);
            }
            _spawnedPieces.Clear();

            if (_looseRoot != null)
            {
                for (int i = _looseRoot.childCount - 1; i >= 0; i--)
                {
                    Destroy(_looseRoot.GetChild(i).gameObject);
                }
            }
        }

        public void OpenBag(LegoSetDefinition set)
        {
            if (IsBagOpened || set == null) return;
            IsBagOpened = true;
            OnBagStateChanged?.Invoke(true);

            LoFiAudioEngine.Instance?.PlayBagOpen();
            StartCoroutine(PourPiecesRoutine(set));
        }

        private IEnumerator PourPiecesRoutine(LegoSetDefinition set)
        {
            if (_bagVisual != null)
            {
                float t = 0f;
                Vector3 startPos = _bagVisual.transform.localPosition;
                Quaternion startRot = _bagVisual.transform.localRotation;
                while (t < 0.28f)
                {
                    t += Time.deltaTime;
                    float k = t / 0.28f;
                    _bagVisual.transform.localPosition = startPos + new Vector3(0f, Mathf.Sin(k * Mathf.PI) * 0.6f, 0f);
                    _bagVisual.transform.localRotation = Quaternion.Slerp(startRot, Quaternion.Euler(115f, -18f, 20f), k);
                    yield return null;
                }
            }

            var allSpecs = new List<BrickSpec>();
            foreach (var pl in set.GetAllStepsFlattened())
                allSpecs.Add(pl.spec);

            // Shuffle so pieces come out in a natural mixed pile
            for (int i = allSpecs.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                (allSpecs[i], allSpecs[j]) = (allSpecs[j], allSpecs[i]);
            }

            Vector3 pourOrigin = new Vector3(4.8f, 1.65f, 0f);

            for (int i = 0; i < allSpecs.Count; i++)
            {
                BrickPiece piece = BrickPiece.Create(allSpecs[i], _looseRoot, true);
                float angle = i * 2.39996f; // golden angle spiral so pieces don't spawn inside each other
                float rad = 0.45f + Mathf.Sqrt(i) * 0.65f;
                Vector3 jitter = new Vector3(
                    Mathf.Cos(angle) * rad,
                    0.35f + (i % 3) * 0.45f,
                    Mathf.Sin(angle) * rad);

                Vector3 spawnPos = pourOrigin + jitter;
                spawnPos.x = Mathf.Clamp(spawnPos.x, 2.4f, 8.8f);
                spawnPos.z = Mathf.Clamp(spawnPos.z, -5.2f, 5.2f);

                piece.transform.position = spawnPos;
                piece.transform.rotation = Quaternion.Euler(
                    UnityEngine.Random.Range(-25f, 25f),
                    UnityEngine.Random.Range(0f, 360f),
                    UnityEngine.Random.Range(-25f, 25f));

                if (piece.Body != null)
                {
                    piece.Body.linearVelocity = new Vector3(
                        UnityEngine.Random.Range(-0.45f, 0.45f),
                        -1.5f,
                        UnityEngine.Random.Range(-0.45f, 0.45f));
                    piece.Body.angularVelocity = UnityEngine.Random.insideUnitSphere * 2.5f;
                }

                _spawnedPieces.Add(piece);
                yield return new WaitForSeconds(0.055f);
            }

            if (_bagVisual != null)
            {
                float fadeT = 0f;
                Vector3 startScale = _bagVisual.transform.localScale;
                while (fadeT < 0.25f)
                {
                    fadeT += Time.deltaTime;
                    if (_bagVisual != null)
                        _bagVisual.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, fadeT / 0.25f);
                    yield return null;
                }
                if (_bagVisual != null)
                    Destroy(_bagVisual);
                BagCollider = null;
            }
        }

        private GameObject BuildPlasticBagMeshObject()
        {
            var bag = new GameObject("LegoPlasticBag");

            // Main translucent pouch
            var pouch = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pouch.name = "Pouch";
            pouch.transform.SetParent(bag.transform, false);
            pouch.transform.localScale = new Vector3(2.8f, 0.75f, 3.6f);
            pouch.GetComponent<MeshRenderer>().sharedMaterial = MaterialHelper.GetBagMaterial();
            Destroy(pouch.GetComponent<Collider>());

            // Top crimp seal
            var crimpTop = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crimpTop.name = "SealTop";
            crimpTop.transform.SetParent(bag.transform, false);
            crimpTop.transform.localPosition = new Vector3(0f, 0f, 1.9f);
            crimpTop.transform.localScale = new Vector3(2.85f, 0.14f, 0.26f);
            crimpTop.GetComponent<MeshRenderer>().sharedMaterial = MaterialHelper.GetBagMaterial();
            Destroy(crimpTop.GetComponent<Collider>());

            // Bottom crimp seal
            var crimpBot = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crimpBot.name = "SealBottom";
            crimpBot.transform.SetParent(bag.transform, false);
            crimpBot.transform.localPosition = new Vector3(0f, 0f, -1.9f);
            crimpBot.transform.localScale = new Vector3(2.85f, 0.14f, 0.26f);
            crimpBot.GetComponent<MeshRenderer>().sharedMaterial = MaterialHelper.GetBagMaterial();
            Destroy(crimpBot.GetComponent<Collider>());

            // Decorative colorful mini-cubes visible inside the unopened bag
            BrickColor[] previewColors = { BrickColor.Yellow, BrickColor.Red, BrickColor.Blue, BrickColor.Orange, BrickColor.White };
            for (int i = 0; i < 8; i++)
            {
                var dummy = GameObject.CreatePrimitive(PrimitiveType.Cube);
                dummy.name = $"BagContent_{i}";
                dummy.transform.SetParent(bag.transform, false);
                dummy.transform.localPosition = new Vector3(
                    UnityEngine.Random.Range(-0.85f, 0.85f),
                    UnityEngine.Random.Range(-0.12f, 0.12f),
                    UnityEngine.Random.Range(-1.1f, 1.1f));
                dummy.transform.localRotation = UnityEngine.Random.rotation;
                dummy.transform.localScale = new Vector3(0.55f, 0.4f, 0.75f);
                dummy.GetComponent<MeshRenderer>().sharedMaterial = MaterialHelper.GetBrickMaterial(previewColors[i % previewColors.Length]);
                Destroy(dummy.GetComponent<Collider>());
            }

            var col = bag.AddComponent<BoxCollider>();
            col.size = new Vector3(3.1f, 1.2f, 4.1f);
            BagCollider = col;

            return bag;
        }
    }
}
