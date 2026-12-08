using System.Collections.Generic;
using UnityEngine;

namespace BrickChill
{
    public class BuildGrid : MonoBehaviour
    {
        public Transform AssemblyRoot { get; private set; }
        public Collider BaseplateCollider { get; private set; }

        private readonly List<BrickPiece> _placedBricks = new List<BrickPiece>();
        private readonly HashSet<Vector3Int> _occupiedCells = new HashSet<Vector3Int>();
        private readonly HashSet<Vector3Int> _topStuds = new HashSet<Vector3Int>();

        public IReadOnlyList<BrickPiece> PlacedBricks => _placedBricks;

        public void Initialize(Transform deskCenter)
        {
            var rootGo = new GameObject("AssemblyRoot");
            rootGo.transform.SetParent(deskCenter, false);
            float half = BrickConstants.BaseplateStuds * BrickConstants.StudSize * 0.5f;
            // Origin at grid (0,0,0) corner; baseplate centered in front-left area of desk
            rootGo.transform.localPosition = new Vector3(-half - 2.2f, 0.09f, -half);
            AssemblyRoot = rootGo.transform;

            var baseGo = new GameObject("Baseplate");
            baseGo.transform.SetParent(AssemblyRoot, false);
            baseGo.transform.localPosition = new Vector3(half, 0f, half);

            var mf = baseGo.AddComponent<MeshFilter>();
            mf.sharedMesh = BrickMeshGenerator.CreateBaseplateMesh(
                BrickConstants.BaseplateStuds, BrickConstants.BaseplateStuds);

            var mr = baseGo.AddComponent<MeshRenderer>();
            mr.sharedMaterial = MaterialHelper.GetBaseplateMaterial();

            var col = baseGo.AddComponent<BoxCollider>();
            float size = BrickConstants.BaseplateStuds * BrickConstants.StudSize;
            float h = BrickConstants.PlateHeight * 0.65f;
            col.center = new Vector3(0f, -h * 0.5f, 0f);
            col.size = new Vector3(size, h + 0.06f, size);
            BaseplateCollider = col;

            RebuildOccupancy();
        }

        public Vector3 GetBuildCenterWorld()
        {
            float half = BrickConstants.BaseplateStuds * BrickConstants.StudSize * 0.5f;
            return AssemblyRoot.TransformPoint(new Vector3(half, 1.2f, half));
        }

        public void ClearAll()
        {
            for (int i = _placedBricks.Count - 1; i >= 0; i--)
            {
                if (_placedBricks[i] != null)
                    Destroy(_placedBricks[i].gameObject);
            }
            _placedBricks.Clear();
            RebuildOccupancy();
        }

        public void RebuildOccupancy()
        {
            _occupiedCells.Clear();
            _topStuds.Clear();

            for (int x = 0; x < BrickConstants.BaseplateStuds; x++)
            {
                for (int z = 0; z < BrickConstants.BaseplateStuds; z++)
                {
                    _topStuds.Add(new Vector3Int(x, 0, z));
                }
            }

            foreach (var piece in _placedBricks)
            {
                if (piece == null) continue;
                AddPieceToOccupancy(piece.Spec, piece.GridPos, piece.RotationSteps);
            }
        }

        private void AddPieceToOccupancy(BrickSpec spec, Vector3Int gridPos, int rotSteps)
        {
            for (int ix = 0; ix < spec.sizeX; ix++)
            {
                for (int iz = 0; iz < spec.sizeZ; iz++)
                {
                    BrickConstants.RotateCell(ix, iz, spec.sizeX, spec.sizeZ, rotSteps, out int rx, out int rz);
                    for (int py = 0; py < spec.heightPlates; py++)
                    {
                        _occupiedCells.Add(new Vector3Int(gridPos.x + rx, gridPos.y + py, gridPos.z + rz));
                    }

                    if (BrickConstants.HasTopStudAtLocalCell(spec, ix, iz))
                    {
                        _topStuds.Add(new Vector3Int(
                            gridPos.x + rx, gridPos.y + spec.heightPlates, gridPos.z + rz));
                    }
                }
            }
        }

