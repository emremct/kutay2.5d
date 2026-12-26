using System.Collections.Generic;
using UnityEngine;

namespace Kutay
{
    /// <summary>Mesh builder. There are no model files in this game: every shape is made of these few calls.</summary>
    public class Mb
    {
        readonly List<Vector3> v = new List<Vector3>(), n = new List<Vector3>(); readonly List<Color32> c = new List<Color32>(); readonly List<Vector2> uv = new List<Vector2>(); readonly List<int> t = new List<int>();
        public Matrix4x4 M = Matrix4x4.identity; Color32 col = Color.white; Vector2 mat;
        public int Count => v.Count;
        public static Color32 Hex(uint h) => new Color32((byte)(h >> 16), (byte)(h >> 8), (byte)h, 255);
        /// <summary>Choose the paint: colour, glow, wetness.</summary>
        public Mb C(uint hex, float glow = 0, float wet = 0) { col = Hex(hex); mat = new Vector2(glow, wet); return this; }
        public Mb C(Color32 k, float glow = 0, float wet = 0) { col = k; mat = new Vector2(glow, wet); return this; }
        public Mb At(Vector3 p, float rz = 0, float ry = 0, float rx = 0, float s = 1) { M = Matrix4x4.TRS(p, Quaternion.Euler(rx, ry, rz), Vector3.one * s); return this; }
        public Mb Home() { M = Matrix4x4.identity; return this; }
        int V(Vector3 p, Vector3 nn) { v.Add(M.MultiplyPoint3x4(p)); n.Add(M.MultiplyVector(nn).normalized); c.Add(col); uv.Add(mat); return v.Count - 1; }
        public void Tri(Vector3 a, Vector3 b, Vector3 d) { var k = Vector3.Cross(b - a, d - a).normalized; int i = V(a, k); V(b, k); V(d, k); t.Add(i); t.Add(i + 1); t.Add(i + 2); }
        public void Quad(Vector3 a, Vector3 b, Vector3 d, Vector3 e) { var k = Vector3.Cross(b - a, d - a).normalized; int i = V(a, k); V(b, k); V(d, k); V(e, k); t.Add(i); t.Add(i + 1); t.Add(i + 2); t.Add(i); t.Add(i + 2); t.Add(i + 3); }
        void Out(Vector3 a, Vector3 b, Vector3 d, Vector3 e, Vector3 from) { if (Vector3.Dot(Vector3.Cross(b - a, d - a), (a + b + d + e) / 4 - from) < 0) Quad(a, e, d, b); else Quad(a, b, d, e); }
        void OutT(Vector3 a, Vector3 b, Vector3 d, Vector3 from) { if (Vector3.Dot(Vector3.Cross(b - a, d - a), (a + b + d) / 3 - from) < 0) Tri(a, d, b); else Tri(a, b, d); }
        static readonly int[] S = { -1, 1 };
        public Mb Box(float x, float y, float z, float w, float h, float d, float bevel = 0) => Box(new Vector3(x, y, z), new Vector3(w, h, d), bevel);
        public Mb Box(Vector3 o, Vector3 size, float bevel = 0)
        {
            var h = size / 2; float b = Mathf.Min(bevel, Mathf.Min(h.x, Mathf.Min(h.y, h.z)) * .98f);
            Vector3 X(int x, int y, int z) => o + new Vector3(x * h.x, y * (h.y - b), z * (h.z - b)); Vector3 Y(int x, int y, int z) => o + new Vector3(x * (h.x - b), y * h.y, z * (h.z - b)); Vector3 Z(int x, int y, int z) => o + new Vector3(x * (h.x - b), y * (h.y - b), z * h.z);
            foreach (int s in S) { Out(X(s, -1, -1), X(s, 1, -1), X(s, 1, 1), X(s, -1, 1), o); Out(Y(-1, s, -1), Y(1, s, -1), Y(1, s, 1), Y(-1, s, 1), o); Out(Z(-1, -1, s), Z(1, -1, s), Z(1, 1, s), Z(-1, 1, s), o); }
            if (b <= 0) return this;
            foreach (int p in S) foreach (int q in S) { Out(X(p, q, -1), Y(p, q, -1), Y(p, q, 1), X(p, q, 1), o); Out(X(p, -1, q), Z(p, -1, q), Z(p, 1, q), X(p, 1, q), o); Out(Y(-1, p, q), Z(-1, p, q), Z(1, p, q), Y(1, p, q), o); foreach (int r in S) OutT(X(p, q, r), Y(p, q, r), Z(p, q, r), o); }
            return this;
        }
        public Mb Cyl(Vector3 a, Vector3 b, float ra, float rb = -1, int seg = 8, bool caps = true)
        {
            if (rb < 0) rb = ra; var ax = (b - a).normalized; var u = Vector3.Cross(ax, Mathf.Abs(ax.y) < .9f ? Vector3.up : Vector3.right).normalized; var w = Vector3.Cross(ax, u); var mid = (a + b) / 2;
            for (int i = 0; i < seg; i++)
            {
                float p = i * Mathf.PI * 2 / seg, q = (i + 1) * Mathf.PI * 2 / seg; var d = u * Mathf.Cos(p) + w * Mathf.Sin(p); var e = u * Mathf.Cos(q) + w * Mathf.Sin(q);
                if (ra < 1e-4f) OutT(a, b + d * rb, b + e * rb, mid); else if (rb < 1e-4f) OutT(b, a + d * ra, a + e * ra, mid); else Out(a + d * ra, a + e * ra, b + e * rb, b + d * rb, mid);
                if (caps) { if (ra > 1e-4f) OutT(a, a + d * ra, a + e * ra, mid); if (rb > 1e-4f) OutT(b, b + d * rb, b + e * rb, mid); }
            }
            return this;
        }
        public Mb Ball(Vector3 o, Vector3 r, int seg = 10, int rings = 6, float from = -90, float to = 90)
        {
            Vector3 P(int i, int j) { float la = Mathf.Deg2Rad * Mathf.Lerp(from, to, (float)j / rings), lo = i * Mathf.PI * 2 / seg; return o + new Vector3(Mathf.Cos(la) * Mathf.Cos(lo) * r.x, Mathf.Sin(la) * r.y, Mathf.Cos(la) * Mathf.Sin(lo) * r.z); }
            for (int j = 0; j < rings; j++) for (int i = 0; i < seg; i++) { Vector3 a = P(i, j), b = P(i + 1, j), d = P(i + 1, j + 1), e = P(i, j + 1); if ((a - b).sqrMagnitude < 1e-8f) OutT(a, d, e, o); else if ((d - e).sqrMagnitude < 1e-8f) OutT(a, b, d, o); else Out(a, b, d, e, o); }
            return this;
        }
        public Mb Ball(Vector3 o, float r, int seg = 10, int rings = 6) => Ball(o, Vector3.one * r, seg, rings);
        /// <summary>A flat outline pulled along z. Points run around a convex shape.</summary>
        public Mb Slab(float z0, float z1, params Vector2[] p)
        {
            Vector2 m = Vector2.zero; foreach (var q in p) m += q; m /= p.Length; var o = new Vector3(m.x, m.y, (z0 + z1) / 2);
            for (int i = 0; i < p.Length; i++) { Vector3 a = p[i], b = p[(i + 1) % p.Length]; Out(a + Vector3.forward * z0, b + Vector3.forward * z0, b + Vector3.forward * z1, a + Vector3.forward * z1, o); OutT((Vector3)m + Vector3.forward * z0, a + Vector3.forward * z0, b + Vector3.forward * z0, o); OutT((Vector3)m + Vector3.forward * z1, a + Vector3.forward * z1, b + Vector3.forward * z1, o); }
            return this;
        }
        /// <summary>Two-sided sheet.</summary>
        public Mb Sheet(Vector3 a, Vector3 b, Vector3 d, Vector3 e) { Quad(a, b, d, e); Quad(a, e, d, b); return this; }
        public Mesh Build(string name = "m")
        {
            var m = new Mesh { name = name }; if (v.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            m.SetVertices(v); m.SetNormals(n); m.SetColors(c); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
        }
        public GameObject Make(string name, Transform parent, Material mt, bool shadow = true)
        {
            var g = new GameObject(name); g.transform.SetParent(parent, false); g.AddComponent<MeshFilter>().sharedMesh = Build(name); var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mt;
            r.shadowCastingMode = shadow ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off; return g;
        }
    }

