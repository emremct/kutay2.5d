using System.Collections.Generic;
using UnityEngine;

namespace Kutay
{
    public class GunDef
    {
        public string Id, Sound; public float Damage, Rate, Spread, Speed, Kick, Body, Len, Reach, Fore, Mass = 1.6f, Heavy = 12; public int Pellets = 1, Ammo; public bool TwoHands, Blast, Enemy; public uint Color = 0xffc36b; public System.Action<Mb> Draw;
        public static readonly GunDef Pistol = new GunDef { Id = "pistol", Sound = "pistol", Damage = 15, Rate = .19f, Spread = 1.2f, Speed = 46, Kick = 4.2f, Body = .35f, Len = .34f, Reach = .47f, Mass = 1.2f, Heavy = 26, Draw = m => { m.C(0x5b6785).Box(.13f, .045f, 0, .34f, .085f, .07f, .015f).C(0x272c42).Box(-.01f, -.05f, 0, .08f, .15f, .06f, .015f).C(0xff8f4a, 2.5f).Box(.16f, .05f, -.037f, .16f, .02f, .01f); } };
        public static readonly GunDef Smg = new GunDef { Id = "smg", Sound = "smg", Damage = 10, Rate = .078f, Spread = 4, Speed = 46, Kick = 2.6f, Body = .3f, Len = .52f, Reach = .34f, Fore = .28f, Mass = 1.9f, Heavy = 18, Ammo = 150, TwoHands = true, Color = 0x5cc8f2, Draw = m => { m.C(0x3d4560).Box(.12f, .04f, 0, .5f, .11f, .08f, .02f).C(0x171a29).Box(-.2f, .02f, 0, .16f, .06f, .05f).Box(0, -.06f, 0, .07f, .14f, .06f).Box(.17f, -.1f, 0, .07f, .2f, .05f).Cyl(new Vector3(.36f, .05f, 0), new Vector3(.52f, .05f, 0), .025f, .025f, 6).C(0x5cc8f2, 3).Box(.12f, .06f, -.042f, .3f, .022f, .01f); } };
        public static readonly GunDef Shotgun = new GunDef { Id = "shotgun", Sound = "shotgun", Damage = 11, Rate = .62f, Spread = 8.5f, Speed = 42, Kick = 13, Body = 5.4f, Len = .74f, Reach = .3f, Fore = .4f, Mass = 2.4f, Heavy = 34, Ammo = 18, Pellets = 8, TwoHands = true, Draw = m => { m.C(0x74422f).Box(-.22f, -.02f, 0, .26f, .1f, .07f, .02f).C(0x5b6785).Box(.02f, .04f, 0, .26f, .1f, .08f, .015f).Cyl(new Vector3(.1f, .06f, 0), new Vector3(.74f, .06f, 0), .032f, .032f, 6).C(0x8792ae).Cyl(new Vector3(.1f, .005f, 0), new Vector3(.62f, .005f, 0), .026f, .026f, 6).C(0xab6a45).Box(.4f, .0f, 0, .2f, .075f, .08f, .02f).C(0x171a29).Box(-.05f, -.05f, 0, .06f, .12f, .06f); } };
        public static readonly GunDef Rocket = new GunDef { Id = "rocket", Sound = "rocket", Damage = 95, Rate = .9f, Spread = .5f, Speed = 19, Kick = 14, Body = 3.6f, Len = .72f, Reach = .27f, Fore = .22f, Mass = 3.4f, Ammo = 6, Blast = true, TwoHands = true, Color = 0xff8f4a, Draw = m => { m.C(0x24552e).Cyl(new Vector3(-.42f, .1f, 0), new Vector3(.62f, .1f, 0), .085f, .085f, 8).C(0x4a8f3a).Cyl(new Vector3(.52f, .1f, 0), new Vector3(.72f, .1f, 0), .085f, .12f, 8).Cyl(new Vector3(-.42f, .1f, 0), new Vector3(-.56f, .1f, 0), .085f, .13f, 8).C(0x171a29).Box(0, -.03f, 0, .07f, .15f, .06f).Box(.22f, -.03f, 0, .07f, .14f, .06f).C(0xf0d040).Box(.3f, .1f, -.08f, .08f, .06f, .03f); } };
        public static readonly GunDef Bolt = new GunDef { Id = "bolt", Sound = "bolt", Damage = 7, Rate = .3f, Spread = 3, Speed = 13.5f, Kick = 3, Body = .1f, Len = .5f, Reach = .4f, Mass = 1.6f, Heavy = 55, Enemy = true, Color = 0xf2583e, Draw = m => { m.C(0x3d4560).Box(.12f, .02f, 0, .42f, .13f, .1f, .03f).C(0x8792ae).Cyl(new Vector3(.3f, .03f, 0), new Vector3(.5f, .03f, 0), .045f, .03f, 6).C(0xf2583e, 3).Box(.12f, .04f, -.052f, .24f, .035f, .01f); } };
        public static readonly GunDef BossGun = new GunDef { Id = "boss", Sound = "bolt", Damage = 5, Rate = .14f, Spread = 7, Speed = 14, Kick = 14, Body = .02f, Len = .72f, Reach = .42f, Mass = 14, Heavy = 80, Enemy = true, Color = 0xff74b0, Draw = m => { m.C(0x272c42).Box(.1f, 0, 0, .5f, .2f, .2f, .04f).C(0x8792ae); for (int i = 0; i < 4; i++) { float a = i * Mathf.PI / 2; var o = new Vector3(0, Mathf.Cos(a), Mathf.Sin(a)) * .055f; m.Cyl(new Vector3(.3f, 0, 0) + o, new Vector3(.72f, 0, 0) + o, .03f, .03f, 5); } m.C(0xff74b0, 3).Box(.1f, .06f, -.102f, .3f, .05f, .01f); } };
    }

