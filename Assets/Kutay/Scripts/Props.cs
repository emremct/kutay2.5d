using System.Collections.Generic;
using UnityEngine;

namespace Kutay
{
    /// <summary>Wooden boxes and barrels: loose, heavy, breakable.</summary>
    public class Crate : MonoBehaviour, IHit
    {
        public Rigidbody Rb; float hp; Vector3 size; bool barrel, dead; string loot; float fuse = -1;
        static Crate Base(string n, Vector2 at, Mb m, Vector3 size, float mass, float hp)
        {
            var g = m.Make(n, Level.Root, Mats.World); g.layer = Mats.LProp; g.transform.position = at; var c = g.AddComponent<BoxCollider>(); c.size = size; c.sharedMaterial = Mats.Grip; var r = g.AddComponent<Rigidbody>(); r.mass = mass; r.interpolation = RigidbodyInterpolation.Interpolate; r.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY; r.maxDepenetrationVelocity = 4; var k = g.AddComponent<Crate>(); k.Rb = r; k.hp = hp; k.size = size; return k;
        }
        /// <summary>x, foot height, edge length.</summary>
        public static Crate Box(float x, float y, float s = 1, string loot = null)
        {
            var m = new Mb(); float h = s / 2, t = .09f * s; m.C(0x74422f).Box(0, 0, 0, s * .94f, s * .94f, s * .94f); m.C(0xab6a45); foreach (float z in new[] { -h, h }) { m.Box(0, h - t, z * .97f, s, t * 2, t).Box(0, -h + t, z * .97f, s, t * 2, t).Box(-h + t, 0, z * .97f, t * 2, s, t).Box(h - t, 0, z * .97f, t * 2, s, t); m.At(new Vector3(0, 0, z * .96f), 45).Box(0, 0, 0, s * 1.05f, t * 1.7f, t * .8f); m.Home(); } m.C(0xab6a45).Box(0, h - .02f, 0, s * .98f, .05f, s * .98f); if (loot != null) m.C(0x2fc49c, 2.2f).Box(0, 0, -h * 1.04f, s * .22f, s * .22f, .03f);
            var c = Base("crate", new Vector2(x, y + h), m, Vector3.one * s, 26 * s * s, 32 * s); c.loot = loot; return c;
        }
        public static Crate Barrel(float x, float y)
        {
            var m = new Mb(); m.C(0xc7303a).Cyl(new Vector3(0, -.5f, 0), new Vector3(0, .5f, 0), .34f, .34f, 12).C(0x8c1f30).Cyl(new Vector3(0, -.2f, 0), new Vector3(0, -.14f, 0), .36f, .36f, 12).Cyl(new Vector3(0, .16f, 0), new Vector3(0, .22f, 0), .36f, .36f, 12).C(0xf0d040, 1.6f).Box(0, .01f, -.345f, .2f, .2f, .03f).C(0x171a29).Box(0, .02f, -.365f, .05f, .1f, .02f).Box(0, -.05f, -.365f, .05f, .03f, .02f); var c = Base("barrel", new Vector2(x, y + .5f), m, new Vector3(.66f, 1, .66f), 24, 24); c.barrel = true; return c;
        }
        void FixedUpdate() { if (fuse >= 0) { fuse -= Time.fixedDeltaTime; Fx.I.Sparks(transform.position + Vector3.up * .5f, Vector3.up, 1, 0xffc36b, 5, .3f); if (fuse < 0) Break(Vector3.zero); } if (Rb.position.y < Level.KillY - 3) Destroy(gameObject); }
        public void Take(Hit h) { if (dead) return; if (h.Impulse > 0) Rb.AddForceAtPosition(h.Dir * h.Impulse, h.Point, ForceMode.Impulse); hp -= h.Damage; if (hp > 0) { if (barrel && hp < 12 && fuse < 0) fuse = 1.1f; return; } if (barrel && h.Blast && fuse < 0) { fuse = Random.Range(.06f, .2f); hp = 1e9f; return; } Break(h.Dir); }
        void Break(Vector3 dir)
        {
            if (dead) return; dead = true; Vector3 p = transform.position; Destroy(gameObject); GetComponent<Collider>().enabled = false; Game.Stats.Broken++;
            if (barrel) { Boom.At(p, 3.4f, 80, 15, true); for (int i = 0; i < 6; i++) Debris.Spawn(new Mb().C(i % 2 == 0 ? 0x8c1f30u : 0xc7303au).Box(0, 0, 0, Random.Range(.2f, .5f), .04f, .3f), p, Random.rotation, Fx.Rnd(6) + Vector3.up * 7, 2); return; }
            Debris.Shatter(p, size, transform.rotation, Rb.linearVelocity + dir * 3, 0x74422f, 0xab6a45, 9); Snd.Play("crate", p, .8f, Random.Range(.9f, 1.15f)); Fx.I.Puff(p, Vector3.zero, 4, 0x452830, .4f, .6f, .5f, 1.5f); if (loot != null) Pickup.Drop(p, loot);
        }
        void OnCollisionEnter(Collision c) { float i = c.relativeVelocity.magnitude; if (i > 2.5f && Time.timeSinceLevelLoad > 1.5f && Pixels.I.Sees(transform.position)) Snd.Play(barrel ? "clank" : "wood", c.GetContact(0).point, Mathf.Clamp01(i / 14), Random.Range(.8f, 1.1f)); if (i > 13 && !barrel) { hp -= i * 2; if (hp <= 0) Break(Vector3.zero); } }
    }