        public bool CanPlace(BrickSpec spec, Vector3Int gridPos, int rotSteps)
        {
            if (gridPos.y < 0) return false;

            bool hasConnection = false;

            for (int ix = 0; ix < spec.sizeX; ix++)
            {
                for (int iz = 0; iz < spec.sizeZ; iz++)
                {
                    BrickConstants.RotateCell(ix, iz, spec.sizeX, spec.sizeZ, rotSteps, out int rx, out int rz);
                    int gx = gridPos.x + rx;
                    int gz = gridPos.z + rz;

                    if (gridPos.y == 0)
                    {
                        if (gx < 0 || gx >= BrickConstants.BaseplateStuds ||
                            gz < 0 || gz >= BrickConstants.BaseplateStuds)
                        {
                            return false;
                        }
                    }

                    for (int py = 0; py < spec.heightPlates; py++)
                    {
                        if (_occupiedCells.Contains(new Vector3Int(gx, gridPos.y + py, gz)))
                            return false;
                    }

                    // Bottom connects to a stud below
                    if (_topStuds.Contains(new Vector3Int(gx, gridPos.y, gz)))
                        hasConnection = true;

                    // Top stud connects to a brick above (underside attach)
                    if (BrickConstants.HasTopStudAtLocalCell(spec, ix, iz) &&
                        _occupiedCells.Contains(new Vector3Int(gx, gridPos.y + spec.heightPlates, gz)))
                    {
                        hasConnection = true;
                    }
                }
            }

            return hasConnection;
        }

        public bool TryFindSnapPosition(BrickSpec spec, Vector3 worldHitPoint, Vector3 worldHitNormal,
            int rotSteps, out Vector3Int bestGridPos)
        {
            bestGridPos = Vector3Int.zero;
            Vector3 localPt = AssemblyRoot.InverseTransformPoint(worldHitPoint);
            Vector3 localNormal = AssemblyRoot.InverseTransformDirection(worldHitNormal);

            BrickConstants.GetRotatedSize(spec.sizeX, spec.sizeZ, rotSteps, out int rotX, out int rotZ);

            // Bias slightly along normal so clicking top of brick targets gy above it,
            // clicking side targets adjacent cell.
            Vector3 samplePt = localPt + localNormal * 0.12f;

            float rawGx = samplePt.x / BrickConstants.StudSize - rotX * 0.5f;
            float rawGz = samplePt.z / BrickConstants.StudSize - rotZ * 0.5f;
            float rawGy = samplePt.y / BrickConstants.PlateHeight;

            if (localNormal.y < -0.5f)
            {
                rawGy = (localPt.y - spec.heightPlates * BrickConstants.PlateHeight) / BrickConstants.PlateHeight;
            }

            int baseGx = Mathf.RoundToInt(rawGx);
            int baseGz = Mathf.RoundToInt(rawGz);
            int baseGy = Mathf.Max(0, Mathf.RoundToInt(rawGy));

            float bestScore = float.MaxValue;
            bool found = false;

            for (int dy = -2; dy <= 2; dy++)
            {
                int gy = baseGy + dy;
                if (gy < 0) continue;

                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dz = -1; dz <= 1; dz++)
                    {
                        var candidate = new Vector3Int(baseGx + dx, gy, baseGz + dz);
                        if (!CanPlace(spec, candidate, rotSteps)) continue;

                        Vector3 centerLocal = new Vector3(
                            (candidate.x + rotX * 0.5f) * BrickConstants.StudSize,
                            (candidate.y + spec.heightPlates * 0.5f) * BrickConstants.PlateHeight,
                            (candidate.z + rotZ * 0.5f) * BrickConstants.StudSize);

                        float dist = Vector3.SqrMagnitude(centerLocal - localPt);
                        if (dist < bestScore)
                        {
                            bestScore = dist;
                            bestGridPos = candidate;
                            found = true;
                        }
                    }
                }
            }

