using System.Collections.Generic;
using UnityEngine;

namespace Kutay
{
    /// <summary>Anything Kutay has to switch off.</summary>
    public interface IFoe { bool Alive { get; } Vector2 At { get; } }
    public static class Foes
    {
        public static readonly List<IFoe> All = new List<IFoe>(); public static int Living { get { int n = 0; foreach (var f in All) if (f as Object && f.Alive) n++; return n; } }
        public static void Clear() => All.Clear();
        public static bool Sees(Vector2 a, Vector2 b) => !Physics.Linecast(a, b, Mats.Solid, QueryTriggerInteraction.Ignore);
        public static void Killed(Vector2 p, int score) { Game.Stats.Kills++; Game.Kill(p, score); }
        public static void Zap(Vector3 p, int n = 10) { Fx.I.Sparks(p, Vector3.up * .4f, n, 0x5cc8f2, 7, .5f); Fx.I.Sparks(p, Vector3.up * .3f, n, 0xffc36b, 8, .7f); Lamps.Flash(p, 0x5cc8f2, 3, 3.5f, .16f); }
    }

    /// <summary>The walking robot. Same body as Kutay's, but every limb can be shot off, and it goes on with what is left.</summary>
    public class Grunt : Humanoid, IFoe
    {
        public enum Kind { Guard, Sniper, Brute } public Kind K; public float Core = 60; float seen, think, burst, pause = .8f, strafe, blocked, spark, dieT, jumpWait, alertT; int shots; bool alert; Vector2 home; Lamp eye; uint accent = 0xf2583e; Vector2 lead; float eyePower = 1;
        public bool Alive => !Dead; public Vector2 At => Chest; public bool Hold;
        public static Grunt Spawn(Vector2 feet, Kind k = Kind.Guard)
        {
            var g = new GameObject("Robot " + k); var r = g.AddComponent<Grunt>(); r.K = k; r.home = feet; r.S = k == Kind.Brute ? 1.38f : 1; r.Mass = k == Kind.Brute ? 170 : 74; r.Core = k == Kind.Brute ? 190 : k == Kind.Sniper ? 48 : 62; r.Speed = k == Kind.Brute ? 2.6f : 3.6f; r.JumpV = 9.6f; r.accent = k == Kind.Brute ? 0xf0d040u : k == Kind.Sniper ? 0xff74b0u : 0xf2583eu; r.Build(feet, Mats.LEnemy, Mats.Actor); r.AccScale = .55f; r.cutJump = false; r.JumpHeld = true;
            foreach (var p in r.P) p.Hp = (p.Id == Limb.Head ? 26 : p.Id is Limb.Torso or Limb.Pelvis ? 1e9f : p.Id is Limb.ArmR or Limb.ForeR ? 34 : 28) * (k == Kind.Brute ? 2.2f : 1); r.Aim = feet + new Vector2(-4, 1.2f); Gun.Give(r, GunDef.Bolt); r.eye = Lamps.Add(feet, r.accent, .9f, 2.4f); r.eye.Follow = r[Limb.Head].transform; r.eye.Off = new Vector3(0, .2f, -.4f) * r.S; Foes.All.Add(r); return r;
        }
        protected override void Dress(Part p, Transform t)
        {
            uint a = K == Kind.Brute ? 0x8792aeu : K == Kind.Sniper ? 0x9560d0u : 0xb8c2d8u, b = K == Kind.Brute ? 0x5b6785u : K == Kind.Sniper ? 0x4b2f8au : 0x5b6785u, c = 0x8792ae, ac = K == Kind.Brute ? 0xb58a2au : K == Kind.Sniper ? 0xb0267au : 0xc7303au; float side = p.Id is Limb.ArmR or Limb.ForeR or Limb.ThighR or Limb.ShinR or Limb.FootR ? -1 : 1; var m = new Mb(); float s = S, w = K == Kind.Brute ? 1.25f : 1; void Z(float z) => m.At(new Vector3(0, 0, z * side) * s, 0, 0, 0, s); Z(0);
            switch (p.Id)
            {
                case Limb.Pelvis: m.C(b).Box(0, 0, 0, .2f, .16f, .3f, .04f).C(c).Cyl(new Vector3(0, -.02f, -.17f), new Vector3(0, -.02f, .17f), .06f, .06f, 8); break;
                case Limb.Torso: m.C(b).Cyl(new Vector3(0, -.02f, 0), new Vector3(0, .16f, 0), .08f, .09f, 7).C(a).Box(.01f, .3f, 0, .32f * w, .3f, .42f * w, .07f).C(ac).Box(.01f, .4f, 0, .33f * w, .05f, .43f * w, .02f).C(b).Box(-.19f * w, .3f, 0, .1f, .22f, .26f, .03f).C(accent, 3).Box(.172f * w, .27f, 0, .014f, .07f, .12f).Box(.03f, .26f, -.213f * w, .12f, .03f, .012f).C(c).Cyl(new Vector3(-.2f, .34f, -.08f), new Vector3(-.2f, .52f, -.08f), .025f, .025f, 5).C(c).Cyl(new Vector3(0, .43f, 0), new Vector3(0, .51f, 0), .05f, .05f, 6); break;
                case Limb.Head: m.C(a).Box(.01f, .15f, 0, .29f, .22f, .27f, .06f).C(b).Box(.13f, .16f, 0, .06f, .11f, .24f, .02f).C(accent, 4.5f).Box(.158f, .165f, 0, .02f, .05f, K == Kind.Sniper ? .07f : .19f).Box(.1f, .165f, -.135f, .08f, .04f, .012f).C(c).Cyl(new Vector3(-.06f, .24f, .06f), new Vector3(-.1f, .44f, .06f), .012f, .008f, 4).C(accent, 4).Ball(new Vector3(-.1f, .45f, .06f), .022f, 5, 3).C(ac).Box(0, .265f, 0, .2f, .03f, .1f, .01f); break;
                case Limb.ArmR: case Limb.ArmL: Z(.26f * w); m.C(ac).Ball(Vector3.zero, .1f * w, 8, 5).C(c).Cyl(Vector3.zero, new Vector3(0, -.27f, 0), .04f * w, .04f * w, 6).C(a).Box(0, -.15f, 0, .1f * w, .12f, .1f * w, .02f); break;
                case Limb.ForeR: case Limb.ForeL: Z(.23f * w); m.C(c).Ball(Vector3.zero, .06f * w, 7, 4).C(a).Box(0, -.13f, 0, .12f * w, .2f, .12f * w, .03f).C(b).Box(0, -.26f, 0, .08f, .08f, .09f, .015f); break;
                case Limb.ThighR: case Limb.ThighL: Z(.11f * w); m.C(c).Ball(Vector3.zero, .08f * w, 7, 4).Cyl(Vector3.zero, new Vector3(0, -.4f, 0), .045f, .045f, 6).C(a).Box(.01f, -.2f, 0, .14f * w, .24f, .14f * w, .04f); break;
                case Limb.ShinR: case Limb.ShinL: Z(.11f * w); m.C(c).Cyl(new Vector3(0, 0, -.08f), new Vector3(0, 0, .08f), .065f * w, .065f * w, 8).Cyl(Vector3.zero, new Vector3(0, -.38f, 0), .04f, .04f, 6).C(a).Box(.015f, -.2f, 0, .14f * w, .26f, .14f * w, .04f).C(ac).Box(.09f * w, -.14f, 0, .02f, .1f, .08f); break;
                default: Z(.11f * w); m.C(b).Box(.05f, -.04f, 0, .29f, .09f, .15f * w, .03f).C(c).Box(-.01f, .01f, 0, .1f, .06f, .1f, .015f); break;
            }
            m.Make("r" + p.Id, t, Mat);
        }
        protected override void Think(float dt)
        {
            if (Dead) { dieT += dt; eye.Power = dieT < 1.4f && Random.value < .3f ? 1 : 0; if (dieT < 2.5f && Random.value < dt * 5) Foes.Zap(P[Random.Range(0, 7)].transform.position, 3); return; }
            var pl = Player.I; Move = 0; if (!pl || pl.Dead || Hold) { alert = false; return; } Vector2 tp = pl.Chest, d = tp - Chest; float dist = d.magnitude; bool see = dist < (K == Kind.Sniper ? 17 : 13.5f) && Foes.Sees(HeadPos + Vector2.up * .05f, pl.HeadPos); seen = see ? seen + dt : Mathf.Max(0, seen - dt * .4f); if (see && !alert) { alert = true; alertT = .45f; Snd.Play("alert", Chest, .5f, K == Kind.Brute ? .7f : 1); Fx.I.Ember(HeadPos + Vector2.up * .45f, Vector3.up, accent, .2f, .4f); }
            if (Pos.y < Level.KillY) { Kill(Vector2.zero, true); return; } alertT -= dt; bool head = Has(Limb.Head), gun = Gun; int legs = Legs2;
            if (!alert) { think -= dt; if (think < 0) { think = Random.Range(1.2f, 3); strafe = Random.value < .4f ? 0 : Mathf.Sign(home.x - Pos.x + Random.Range(-3f, 3f)); } Move = strafe * .35f; if (strafe != 0) Aim = Pos + new Vector2(strafe * 4, .5f); }
            else
            {
                Vector2 wob = new Vector2(Mathf.PerlinNoise(Time.time * .9f, home.x) - .5f, Mathf.PerlinNoise(home.x, Time.time * .9f) - .5f) * (K == Kind.Sniper ? .5f : 1.6f) + (head ? Vector2.zero : new Vector2(Mathf.Sin(Time.time * 7), Mathf.Cos(Time.time * 5)) * 5); Aim = Vector2.Lerp(Aim, tp + wob + Vector2.up * .1f, dt * (head ? 7 : 3)); think -= dt; if (think < 0) { think = Random.Range(.7f, 1.8f); strafe = Random.Range(-1f, 1f); }
                float keep = !gun ? 0 : K == Kind.Brute ? 4 : K == Kind.Sniper ? 11 : 6.5f, x = d.x; if (Mathf.Abs(x) > keep + 1.2f) Move = Mathf.Sign(x); else if (Mathf.Abs(x) < keep - 1.5f) Move = -Mathf.Sign(x) * .8f; else Move = strafe * .6f;
                if (!gun && dist < 1.3f * S && Muscle > .8f) { Boom.At(Chest, 2.2f, 38, 11, false); Kill(-d.normalized * 3, false); return; } // no gun left: it runs at you and blows itself up
                if (gun && see && alertT < 0) { pause -= dt; if (pause < 0) { if (burst <= 0) { burst = K == Kind.Sniper ? 1 : K == Kind.Brute ? 5 : 3; } if (pause < -.28f && Gun.Fire(Aim, false, K == Kind.Brute ? .7f : 1)) { burst--; if (K == Kind.Brute) for (int i = -1; i <= 1; i += 2) Shots.Add(Gun.Muzzle, Quaternion.Euler(0, 0, 9 * i) * (Aim - Gun.Muzzle).normalized * 12, GunDef.Bolt, false); if (burst <= 0) pause = Random.Range(1.1f, 2) * (K == Kind.Sniper ? 1.3f : 1); } } }
            }
            eyePower = Mathf.Lerp(eyePower, pause < 0 && alert ? 4 : 1, dt * 14); eye.Power = eyePower; eye.On = head;
            if (Mathf.Abs(Move) > .1f && Grounded) // do not walk off the roof; hop over what is in the way
            {
                float s = Mathf.Sign(Move); var f = GroundP; if (!Physics.Raycast(new Vector3(f.x + s * .75f * S, f.y + .5f, 0), Vector3.down, 3.2f, Mats.Solid, QueryTriggerInteraction.Ignore)) { Move = 0; strafe = -strafe; if (Mathf.Abs(Vel.x) > 1) Push(new Vector2(-Vel.x * dt * 8, 0)); }
                jumpWait -= dt; if (jumpWait < 0 && Physics.Raycast(new Vector3(f.x, f.y + .3f * S, 0), Vector3.right * s, .8f * S, Mats.Solid, QueryTriggerInteraction.Ignore)) { jumpWait = 1.1f; if (!Physics.Raycast(new Vector3(f.x, f.y + 2.1f, 0), Vector3.right * s, 1, Mats.Solid, QueryTriggerInteraction.Ignore)) Jump(); else strafe = -strafe; }
            }
            if (legs < 2) { Sway = Mathf.Sin(Time.time * 9) * 1.4f; spark -= dt; if (spark < 0) { spark = Random.Range(.2f, .7f); Foes.Zap(this[Limb.Pelvis].transform.position, 3); } }
        }
        public override void OnHit(Part p, Hit h)
        {
            if (Dead) { if (h.Damage > 8 && !p.Off && p.J && Random.value < .5f) { Detach(p.Id, h.Dir * 4); Foes.Zap(h.Point, 5); } return; } if (!h.ByPlayer) h.Damage *= h.Blast ? .6f : 0; alert = true; seen = 1; float d = h.Damage * (p.Id == Limb.Head ? 1.7f : p.Id >= Limb.ArmR ? .55f : 1); Core -= d; p.Hp -= h.Damage; if (h.ByPlayer) { Game.Stats.Hits++; Game.HitMark = 1; } if (h.Blast) Knock(.5f); else if (h.Damage > 6 && p.Id >= Limb.ThighR && Random.value < .12f) Knock(.35f);
            if (p.Hp <= 0 && !p.Off) { Vector2 at = p.transform.position; Detach(p.Id, h.Dir * 4 + Vector3.up * 3); Foes.Zap(at, 12); Snd.Play("snap", at, .8f, Random.Range(.85f, 1.15f)); Game.Stats.Limbs++; Core -= 12; if (Legs2 == 0) Knock(.4f); }
            if (Core <= 0) Kill(h.Dir * (h.Blast ? 5 : 2.5f), false);
        }
        public void Kill(Vector2 push, bool fell)
        {
            if (Dead) return; Dead = true; DropGun(); Vector2 at = Chest; if (!fell) { Foes.Killed(at, K == Kind.Brute ? 300 : 100); Foes.Zap(at, 18); Fx.I.Puff(at, Vector3.up, 6, 0x272c42, .4f, 1, .7f, 1.5f); Snd.Play("down", at, .9f, K == Kind.Brute ? .75f : Random.Range(.92f, 1.08f)); Game.HitStop(K == Kind.Brute ? .09f : .045f); if (Random.value < .5f) Detach((Limb)Random.Range(2, 7), push + Vector2.up * 4); if (Random.value < .5f) Detach(Random.value < .5f ? Limb.ThighR : Limb.ShinL, push + Vector2.up * 2); Push(push); if (Random.value < .42f) Pickup.Drop(at, Player.I && Player.I.Hp < 60 ? "tea" : "ammo"); }
            foreach (var p in P) if (p) foreach (var r in p.Skin) if (r) r.sharedMaterial = Game.DeadMat; Destroy(gameObject, fell ? 1 : 14);
        }
        public override void OnBump(Part p, Collision c) { if (Dead) { if (c.relativeVelocity.magnitude > 3 && Random.value < .3f) Snd.Play("clank", c.GetContact(0).point, .3f, Random.Range(.7f, 1)); return; } var o = c.rigidbody; if (o && !o.isKinematic && c.collider.gameObject.layer == Mats.LProp && c.impulse.magnitude > 160 && p.Id <= Limb.Head) { Knock(.8f); OnHit(p, new Hit { Damage = c.impulse.magnitude / 9, ByPlayer = true, Point = c.GetContact(0).point, Dir = o.linearVelocity.normalized }); } }
        protected override void OnStep(float s) { if (Pixels.I.Sees(Pos)) Snd.Play("servo", Pos, .1f * S, Random.Range(.9f, 1.2f) / S); }
        protected override void OnLand(float v) => Snd.Play("land", Pos, Mathf.Clamp01(v / 18), .8f);
        void OnDestroy() { Lamps.Remove(eye); Foes.All.Remove(this); }
    }