    /// <summary>Tea heals. The rest is ammunition or a new gun.</summary>
    public class Pickup : MonoBehaviour
    {
        string kind; float t; Lamp l; Transform art; Rigidbody rb; bool fixedPlace; GunDef gun;
        public static readonly Dictionary<string, GunDef> Guns = new Dictionary<string, GunDef> { { "smg", GunDef.Smg }, { "shotgun", GunDef.Shotgun }, { "rocket", GunDef.Rocket } };
        public static void Drop(Vector2 p, string kind) { var k = Make(p, kind); k.rb.linearVelocity = new Vector3(Random.Range(-1.5f, 1.5f), 5); }
        public static void Put(float x, float y, string kind) { var k = Make(new Vector2(x, y + .7f), kind); k.fixedPlace = true; k.rb.isKinematic = true; }
        static Pickup Make(Vector2 p, string kind)
        {
            var g = new GameObject("pickup " + kind) { layer = Mats.LNoPlayer }; g.transform.SetParent(Level.Root); g.transform.position = p; var k = g.AddComponent<Pickup>(); k.kind = kind; Guns.TryGetValue(kind, out k.gun); var m = new Mb(); uint c;
            if (kind == "tea") { c = 0xff8f4a; m.C(0xc7303a, .7f).Cyl(new Vector3(0, -.2f, 0), new Vector3(0, -.05f, 0), .1f, .075f, 9).Cyl(new Vector3(0, -.05f, 0), new Vector3(0, .1f, 0), .075f, .11f, 9).C(0xb4f0ff, .5f).Cyl(new Vector3(0, .1f, 0), new Vector3(0, .2f, 0), .11f, .13f, 9).C(0xf4f6ff, .3f).Cyl(new Vector3(0, -.25f, 0), new Vector3(0, -.21f, 0), .2f, .22f, 10).C(0xf0d040).Box(.16f, -.17f, 0, .16f, .02f, .03f); }
            else if (kind == "ammo") { c = 0x2fc49c; m.C(0x24552e).Box(0, 0, 0, .44f, .3f, .3f, .03f).C(0x2fc49c, 2).Box(0, .02f, -.155f, .3f, .06f, .01f).C(0x4a8f3a).Box(0, .16f, 0, .46f, .05f, .32f, .01f); } else { c = Guns[kind].Color; m.At(new Vector3(-.15f, 0, 0), 0, 0, 0, 1.25f); Guns[kind].Draw(m); }
            k.art = m.Make("art", g.transform, Mats.Actor).transform; var b = g.AddComponent<BoxCollider>(); b.size = Vector3.one * .45f; k.rb = g.AddComponent<Rigidbody>(); k.rb.mass = 2; k.rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation; k.l = Lamps.Add(p, c, 2.2f, 3); k.l.Follow = g.transform; k.l.Off = new Vector3(0, .2f, -.4f); return k;
        }
        void Update()
        {
            t += Time.deltaTime; art.localRotation = Quaternion.Euler(0, Mathf.Sin(t * 1.6f) * 50, 0); art.localPosition = new Vector3(0, .1f + Mathf.Sin(t * 2.6f) * .07f, 0); if (!fixedPlace && t > 22) Destroy(gameObject); if (kind == "tea" && Random.value < Time.deltaTime * 5) Fx.I.Puff(transform.position + Vector3.up * .35f, Vector3.up * .5f, 1, 0xb8c2d8, .1f, .7f, .35f, .1f); var p = Player.I; if (!p || p.Dead || t < .35f) return; float d = Vector2.Distance(p.Pos, transform.position); if (d > 1.15f) return; if (kind == "tea" && p.Hp >= 100) return;
            if (kind == "tea") { p.Heal(45); Snd.Play("tea", p.Chest, .8f); Game.Say(Lang.T("tea")); } else if (kind == "ammo") { bool any = false; foreach (var g in p.Guns) if (g.Ammo > 0) { p.Ammo[g.Id] = Mathf.Min(g.Ammo * 2, p.Ammo.GetValueOrDefault(g.Id) + Mathf.CeilToInt(g.Ammo * .4f)); any = true; } if (!any) p.Heal(5); Snd.Play("ammo", p.Chest, .7f); } else { p.Get(gun); Snd.Play("weapon", p.Chest, .9f); Game.Say(Lang.T("got_" + kind), 3.5f); } Fx.I.Sparks(transform.position, Vector3.up * .3f, 12, 0xffecb0, 4, .4f); Destroy(gameObject);
        }
        void OnDestroy() => Lamps.Remove(l);
    }

