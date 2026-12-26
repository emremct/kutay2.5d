using System.Collections.Generic;
using UnityEngine;

namespace Kutay
{
    /// <summary>Everything behind the roofs: three rows of towers, a bridge, the Galata Tower, flying ferries and cars.</summary>
    public class City : MonoBehaviour
    {
        class Fly { public Transform t; public float v, y, z, bob; } readonly List<Fly> fly = new List<Fly>();
        public static void Build(Transform root)
        {
            var g = new GameObject("City"); g.transform.SetParent(root); var c = g.AddComponent<City>(); var rn = new System.Random(2087); float R(float a, float b) => a + (float)rn.NextDouble() * (b - a);
            uint[] wall = { 0x231a4a, 0x14234f, 0x2a0d30, 0x161233, 0x0f3b42, 0x35246b }; float[] zs = { 17, 38, 72, 125 };
            for (int row = 0; row < 4; row++)
            {
                float z = zs[row], x = -40 - z * .5f, end = 275 + z * .5f; Mb m = null; int n = 0, part = 0;
                while (x < end)
                {
                    m ??= new Mb(); float w = R(5, 10) * (1 + row * .45f), gap = row == 0 ? R(2, 11) : R(-.6f, 3f), h = row == 0 ? R(-10, -1.5f) : row == 1 ? R(-5, 5.5f) : row == 2 ? R(-3, 12) : R(0, 30) , d = R(5, 9), lit = R(.05f, .2f), zz = z + R(-3, 5); uint k = wall[rn.Next(wall.Length)]; m.C(Mb.Hex(k)); Paint(m, new Vector3(x + w / 2, h - 40, zz), new Vector3(w, 80, d), k, (float)rn.NextDouble(), lit);
                    if (rn.NextDouble() < .55) { float w2 = w * R(.35f, .7f), h2 = R(2, 7 + row * 3); Paint(m, new Vector3(x + w / 2 + R(-1, 1), h + h2 / 2, zz), new Vector3(w2, h2, d * .7f), k, (float)rn.NextDouble(), lit); h += h2; } if (rn.NextDouble() < .5) Paint(m, new Vector3(x + w / 2, h + 1.6f + row, zz), new Vector3(.14f + row * .09f, 3.2f + row * 2, .2f), 0x272c42, 0, 0);
                    x += w + gap; if (++n % 26 == 0) { m.Make("row " + row + "." + part++, g.transform, Mats.City, false); m = null; }
                }
                if (m != null) m.Make("row " + row + "." + part, g.transform, Mats.City, false);
            }
            // glowing roof lines and far signs
            var gl = new Mb(); uint[] nc = { 0xe8388a, 0x5cc8f2, 0xff8f4a, 0x2fc49c, 0x9560d0 }; for (int i = 0; i < 60; i++) { float z = R(30, 80); bool flat = rn.NextDouble() < .5; gl.C(nc[rn.Next(5)], R(.8f, 1.7f)).Box(R(-40, 290), R(-6, 4), z, flat ? R(2, 5) : .28f, flat ? .2f : R(2, 5), .2f); } gl.Make("far neon", g.transform, Mats.World, false);
            string[] far = { "KAHVE", "OTEL", "24 SAAT", "BALIK", "SİNEMA", "RADYO", "ÇORBA", "HAMAM" }; for (int i = 0; i < far.Length; i++) Neon.Word(far[i], new Vector3(24 + i * 29, 1 + i * 37 % 4, 36 + i % 3 * 5), 1.7f, nc[i % 5], 1.3f, 0, i % 3 == 0 ? .12f : 0);
            Galata(g.transform, 47, 62, 1.25f); Galata(g.transform, 228, 58, 1.35f); Bridge(g.transform, 96, 215, 112);
            for (int i = 0; i < 4; i++) c.fly.Add(new Fly { t = Ferry(g.transform), v = i % 2 == 0 ? 1.7f : -1.3f, y = 7 + i * 2.6f, z = 34 + i * 12, bob = i }); c.fly[0].t.position = new Vector3(12, 8, 34); c.fly[1].t.position = new Vector3(75, 10, 46); c.fly[2].t.position = new Vector3(140, 12, 58); c.fly[3].t.position = new Vector3(215, 15, 70);
            for (int i = 0; i < 34; i++) { bool r = i % 2 == 0; var t = new Mb().C(0x272c42).Box(0, 0, 0, 1.5f, .4f, .7f, .1f).C(r ? 0xffecb0u : 0xf2583eu, 4).Box(.76f, 0, 0, .06f, .2f, .6f).C(r ? 0xf2583eu : 0xffecb0u, 3).Box(-.76f, 0, 0, .06f, .2f, .6f).C(i % 3 == 0 ? 0xf0d040u : 0x5cc8f2u, 2).Box(0, -.22f, 0, 1, .06f, .5f).Make("car", g.transform, Mats.World, false).transform; int lane = i % 4; t.position = new Vector3(R(-30, 280), 0, 0); c.fly.Add(new Fly { t = t, v = (lane % 2 == 0 ? 1 : -1) * R(7, 12), y = 1.5f + lane * 1.7f, z = 24 + lane * 7, bob = i }); }
        }
        static void Paint(Mb m, Vector3 c, Vector3 s, uint hex, float seed, float lit) { m.C(hex, seed, lit); m.Box(c, s); }
        static void Galata(Transform r, float x, float z, float s)
        {
            var m = new Mb(); m.At(new Vector3(x, -14, z), 0, 0, 0, s); m.C(0x3d4560).Cyl(new Vector3(0, 0, 0), new Vector3(0, 17, 0), 3.4f, 3.1f, 14).C(0x5b6785).Cyl(new Vector3(0, 17, 0), new Vector3(0, 17.8f, 0), 3.7f, 3.7f, 14).C(0x3d4560).Cyl(new Vector3(0, 17.8f, 0), new Vector3(0, 21, 0), 2.7f, 2.6f, 14).C(0x5b6785).Cyl(new Vector3(0, 21, 0), new Vector3(0, 21.6f, 0), 3.3f, 3.3f, 14).C(0x35246b).Cyl(new Vector3(0, 21.6f, 0), new Vector3(0, 28, 0), 3, 0, 14).C(0xf0d040, 2).Cyl(new Vector3(0, 28, 0), new Vector3(0, 29.4f, 0), .12f, .05f, 5); m.C(0xffc36b, 1.8f); for (int i = 0; i < 10; i++) { float a = i * Mathf.PI / 5; var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); for (int k = 0; k < 2; k++) { m.Box(d * (k == 0 ? 2.75f : 3.2f) + Vector3.up * (k == 0 ? 19.3f : 13.4f), new Vector3(.5f, 1.4f, .5f)); } } m.C(0xff8f4a, 1.4f).Cyl(new Vector3(0, 17.2f, 0), new Vector3(0, 17.4f, 0), 3.8f, 3.8f, 14, false); m.Make("Galata", r, Mats.World, false);
        }
        static void Bridge(Transform r, float x0, float x1, float z)
        {
            var m = new Mb(); float w = x1 - x0; m.C(0x272c42).Box((x0 + x1) / 2, 2, z, w + 60, 1.1f, 4); foreach (float x in new[] { x0, x1 }) { m.C(0x3d4560).Box(x, 8, z - 1.6f, 1.5f, 44, 1.2f).Box(x, 8, z + 1.6f, 1.5f, 44, 1.2f).C(0xf2583e, 4).Ball(new Vector3(x, 30.6f, z), .5f, 6, 4); for (int i = 0; i < 4; i++) m.C(0x9560d0, 1.6f).Box(x, 8 + i * 6.5f, z - 2.3f, 1.6f, .35f, .2f); }
            const int N = 34; for (int i = 0; i < N; i++) { float a = i / (float)N, b = (i + 1f) / N; float Y(float t) => 4 + 25 * Mathf.Pow(2 * t - 1, 2); var p = new Vector3(x0 + w * a, Y(a), z - 1.8f); var q = new Vector3(x0 + w * b, Y(b), z - 1.8f); m.C(0x5b6785).Cyl(p, q, .16f, .16f, 4, false).C(i % 2 == 0 ? 0xe8388au : 0x5cc8f2u, 2.6f).Box(p, Vector3.one * .5f).C(0x3d4560).Box(p.x, (p.y + 2) / 2, p.z, .12f, p.y - 2, .12f).C(0xffecb0, 2.2f).Box(p.x, 3, z - 2.2f, .3f, .3f, .3f); } m.Make("bridge", r, Mats.World, false);
        }
        static Transform Ferry(Transform r)
        {
            var m = new Mb(); m.C(0xf4f6ff, .1f).Slab(-1.3f, 1.3f, new Vector2(-5.2f, 0), new Vector2(5.6f, 0), new Vector2(6.6f, 1.3f), new Vector2(-5.6f, 1.3f)).C(0x8c1f30).Box(.2f, .1f, 0, 10.6f, .35f, 2.7f).C(0xb8c2d8).Box(-.3f, 1.9f, 0, 8.6f, 1.2f, 2.3f, .1f).Box(-.6f, 2.95f, 0, 6, .9f, 2, .1f).C(0xffc36b, 2); for (int i = 0; i < 10; i++) m.Box(-4 + i * .82f, 1.95f, -1.17f, .5f, .5f, .05f); for (int i = 0; i < 7; i++) m.Box(-3 + i * .82f, 3, -1.02f, .45f, .4f, .05f); m.C(0xf0d040).Cyl(new Vector3(-1, 3.3f, 0), new Vector3(-1.3f, 5.2f, 0), .5f, .45f, 9).C(0x171a29).Cyl(new Vector3(-1.23f, 4.7f, 0), new Vector3(-1.31f, 5.25f, 0), .5f, .47f, 9).C(0x5cc8f2, 3).Box(.2f, -.25f, -.8f, 8, .16f, .5f).Box(.2f, -.25f, .8f, 8, .16f, .5f).C(0xf2583e, 4).Ball(new Vector3(6.3f, 1.6f, 0), .16f, 5, 3); return m.Make("vapur", r, Mats.World, false).transform;
        }
        void Update() { float x = Pixels.I.Focus.x; foreach (var f in fly) { var p = f.t.position; p.x += f.v * Time.deltaTime; float w = 26 + f.z * .75f; if (Mathf.Abs(f.v) > 5) { if (p.x > x + w) p.x -= 2 * w; if (p.x < x - w) p.x += 2 * w; } p.y = f.y + Mathf.Sin(Time.time * .7f + f.bob * 2) * .35f; p.z = f.z; f.t.position = p; f.t.rotation = Quaternion.Euler(0, f.v < 0 ? 180 : 0, Mathf.Sin(Time.time * .5f + f.bob) * 1.5f); } }
    }
}
