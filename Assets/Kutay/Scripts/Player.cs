using System.Collections.Generic;
using UnityEngine;

namespace Kutay
{
    /// <summary>Kutay.</summary>
    public class Player : Humanoid
    {
        public static Player I; public float Hp = 100, Focus = 1; public readonly List<GunDef> Guns = new List<GunDef>(); public readonly Dictionary<string, int> Ammo = new Dictionary<string, int>(); public int Cur; Scarf scarf; float safe, regen, hurtSound; public bool Slowing; Lamp lamp; public float DeadT; string lastHit = "";
        public static Player Spawn(Vector2 feet, List<GunDef> guns, Dictionary<string, int> ammo, int cur)
        {
            var g = new GameObject("Kutay"); I = g.AddComponent<Player>(); I.S = 1; I.Mass = 70; I.CanClimb = true; I.Build(feet, Mats.LPlayer, Mats.Actor); Physics.IgnoreLayerCollision(Mats.LPlayer, Mats.LPlayer, true);
            if (guns != null) { I.Guns.AddRange(guns); foreach (var a in ammo) I.Ammo[a.Key] = a.Value; } else I.Guns.Add(GunDef.Pistol); I.Cur = Mathf.Clamp(cur, 0, I.Guns.Count - 1); I.Aim = feet + new Vector2(5, 1.3f); Gun.Give(I, I.Guns[I.Cur]); I.safe = 1.2f;
            I.scarf = Scarf.Tie(I[Limb.Torso].transform, new Vector3(-.09f, .47f, 0), 11, .115f, .17f, 0xc7303a, 0x8c1f30); I.lamp = Lamps.Add(feet, 0xffd9a0, .95f, 4.2f); I.lamp.Follow = I[Limb.Torso].transform; I.lamp.Off = new Vector3(0, .9f, -1.6f); return I;
        }
        protected override void Dress(Part p, Transform t)
        {
            const uint coat = 0xf0d040, coat2 = 0xb58a2a, jean = 0x2f93d6, jean2 = 0x2560a8, skin = 0xdc9f70, hair = 0x20131a, dark = 0x171a29, white = 0xf4f6ff; var m = new Mb(); float side = p.Id is Limb.ArmR or Limb.ForeR or Limb.ThighR or Limb.ShinR or Limb.FootR ? -1 : 1; bool far = side > 0; void Z(float z) => m.At(new Vector3(0, 0, z * side));
            switch (p.Id)
            {
                case Limb.Pelvis: m.C(jean).Box(0, -.02f, 0, .23f, .18f, .3f, .05f).C(coat).Box(0, .07f, 0, .28f, .12f, .36f, .04f).C(coat2).Box(-.01f, .012f, 0, .285f, .025f, .365f); break;
                case Limb.Torso:
                    m.C(coat).Box(0, .13f, 0, .27f, .28f, .35f, .06f).Box(.005f, .33f, 0, .3f, .22f, .4f, .08f).C(coat2).Box(.145f, .2f, 0, .02f, .38f, .03f).Box(.13f, .12f, -.1f, .03f, .07f, .1f).C(coat2).Box(-.12f, .43f, 0, .14f, .12f, .3f, .05f);
                    m.C(0x272c42).Box(-.2f, .24f, 0, .15f, .34f, .28f, .05f).C(0x3d4560).Box(-.22f, .33f, 0, .13f, .12f, .24f, .03f).C(0x2fc49c, 3.2f).Box(-.283f, .2f, -.04f, .012f, .06f, .05f).Box(-.2f, .2f, -.146f, .05f, .06f, .012f); m.C(0xc7303a).Cyl(new Vector3(0, .43f, 0), new Vector3(0, .53f, 0), .135f, .12f, 8); break;
                case Limb.Head:
                    m.C(skin).Cyl(new Vector3(-.01f, -.02f, 0), new Vector3(-.01f, .06f, 0), .065f, .065f, 6).Box(.01f, .165f, 0, .27f, .25f, .26f, .07f).Box(.155f, .14f, 0, .05f, .06f, .05f, .015f).Box(-.03f, .15f, -.135f, .06f, .07f, .03f, .01f);
                    m.C(hair).Box(-.02f, .285f, 0, .31f, .1f, .29f, .04f).Box(-.115f, .2f, 0, .1f, .2f, .28f, .04f).Box(.12f, .315f, 0, .1f, .07f, .24f, .03f); m.At(new Vector3(.12f, .35f, -.05f), -28).Box(0, 0, 0, .16f, .06f, .09f, .02f); m.At(new Vector3(.02f, .37f, .04f), -14).Box(0, 0, 0, .17f, .07f, .1f, .02f); m.At(new Vector3(-.12f, .35f, -.03f), 24).Box(0, 0, 0, .13f, .07f, .1f, .02f); m.Home();
                    m.C(hair).Box(.125f, .225f, -.075f, .035f, .022f, .07f).Box(.125f, .225f, .075f, .035f, .022f, .07f).C(white, .5f).Box(.145f, .185f, -.075f, .012f, .05f, .055f).Box(.145f, .185f, .075f, .012f, .05f, .055f).C(dark).Box(.152f, .183f, -.07f, .01f, .042f, .03f).Box(.152f, .183f, .07f, .01f, .042f, .03f).C(0x74422f).Box(.142f, .085f, 0, .012f, .018f, .09f);
                    m.C(dark).Cyl(new Vector3(-.03f, .17f, -.14f), new Vector3(-.03f, .17f, -.175f), .06f, .055f, 8).C(0x2fc49c, 2.5f).Cyl(new Vector3(-.03f, .17f, -.176f), new Vector3(-.03f, .17f, -.182f), .03f, .03f, 6); break;
                case Limb.ArmR: case Limb.ArmL: Z(.215f); m.C(far ? coat2 : coat).Ball(new Vector3(0, 0, 0), new Vector3(.085f, .085f, .085f), 8, 5).Cyl(new Vector3(0, 0, 0), new Vector3(0, -.27f, 0), .078f, .065f, 7); break;
                case Limb.ForeR: case Limb.ForeL: Z(side < 0 ? .19f : .15f); m.C(far ? coat2 : coat).Ball(Vector3.zero, .068f, 7, 4).Cyl(new Vector3(0, 0, 0), new Vector3(0, -.2f, 0), .066f, .06f, 7).C(coat2).Cyl(new Vector3(0, -.18f, 0), new Vector3(0, -.205f, 0), .067f, .067f, 7).C(skin).Box(0, -.255f, 0, .085f, .1f, .075f, .025f); break;
                case Limb.ThighR: case Limb.ThighL: Z(.09f); m.C(far ? jean2 : jean).Ball(Vector3.zero, .095f, 8, 5).Cyl(Vector3.zero, new Vector3(0, -.4f, 0), .095f, .072f, 8); break;
                case Limb.ShinR: case Limb.ShinL: Z(.09f); m.C(far ? jean2 : jean).Ball(Vector3.zero, .075f, 8, 5).Cyl(Vector3.zero, new Vector3(0, -.36f, 0), .074f, .058f, 8).C(0x5cc8f2).Cyl(new Vector3(0, -.33f, 0), new Vector3(0, -.37f, 0), .064f, .064f, 8); break;
                default: Z(.09f); m.C(white).Box(.05f, -.035f, 0, .27f, .075f, .115f, .03f).Box(-.02f, .01f, 0, .13f, .07f, .11f, .025f).C(0xf2583e).Box(.05f, -.078f, 0, .275f, .025f, .12f).C(0xf2583e).Box(.03f, -.025f, -.058f, .1f, .025f, .008f); break;
            }
            m.Make("k" + p.Id, t, Mat);
        }
        protected override void Update()
        {
            base.Update(); if (Game.State != Game.Mode.Play || Dead) { if (Dead) DeadT += Clock.Dt; return; }
            Move = GameInput.Move; Crouch = GameInput.Crouch; JumpHeld = GameInput.JumpHeld; Aim = GameInput.AimWorld; if (GameInput.Jump) Jump(); Limp = GameInput.Limp ? .1f : 0; safe -= Time.deltaTime; regen += Time.deltaTime;
            if (GameInput.Slot >= 0) Pick(GameInput.Slot); if (GameInput.Wheel != 0) Pick((Cur + GameInput.Wheel + Guns.Count) % Guns.Count);
            bool fire = GameInput.Fire; if (fire && Gun && Gun.Ready && !Knocked) { var d = Gun.D; if (d.Ammo > 0 && Ammo.GetValueOrDefault(d.Id) <= 0) { if (GameInput.FireDown) Snd.Play("empty", Chest, .6f); Pick(0); } else if (Gun.Fire(Aim, true)) { if (d.Ammo > 0) Ammo[d.Id]--; Game.Stats.Shots++; Pixels.I.Shake(d.Pellets > 1 || d.Blast ? .32f : .13f); } }
            bool was = Slowing; Slowing = GameInput.Slow && Focus > (Slowing ? 0 : .15f); Focus = Mathf.Clamp01(Focus + Clock.Dt * (Slowing ? -.3f : .085f)); if (Slowing != was) Snd.Play(Slowing ? "slowin" : "slowout", Chest, .6f, 1, true);
            if (regen > 5 && Hp < 35) Hp = Mathf.Min(35, Hp + Time.deltaTime * 6); if (Pos.y < Level.KillY) Fell();
        }
        Vector2 ledge; float still;
        protected override void FixedUpdate()
        {
            base.FixedUpdate(); if (!Grounded || Dead || GroundRb || Knocked) { still = 0; return; } still += Time.fixedDeltaTime; if (still < .12f) return; // remember the last solid place with room on both sides
            if (Physics.Raycast(GroundP + new Vector2(-.9f, .4f), Vector2.down, .8f, 1 << Mats.LWorld) && Physics.Raycast(GroundP + new Vector2(.9f, .4f), Vector2.down, .8f, 1 << Mats.LWorld)) ledge = GroundP;
        }
        void Fell()
        {
            if (ledge == Vector2.zero || Hp <= 25 && !(GameInput.Bot && Game.God)) { Die(true); return; } if (!(GameInput.Bot && Game.God)) Hp -= 25; if (GameInput.Bot) Bot.Report += $"slipped x{Pos.x:0}\n"; Teleport(ledge + Vector2.up * .1f); still = 0; safe = 1.5f; Game.Blink(); Snd.Play("hurt", Chest, .8f); Pixels.I.Snap(new Vector3(ledge.x, ledge.y + 2.4f, 0));
        }
        public void Pick(int i) { if (i < 0 || i >= Guns.Count || i == Cur && Gun) return; Cur = i; Gun.Give(this, Guns[i]); Snd.Play("swap", Chest, .5f); }
        public void Get(GunDef d) { int i = Guns.IndexOf(d); if (i < 0) { Guns.Add(d); i = Guns.Count - 1; } Ammo[d.Id] = Mathf.Min(d.Ammo * 2, Ammo.GetValueOrDefault(d.Id) + d.Ammo); Pick(i); }
        public override void OnHit(Part p, Hit h)
        {
            if (Dead || Game.State != Game.Mode.Play) return; if (h.ByPlayer) h.Damage *= .28f; if (safe > 0 || GameInput.Bot && Game.God) h.Damage = 0; if (Game.Easy) h.Damage *= .5f; h.Damage *= p.Id == Limb.Head ? 1.25f : p.Id >= Limb.ArmR ? .8f : 1; Hp -= h.Damage; if (h.Damage > 0) lastHit = $"{(h.Blast ? "blast" : h.Impulse > 0 ? "bolt" : "bump")} {h.Damage:0}"; regen = 0; Pixels.I.Hurt = Mathf.Min(1, Pixels.I.Hurt + h.Damage / 22); Pixels.I.Shake(h.Damage / 45); if (h.Blast && h.Damage > 12) Knock(.55f); if (Hp <= 0) { Die(false); if (h.Blast) foreach (var q in P) q.Rb.AddTorque(0, 0, Random.Range(-14f, 14f), ForceMode.VelocityChange); }
        }
        public override void OnBump(Part p, Collision c)
        {
            if (Dead) return; var o = c.rigidbody; float v = c.relativeVelocity.magnitude; if (o && !o.isKinematic && o.mass > 14 && c.impulse.magnitude > 260 && p.Id <= Limb.Head) { Knock(.8f); OnHit(p, new Hit { Damage = Mathf.Min(22, c.impulse.magnitude / 40) }); Snd.Play("thud", c.GetContact(0).point, .9f); } else if (v > 7 && p.Id <= Limb.Head) Snd.Play("thud", c.GetContact(0).point, Mathf.Clamp01(v / 18), Random.Range(.8f, 1.1f));
        }
        protected override void OnStep(float s) { Snd.Play("step", Pos, .16f + s * .02f, Random.Range(.85f, 1.15f)); if (s > 4) Fx.I.Sparks(GroundP + Vector2.up * .04f, new Vector2(-Mathf.Sign(Vel.x) * .3f, .6f), 3, 0x3d4560, 2.6f, .22f); }
        protected override void OnJump() { Snd.Play("jump", Pos, .4f, Random.Range(.95f, 1.05f)); Fx.I.Puff(GroundP, Vector3.up * .4f, 3, 0x3d4560, .2f, .4f, .4f, 1); }
        protected override void OnLand(float v) { Snd.Play("land", Pos, Mathf.Clamp01(v / 16), Random.Range(.9f, 1.1f)); Fx.I.Sparks(GroundP + Vector2.up * .05f, Vector2.up * .3f, (int)v, 0x5b6785, 4, .3f); if (v > 19) { Knock(.45f); Pixels.I.Shake(.4f); } else if (v > 11) Pixels.I.Shake(.14f); }
        protected override void OnGrab() { Snd.Play("step", Edge, .5f, .8f); Fx.I.Puff(Edge, Vector3.up * .5f, 2, 0x5b6785, .14f, .35f, .5f, .6f); }
        protected override void OnSlide() => Snd.Play("slide", Pos, .5f);
        public void Die(bool fell) { if (Dead) return; Dead = true; Hp = 0; if (GameInput.Bot) Bot.Report += $"DIED {(fell ? "fall" : "shot by " + lastHit)} x{Pos.x:0} y{Pos.y:0.0}\n"; DropGun(); Snd.Play("die", Chest, .9f); Game.Stats.Deaths++; if (Level.BossOn) Boss.Tries++; if (fell) DeadT = .9f; else { Game.HitStop(.12f); Pixels.I.Shake(.6f); } }
        public void Heal(float a) => Hp = Mathf.Min(100, Hp + a);
        void OnDestroy() { if (scarf) Destroy(scarf.gameObject); Lamps.Remove(lamp); }
    }

