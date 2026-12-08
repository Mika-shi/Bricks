using System.Collections.Generic;
using UnityEngine;

namespace BrickChill
{
    public static class BrickMeshGenerator
    {
        private static readonly Dictionary<string, Mesh> MeshCache = new Dictionary<string, Mesh>();

        public static Mesh GetOrCreateBrickMesh(BrickSpec spec)
        {
            string key = $"{spec.shape}_{spec.sizeX}_{spec.sizeZ}_{spec.heightPlates}";
            if (MeshCache.TryGetValue(key, out Mesh cached) && cached != null)
                return cached;

            Mesh mesh = BuildBrickMesh(spec);
            mesh.name = $"Mesh_{key}";
            MeshCache[key] = mesh;
            return mesh;
        }

        public static Mesh CreateBaseplateMesh(int studsX, int studsZ)
        {
            string key = $"Baseplate_{studsX}_{studsZ}";
            if (MeshCache.TryGetValue(key, out Mesh cached) && cached != null)
                return cached;

            var verts = new List<Vector3>();
            var tris = new List<int>();
            var uvs = new List<Vector2>();

            float w = studsX * BrickConstants.StudSize;
            float d = studsZ * BrickConstants.StudSize;
            float h = BrickConstants.PlateHeight * 0.65f;

            // Baseplate sits from y = -h to y = 0 so placed bricks at gy=0 rest at y=0
            AddBox(verts, tris, uvs, new Vector3(0f, -h * 0.5f, 0f), new Vector3(w, h, d));

            for (int ix = 0; ix < studsX; ix++)
            {
                for (int iz = 0; iz < studsZ; iz++)
                {
                    float sx = (ix + 0.5f - studsX * 0.5f) * BrickConstants.StudSize;
                    float sz = (iz + 0.5f - studsZ * 0.5f) * BrickConstants.StudSize;
                    AddSimpleStud(verts, tris, uvs, new Vector3(sx, 0f, sz), 8);
                }
            }

            Mesh mesh = FinalizeMesh(verts, tris, uvs);
            mesh.name = key;
            MeshCache[key] = mesh;
            return mesh;
        }

        private static Mesh BuildBrickMesh(BrickSpec spec)
        {
            var verts = new List<Vector3>();
            var tris = new List<int>();
            var uvs = new List<Vector2>();

            float w = spec.sizeX * BrickConstants.StudSize - BrickConstants.SeamGap * 2f;
            float d = spec.sizeZ * BrickConstants.StudSize - BrickConstants.SeamGap * 2f;
            float h = spec.heightPlates * BrickConstants.PlateHeight;

            if (spec.shape == BrickShape.RoundPlate)
            {
                float radius = Mathf.Min(spec.sizeX, spec.sizeZ) * BrickConstants.StudSize * 0.5f - BrickConstants.SeamGap;
                AddCylinder(verts, tris, uvs, Vector3.zero, radius, h, 16);
            }
            else if (spec.shape == BrickShape.Slope)
            {
                AddSlopeBody(verts, tris, uvs, w, h, d, spec.sizeZ);
            }
            else
            {
                AddBox(verts, tris, uvs, new Vector3(0f, h * 0.5f, 0f), new Vector3(w, h, d));
            }

            for (int ix = 0; ix < spec.sizeX; ix++)
            {
                for (int iz = 0; iz < spec.sizeZ; iz++)
                {
                    if (!BrickConstants.HasTopStudAtLocalCell(spec, ix, iz))
                        continue;

                    float sx = (ix + 0.5f - spec.sizeX * 0.5f) * BrickConstants.StudSize;
                    float sz = (iz + 0.5f - spec.sizeZ * 0.5f) * BrickConstants.StudSize;
                    AddStud(verts, tris, uvs, new Vector3(sx, h, sz), 10);
                }
            }

            return FinalizeMesh(verts, tris, uvs);
        }