    /// <summary>Real seconds since the last picture, or the fixed step when the test pilot runs faster than real time.</summary>
    public static class Clock { public static float Dt => Time.captureDeltaTime > 0 ? Time.captureDeltaTime : Time.unscaledDeltaTime; }

    /// <summary>Shared materials and layers.</summary>
    public static class Mats
    {
        public static Material World, Actor, Glow, Smoke, City, Sky, Neon;
        public const int LWorld = 0, LPlayer = 8, LEnemy = 9, LDebris = 10, LProp = 11, LNoPlayer = 12;
        public const int Solid = (1 << LWorld) | (1 << LProp);
        public static PhysicsMaterial Slick, Grip, Bounce;
        public static Shader Sh(string n) => Resources.Load<Shader>("Shaders/" + n);
        public static void Init()
        {
            World = new Material(Sh("PixelLit")); Actor = new Material(Sh("PixelLit")); Actor.SetFloat("_Rim", .85f); Actor.SetFloat("_Lift", 1.9f); Neon = new Material(Sh("PixelLit"));
            Glow = new Material(Sh("Glow")); Smoke = new Material(Sh("Smoke")); City = new Material(Sh("City")); Sky = new Material(Sh("Sky"));
            Slick = new PhysicsMaterial("slick") { dynamicFriction = .02f, staticFriction = .02f, bounciness = 0, frictionCombine = PhysicsMaterialCombine.Minimum };
            Grip = new PhysicsMaterial("grip") { dynamicFriction = .7f, staticFriction = .8f, bounciness = .05f, frictionCombine = PhysicsMaterialCombine.Average };
            Bounce = new PhysicsMaterial("bounce") { dynamicFriction = .5f, staticFriction = .5f, bounciness = .45f, bounceCombine = PhysicsMaterialCombine.Maximum };
            int[] all = { LWorld, LPlayer, LEnemy, LDebris, LProp, LNoPlayer };
            foreach (int a in all) foreach (int b in all) Physics.IgnoreLayerCollision(a, b, false);
            Physics.IgnoreLayerCollision(LDebris, LPlayer); Physics.IgnoreLayerCollision(LDebris, LEnemy); Physics.IgnoreLayerCollision(LNoPlayer, LPlayer); Physics.IgnoreLayerCollision(LEnemy, LEnemy);
        }
    }
}