    /// <summary>A gun is a rigid body pinned to the hand. The wrist motor turns it to the target; firing kicks it back and the arm has to catch it.</summary>
    public class Gun : MonoBehaviour
    {
        public GunDef D; public Rigidbody Rb; public Humanoid H; Transform skin; float next; Lamp glow; ConfigurableJoint j;
        public static Gun Give(Humanoid h, GunDef d)
        {
            if (h.Gun) { Destroy(h.Gun.gameObject); h.Gun = null; } var fore = h[Limb.ForeR]; if (!fore || fore.Off) return null; float s = h.S;
            var g = new GameObject("gun " + d.Id) { layer = fore.gameObject.layer }; g.transform.SetParent(h.transform); g.transform.position = fore.transform.TransformPoint(0, -.27f * s, 0); var u = g.AddComponent<Gun>(); u.D = d; u.H = h; h.Gun = u;
            var r = u.Rb = g.AddComponent<Rigidbody>(); r.mass = d.Mass; r.interpolation = RigidbodyInterpolation.Interpolate; r.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY; r.inertiaTensor = Vector3.one * .06f * s * s * d.Mass; r.centerOfMass = Vector3.zero; r.maxAngularVelocity = 60; r.solverIterations = 16; r.rotation = Quaternion.Euler(0, 0, h.Facing > 0 ? 0 : 180); g.transform.rotation = r.rotation; r.linearVelocity = fore.Rb.linearVelocity;
            var c = u.j = g.AddComponent<ConfigurableJoint>(); c.autoConfigureConnectedAnchor = false; c.connectedBody = fore.Rb; c.anchor = Vector3.zero; c.connectedAnchor = new Vector3(0, -.27f * s, 0); c.xMotion = c.yMotion = c.zMotion = ConfigurableJointMotion.Locked; c.enablePreprocessing = false;
            u.skin = new GameObject("skin").transform; u.skin.SetParent(g.transform, false); var m = new Mb().At(Vector3.zero, 0, 0, 0, s); d.Draw(m); m.Make("gun", u.skin, Mats.Actor); return u;
        }
        public Vector2 Muzzle => Rb.position + Rb.rotation * new Vector3(D.Len * H.S, .04f * H.S * H.Facing);
        public void Point(float angle, float mus) { float e = Mathf.DeltaAngle(Rb.rotation.eulerAngles.z, angle) * Mathf.Deg2Rad; Rb.AddTorque(0, 0, (1500 * e - 72 * Rb.angularVelocity.z) * mus, ForceMode.Acceleration); }
        public void Roll(float yaw) { if (skin) skin.localRotation = Quaternion.Euler(yaw, 0, 0); }
        public bool Ready => Time.time >= next;
        public bool Fire(Vector2 aim, bool byPlayer, float rate = 1)
        {
            if (!Ready || H.Muscle < .5f) return false; next = Time.time + D.Rate * rate; Vector2 mz = Muzzle, barrel = Rb.rotation * Vector3.right, dir = aim - mz; if (dir.magnitude < .7f) dir = aim - H.Chest; dir.Normalize(); if (Vector2.Angle(dir, barrel) > 28) dir = barrel;
            // a muzzle pushed through a wall must not shoot from the other side
            if (Physics.Linecast(H.Chest, mz, out var w, Mats.Solid, QueryTriggerInteraction.Ignore)) mz = (Vector2)w.point - dir * .08f;
            for (int i = 0; i < D.Pellets; i++) { float a = Random.Range(-D.Spread, D.Spread) * (D.Pellets > 1 ? 1 : .6f); Vector2 q = Quaternion.Euler(0, 0, a) * dir; Shots.Add(mz, q * D.Speed * (D.Pellets > 1 ? Random.Range(.85f, 1.1f) : 1), D, byPlayer); }
            Rb.AddForceAtPosition(-dir * D.Kick, mz, ForceMode.Impulse); Rb.AddTorque(0, 0, D.Kick * 1.6f * H.Facing, ForceMode.VelocityChange); H.Push(-dir * D.Body * (H.Grounded ? .3f : 1)); H.Kicked(D.Kick / 8);
            Lamps.Flash(mz + dir * .2f, D.Color, D.Enemy ? 2.5f : 5, D.Blast ? 7 : 5, .07f); Fx.I.Sparks(mz, dir, D.Enemy ? 3 : D.Pellets > 1 ? 14 : 6, D.Color, 9, .12f); Fx.I.Ember(mz + dir * .12f, Vector3.zero, 0xffecb0, D.Pellets > 1 || D.Blast ? .5f : .3f, .05f); if (D.Pellets > 1 || D.Blast) Fx.I.Puff(mz, dir * 2, 4, 0x5b6785, .16f, .5f, .4f, .6f);
            if (!D.Enemy && !D.Blast) Casings.Drop(Rb.position, new Vector2(-H.Facing * 1.5f, 3.5f) + H.Vel, D.Pellets > 1); Snd.Play(D.Sound, mz, D.Enemy ? .5f : .8f, Random.Range(.94f, 1.06f)); return true;
        }
        public void Drop() { if (j) Destroy(j); gameObject.layer = Mats.LDebris; transform.SetParent(null); gameObject.AddComponent<BoxCollider>().size = new Vector3(D.Len * H.S, .1f * H.S, .08f * H.S); Rb.constraints = RigidbodyConstraints.FreezePositionZ; Rb.AddForce(new Vector3(Random.Range(-2, 2), 3), ForceMode.VelocityChange); Rb.AddTorque(Fx.Rnd(9), ForceMode.VelocityChange); Destroy(gameObject, 9); enabled = false; }
    }