            return found;
        }

        public void PlaceBrick(BrickPiece piece, Vector3Int gridPos, int rotSteps)
        {
            piece.SetPlacedState(AssemblyRoot, gridPos, rotSteps);
            _placedBricks.Add(piece);
            RebuildOccupancy();
        }

        public void RemoveBrick(BrickPiece piece)
        {
            _placedBricks.Remove(piece);
            RebuildOccupancy();
        }

        public bool MatchesSet(LegoSetDefinition set)
        {
            if (set == null || _placedBricks.Count != set.TotalBrickCount)
                return false;

            var targetSignature = BuildCanonicalSignature(set.GetAllStepsFlattened());
            if (targetSignature.Count != _placedBricks.Count)
                return false;

            // Try all 4 global 90-degree rotations around Y so player can build facing any direction
            for (int globalRot = 0; globalRot < 4; globalRot++)
            {
                var placedTransformed = new List<PlacedSignatureEntry>(_placedBricks.Count);
                foreach (var p in _placedBricks)
                {
                    placedTransformed.Add(CreateRotatedSignatureEntry(
                        p.Spec, p.GridPos, p.RotationSteps, globalRot));
                }

                if (MatchesWithTranslation(placedTransformed, targetSignature))
                    return true;
            }

            return false;
        }

        private struct PlacedSignatureEntry
        {
            public BrickShape shape;
            public BrickColor color;
            public int heightPlates;
            public Vector3Int minCell;
            public int rotX;
            public int rotZ;
            public int effectiveDir; // only meaningful for asymmetric shapes (Slope, EyeBrick)
        }

        private static int EffectiveDirection(BrickSpec spec, int rotSteps)
        {
            rotSteps = ((rotSteps % 4) + 4) % 4;
            if (spec.shape == BrickShape.Slope || spec.shape == BrickShape.EyeBrick)
                return rotSteps;
            if (spec.sizeX == spec.sizeZ)
                return 0;
            return rotSteps % 2;
        }

        private static PlacedSignatureEntry CreateRotatedSignatureEntry(
            BrickSpec spec, Vector3Int gridPos, int brickRot, int globalRot)
        {
            // Rotate all occupied cells around (0,0) in grid space by globalRot * 90 deg
            int minX = int.MaxValue, minZ = int.MaxValue;
            int maxX = int.MinValue, maxZ = int.MinValue;

            for (int ix = 0; ix < spec.sizeX; ix++)
            {
                for (int iz = 0; iz < spec.sizeZ; iz++)
                {
                    BrickConstants.RotateCell(ix, iz, spec.sizeX, spec.sizeZ, brickRot, out int rx, out int rz);
                    int gx = gridPos.x + rx;
                    int gz = gridPos.z + rz;
                    RotateGridPoint(gx, gz, globalRot, out int rgx, out int rgz);

                    if (rgx < minX) minX = rgx;
                    if (rgz < minZ) minZ = rgz;
                    if (rgx > maxX) maxX = rgx;
                    if (rgz > maxZ) maxZ = rgz;
                }
            }

            return new PlacedSignatureEntry
            {
                shape = spec.shape,
                color = spec.color,
                heightPlates = spec.heightPlates,
                minCell = new Vector3Int(minX, gridPos.y, minZ),
                rotX = maxX - minX + 1,
                rotZ = maxZ - minZ + 1,
                effectiveDir = EffectiveDirection(spec, brickRot + globalRot)
            };
        }

        private static void RotateGridPoint(int x, int z, int rotSteps, out int rx, out int rz)
        {
            rotSteps = ((rotSteps % 4) + 4) % 4;
            switch (rotSteps)
            {
                case 1: rx = z; rz = -x; break;
                case 2: rx = -x; rz = -z; break;
                case 3: rx = -z; rz = x; break;
                default: rx = x; rz = z; break;
            }
        }

        private static List<PlacedSignatureEntry> BuildCanonicalSignature(List<SetPlacement> placements)
        {
            var list = new List<PlacedSignatureEntry>(placements.Count);
            foreach (var pl in placements)
            {
                list.Add(CreateRotatedSignatureEntry(pl.spec, pl.gridPos, pl.rotationSteps, 0));
            }
            return list;
        }

        private static bool MatchesWithTranslation(
            List<PlacedSignatureEntry> placed, List<PlacedSignatureEntry> target)
        {
            Vector3Int minP = FindMinCorner(placed);
            Vector3Int minT = FindMinCorner(target);
            Vector3Int offset = minT - minP;

            var targetSet = new HashSet<string>();
            foreach (var t in target)
            {
                targetSet.Add(FormatEntryKey(t, Vector3Int.zero));
            }

            foreach (var p in placed)
            {
                if (!targetSet.Contains(FormatEntryKey(p, offset)))
                    return false;
            }
            return true;
        }

        private static Vector3Int FindMinCorner(List<PlacedSignatureEntry> list)
        {
            int mx = int.MaxValue, my = int.MaxValue, mz = int.MaxValue;
            foreach (var item in list)
            {
                if (item.minCell.x < mx) mx = item.minCell.x;
                if (item.minCell.y < my) my = item.minCell.y;
                if (item.minCell.z < mz) mz = item.minCell.z;
            }
            return new Vector3Int(mx, my, mz);
        }

        private static string FormatEntryKey(PlacedSignatureEntry e, Vector3Int offset)
        {
            var c = e.minCell + offset;
            return $"{(int)e.shape}:{(int)e.color}:{e.heightPlates}:{c.x},{c.y},{c.z}:{e.rotX}x{e.rotZ}:{e.effectiveDir}";
        }
    }
}