    /// <summary>Flies on four real thrusts. Shoot a rotor off and it cannot keep itself level any more.</summary>
    public class Drone : MonoBehaviour, IFoe, IHit
    {
        Rigidbody rb; float hp = 34, fire = 1.2f, t, dead; Vector2 off; Lamp l; Transform[] rotor = new Transform[2]; bool[] lost = new bool[2]; bool alert; AudioSource hum; public bool Alive => dead <= 0; public Vector2 At => rb.position;
        public static Drone Spawn(Vector2 p)
        {
            var g = new GameObject("Drone") { layer = Mats.LEnemy }; g.transform.position = p; var d = g.AddComponent<Drone>(); var m = new Mb(); m.C(0x8792ae).Box(0, 0, 0, .5f, .2f, .42f, .07f).C(0x272c42).Box(0, -.13f, 0, .22f, .1f, .22f, .03f).C(0x5cc8f2, 4.5f).Box(-.19f, -.02f, -.215f, .13f, .06f, .02f).Box(.19f, -.02f, -.215f, .13f, .06f, .02f).C(0xf2583e, 4).Ball(new Vector3(0, -.19f, 0), .06f, 6, 4).C(0x8792ae).Box(0, .05f, 0, 1.0f, .05f, .08f, .01f); m.Make("body", g.transform, Mats.Actor);
            for (int i = 0; i < 2; i++) { var r = new GameObject("rotor").transform; r.SetParent(g.transform, false); r.localPosition = new Vector3(i == 0 ? -.5f : .5f, .1f, 0); new Mb().C(0x272c42).Cyl(new Vector3(0, -.08f, 0), new Vector3(0, .03f, 0), .05f, .05f, 6).C(0x8792ae).Box(0, .04f, 0, .5f, .015f, .06f).Box(0, .04f, 0, .06f, .015f, .5f).Make("r", r, Mats.Actor); d.rotor[i] = r; }
            var c = g.AddComponent<BoxCollider>(); c.size = new Vector3(1, .3f, .4f); var b = d.rb = g.AddComponent<Rigidbody>(); b.mass = 14; b.interpolation = RigidbodyInterpolation.Interpolate; b.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY; b.inertiaTensor = Vector3.one * 1.1f; b.angularDamping = 1; d.l = Lamps.Add(p, 0x5cc8f2, 1.6f, 3.6f); d.l.Follow = g.transform; d.l.Off = new Vector3(0, -.3f, -.5f); d.off = new Vector2(Random.Range(-4f, 4f), Random.Range(2.6f, 4)); d.hum = Snd.Loop("drone", g.transform, .22f); Foes.All.Add(d); return d;
        }
        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime; t += dt; float g = -Physics.gravity.y, m = rb.mass; if (rb.position.y < Level.KillY) { Destroy(gameObject); return; } var pl = Player.I; Vector2 p = rb.position; int n = (lost[0] ? 0 : 1) + (lost[1] ? 0 : 1);
            if (dead > 0) { dead += dt; if (!lost[0]) rb.AddForceAtPosition(transform.up * m * g * .75f, rotor[0].position); if (Random.value < .4f) Fx.I.Puff(p, Vector3.up, 1, 0x272c42, .25f, .7f, .7f, .6f); if (Random.value < .1f) Foes.Zap(p, 3); if (dead > 2.6f) Pop(); return; }
            Vector2 goal = p, tp = p; if (pl && !pl.Dead) { tp = pl.Chest; if (!alert && Vector2.Distance(tp, p) < 14) { alert = true; Snd.Play("alert", p, .5f, 1.4f); } if (alert) goal = tp + off + new Vector2(Mathf.Sin(t * .9f + off.x) * 1.6f, Mathf.Sin(t * 1.7f) * .5f); if (Random.value < dt * .25f) off = new Vector2(Random.Range(2.5f, 5f) * (Random.value < .5f ? -1 : 1), Random.Range(1.8f, 4)); }
            // a flight controller: tilt towards the goal, then share the thrust between the two sides
            Vector2 acc = Vector2.ClampMagnitude((goal - p) * 5 - (Vector2)rb.linearVelocity * 3.2f, 11); float ang = Mathf.DeltaAngle(0, rb.rotation.eulerAngles.z) * Mathf.Deg2Rad, want = Mathf.Clamp(-acc.x / g * .8f, -.6f, .6f), lift = m * (g + acc.y) / Mathf.Max(.5f, Mathf.Cos(ang)), turn = ((want - ang) * 42 - rb.angularVelocity.z * 11) * 1.1f; for (int i = 0; i < 2; i++) if (!lost[i]) { float f = Mathf.Clamp(lift * .5f + (i == 0 ? -turn : turn), 0, m * g * 1.8f); rb.AddForceAtPosition(transform.up * f, transform.TransformPoint(rotor[i].localPosition)); } rb.AddForce(acc.x * m * .35f, 0, 0);
            fire -= dt; if (alert && fire < 0 && pl && Foes.Sees(p + Vector2.down * .3f, tp)) { fire = Random.Range(1.3f, 2.3f); Vector2 a = p + Vector2.down * .28f, d = (tp + pl.Vel * .15f - a).normalized; Shots.Add(a, d * 11.5f, GunDef.Bolt, false); rb.AddForce(-d * 2.2f, ForceMode.VelocityChange); Snd.Play("bolt", p, .5f, 1.3f); Lamps.Flash(a, 0xf2583e, 2, 3, .08f); }
        }
        void Update() { for (int i = 0; i < 2; i++) if (rotor[i] && !lost[i]) rotor[i].Rotate(0, 1700 * Time.deltaTime * (i == 0 ? 1 : -1), 0); }
        public void Take(Hit h)
        {
            if (popped) return; if (h.Impulse > 0) rb.AddForceAtPosition(h.Dir * h.Impulse * .5f, h.Point, ForceMode.Impulse); if (!h.ByPlayer && !h.Blast) return; if (dead > 0) { if (dead > .15f) Pop(); return; } alert = true; hp -= h.Damage; Game.Stats.Hits++; Game.HitMark = 1; Foes.Zap(h.Point, 3); float x = transform.InverseTransformPoint(h.Point).x; int k = x < 0 ? 0 : 1;
            if (hp <= 0) { dead = .01f; Foes.Killed(At, 120); Snd.Play("snap", At, .8f); if (hum) Destroy(hum.gameObject); l.C = ((Color)Mb.Hex(0xf2583e)).linear * 2; if (Mathf.Abs(x) < .2f) k = 1; lost[1] = true; Lose(k); rb.AddTorque(0, 0, k == 0 ? 25 : -25, ForceMode.VelocityChange); rb.maxAngularVelocity = 26; }
        }
        void Lose(int k) { var r = rotor[k]; if (!r) return; if (k == 0) { lost[0] = true; lost[1] = true; } r.SetParent(null); r.gameObject.layer = Mats.LDebris; var c = r.gameObject.AddComponent<BoxCollider>(); c.size = new Vector3(.4f, .05f, .4f); var b = r.gameObject.AddComponent<Rigidbody>(); b.mass = 1; b.linearVelocity = (Vector3)(Vector2)rb.linearVelocity + new Vector3(Random.Range(-3, 3), 6, -.5f); b.angularVelocity = new Vector3(2, 30, 3); Debris.Adopt(r.gameObject, b, 5); }
        void OnCollisionEnter(Collision c) { if (dead > .1f) Pop(); }
        bool popped; void Pop() { if (popped) return; popped = true; Vector2 p = rb.position; Destroy(gameObject); if (Pixels.I.Sees(p, .3f)) Boom.At(p, 1.9f, 26, 9, true); for (int i = 0; i < 4; i++) Debris.Spawn(new Mb().C(i % 2 == 0 ? 0x3d4560u : 0x272c42u).Box(0, 0, 0, Random.Range(.1f, .3f), .1f, .18f, .02f), p, Random.rotation, (Vector3)(Vector2)rb.linearVelocity * .4f + Fx.Rnd(5) + Vector3.up * 4, 1); if (Random.value < .3f) Pickup.Drop(p, "tea"); }
        void OnDestroy() { Lamps.Remove(l); Foes.All.Remove(this); }
    }

    /// <summary>A rolling mine: a ball with a motor that wants to be next to you.</summary>
    public class Roller : MonoBehaviour, IFoe, IHit
    {
        Rigidbody rb; float hp = 22, fuse = -1, beep; bool alert, done; Lamp l; public bool Alive => !done; public Vector2 At => rb.position; const float R = .34f;
        public static Roller Spawn(Vector2 p)
        {
            var g = new GameObject("Roller") { layer = Mats.LEnemy }; g.transform.position = p + Vector2.up * R; var d = g.AddComponent<Roller>(); var m = new Mb(); m.C(0x8792ae).Ball(Vector3.zero, R, 10, 7).C(0x272c42).Cyl(new Vector3(0, 0, -.12f), new Vector3(0, 0, .12f), R * 1.03f, R * 1.03f, 12).C(0xf0d040, 3.5f); for (int i = 0; i < 6; i++) { float a = i * Mathf.PI / 3; m.At(new Vector3(Mathf.Cos(a), Mathf.Sin(a)) * R, a * Mathf.Rad2Deg).Box(0, 0, 0, .06f, .12f, .14f); } m.Home().C(0xf0d040, 4).Cyl(new Vector3(0, 0, -R * 1.02f), new Vector3(0, 0, -R * .9f), .1f, .1f, 6); m.Make("ball", g.transform, Mats.Actor);
            var c = g.AddComponent<SphereCollider>(); c.radius = R; c.sharedMaterial = Mats.Grip; var b = d.rb = g.AddComponent<Rigidbody>(); b.mass = 22; b.interpolation = RigidbodyInterpolation.Interpolate; b.maxAngularVelocity = 40; b.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY; d.l = Lamps.Add(p, 0xf0d040, 1.4f, 3); d.l.Follow = g.transform; d.l.Off = Vector3.zero; Foes.All.Add(d); return d;
        }
        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime; if (rb.position.y < Level.KillY) { Destroy(gameObject); return; } var pl = Player.I; if (!pl || pl.Dead) return; Vector2 d = pl.Pos - (Vector2)rb.position; if (!alert) { if (d.magnitude < 11 && Mathf.Abs(d.y) < 5) { alert = true; Snd.Play("alert", At, .5f, .8f); rb.AddForce(0, 4, 0, ForceMode.VelocityChange); } return; }
            rb.AddTorque(0, 0, -Mathf.Sign(d.x) * 60 * Mathf.Clamp01(1 - rb.linearVelocity.x * Mathf.Sign(d.x) / 7.5f)); if (Physics.Raycast(rb.position, Vector3.right * Mathf.Sign(d.x), R + .2f, Mats.Solid, QueryTriggerInteraction.Ignore) && Physics.Raycast(rb.position, Vector3.down, R + .1f, Mats.Solid)) rb.AddForce(0, 8.5f, 0, ForceMode.VelocityChange);
            if (fuse < 0 && d.magnitude < 1.7f) { fuse = .42f; rb.AddForce(d.normalized.x * 1.5f, 5, 0, ForceMode.VelocityChange); } if (fuse >= 0) { fuse -= dt; beep -= dt; if (beep < 0) { beep = .08f; Snd.Play("beep", At, .6f, 1.5f); l.Power = l.Power > 2 ? .5f : 5; } if (fuse < 0) Blow(false); } else { beep -= dt; if (beep < 0) { beep = Mathf.Clamp(d.magnitude * .09f, .12f, .8f); Snd.Play("beep", At, .3f); l.Power = 3; } l.Power = Mathf.Lerp(l.Power, .6f, dt * 9); }
        }
        public void Take(Hit h) { if (done) return; if (h.Impulse > 0) rb.AddForceAtPosition(h.Dir * h.Impulse, h.Point, ForceMode.Impulse); if (!h.ByPlayer && !h.Blast) return; hp -= h.Damage; alert = true; Game.Stats.Hits++; Game.HitMark = 1; if (hp <= 0) { Foes.Killed(At, 80); Blow(true); } }
        void Blow(bool mine) { if (done) return; done = true; Vector2 p = rb.position; Destroy(gameObject); Boom.At(p, 2.5f, mine ? 45 : 24, 12, mine); for (int i = 0; i < 5; i++) Debris.Spawn(new Mb().C(i % 2 == 0 ? 0x3d4560u : 0xb58a2au).Box(0, 0, 0, Random.Range(.12f, .28f), .06f, .2f, .02f), p, Random.rotation, Fx.Rnd(6) + Vector3.up * 5, 1); }
        void OnDestroy() { Lamps.Remove(l); Foes.All.Remove(this); }
    }

    /// <summary>DEV-1. Four and a half metres of the same body, with armour, a machine gun, rockets and a bad temper.</summary>
    public class Boss : Humanoid, IFoe
    {
        public static Boss I; public float Core = 1900, Max = 1900; float t = 2, act, spark; int move, last = -1; Lamp eye, chest; bool angry; float left, right; public bool Alive => !Dead; public Vector2 At => Chest; public float DieT; public static int Tries; // every lost fight leaves a dent
        public static Boss Spawn(Vector2 feet, float l, float r)
        {
            var g = new GameObject("DEV-1"); var b = I = g.AddComponent<Boss>(); b.S = 2.55f; b.Mass = 900; b.Speed = 3.2f; b.JumpV = 13; b.Core = b.Max * Mathf.Max(.5f, 1 - .12f * Tries); b.left = l; b.right = r; b.Build(feet, Mats.LEnemy, Mats.Actor); b.AccScale = .5f; b.cutJump = false; b.JumpHeld = true; foreach (var p in b.P) p.Hp = p.Id switch { Limb.Head => 420, Limb.ArmL or Limb.ForeL => 330, Limb.ArmR or Limb.ForeR => 460, _ => 1e9f }; Gun.Give(b, GunDef.BossGun); b.Aim = feet + new Vector2(-6, 3);
            b.eye = Lamps.Add(feet, 0xff74b0, 3, 6); b.eye.Follow = b[Limb.Head].transform; b.eye.Off = new Vector3(0, .5f, -1.2f); b.chest = Lamps.Add(feet, 0xf2583e, 2, 6); b.chest.Follow = b[Limb.Torso].transform; b.chest.Off = new Vector3(0, .7f, -1.4f); Foes.All.Add(b); return b;
        }
        protected override void Dress(Part p, Transform t)
        {
            const uint a = 0x9560d0, b = 0x3d4560, c = 0x8792ae, d = 0x161233, ac = 0xe8388a; float side = p.Id is Limb.ArmR or Limb.ForeR or Limb.ThighR or Limb.ShinR or Limb.FootR ? -1 : 1; var m = new Mb(); void Z(float z) => m.At(new Vector3(0, 0, z * side) * S, 0, 0, 0, S); Z(0);
            switch (p.Id)
            {
                case Limb.Pelvis: m.C(b).Box(0, 0, 0, .28f, .2f, .36f, .05f).C(c).Cyl(new Vector3(0, -.02f, -.21f), new Vector3(0, -.02f, .21f), .08f, .08f, 8).C(a).Box(.13f, -.06f, 0, .05f, .2f, .16f, .02f); break;
                case Limb.Torso: m.C(b).Cyl(new Vector3(0, -.03f, 0), new Vector3(0, .15f, 0), .13f, .12f, 8).C(a).Box(.02f, .3f, 0, .44f, .34f, .54f, .09f).C(d).Box(.02f, .45f, 0, .36f, .06f, .46f, .02f).C(c).Box(.21f, .33f, -.13f, .06f, .2f, .16f, .02f).Box(.21f, .33f, .13f, .06f, .2f, .16f, .02f).C(0xf2583e, 3.4f).Cyl(new Vector3(.235f, .3f, 0), new Vector3(.262f, .3f, 0), .055f, .045f, 8).Box(.04f, .24f, -.273f, .2f, .035f, .012f).Box(.04f, .3f, -.273f, .14f, .035f, .012f).C(b).Box(-.25f, .32f, 0, .14f, .3f, .4f, .03f); for (int i = -1; i <= 1; i += 2) m.C(c).Cyl(new Vector3(-.26f, .4f, .13f * i), new Vector3(-.3f, .64f, .13f * i), .045f, .05f, 7).C(0xff8f4a, 2).Cyl(new Vector3(-.301f, .645f, .13f * i), new Vector3(-.302f, .65f, .13f * i), .035f, .035f, 6); break;
                case Limb.Head: m.C(a).Box(.02f, .13f, 0, .28f, .19f, .26f, .05f).C(d).Box(.14f, .14f, 0, .05f, .1f, .22f, .015f).C(0xff74b0, 5.5f).Box(.166f, .15f, 0, .015f, .035f, .19f).Box(.1f, .15f, -.13f, .1f, .03f, .012f).C(c); for (int i = -1; i <= 1; i += 2) m.Cyl(new Vector3(-.03f, .2f, .1f * i), new Vector3(-.12f, .4f, .16f * i), .035f, 0, 5); break;
                case Limb.ArmR: case Limb.ArmL: Z(.35f); m.C(ac).Ball(new Vector3(0, .02f, 0), .15f, 9, 5).C(d).Box(0, .1f, 0, .22f, .06f, .2f, .02f).C(c).Cyl(Vector3.zero, new Vector3(0, -.27f, 0), .06f, .06f, 7).C(a).Box(0, -.17f, 0, .15f, .14f, .15f, .03f); break;
                case Limb.ForeR: case Limb.ForeL: Z(.33f); m.C(c).Ball(Vector3.zero, .08f, 7, 4).C(a).Box(0, -.13f, 0, .18f, .22f, .18f, .04f).C(ac).Box(0, -.05f, 0, .19f, .03f, .19f, .01f); if (side > 0) { m.C(b).Box(.02f, -.27f, 0, .15f, .14f, .17f, .03f); for (int i = -1; i <= 1; i++) m.C(c).Cyl(new Vector3(.05f * i, -.3f, 0), new Vector3(.07f * i, -.4f, 0), .025f, .012f, 5); } else m.C(b).Box(0, -.26f, 0, .11f, .1f, .12f, .02f); break;
                case Limb.ThighR: case Limb.ThighL: Z(.15f); m.C(c).Ball(Vector3.zero, .11f, 8, 5).Cyl(Vector3.zero, new Vector3(0, -.4f, 0), .06f, .06f, 7).C(a).Box(.01f, -.2f, 0, .21f, .27f, .19f, .05f).C(ac).Box(.12f, -.2f, 0, .015f, .16f, .06f); break;
                case Limb.ShinR: case Limb.ShinL: Z(.15f); m.C(c).Cyl(new Vector3(0, 0, -.12f), new Vector3(0, 0, .12f), .09f, .09f, 8).Cyl(Vector3.zero, new Vector3(0, -.38f, 0), .055f, .055f, 7).C(a).Box(.02f, -.21f, 0, .22f, .28f, .2f, .05f).C(d).Box(.13f, -.16f, 0, .03f, .14f, .12f, .01f); break;
                default: Z(.15f); m.C(b).Box(.05f, -.035f, 0, .4f, .11f, .24f, .03f).C(c).Box(-.02f, .03f, 0, .16f, .08f, .16f, .02f).C(ac).Box(.25f, -.03f, 0, .02f, .06f, .2f); break;
            }
            m.Make("b" + p.Id, t, Mat);
        }
        protected override void Think(float dt)
        {
            if (Dead) { DieT += dt; if (DieT < 4.2f && Random.value < dt * 5) { var p = P[Random.Range(0, 13)]; Boom.At(p.transform.position, 1.4f, 0, 5, true); if (p.Id >= Limb.Head && Random.value < .5f) Detach(p.Id, Vector2.up * 5 + Random.insideUnitCircle * 4); } eye.On = chest.On = Random.value < .4f && DieT < 4; return; }
            var pl = Player.I; Move = 0; if (!pl || pl.Dead || Game.State != Game.Mode.Play) return; Vector2 tp = pl.Chest; float dx = tp.x - Pos.x; t -= dt; act += dt; Aim = Vector2.Lerp(Aim, tp, dt * (move == 1 ? 1.6f : 4)); chest.Power = 1 + (move == 2 ? 3 * Mathf.Abs(Mathf.Sin(act * 14)) : 0); if (!angry && Core < Max * .5f) { angry = true; Snd.Play("bossroar", Chest, 1); Pixels.I.Shake(.6f); Drone.Spawn(new Vector2(left + 2, Pos.y + 7)); Drone.Spawn(new Vector2(right - 2, Pos.y + 7)); }
            if (t < 0) { int n; do n = Random.Range(1, 5); while (n == last || n == 1 && !Gun || n == 4 && !Has(Limb.ArmL)); last = move = n; act = 0; t = n switch { 1 => 3.4f, 2 => 2.6f, 3 => 3f, _ => 2.4f } * (angry ? .85f : 1); if (n == 2) Snd.Play("bosswarn", Chest, .8f); if (n == 3) Snd.Play("bossroar", Chest, .7f, 1.2f); }
            switch (move)
            {
                case 1: Move = Mathf.Abs(dx) > 7 ? Mathf.Sign(dx) * .6f : 0; if (Gun && act > .7f && act < 2.8f) Gun.Fire(Aim, false, angry ? .8f : 1.15f); break; // machine gun, sweeping slowly
                case 2: Crouch = act < .8f; if (act > .8f) { int k = (int)((act - .8f) / .22f); int max = angry ? 6 : 4; if (k < max && k != (int)((act - .8f - dt) / .22f) || act - dt <= .8f) { Vector2 a = this[Limb.Torso].transform.TransformPoint(new Vector3(-.3f * Facing, .7f, 0) * S * .9f); float T = 1.35f, g = 9; float x = tp.x + (k - max * .4f) * 1.5f; Mortar.Fire(a, new Vector2((x - a.x) / T, (GroundP.y - a.y) / T + g * T * .5f), g); Push(new Vector2(0, -.4f)); } } break; // rockets that come down around you
                case 3: if (act < .7f) Crouch = true; else { Crouch = false; if (act - dt < .7f) { Jump(); } if (!Grounded) { float wx = Mathf.Clamp(dx * 1.6f, -9, 9); Push(new Vector2((wx - Vel.x) * dt * 3, 0)); } } break; // jump on you
                case 4: Move = Mathf.Abs(dx) > 2.8f ? Mathf.Sign(dx) * 1.3f : 0; break; // walk up and hit
                default: Move = Mathf.Abs(dx) > 6 ? Mathf.Sign(dx) * .5f : 0; break;
            }
            if (move != 4 && Mathf.Abs(dx) < 3.4f && Mathf.Abs(Pos.x - (left + right) / 2) > 2) Move = Mathf.Sign((left + right) / 2 - Pos.x); /* gives you room instead of pinning you to a wall */ if (Pos.x < left + 2 && Move < 0 || Pos.x > right - 2 && Move > 0) Move = 0; if (Core < Max * .3f) { spark -= dt; if (spark < 0) { spark = Random.Range(.1f, .4f); Foes.Zap(P[Random.Range(0, 13)].transform.position, 5); } }
        }
        protected override void Arms(float dt)
        {
            base.Arms(dt); if (move != 4 || !Has(Limb.ArmL) || !Has(Limb.ForeL)) return; float dx = Player.I ? Player.I.Pos.x - Pos.x : 9; bool near = Mathf.Abs(dx) < 3.6f || act > 1.4f; float w = Mathf.Repeat(act, 1.2f); float a = near ? (w < .6f ? Mathf.Lerp(-30, 175, w / .6f) : Mathf.Lerp(175, 20, (w - .6f) / .14f)) : 40; this[Limb.ArmL].PullWorld(a * Facing, w > .6f ? 3 : 1); this[Limb.ForeL].Pull(20 * Facing, 1.5f);
        }
        public override void OnHit(Part p, Hit h)
        {
            if (Dead) return; if (!h.ByPlayer) return; float d = h.Damage * (p.Id == Limb.Head ? 1.6f : p.Id == Limb.Torso ? 1 : .7f); Core -= d; p.Hp -= h.Damage; Game.Stats.Hits++; Game.HitMark = 1; if (p.Hp <= 0 && !p.Off) { Vector2 at = p.transform.position; Detach(p.Id, h.Dir * 4 + Vector3.up * 5); Boom.At(at, 1.6f, 0, 5, true); Snd.Play("snap", at, 1, .7f); Core -= 90; Game.Stats.Limbs++; Knock(.7f); Pickup.Drop(at, "tea"); Game.HitStop(.1f); }
            if (Core <= 0) { Dead = true; DropGun(); Game.HitStop(.25f); Pixels.I.Shake(1); Snd.Play("bossroar", Chest, 1, .7f); Foes.Killed(Chest, 2000); foreach (var f in Foes.All.ToArray()) if (f is Drone r && r) r.Take(new Hit { Damage = 999, ByPlayer = true, Point = r.At + Vector2.right * .4f }); }
        }
        public override void OnBump(Part p, Collision c)
        {
            if (Dead) { if (c.relativeVelocity.magnitude > 3) Snd.Play("land", c.GetContact(0).point, .7f, .6f); return; } var pa = c.collider.GetComponent<Part>(); if (pa && pa.H == Player.I && (p.Id is Limb.ForeL or Limb.ArmL && c.relativeVelocity.magnitude > 6 || p.Id is Limb.FootL or Limb.FootR && Vel.y < -4)) { Player.I.OnHit(pa, new Hit { Damage = 17, Blast = true }); Player.I.Push(new Vector2(Mathf.Sign(Player.I.Pos.x - Pos.x) * 9, 6)); Snd.Play("thud", c.GetContact(0).point, 1); Pixels.I.Shake(.4f); }
            else if (c.collider.gameObject.layer == Mats.LProp) { var t = Shots.Find(c.collider); if (t != null && Vel.magnitude > 1) t.Take(new Hit { Damage = 60, Point = c.GetContact(0).point, Dir = Vector3.up }); }
        }
        protected override void OnStep(float s) { Snd.Play("stomp", Pos, .5f, Random.Range(.9f, 1.1f)); Pixels.I.Shake(.13f); Fx.I.Puff(GroundP, Vector3.up * .3f, 4, 0x3d4560, .3f, .6f, .5f, 1.6f); }
        protected override void OnLand(float v)
        {
            if (v < 6) return; Snd.Play("boom", Pos, .8f, .7f); Pixels.I.Shake(.75f); Fx.I.Puff(GroundP, Vector3.up * .5f, 16, 0x3d4560, .5f, .9f, .7f, 5); var pl = Player.I; if (pl && pl.Grounded && Mathf.Abs(pl.Pos.x - Pos.x) < 6.5f && Mathf.Abs(pl.GroundP.y - GroundP.y) < 1) { pl.OnHit(pl[Limb.Pelvis], new Hit { Damage = 15, Blast = true }); pl.Push(new Vector2(Mathf.Sign(pl.Pos.x - Pos.x) * 6, 8)); }
            foreach (var c in Physics.OverlapBox(GroundP + Vector2.up, new Vector3(8, 1.2f, 1), Quaternion.identity, 1 << Mats.LProp)) if (c.attachedRigidbody) c.attachedRigidbody.AddForce(Random.Range(-1, 1), 5, 0, ForceMode.VelocityChange);
        }
        void OnDestroy() { Lamps.Remove(eye); Lamps.Remove(chest); Foes.All.Remove(this); }
    }

    /// <summary>The boss's rockets: slow arcs with a red mark where they will land. They can be shot down.</summary>
    public class Mortar : MonoBehaviour, IHit
    {
        Vector2 v, p; float g; bool done; Lamp l; float t;
        public static void Fire(Vector2 at, Vector2 v, float g) { var o = new GameObject("rocket") { layer = Mats.LEnemy }; o.transform.position = at; new Mb().C(0xb8c2d8).Cyl(new Vector3(-.2f, 0, 0), new Vector3(.18f, 0, 0), .08f, .08f, 7).C(0xc7303a).Cyl(new Vector3(.18f, 0, 0), new Vector3(.34f, 0, 0), .08f, 0, 7).Box(-.18f, 0, 0, .1f, .26f, .03f).Box(-.18f, 0, 0, .1f, .03f, .26f).Make("r", o.transform, Mats.Actor); var c = o.AddComponent<SphereCollider>(); c.radius = .2f; c.isTrigger = false; var r = o.AddComponent<Rigidbody>(); r.isKinematic = true; r.interpolation = RigidbodyInterpolation.Interpolate; var m = o.AddComponent<Mortar>(); m.p = at; m.v = v; m.g = g; m.l = Lamps.Add(at, 0xff8f4a, 3, 4); m.l.Follow = o.transform; Snd.Play("rocket", at, .6f, .9f); }
        void FixedUpdate() { float dt = Time.fixedDeltaTime; t += dt; v.y -= g * dt; Vector2 q = p + v * dt; if (t > .15f && Physics.Linecast(p, q, out var h, Mats.Solid | (1 << Mats.LPlayer), QueryTriggerInteraction.Ignore)) { p = h.point; Blow(false); return; } p = q; var r = GetComponent<Rigidbody>(); r.MovePosition(p); r.MoveRotation(Quaternion.Euler(0, 0, Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg)); if (Random.value < .5f) Fx.I.Puff(p - v.normalized * .3f, Vector3.zero, 1, 0x5b6785, .2f, .8f, .5f, .3f); if (p.y < Level.KillY) Destroy(gameObject); }
        void Update() { Vector2 a = p, b = v; for (int i = 0; i < 40; i++) { Vector2 q = a + b * .05f; b.y -= g * .05f; if (b.y < 0 && Physics.Linecast(a, q, out var h, 1 << Mats.LWorld)) { float w = .5f + .12f * Mathf.Sin(Time.time * 20); Fx.I.Line(h.point + new Vector3(-w, .05f), h.point + new Vector3(w, .05f), .07f, Mb.Hex(0xf2583e)); break; } a = q; } }
        public void Take(Hit h) { if (h.ByPlayer) Blow(true); }
        void Blow(bool mine) { if (done) return; done = true; Destroy(gameObject); Boom.At(p, 1.9f, mine ? 10 : 17, 9, mine); }
        void OnDestroy() => Lamps.Remove(l);
    }
}