    /// <summary>A platform that goes back and forth. Everything standing on it is told how fast it moves.</summary>
    public class Mover : MonoBehaviour
    {
        public Vector2 A, B, Vel; public float Period = 6, Phase; Rigidbody rb;
        void Awake() => rb = GetComponent<Rigidbody>();
        void FixedUpdate() { float k = .5f - .5f * Mathf.Cos((Time.time / Period + Phase) * Mathf.PI * 2); Vector2 p = Vector2.Lerp(A, B, k); Vel = (p - (Vector2)rb.position) / Time.fixedDeltaTime; if (Vel.magnitude > 30) Vel = Vector2.zero; rb.MovePosition(p); }
    }

    /// <summary>A big fan. It pushes up everything that has mass.</summary>
    public class Fan : MonoBehaviour
    {
        public float H = 9, Up = 9, W = 2.2f; Transform blade; AudioSource s; readonly HashSet<Rigidbody> set = new HashSet<Rigidbody>(); static readonly Collider[] c = new Collider[60];
        public static void Make(float x, float y, float h, float up) { var g = new GameObject("fan"); g.transform.SetParent(Level.Root); g.transform.position = new Vector3(x, y, 0); var f = g.AddComponent<Fan>(); f.H = h; f.Up = up; f.blade = new GameObject("blades").transform; f.blade.SetParent(g.transform, false); f.blade.localPosition = Vector3.up * .06f; var m = new Mb().C(0x8792ae); for (int i = 0; i < 4; i++) { m.At(Vector3.zero, 0, i * 90, 18).Box(.5f, 0, 0, .95f, .04f, .3f); } m.Home().C(0x272c42).Cyl(new Vector3(0, -.08f, 0), new Vector3(0, .1f, 0), .14f, .1f, 8); m.Make("b", f.blade, Mats.World); Lamps.Add(new Vector3(x, y + .5f, -.6f), 0x5cc8f2, 2.4f, 4); f.s = Snd.Loop("fan", g.transform, .5f); }
        void FixedUpdate()
        {
            var p = transform.position; int n = Physics.OverlapBoxNonAlloc(p + Vector3.up * H / 2, new Vector3(W / 2, H / 2, 1.5f), c); set.Clear(); for (int i = 0; i < n; i++) { var r = c[i].attachedRigidbody; if (!r || r.isKinematic || !set.Add(r)) continue; float k = Mathf.Clamp01(1.3f - (r.position.y - p.y) / H); float want = Up * k; float a = Mathf.Clamp((want - r.linearVelocity.y) * 7, 0, 46); r.AddForce(-r.linearVelocity.x * .2f, a, 0, ForceMode.Acceleration); }
        }
        void Update() { blade.Rotate(0, 900 * Time.deltaTime, 0); if (Random.value < Time.deltaTime * 34 && Pixels.I.Sees(transform.position, .6f)) Fx.I.Ember(transform.position + new Vector3(Random.Range(-W, W) * .45f, .2f, Random.Range(-.6f, .6f)), Vector3.up * Random.Range(7f, 11f), 0x2f93d6, .05f, .8f); }
    }