    /// <summary>Everything that flies: stepped by hand with rays so that nothing passes through a wall.</summary>
    public class Shots : MonoBehaviour
    {
        struct S { public Vector2 p, v, old; public GunDef d; public bool mine; public float life; public Lamp l; } static readonly List<S> all = new List<S>();
        public static void Create() { all.Clear(); new GameObject("Shots").AddComponent<Shots>(); }
        public static void Clear() { foreach (var s in all) if (s.l != null) Lamps.Remove(s.l); all.Clear(); }
        public static int Hostile { get { int n = 0; foreach (var s in all) if (!s.mine) n++; return n; } }
        public static void Add(Vector2 p, Vector2 v, GunDef d, bool mine) { var s = new S { p = p, old = p, v = v, d = d, mine = mine, life = d.Speed > 30 ? .8f : 4 }; if (d.Speed < 30) s.l = Lamps.Add(p, d.Color, d.Blast ? 3 : 1.6f, d.Blast ? 5 : 2.8f); all.Add(s); }
        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            for (int i = all.Count - 1; i >= 0; i--)
            {
                var s = all[i]; s.life -= dt; Vector2 q = s.p + s.v * dt; int mask = Mats.Solid | (1 << (s.mine ? Mats.LEnemy : Mats.LPlayer)); bool hit = s.mine || s.d.Blast ? Physics.Raycast(s.p, s.v, out var h, s.v.magnitude * dt, mask, QueryTriggerInteraction.Ignore) : Physics.SphereCast(s.p, .05f, s.v, out h, s.v.magnitude * dt, mask, QueryTriggerInteraction.Ignore);
                if (hit || s.life <= 0) { if (s.l != null) Lamps.Remove(s.l); all.RemoveAt(i); if (hit || s.d.Blast) Land(s, hit ? h : default, hit ? (Vector2)h.point : s.p, hit); continue; }
                s.old = s.p; s.p = q; if (s.l != null) s.l.P = (Vector3)q + Vector3.back * .3f; if (s.d.Blast && Random.value < .5f) Fx.I.Puff(q - s.v.normalized * .2f, Vector3.zero, 1, 0x5b6785, .16f, .7f, .5f, .4f); all[i] = s;
            }
        }
        static void Land(S s, RaycastHit h, Vector2 at, bool solid)
        {
            Vector2 dir = s.v.normalized; if (s.d.Blast) { Boom.At(at - dir * .1f, 3.3f, s.d.Damage, 15, s.mine); return; }
            var t = Find(h.collider); var hit = new Hit { Point = h.point, Dir = dir, Damage = s.d.Damage, Impulse = s.d.Heavy, ByPlayer = s.mine, Col = h.collider }; if (t != null) t.Take(hit); else if (h.rigidbody && !h.rigidbody.isKinematic) h.rigidbody.AddForceAtPosition(dir * s.d.Heavy, h.point, ForceMode.Impulse);
            bool flesh = h.collider.gameObject.layer == Mats.LPlayer; Vector3 n = Vector3.Reflect(dir, h.normal); Fx.I.Sparks(h.point, (n + h.normal) * .5f, s.d.Pellets > 1 ? 3 : 6, flesh ? 0xc7303a : s.d.Color, 7, .28f); if (s.d.Pellets == 1 || Random.value < .3f) Lamps.Flash(h.point + h.normal * .2f, s.d.Color, 1.6f, 2, .06f); if (t == null && Random.value < .5f) Fx.I.Puff(h.point, h.normal, 1, 0x3d4560, .14f, .4f, .5f, .4f); if (s.d.Pellets == 1 || Random.value < .3f) Snd.Play(flesh ? "hurt" : t != null ? "clank" : "tick", h.point, flesh ? .5f : .35f, Random.Range(.85f, 1.2f));
        }
        public static IHit Find(Collider c) { if (!c) return null; var t = c.GetComponent<IHit>(); if (t == null && c.attachedRigidbody) t = c.attachedRigidbody.GetComponent<IHit>(); return t; }
        void Update()
        {
            float k = Mathf.Clamp01((Time.time - Time.fixedTime) / Time.fixedDeltaTime);
            foreach (var s in all) { Vector3 p = Vector2.Lerp(s.old, s.p, k); Vector3 d = s.v.normalized; var c = Mb.Hex(s.d.Color); if (s.d.Blast) { Fx.I.Line(p - d * .22f, p + d * .16f, .13f, Mb.Hex(0xb8c2d8)); Fx.I.Line(p - d * .5f, p - d * .2f, .12f, c); } else if (s.d.Speed > 30) { Fx.I.Line(p - d * (s.d.Pellets > 1 ? .5f : .95f), p, .05f, c); } else { Fx.I.Line(p - d * .3f, p + d * .08f, .14f, c); Fx.I.Line(p - d * .16f, p + d * .04f, .07f, Color.white); } }
        }
    }

    /// <summary>Explosions push every rigid body in reach, each at its own distance.</summary>
    public static class Boom
    {
        static readonly Collider[] cols = new Collider[160]; static readonly HashSet<Rigidbody> done = new HashSet<Rigidbody>(); static readonly Dictionary<Humanoid, float> who = new Dictionary<Humanoid, float>();
        public static void At(Vector2 p, float r, float dmg, float speed, bool byPlayer)
        {
            int n = Physics.OverlapSphereNonAlloc(p, r * 1.25f, cols, ~0, QueryTriggerInteraction.Ignore); done.Clear(); who.Clear(); var later = new List<(IHit, Hit)>();
            for (int i = 0; i < n; i++)
            {
                var c = cols[i]; var rb = c.attachedRigidbody; if (rb && !done.Add(rb)) continue; Vector2 q = c.bounds.center; float d = Vector2.Distance(p, c.bounds.ClosestPoint(p)); float k = Mathf.Clamp01(1.15f - d / (r * 1.1f)); if (k <= 0) continue; if (Physics.Linecast(p, q, out var b, 1 << Mats.LWorld, QueryTriggerInteraction.Ignore) && b.collider != c && d > .9f) k *= .25f;
                var dir = (q - p).normalized; dir.y += .45f; dir.Normalize(); var part = c.GetComponent<Part>(); if (rb && !rb.isKinematic) { float v = speed * k * Mathf.Clamp(30 / rb.mass, .15f, 1); if (part && part.H) v = speed * k * .5f / part.H.S; rb.AddForce((Vector3)dir * v + (part ? Vector3.zero : Vector3.forward * Random.Range(-1f, 1f)), ForceMode.VelocityChange); if (!part) rb.AddTorque(Fx.Rnd(9) * k, ForceMode.VelocityChange); }
                var t = Shots.Find(c); if (t == null) continue; float dm = dmg * k; if (part && part.H) { who.TryGetValue(part.H, out float was); if (dm <= was * 1.01f) continue; who[part.H] = dm; dm -= was; } later.Add((t, new Hit { Point = q, Dir = dir, Damage = dm, Impulse = 0, ByPlayer = byPlayer, Blast = true, Col = c }));
            }
            foreach (var (t, h) in later) if (t as Object) t.Take(h);
            Vector3 o = p; Lamps.Flash(o + Vector3.back * .5f, 0xff8f4a, 9, r * 3.4f, .42f); Fx.I.Ember(o, Vector3.zero, 0xffecb0, r * .9f, .09f); Fx.I.Sparks(o, Vector3.up * .5f, 34, 0xffc36b, 13, .7f); Fx.I.Sparks(o, Vector3.zero, 16, 0xf2583e, 9, .9f); Fx.I.Puff(o, Vector3.up * 1.2f, 9, 0xf2583e, r * .28f, .35f, .9f, 4); Fx.I.Puff(o, Vector3.up * 1.6f, 12, 0x272c42, r * .3f, 1.3f, .75f, 3); Pixels.I.Shake(.55f * Mathf.Clamp01(1.4f - Vector2.Distance(p, Pixels.I.Focus) / 14)); Snd.Play("boom", o, 1, Random.Range(.9f, 1.1f));
        }
    }

    /// <summary>Loose pieces. The oldest ones shrink away so the physics never has too much to do.</summary>
    public class Debris : MonoBehaviour
    {
        static readonly List<Debris> all = new List<Debris>(); public Rigidbody Rb; float life; Vector3 size; bool still;
        public static void Clear() => all.Clear();
        public static Debris Spawn(Mb m, Vector3 p, Quaternion q, Vector3 v, float mass, float life = 7, Vector3? box = null)
        {
            var g = m.Make("piece", null, Mats.World); g.layer = Mats.LDebris; g.transform.SetPositionAndRotation(p, q); var c = g.AddComponent<BoxCollider>(); var b = g.GetComponent<MeshFilter>().sharedMesh.bounds; c.center = b.center; c.size = box ?? b.size * .9f; c.sharedMaterial = Mats.Grip; var r = g.AddComponent<Rigidbody>(); r.mass = mass; r.linearVelocity = v; r.angularVelocity = Fx.Rnd(11); r.interpolation = RigidbodyInterpolation.Interpolate;
            return Adopt(g, r, life);
        }
        public static Debris Adopt(GameObject g, Rigidbody r, float life) { var d = g.AddComponent<Debris>(); d.Rb = r; d.life = life + Random.value * 2; d.size = g.transform.localScale; all.Add(d); if (all.Count > 70) { for (int i = 0; i < all.Count - 70; i++) all[i].life = Mathf.Min(all[i].life, .3f); } return d; }
        void Update() { life -= Time.deltaTime; if (transform.position.y < Level.KillY - 4) life = 0; if (life < .3f) transform.localScale = size * Mathf.Clamp01(life / .3f); if (life <= 0) Destroy(gameObject); }
        void OnDestroy() { all.Remove(this); var f = GetComponent<MeshFilter>(); if (f && f.sharedMesh && f.sharedMesh.name == "piece") Destroy(f.sharedMesh); }
        /// <summary>Breaks a box into boards and chips.</summary>
        public static void Shatter(Vector3 p, Vector3 size, Quaternion rot, Vector3 v, uint a, uint b, int n)
        {
            for (int i = 0; i < n; i++) { bool plank = i % 2 == 0; var s = plank ? new Vector3(size.x * Random.Range(.5f, .95f), size.y * .16f, size.z * .22f) : new Vector3(size.x, size.y, size.z) * Random.Range(.14f, .26f); var m = new Mb().C(i % 3 == 0 ? b : a).Box(Vector3.zero, s, .01f); Spawn(m, p + rot * Vector3.Scale(Fx.Rnd(.35f), size), rot * Quaternion.Euler(0, Random.Range(-30, 30), Random.Range(0, 180)), v + Fx.Rnd(3.4f) + Vector3.up * 2, 1.5f, 4 + Random.value * 3); }
        }
    }

    /// <summary>Real brass: 30 tiny rigid bodies that are used over and over.</summary>
    public static class Casings
    {
        static readonly Rigidbody[] r = new Rigidbody[30]; static int n; static Mesh small, red;
        public static void Create() { small = new Mb().C(0xf0d040, .3f).Box(0, 0, 0, .07f, .035f, .035f).Build(); red = new Mb().C(0xc7303a, .2f).Box(.02f, 0, 0, .09f, .05f, .05f).C(0xf0d040).Box(-.04f, 0, 0, .03f, .052f, .052f).Build(); for (int i = 0; i < r.Length; i++) { var g = new GameObject("casing") { layer = Mats.LDebris }; g.AddComponent<MeshFilter>(); var m = g.AddComponent<MeshRenderer>(); m.sharedMaterial = Mats.World; m.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; g.AddComponent<BoxCollider>().size = new Vector3(.07f, .04f, .04f); g.GetComponent<BoxCollider>().sharedMaterial = Mats.Bounce; r[i] = g.AddComponent<Rigidbody>(); r[i].mass = .05f; r[i].interpolation = RigidbodyInterpolation.Interpolate; g.SetActive(false); } n = 0; }
        public static void Drop(Vector2 p, Vector2 v, bool shell) { var b = r[n = (n + 1) % r.Length]; if (!b) return; b.gameObject.SetActive(true); b.GetComponent<MeshFilter>().sharedMesh = shell ? red : small; b.transform.SetPositionAndRotation((Vector3)p + Vector3.back * .12f, Random.rotation); b.position = b.transform.position; b.linearVelocity = (Vector3)(v + Random.insideUnitCircle * .8f) + Vector3.back * Random.Range(.2f, 1.2f); b.angularVelocity = Fx.Rnd(20); }
    }
}
