using UnityEngine;
using UnityEngine.Rendering;

namespace Kutay
{
    /// <summary>Sparks, smoke, tracers, casings of light and rain. Two meshes rebuilt every frame.</summary>
    public class Fx : MonoBehaviour
    {
        public static Fx I;
        static readonly Vector2 Mid = Vector2.one * .5f; struct P { public Vector3 p, v; public float life, max, size, grav, drag, grow; public Color32 c; public bool line; }
        class Layer { public P[] a = new P[900]; public int n; public Mesh m; public Vector3[] v; public Color32[] c; public Vector2[] u; public int[] t; }
        Layer glow, smoke; int extra; const int ExtraMax = 500; readonly Vector3[] ex = new Vector3[ExtraMax * 4]; readonly Color32[] ec = new Color32[ExtraMax * 4];
        Vector3[] rain = new Vector3[190]; float[] rs = new float[190]; public float Rain = 1; bool rainInit;
        public static void Create() { var g = new GameObject("Effects"); I = g.AddComponent<Fx>(); I.glow = Make(g, "glow", Mats.Glow, ExtraMax); I.smoke = Make(g, "smoke", Mats.Smoke, 0); }
        static Layer Make(GameObject g, string n, Material m, int more)
        {
            var l = new Layer(); int q = l.a.Length + more; l.v = new Vector3[q * 4]; l.c = new Color32[q * 4]; l.u = new Vector2[q * 4]; l.t = new int[q * 6];
            for (int i = 0; i < q; i++) { int k = i * 4, j = i * 6; l.t[j] = k; l.t[j + 1] = k + 1; l.t[j + 2] = k + 2; l.t[j + 3] = k; l.t[j + 4] = k + 2; l.t[j + 5] = k + 3; if (more > 0) { l.u[k] = l.u[k + 1] = l.u[k + 2] = l.u[k + 3] = Vector2.one * .5f; } else { l.u[k + 1] = Vector2.up; l.u[k + 2] = Vector2.one; l.u[k + 3] = Vector2.right; } }
            l.m = new Mesh { name = n, indexFormat = IndexFormat.UInt32 }; l.m.MarkDynamic(); l.m.vertices = l.v; l.m.colors32 = l.c; l.m.uv = l.u; l.m.triangles = l.t; l.m.bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f);
            var o = new GameObject(n); o.transform.SetParent(g.transform); o.AddComponent<MeshFilter>().sharedMesh = l.m; var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; return l;
        }
        static void Put(Layer l, P p) { if (l.n < l.a.Length) l.a[l.n++] = p; else l.a[Random.Range(0, l.a.Length)] = p; }
        public static Vector3 Rnd(float s) => new Vector3(Random.Range(-s, s), Random.Range(-s, s), Random.Range(-s, s));
        public void Sparks(Vector3 p, Vector3 dir, int n, uint hex, float speed = 7, float life = .45f) { var c = Mb.Hex(hex); for (int i = 0; i < n; i++) Put(glow, new P { p = p, v = dir * Random.Range(.2f, 1f) * speed + Rnd(speed * .45f), life = life * Random.Range(.4f, 1.2f), max = life, size = Random.Range(.03f, .06f), grav = 16, drag = 1, c = c, line = true }); }
        public void Puff(Vector3 p, Vector3 v, int n, uint hex, float size, float life, float alpha = .5f, float spread = 1) { var c = Mb.Hex(hex); c.a = (byte)(alpha * 255); for (int i = 0; i < n; i++) Put(smoke, new P { p = p + Rnd(size * .5f), v = v + Rnd(spread), life = life * Random.Range(.6f, 1.2f), max = life * 1.2f, size = size * Random.Range(.6f, 1.2f), grav = -.8f, drag = 2.2f, grow = size * 1.2f, c = c }); }
        public void Ember(Vector3 p, Vector3 v, uint hex, float size, float life, float grav = 0) => Put(glow, new P { p = p, v = v, life = life, max = life, size = size, grav = grav, drag = .5f, c = Mb.Hex(hex) });
        /// <summary>A line of light for this frame only.</summary>
        public void Line(Vector3 a, Vector3 b, float w, Color32 c) { if (extra >= ExtraMax) return; Vector3 d = (b - a).normalized, s = new Vector3(-d.y, d.x) * w * .5f; int k = extra++ * 4; ex[k] = a - s; ex[k + 1] = a + s; ex[k + 2] = b + s; ex[k + 3] = b - s; ec[k] = ec[k + 1] = ec[k + 2] = ec[k + 3] = c; }
        public void Dot(Vector3 p, float r, Color32 c) => Line(p - Vector3.right * r, p + Vector3.right * r, r * 2, c);
        void LateUpdate()
        {
            float dt = Time.deltaTime; if (Rain > 0) DoRain(dt); Step(glow, dt, true); Step(smoke, dt, false); extra = 0;
        }
        void DoRain(float dt)
        {
            var f = Pixels.I.Focus; float w = Pixels.I.View * Pixels.I.Aspect * .5f + 3, h = Pixels.I.View * .5f + 2; var c = new Color32(120, 150, 215, (byte)(70 * Rain)); int n = (int)(rain.Length * Mathf.Clamp01(Rain));
            for (int i = 0; i < n; i++)
            {
                if (!rainInit) { rain[i] = new Vector3(f.x + Random.Range(-w, w), f.y + Random.Range(-h, h), Random.Range(-2f, 7f)); rs[i] = Random.Range(15f, 22f); }
                var p = rain[i]; p += new Vector3(-3.2f, -rs[i]) * dt; if (p.y < f.y - h) { p.y += 2 * h; p.x = f.x + Random.Range(-w, w); } if (p.x < f.x - w) p.x += 2 * w; if (p.x > f.x + w) p.x -= 2 * w; if (p.y > f.y + h) p.y -= 2 * h; rain[i] = p; Line(p, p + new Vector3(.075f, .47f), .034f, c);
            }
            rainInit = true;
        }
        void Step(Layer l, float dt, bool lines)
        {
            int q = 0;
            for (int i = 0; i < l.n; i++)
            {
                ref var p = ref l.a[i]; p.life -= dt; if (p.life <= 0) { l.a[i] = l.a[--l.n]; i--; continue; }
                p.v.y -= p.grav * dt; p.v *= Mathf.Max(0, 1 - p.drag * dt); p.p += p.v * dt; p.size += p.grow * dt; float k = Mathf.Clamp01(p.life / p.max); int o = q * 4; Vector3 a, b, d, e;
                if (p.line) { var t = p.v * .022f; var s = new Vector3(-p.v.y, p.v.x).normalized * p.size * .5f; a = p.p - t - s; b = p.p - t + s; d = p.p + t + s; e = p.p + t - s; } else { float r = p.size * (lines ? .5f * k + .2f : .5f); a = p.p + new Vector3(-r, -r); b = p.p + new Vector3(-r, r); d = p.p + new Vector3(r, r); e = p.p + new Vector3(r, -r); }
                l.v[o] = a; l.v[o + 1] = b; l.v[o + 2] = d; l.v[o + 3] = e; var c = p.c; c.a = (byte)(c.a * Mathf.Min(1, k * 1.6f)); l.c[o] = l.c[o + 1] = l.c[o + 2] = l.c[o + 3] = c; if (lines) { if (p.line) l.u[o] = l.u[o + 1] = l.u[o + 2] = l.u[o + 3] = Mid; else { l.u[o] = Vector2.zero; l.u[o + 1] = Vector2.up; l.u[o + 2] = Vector2.one; l.u[o + 3] = Vector2.right; } } q++;
            }
            if (lines) { System.Array.Copy(ex, 0, l.v, q * 4, extra * 4); System.Array.Copy(ec, 0, l.c, q * 4, extra * 4); for (int i = q * 4; i < (q + extra) * 4; i++) l.u[i] = Mid; q += extra; }
            l.m.SetIndices(l.t, 0, 0, MeshTopology.Triangles, 0, false); l.m.SetVertices(l.v, 0, q * 4); l.m.SetColors(l.c, 0, q * 4); l.m.SetUVs(0, l.u, 0, q * 4); l.m.SetIndices(l.t, 0, q * 6, MeshTopology.Triangles, 0, false); l.m.bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f);
        }
    }
}