    /// <summary>A checkpoint: a neon ring that turns green.</summary>
    public class Check : MonoBehaviour
    {
        public int Index; bool on; Material mt; Lamp l; public Vector2 At;
        public static Check Make(int i, float x, float y, bool on) { var g = new GameObject("checkpoint " + i); g.transform.SetParent(Level.Root); g.transform.position = new Vector3(x, y, 1.1f); var c = g.AddComponent<Check>(); c.Index = i; c.At = new Vector2(x, y); new Mb().C(0x272c42).Cyl(Vector3.zero, new Vector3(0, 1.6f, 0), .06f, .06f, 6).Box(0, .05f, 0, .5f, .1f, .5f, .03f).Make("pole", g.transform, Mats.World); c.mt = new Material(Mats.World); var m = new Mb().C(0xffffff, 1); for (int k = 0; k < 12; k++) { float a = k * Mathf.PI / 6; m.At(new Vector3(Mathf.Cos(a) * .32f, 1.95f + Mathf.Sin(a) * .32f, 0), a * Mathf.Rad2Deg).Box(0, 0, 0, .07f, .18f, .07f); } m.Make("ring", g.transform, Mats.Neon).AddComponent<Neon>().Set(on ? 0x2fc49cu : 0xe8388au, 2.6f); c.l = Lamps.Add(new Vector3(x, y + 1.9f, .4f), on ? 0x2fc49cu : 0xe8388au, 2.4f, 4); c.on = on; return c; }
        void Update() { var p = Player.I; if (on || !p || p.Dead || p.Pos.x < At.x - .3f || Mathf.Abs(p.Pos.y - At.y) > 5) return; on = true; Game.Reach(Index, At); GetComponentInChildren<Neon>().Set(0x2fc49c, 2.6f); l.C = ((Color)Mb.Hex(0x2fc49c)).linear * 3; Snd.Play("check", At, .8f); Fx.I.Sparks(transform.position + Vector3.up * 1.95f, Vector3.zero, 26, 0x8af5cc, 6, .7f); }
    }