        private static void AddSlopeBody(List<Vector3> verts, List<int> tris, List<Vector2> uvs,
            float w, float h, float d, int sizeZ)
        {
            float hx = w * 0.5f;
            float hz = d * 0.5f;
            float backStep = Mathf.Min(d, BrickConstants.StudSize - BrickConstants.SeamGap);
            float zBackTop = -hz + backStep;
            float frontLipH = Mathf.Min(h * 0.28f, BrickConstants.PlateHeight * 0.65f);

            // 8 corners of the slope profile (extruded along X from -hx to +hx)
            // Profile in (Y, Z):
            // 0: (0, -hz)        bottom-back
            // 1: (h, -hz)        top-back
            // 2: (h, zBackTop)   top-step
            // 3: (frontLipH, hz) front-lip-top
            // 4: (0, hz)         bottom-front
            Vector3 l0 = new Vector3(-hx, 0f, -hz);
            Vector3 l1 = new Vector3(-hx, h, -hz);
            Vector3 l2 = new Vector3(-hx, h, zBackTop);
            Vector3 l3 = new Vector3(-hx, frontLipH, hz);
            Vector3 l4 = new Vector3(-hx, 0f, hz);

            Vector3 r0 = new Vector3(hx, 0f, -hz);
            Vector3 r1 = new Vector3(hx, h, -hz);
            Vector3 r2 = new Vector3(hx, h, zBackTop);
            Vector3 r3 = new Vector3(hx, frontLipH, hz);
            Vector3 r4 = new Vector3(hx, 0f, hz);

            // Bottom
            AddQuad(verts, tris, uvs, l0, r0, r4, l4);
            // Back
            AddQuad(verts, tris, uvs, r0, l0, l1, r1);
            // Top flat shelf
            AddQuad(verts, tris, uvs, l1, l2, r2, r1);
            // Sloped face
            AddQuad(verts, tris, uvs, l2, l3, r3, r2);
            // Front lip
            AddQuad(verts, tris, uvs, l3, l4, r4, r3);

            // Left cap (-X)
            AddTri(verts, tris, uvs, l0, l4, l3);
            AddTri(verts, tris, uvs, l0, l3, l2);
            AddTri(verts, tris, uvs, l0, l2, l1);

            // Right cap (+X)
            AddTri(verts, tris, uvs, r0, r3, r4);
            AddTri(verts, tris, uvs, r0, r2, r3);
            AddTri(verts, tris, uvs, r0, r1, r2);
        }

        private static void AddBox(List<Vector3> verts, List<int> tris, List<Vector2> uvs, Vector3 center, Vector3 size)
        {
            Vector3 h = size * 0.5f;
            Vector3 p000 = center + new Vector3(-h.x, -h.y, -h.z);
            Vector3 p001 = center + new Vector3(-h.x, -h.y, h.z);
            Vector3 p010 = center + new Vector3(-h.x, h.y, -h.z);
            Vector3 p011 = center + new Vector3(-h.x, h.y, h.z);
            Vector3 p100 = center + new Vector3(h.x, -h.y, -h.z);
            Vector3 p101 = center + new Vector3(h.x, -h.y, h.z);
            Vector3 p110 = center + new Vector3(h.x, h.y, -h.z);
            Vector3 p111 = center + new Vector3(h.x, h.y, h.z);

            // Top (+Y)
            AddQuad(verts, tris, uvs, p010, p011, p111, p110);
            // Bottom (-Y)
            AddQuad(verts, tris, uvs, p000, p100, p101, p001);
            // Front (+Z)
            AddQuad(verts, tris, uvs, p001, p101, p111, p011);
            // Back (-Z)
            AddQuad(verts, tris, uvs, p100, p000, p010, p110);
            // Right (+X)
            AddQuad(verts, tris, uvs, p101, p100, p110, p111);
            // Left (-X)
            AddQuad(verts, tris, uvs, p000, p001, p011, p010);
        }

        private static void AddSimpleStud(List<Vector3> verts, List<int> tris, List<Vector2> uvs, Vector3 baseCenter, int segments)
        {
            float r = BrickConstants.StudRadius;
            float h = BrickConstants.StudHeight;
            AddCylinderWall(verts, tris, uvs, baseCenter, r, r, h, segments);
            AddDisk(verts, tris, uvs, baseCenter + Vector3.up * h, r, segments, true);
        }