    /// <summary>A strip of cloth: a chain of points that remember where they were (Verlet), pulled by the wind and by whoever wears it.</summary>
    public class Scarf : MonoBehaviour
    {
        Transform tie; Vector3 off; Vector3[] p, o; float seg, w; Mesh m; Vector3[] v, nn; Color32[] c; float acc;
        public static Scarf Tie(Transform t, Vector3 off, int n, float seg, float w, uint a, uint b)
        {
            var g = new GameObject("scarf"); var s = g.AddComponent<Scarf>(); s.tie = t; s.off = off; s.seg = seg; s.w = w; s.p = new Vector3[n]; s.o = new Vector3[n]; for (int i = 0; i < n; i++) s.p[i] = s.o[i] = t.TransformPoint(off) + new Vector3(-i * seg, 0, 0); s.m = new Mesh(); s.m.MarkDynamic(); s.v = new Vector3[n * 4]; s.nn = new Vector3[n * 4]; s.c = new Color32[n * 4]; var u = new Vector2[n * 4]; var tr = new List<int>(); for (int i = 0; i < n; i++) { s.c[i * 4] = s.c[i * 4 + 1] = Mb.Hex(i % 4 == 3 ? 0xf4f6ff : a); s.c[i * 4 + 2] = s.c[i * 4 + 3] = Mb.Hex(i % 4 == 3 ? 0xb8c2d8 : b); if (i < n - 1) { int k = i * 4; tr.AddRange(new[] { k, k + 1, k + 5, k, k + 5, k + 4, k + 2, k + 7, k + 3, k + 2, k + 6, k + 7 }); } }
            s.m.vertices = s.v; s.m.normals = s.nn; s.m.colors32 = s.c; s.m.uv = u; s.m.triangles = tr.ToArray(); g.AddComponent<MeshFilter>().sharedMesh = s.m; g.AddComponent<MeshRenderer>().sharedMaterial = Mats.Actor; return s;
        }
        void LateUpdate()
        {
            if (!tie) return; acc = Mathf.Min(acc + Time.deltaTime, .05f); while (acc > .01f) { acc -= .01f; for (int i = 1; i < p.Length; i++) { var d = (p[i] - o[i]) * .985f; o[i] = p[i]; float gust = Mathf.PerlinNoise(Time.time * 1.6f - i * .25f, 3) - .35f; p[i] += d + new Vector3(-9 * gust - 2.5f, -8 + 11 * (Mathf.PerlinNoise(Time.time * 3 - i * .3f, 8) - .3f), 6 * (Mathf.PerlinNoise(Time.time * 2 - i * .2f, 5) - .5f)) * .0001f; } p[0] = tie.TransformPoint(off); for (int k = 0; k < 5; k++) for (int i = 1; i < p.Length; i++) { var d = p[i] - p[i - 1]; float l = d.magnitude; if (l < 1e-5f) continue; var q = d * ((l - seg) / l); if (i > 1) { p[i - 1] += q * .5f; p[i] -= q * .5f; } else p[i] -= q; } }
            for (int i = 0; i < p.Length; i++) { var d = (p[Mathf.Min(i + 1, p.Length - 1)] - p[Mathf.Max(i - 1, 0)]).normalized; var s = Vector3.Cross(d, Vector3.forward).normalized * w * .5f * Mathf.Lerp(.7f, 1.1f, i / (float)p.Length) + Vector3.forward * .05f; int k = i * 4; v[k] = v[k + 2] = p[i] - s; v[k + 1] = v[k + 3] = p[i] + s; var nr = Vector3.Cross(d, s).normalized; if (nr.z > 0) nr = -nr; nr = (nr + Vector3.up * .5f).normalized; nn[k] = nn[k + 1] = nr; nn[k + 2] = nn[k + 3] = nr; }
            m.vertices = v; m.normals = nn; m.RecalculateBounds();
        }
        void OnDestroy() => Destroy(m);
    }
}