    /// <summary>A glass tube with its own colour, buzz and breaking point.</summary>
    public class Neon : MonoBehaviour
    {
        MeshRenderer r; MaterialPropertyBlock b; public float Broken; float power, next; Lamp l; Color c; Color32[] cols;
        public void Set(uint hex, float glow) { r = GetComponent<MeshRenderer>(); var m = GetComponent<MeshFilter>().sharedMesh; var a = new Color32[m.vertexCount]; var h = Mb.Hex(hex); for (int i = 0; i < a.Length; i++) a[i] = h; m.colors32 = a; power = glow; b = new MaterialPropertyBlock(); Apply(glow); }
        public void Tie(Lamp lamp) => l = lamp;
        void Apply(float g) { b.SetFloat("_Glow", g); r.SetPropertyBlock(b); if (l != null) l.Power = g / Mathf.Max(.01f, power); }
        void Update() { if (Time.time < next) return; next = Time.time + Random.Range(.04f, .12f); if (Broken > 0) Apply(Random.value < Broken ? power * .15f : power); }
        /// <summary>Bends a word into neon. h = height of a letter in metres.</summary>
        public static Neon Word(string s, Vector3 p, float h, uint hex, float glow = 2.6f, float light = 3, float broken = 0, bool vertical = false, float ry = 0)
        {
            float u = h / 7; var m = new Mb(); m.C(hex, 1); float w = PixelFont.Width(s) * u, x = vertical ? 0 : -w / 2, y = vertical ? (s.Length - 1) * h * .72f : 0;
            foreach (char ch in s) { var g = PixelFont.Of(ch); if (g == null) { x += 4 * u; continue; } int gw = g[0].Length; float ox = vertical ? -gw * u / 2 : x; for (int j = 0; j < g.Length; j++) { int i = 0; while (i < gw) { if (g[j][i] != '#') { i++; continue; } int e = i; while (e < gw && g[j][e] == '#') e++; m.Box(ox + (i + e) * .5f * u, y + (9.5f - j) * u - u * 2, 0, (e - i) * u * 1.01f, u * 1.02f, u * .8f); i = e; } } if (vertical) y -= h * 1.44f; else x += (gw + 1) * u; }
            var o = m.Make("neon " + s, Level.Root, Mats.Neon, false); o.transform.position = p; o.transform.rotation = Quaternion.Euler(0, ry, 0); var n = o.AddComponent<Neon>(); n.Set(hex, glow); n.Broken = broken; if (light > 0) { n.l = Lamps.Add(p + new Vector3(0, h * .5f, -1.1f), hex, light, 3.5f + w * .5f); if (w > 5) Lamps.Add(p + new Vector3(-w * .33f, h * .5f, -1.1f), hex, light * .7f, 4); } return n;
        }
    }