        private static void AddStud(List<Vector3> verts, List<int> tris, List<Vector2> uvs, Vector3 baseCenter, int segments)
        {
            float r = BrickConstants.StudRadius;
            float h = BrickConstants.StudHeight;
            float bevel = 0.025f;

            // Main cylinder wall up to h - bevel
            AddCylinderWall(verts, tris, uvs, baseCenter, r, r, h - bevel, segments);
            // Bevel ring from (h - bevel, r) to (h, r - bevel)
            AddCylinderWall(verts, tris, uvs, baseCenter + Vector3.up * (h - bevel), r, r - bevel, bevel, segments);
            // Top cap
            AddDisk(verts, tris, uvs, baseCenter + Vector3.up * h, r - bevel, segments, true);
        }

        private static void AddCylinder(List<Vector3> verts, List<int> tris, List<Vector2> uvs,
            Vector3 baseCenter, float radius, float height, int segments)
        {
            AddCylinderWall(verts, tris, uvs, baseCenter, radius, radius, height, segments);
            AddDisk(verts, tris, uvs, baseCenter + Vector3.up * height, radius, segments, true);
            AddDisk(verts, tris, uvs, baseCenter, radius, segments, false);
        }

        private static void AddCylinderWall(List<Vector3> verts, List<int> tris, List<Vector2> uvs,
            Vector3 baseCenter, float rBottom, float rTop, float height, int segments)
        {
            for (int i = 0; i < segments; i++)
            {
                float a0 = (i / (float)segments) * Mathf.PI * 2f;
                float a1 = ((i + 1) / (float)segments) * Mathf.PI * 2f;

                Vector3 b0 = baseCenter + new Vector3(Mathf.Cos(a0) * rBottom, 0f, Mathf.Sin(a0) * rBottom);
                Vector3 b1 = baseCenter + new Vector3(Mathf.Cos(a1) * rBottom, 0f, Mathf.Sin(a1) * rBottom);
                Vector3 t0 = baseCenter + new Vector3(Mathf.Cos(a0) * rTop, height, Mathf.Sin(a0) * rTop);
                Vector3 t1 = baseCenter + new Vector3(Mathf.Cos(a1) * rTop, height, Mathf.Sin(a1) * rTop);

                AddQuad(verts, tris, uvs, b1, b0, t0, t1);
            }
        }

        private static void AddDisk(List<Vector3> verts, List<int> tris, List<Vector2> uvs,
            Vector3 center, float radius, int segments, bool faceUp)
        {
            for (int i = 0; i < segments; i++)
            {
                float a0 = (i / (float)segments) * Mathf.PI * 2f;
                float a1 = ((i + 1) / (float)segments) * Mathf.PI * 2f;
                Vector3 p0 = center + new Vector3(Mathf.Cos(a0) * radius, 0f, Mathf.Sin(a0) * radius);
                Vector3 p1 = center + new Vector3(Mathf.Cos(a1) * radius, 0f, Mathf.Sin(a1) * radius);

                if (faceUp)
                    AddTri(verts, tris, uvs, center, p1, p0);
                else
                    AddTri(verts, tris, uvs, center, p0, p1);
            }
        }

        private static void AddQuad(List<Vector3> verts, List<int> tris, List<Vector2> uvs,
            Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            int idx = verts.Count;
            verts.Add(a);
            verts.Add(b);
            verts.Add(c);
            verts.Add(d);

            uvs.Add(new Vector2(0, 0));
            uvs.Add(new Vector2(1, 0));
            uvs.Add(new Vector2(1, 1));
            uvs.Add(new Vector2(0, 1));

            tris.Add(idx);
            tris.Add(idx + 1);
            tris.Add(idx + 2);
            tris.Add(idx);
            tris.Add(idx + 2);
            tris.Add(idx + 3);
        }

        private static void AddTri(List<Vector3> verts, List<int> tris, List<Vector2> uvs,
            Vector3 a, Vector3 b, Vector3 c)
        {
            int idx = verts.Count;
            verts.Add(a);
            verts.Add(b);
            verts.Add(c);

            uvs.Add(new Vector2(0, 0));
            uvs.Add(new Vector2(1, 0));
            uvs.Add(new Vector2(0.5f, 1));

            tris.Add(idx);
            tris.Add(idx + 1);
            tris.Add(idx + 2);
        }

        private static Mesh FinalizeMesh(List<Vector3> verts, List<int> tris, List<Vector2> uvs)
        {
            Mesh mesh = new Mesh();
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.SetUVs(0, uvs);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