    /// <summary>Washing on a line: small Verlet cloths. Walk through them.</summary>
    public class Laundry : MonoBehaviour
    {
        const int NX = 5, NY = 6; Vector3[] p, o; Vector3 a; float w, h; Mesh m; Vector3[] v, nn; float acc;
        public static void Line(float x0, float x1, float y, float z, uint[] cols)
        {
            new Mb().C(0x3d4560).Cyl(new Vector3(x0, y, z), new Vector3(x1, y, z), .015f, .015f, 4).Make("line", Level.Root, Mats.World); float x = x0 + .3f; for (int i = 0; i < cols.Length; i++) { float w = i % 3 == 1 ? .5f : .85f; if (x + w > x1) break; var g = new GameObject("washing"); g.transform.SetParent(Level.Root); g.AddComponent<Laundry>().Make(new Vector3(x, y, z), w, i % 3 == 1 ? 1.15f : i % 3 == 2 ? .7f : .95f, cols[i]); x += w + .22f; }
        }
        void Make(Vector3 a, float w, float h, uint hex)
        {
            this.a = a; this.w = w; this.h = h; int n = NX * NY; p = new Vector3[n]; o = new Vector3[n]; v = new Vector3[n * 2]; nn = new Vector3[n * 2]; var c = new Color32[n * 2]; var t = new List<int>(); for (int j = 0; j < NY; j++) for (int i = 0; i < NX; i++) { int k = j * NX + i; p[k] = o[k] = a + new Vector3(w * i / (NX - 1), -h * j / (NY - 1), 0); c[k] = c[k + n] = Mb.Hex(j == NY - 2 ? 0xb8c2d8 : hex); if (i < NX - 1 && j < NY - 1) { int q = k + 1, r = k + NX, s = r + 1; t.AddRange(new[] { k, q, s, k, s, r, n + k, n + s, n + q, n + k, n + r, n + s }); } }
            m = new Mesh(); m.MarkDynamic(); m.vertices = v; m.normals = nn; m.colors32 = c; m.uv = new Vector2[n * 2]; m.triangles = t.ToArray(); gameObject.AddComponent<MeshFilter>().sharedMesh = m; gameObject.AddComponent<MeshRenderer>().sharedMaterial = Mats.World;
        }
        void LateUpdate()
        {
            if (!Pixels.I.Sees(a, .3f)) return; acc = Mathf.Min(acc + Time.deltaTime, .05f); int n = NX * NY; float sx = w / (NX - 1), sy = h / (NY - 1);
            while (acc > .016f) { acc -= .016f; for (int i = NX; i < n; i++) { var d = (p[i] - o[i]) * .975f; o[i] = p[i]; float g = Mathf.PerlinNoise(Time.time * .9f + a.x + i * .03f, i * .05f); p[i] += d + new Vector3(-5 * g, -9, 9 * (g - .5f)) * .000256f; }
                if (Player.I) foreach (var b in Player.I.P) { Vector3 q = b.transform.position; float R = .24f; if (Mathf.Abs(q.x - a.x - w / 2) > w + .6f) continue; for (int i = NX; i < n; i++) { var e = p[i] - q; e.z += .02f; float l = e.magnitude; if (l < R) p[i] = q + e * (R / Mathf.Max(l, .01f)); } }
                for (int it = 0; it < 4; it++) for (int j = 0; j < NY; j++) for (int i = 0; i < NX; i++) { int k = j * NX + i; if (i < NX - 1) Pull(k, k + 1, sx, j == 0); if (j < NY - 1) Pull(k, k + NX, sy, j == 0); } }
            for (int j = 0; j < NY; j++) for (int i = 0; i < NX; i++) { int k = j * NX + i; v[k] = v[k + n] = p[k]; var dx = p[j * NX + Mathf.Min(i + 1, NX - 1)] - p[j * NX + Mathf.Max(i - 1, 0)]; var dy = p[Mathf.Min(j + 1, NY - 1) * NX + i] - p[Mathf.Max(j - 1, 0) * NX + i]; var r = Vector3.Cross(dx, dy).normalized; nn[k] = nn[k + n] = r.z > 0 ? -r : r; }
            m.vertices = v; m.normals = nn; m.RecalculateBounds();
        }
        void Pull(int i, int j, float rest, bool pin) { var d = p[j] - p[i]; float l = d.magnitude; if (l < 1e-5f) return; d *= (l - rest) / l; if (pin && j < NX) return; if (i < NX) p[j] -= d; else { p[i] += d * .5f; p[j] -= d * .5f; } }
        void OnDestroy() => Destroy(m);
    }

    /// <summary>Boncuk. Also physics.</summary>
    public class Cat : MonoBehaviour
    {
        public static Cat I; public Rigidbody Rb; Transform tail1, tail2, head, body; Transform[] leg = new Transform[4]; public bool Free; float t, hop, meow = 3, face = 1;
        public static Cat Make(Vector2 p)
        {
            const uint f = 0xff8f4a, w = 0xf6d2a6; var g = new GameObject("Boncuk") { layer = Mats.LDebris }; g.transform.position = p; var c = I = g.AddComponent<Cat>(); c.body = new GameObject("body").transform; c.body.SetParent(g.transform, false); Transform T(string n, Vector3 at, Transform par) { var q = new GameObject(n).transform; q.SetParent(par, false); q.localPosition = at; return q; }
            new Mb().C(f).Box(0, 0, 0, .42f, .2f, .2f, .06f).C(0xc7303a).Box(.19f, .06f, 0, .04f, .15f, .17f, .02f).C(0xf2583e).Box(-.05f, .09f, 0, .05f, .035f, .205f).Box(.06f, .09f, 0, .05f, .035f, .205f).C(w).Box(.03f, -.09f, 0, .3f, .04f, .14f, .01f).Make("b", c.body, Mats.Actor); c.head = T("head", new Vector3(.25f, .12f, 0), c.body); new Mb().C(f).Box(.03f, .05f, 0, .2f, .18f, .2f, .05f).Cyl(new Vector3(.0f, .12f, -.06f), new Vector3(0, .22f, -.07f), .05f, 0, 4).Cyl(new Vector3(.0f, .12f, .06f), new Vector3(0, .22f, .07f), .05f, 0, 4).C(w).Box(.13f, .015f, 0, .05f, .07f, .1f, .02f).C(0x94d354, 1.5f).Box(.135f, .075f, -.05f, .01f, .045f, .04f).Box(.135f, .075f, .05f, .01f, .045f, .04f).C(0x20131a).Box(.158f, .03f, 0, .01f, .02f, .03f).Make("h", c.head, Mats.Actor);
            for (int i = 0; i < 4; i++) { c.leg[i] = T("leg", new Vector3(i < 2 ? .15f : -.15f, -.06f, i % 2 == 0 ? -.06f : .06f), c.body); new Mb().C(f).Box(0, -.09f, 0, .06f, .17f, .06f, .015f).C(w).Box(.01f, -.165f, 0, .075f, .035f, .065f, .01f).Make("l", c.leg[i], Mats.Actor); } c.tail1 = T("tail", new Vector3(-.2f, .05f, 0), c.body); new Mb().C(f).Cyl(Vector3.zero, new Vector3(-.16f, .1f, 0), .03f, .028f, 5).Make("t", c.tail1, Mats.Actor); c.tail2 = T("tail2", new Vector3(-.16f, .1f, 0), c.tail1); new Mb().C(f).Cyl(Vector3.zero, new Vector3(-.03f, .17f, 0), .028f, .024f, 5).C(w).Ball(new Vector3(-.03f, .18f, 0), .03f, 5, 3).Make("t", c.tail2, Mats.Actor);
            var b = g.AddComponent<BoxCollider>(); b.size = new Vector3(.45f, .4f, .2f); b.center = new Vector3(0, -.04f, 0); b.sharedMaterial = Mats.Grip; c.Rb = g.AddComponent<Rigidbody>(); c.Rb.mass = 4; c.Rb.interpolation = RigidbodyInterpolation.Interpolate; c.Rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY; c.Rb.centerOfMass = new Vector3(0, -.2f, 0); return c;
        }
        void Update()
        {
            t += Time.deltaTime; meow -= Time.deltaTime; if (meow < 0 && Pixels.I.Sees(transform.position)) { meow = Random.Range(3.5f, 7); Snd.Play("meow", transform.position, Free ? .7f : .4f, Random.Range(.95f, 1.1f)); } var pl = Player.I; float dx = pl ? pl.Pos.x - transform.position.x : 1; if (Mathf.Abs(dx) > .3f) face = Mathf.Sign(dx); body.localRotation = Quaternion.Slerp(body.localRotation, Quaternion.Euler(0, face > 0 ? 0 : 180, 0), Time.deltaTime * 9); float v = Rb.linearVelocity.x; tail1.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 2.4f) * 14 - v * 4 * face); tail2.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 2.4f - .9f) * 26); head.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 1.1f) * 5); for (int i = 0; i < 4; i++) leg[i].localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 17 + (i is 0 or 3 ? 0 : Mathf.PI)) * 36 * Mathf.Clamp01(Mathf.Abs(v) / 2));
            if (!Free || !pl) return; hop -= Time.deltaTime; bool ground = Physics.Raycast(transform.position, Vector3.down, .32f, Mats.Solid); if (ground) { float want = Mathf.Abs(dx) > 1.1f ? Mathf.Sign(dx) * 4.5f : 0; Rb.linearVelocity = new Vector3(Mathf.Lerp(v, want, Time.deltaTime * 7), Rb.linearVelocity.y, 0); if (hop < 0) { hop = Random.Range(.7f, 1.5f); Rb.linearVelocity += Vector3.up * (Mathf.Abs(dx) < 1.4f ? 3.6f : 5); } } float a = Mathf.DeltaAngle(0, Rb.rotation.eulerAngles.z); Rb.AddTorque(0, 0, (-a * .06f - Rb.angularVelocity.z * .25f), ForceMode.VelocityChange);
        }
    }
}
