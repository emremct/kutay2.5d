using System.Collections.Generic;
using UnityEngine;

namespace Kutay
{
    public struct Hit { public Vector3 Point, Dir; public float Damage, Impulse; public bool ByPlayer, Blast; public Collider Col; }
    public interface IHit { void Take(Hit h); }

    public enum Limb { Pelvis, Torso, Head, ArmR, ForeR, ArmL, ForeL, ThighR, ShinR, FootR, ThighL, ShinL, FootL }

    /// <summary>One bone: a rigid body, the joint that holds it and the muscle (joint motor) that moves it.</summary>
    public class Part : MonoBehaviour, IHit
    {
        public Humanoid H; public Limb Id; public Rigidbody Rb; public ConfigurableJoint J; public Part Parent; public Transform Yaw; public Collider Col; public float Hp = 1e9f, K, D; public bool Off; public Renderer[] Skin; float flash;
        public float Angle => Rb.rotation.eulerAngles.z;
        public void Take(Hit h) { if (h.Impulse > 0) Rb.AddForceAtPosition(h.Dir * h.Impulse, h.Point, ForceMode.Impulse); flash = 1; if (H) H.OnHit(this, h); }
        void OnCollisionEnter(Collision c) { if (H && !Off) H.OnBump(this, c); }
        static MaterialPropertyBlock mpb; static readonly int F = Shader.PropertyToID("_Flash");
        void Update() { if (flash <= 0) return; flash -= Time.deltaTime * 9; mpb ??= new MaterialPropertyBlock(); foreach (var r in Skin) if (r) { if (flash <= 0) r.SetPropertyBlock(null); else { r.GetPropertyBlock(mpb); mpb.SetFloat(F, Mathf.Clamp01(flash) * (H is Boss ? .3f : .8f)); r.SetPropertyBlock(mpb); } } }
        /// <summary>Tell the muscle which angle (degrees, relative to the parent bone) it should pull towards, and how hard.</summary>
        public void Pull(float rel, float strength) { if (Off || !J) return; J.targetRotation = Quaternion.AngleAxis(-Mathf.DeltaAngle(0, rel), Vector3.right); J.angularXDrive = new JointDrive { positionSpring = K * strength, positionDamper = D * Mathf.Max(.06f, Mathf.Sqrt(strength)), maximumForce = 1e6f }; }
        public void PullWorld(float abs, float strength) => Pull(Mathf.DeltaAngle(Parent.Angle, abs), strength);
        public void Limit(float a, float b) { if (!J) return; float lo = -Mathf.Max(a, b), hi = -Mathf.Min(a, b); J.lowAngularXLimit = new SoftJointLimit { limit = lo }; J.highAngularXLimit = new SoftJointLimit { limit = hi }; }
    }

    /// <summary>A two-legged body with no animation clips at all. 13 rigid bodies, 12 joints. Every physics step this class looks at where the body is,
    /// decides where the feet and hands should be, solves the knees and elbows, and lets joint motors pull the bones there.
    /// The legs carry the body with a spring that pushes against whatever is under it. Weaken the muscles and it is a ragdoll.</summary>
    public abstract class Humanoid : MonoBehaviour
    {
        public readonly Part[] P = new Part[13]; public Part this[Limb l] => P[(int)l];
        public float S = 1, Mass = 70; protected int Layer; protected Material Mat;
        const float L1 = .40f, L2 = .40f, Ankle = .09f, UA = .27f, FA = .27f, Shoulder = .40f, Neck = .49f;
        // wishes, set by the player or by a robot's brain
        public float Move; public bool Crouch, JumpHeld; public Vector2 Aim; public float Speed = 6.4f, JumpV = 10.6f; protected float jumpWish = -9, coyote;
        // state
        public int Facing { get; private set; } = 1; public bool Grounded { get; private set; } public bool Dead { get; protected set; } public float Muscle { get; private set; } = 1; public Vector2 Vel { get; private set; } public Vector2 GroundVel { get; private set; }
        public Rigidbody GroundRb { get; private set; } public Vector2 GroundP { get; private set; } Vector2 groundN = Vector2.up; float phase, yaw, knocked, airTime, jumpLock, crouchK, total, lastFallV, stepSide = 1; public float AirTime => airTime; protected bool Sliding;
        public Gun Gun; protected float Limp; bool slick = true; public float SupportScale = 1; public virtual bool TwoHands => Gun && Gun.D.TwoHands; protected float ArmKick;
        public Vector2 Pos => this[Limb.Pelvis].Rb.position; public Vector2 Chest => this[Limb.Torso].Rb.worldCenterOfMass; public bool Has(Limb l) => P[(int)l] && !P[(int)l].Off; public float LegLen => (L1 + L2 + Ankle) * S; public Vector2 HeadPos => Has(Limb.Head) ? (Vector2)this[Limb.Head].Rb.worldCenterOfMass : Chest + Vector2.up * .4f * S;

        // ---------------------------------------------------------------- building the body
        protected void Build(Vector2 feet, int layer, Material mat)
        {
            Layer = layer; Mat = mat; float s = S, m = Mass / 70f; Vector3 o = new Vector3(feet.x, feet.y + LegLen * .97f, 0);
            var pe = Add(Limb.Pelvis, null, o, .24f, .20f, .26f, 0, 11 * m, 0); var to = Add(Limb.Torso, pe, o + V(0, .1f), .27f, .46f, .3f, .23f, 21 * m, 55); Add(Limb.Head, to, o + V(0, .1f + Neck), .28f, .3f, .28f, .17f, 5 * m, 30);
            foreach (int side in new[] { 0, 2 }) { var a = Add(Limb.ArmR + side, to, o + V(0, .1f + Shoulder), .11f, UA, .11f, -UA / 2, 2.4f * m, 45); Add(Limb.ForeR + side, a, o + V(0, .1f + Shoulder - UA), .1f, FA, .1f, -FA / 2, 1.8f * m, 40); }
            foreach (int side in new[] { 0, 3 }) { var a = Add(Limb.ThighR + side, pe, o + V(0, -.02f), .15f, L1, .15f, -L1 / 2, 6.5f * m, 32); var b = Add(Limb.ShinR + side, a, o + V(0, -.02f - L1), .12f, L2, .12f, -L2 / 2, 4 * m, 32); Add(Limb.FootR + side, b, o + V(0, -.02f - L1 - L2), .27f, .09f, .13f, -.045f, 1.6f * m, 30); }
            total = 0; foreach (var p in P) total += p.Rb.mass; SetFacing(1, true); foreach (var p in P) Dress(p, p.Yaw); foreach (var p in P) p.Skin = p.Yaw.GetComponentsInChildren<Renderer>();
            Vector3 V(float x, float y) => new Vector3(x, y) * s;
        }
        Part Add(Limb id, Part parent, Vector3 at, float w, float h, float d, float mid, float mass, float omega)
        {
            var g = new GameObject(id.ToString()) { layer = Layer }; g.transform.SetParent(transform, false); g.transform.position = at; var p = g.AddComponent<Part>(); P[(int)id] = p; p.H = this; p.Id = id; p.Parent = parent; float s = S;
            if (id == Limb.Head) { var c = g.AddComponent<SphereCollider>(); c.radius = .16f * s; c.center = new Vector3(0, mid * s); p.Col = c; }
            else if (id >= Limb.FootR && (id == Limb.FootR || id == Limb.FootL) || id == Limb.Pelvis) { var c = g.AddComponent<BoxCollider>(); c.size = new Vector3(w, h, d) * s; c.center = new Vector3(0, mid * s); p.Col = c; }
            else { var c = g.AddComponent<CapsuleCollider>(); c.radius = w * .5f * s; c.height = h * s + (id == Limb.Torso ? .06f : w) * s; c.center = new Vector3(0, mid * s); p.Col = c; }
            p.Col.sharedMaterial = Mats.Slick; var r = g.AddComponent<Rigidbody>(); p.Rb = r; r.mass = mass; r.interpolation = RigidbodyInterpolation.Interpolate; r.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY; r.solverIterations = 16; r.solverVelocityIterations = 6; r.maxAngularVelocity = 40; r.maxDepenetrationVelocity = 6; r.angularDamping = .3f; r.linearDamping = .02f; r.collisionDetectionMode = id <= Limb.Head ? CollisionDetectionMode.Continuous : CollisionDetectionMode.Discrete;
            r.centerOfMass = new Vector3(0, mid * s); r.inertiaTensor = Vector3.one * Mathf.Max(mass * (h * h + w * w) * s * s / 12, mass * .018f * s * s); r.inertiaTensorRotation = Quaternion.identity;
            p.Yaw = new GameObject("skin").transform; p.Yaw.SetParent(g.transform, false);
            if (parent)
            {
                var j = g.AddComponent<ConfigurableJoint>(); p.J = j; j.connectedBody = parent.Rb; j.autoConfigureConnectedAnchor = true; j.anchor = Vector3.zero; j.axis = Vector3.forward; j.secondaryAxis = Vector3.up; j.xMotion = j.yMotion = j.zMotion = ConfigurableJointMotion.Locked; j.angularXMotion = ConfigurableJointMotion.Limited; j.angularYMotion = j.angularZMotion = ConfigurableJointMotion.Free; /* the bodies are already held in the plane; locking twice makes the solver explode */ j.rotationDriveMode = RotationDriveMode.XYAndZ; j.enablePreprocessing = false;
                float I = id switch { Limb.Torso => 4.5f, Limb.Head => .2f, Limb.ArmR or Limb.ArmL => .62f, Limb.ForeR or Limb.ForeL => .22f, Limb.ThighR or Limb.ThighL => 1.9f, Limb.ShinR or Limb.ShinL => .5f, _ => .06f }; float om = omega / Mathf.Sqrt(s); p.K = I * om * om * mass / BaseMass(id) * s * s; p.D = 2 * .75f * I * om * mass / BaseMass(id) * s * s;
            }
            return p;
        }
        static float BaseMass(Limb id) => id switch { Limb.Torso => 21, Limb.Head => 5, Limb.ArmR or Limb.ArmL => 2.4f, Limb.ForeR or Limb.ForeL => 1.8f, Limb.ThighR or Limb.ThighL => 6.5f, Limb.ShinR or Limb.ShinL => 4, _ => 1.6f };
        /// <summary>Puts the visible shape on a bone. Drawn facing right; +y is up the bone, limbs hang down.</summary>
        protected abstract void Dress(Part p, Transform t);
        void SetFacing(int f, bool now = false)
        {
            Facing = f; if (now) yaw = f > 0 ? 0 : 180;
            this[Limb.ThighR].Limit(-60 * f, 135 * f); this[Limb.ThighL].Limit(-60 * f, 135 * f); this[Limb.ShinR].Limit(2 * f, -145 * f); this[Limb.ShinL].Limit(2 * f, -145 * f); foreach (var l in new[] { Limb.FootR, Limb.FootL }) { this[l].Limit(-60 * f, 45 * f); if (this[l].Col is BoxCollider b) b.center = new Vector3(.055f * f, -.045f, 0) * S; }
            this[Limb.ForeR].Limit(-4 * f, 150 * f); this[Limb.ForeL].Limit(-4 * f, 150 * f); this[Limb.Torso].Limit(-50, 50); this[Limb.Head].Limit(-55, 55); foreach (var l in new[] { Limb.ArmR, Limb.ArmL }) if (this[l].J) this[l].J.angularXMotion = ConfigurableJointMotion.Free;
        }

        // ---------------------------------------------------------------- moving
        public void Jump() => jumpWish = Time.fixedTime; public void Knock(float t) { knocked = Mathf.Max(knocked, t); }
        public bool Knocked => knocked > 0 || Muscle < .55f; public float LastLand;
        protected virtual void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime; Vector2 mom = Vector2.zero; float mm = 0; foreach (var p in P) if (p && !p.Off) { mom += (Vector2)p.Rb.linearVelocity * p.Rb.mass; mm += p.Rb.mass; } if (mm <= 0) return; Vel = mom / mm; total = mm;
            Think(dt); knocked -= dt; bool limp = Dead || knocked > 0 || Limp > 0; Muscle = Mathf.MoveTowards(Muscle, limp ? 0 : 1, dt * (limp ? 14 : 1.7f)); if (slick == limp) { slick = !limp; foreach (var p in P) if (p && !p.Off) p.Col.sharedMaterial = slick ? Mats.Slick : Mats.Grip; }
            Ground(); airTime = Grounded ? 0 : airTime + dt; if (Grounded) coyote = Time.fixedTime; if (!Grounded) lastFallV = Vel.y;
            if (Muscle > .02f) { Balance(dt); Legs(dt); Arms(dt); } else foreach (var p in P) if (p) p.Pull(p.Id is Limb.ShinR or Limb.ShinL ? -12 * Facing : 0, .012f);
            if (!Dead && Muscle > .7f) { float dx = Aim.x - Pos.x; if (Mathf.Abs(dx) > .12f && dx * Facing < 0) SetFacing(-Facing); }
        }
        protected virtual void Think(float dt) { }
        protected int Legs2 => (Has(Limb.ThighR) && Has(Limb.ShinR) ? 1 : 0) + (Has(Limb.ThighL) && Has(Limb.ShinL) ? 1 : 0);
        static readonly RaycastHit[] hits = new RaycastHit[8];
        void Ground()
        {
            Grounded = false; GroundRb = null; GroundVel = Vector2.zero; jumpLock -= Time.fixedDeltaTime; if (jumpLock > 0) return; var pe = this[Limb.Pelvis].Rb.position; float reach = LegLen * (Vel.y < -1 ? 1.06f : 1.2f), best = -1e9f; bool had = airTime < .05f; if (!had) reach = LegLen * 1.0f;
            for (int i = -1; i <= 1; i++)
            {
                var o = new Vector3(pe.x + i * .15f * S + (i == 1 && Mathf.Abs(Move) > .1f ? 0 : 0), pe.y + .1f * S, 0); int n = Physics.SphereCastNonAlloc(o, .07f * S, Vector3.down, hits, reach + .1f * S - .07f * S, Mats.Solid, QueryTriggerInteraction.Ignore);
                for (int k = 0; k < n; k++) { var h = hits[k]; if (h.distance <= 0 || h.normal.y < .55f) continue; if (h.point.y > best) { best = h.point.y; GroundP = h.point; groundN = h.normal; GroundRb = h.rigidbody; Grounded = true; } }
            }
            if (Grounded && GroundRb) { var mv = GroundRb.GetComponent<Mover>(); GroundVel = mv ? mv.Vel : (Vector2)GroundRb.GetPointVelocity(GroundP); if (GroundVel.sqrMagnitude > 400) GroundVel = Vector2.zero; }
        }
        float Target => LegLen * (Sliding ? .5f : Mathf.Lerp(.965f, .62f, crouchK));
        void Balance(float dt)
        {
            var pel = this[Limb.Pelvis]; var tor = this[Limb.Torso]; float mu = Muscle * Muscle; int legs = Legs2; float g = -Physics.gravity.y; Vector2 rel = Vel - GroundVel; crouchK = Mathf.MoveTowards(crouchK, Crouch ? 1 : 0, dt * 7);
            bool wasSliding = Sliding; Sliding = Crouch && Grounded && Mathf.Abs(rel.x) > (Sliding ? 2.2f : 4.6f) && Muscle > .8f; if (Sliding && !wasSliding) { Push(new Vector2(Mathf.Sign(rel.x) * 2.2f, 0)); OnSlide(); }
            // the jump
            if (Time.fixedTime - jumpWish < .13f && Time.fixedTime - coyote < .1f && Muscle > .6f && legs > 0 && jumpLock <= 0)
            {
                float v = JumpV * (legs == 1 ? .6f : 1); float dv = Mathf.Max(0, v + Mathf.Max(0, GroundVel.y) * .6f - Vel.y); Push(new Vector2(0, dv)); if (GroundRb && !GroundRb.isKinematic) GroundRb.AddForceAtPosition(Vector3.down * Mathf.Min(total * dv, GroundRb.mass * 4), GroundP, ForceMode.Impulse); jumpWish = -9; coyote = -9; jumpLock = .16f; Grounded = false; Sliding = false; OnJump();
            }
            // hands on the edge: if the jump was a little short, the arms pull the body up
            grab -= dt; if (CanClimb && !Grounded && Mathf.Abs(Move) > .3f && Vel.y < 3.5f && Muscle > .7f && grab < 0)
            {
                float s = Mathf.Sign(Move); Vector3 o = pel.Rb.position; if ((Physics.Raycast(o + Vector3.down * .35f, Vector3.right * s, .55f, Mats.Solid, QueryTriggerInteraction.Ignore) || Physics.Raycast(o + Vector3.up * .25f, Vector3.right * s, .55f, Mats.Solid, QueryTriggerInteraction.Ignore)) && Physics.Raycast(o + new Vector3(s * .5f, 1.4f, 0), Vector3.down, out var e, 2f, Mats.Solid, QueryTriggerInteraction.Ignore) && e.normal.y > .7f && !Physics.Raycast(e.point + Vector3.up * .1f, Vector3.up, 1.3f, Mats.Solid, QueryTriggerInteraction.Ignore))
                { float rise = Mathf.Sqrt(2 * g * (e.point.y + LegLen * .8f - o.y + .12f)); grab = .4f; Edge = e.point; edgeT = .3f; Push(new Vector2(s * 1.2f, Mathf.Max(0, rise - Vel.y))); OnGrab(); }
            }
            if (!Grounded && !JumpHeld && Vel.y > 3 && airTime < .5f && cutJump && edgeT < 0) Push(new Vector2(0, -Vel.y * 5.5f * dt));
            // legs carry the body: a damped spring between the hips and the ground, with an equal push down on whatever is there
            if (Grounded && legs > 0)
            {
                float h = pel.Rb.position.y - GroundP.y, om = 17f / Mathf.Sqrt(S), a = g + om * om * (Target - h) - 1.7f * om * (Vel.y - GroundVel.y); a = Mathf.Clamp(a, 0, g * 5) * mu * (legs == 2 ? 1 : .82f + .3f * Mathf.Sin(Time.time * 11)) * SupportScale; float f = a * total; pel.Rb.AddForce(0, f * .5f, 0); tor.Rb.AddForce(0, f * .5f, 0);
                if (GroundRb && !GroundRb.isKinematic) GroundRb.AddForceAtPosition(Vector3.down * Mathf.Min(f, total * g * 1.3f), GroundP); if (lastFallV < -5) { LastLand = -lastFallV; OnLand(-lastFallV); lastFallV = 0; }
            }
            // running: a push at the hips and chest, limited, so heavy things and recoil still win
            float want = Move * Speed * Mathf.Lerp(1, .45f, crouchK) * (legs == 2 ? 1 : legs == 1 ? .4f : .12f); Vector2 tan = Grounded ? new Vector2(groundN.y, -groundN.x) : Vector2.right; float vt = Vector2.Dot(rel, tan), acc;
            if (Grounded) acc = Sliding ? Mathf.Clamp((0 - vt) * .8f, -4, 4) : Mathf.Clamp((want - vt) * 13, -52, 52); else { acc = Mathf.Abs(Move) > .05f ? Mathf.Clamp((want - vt) * 6, -24, 24) : Mathf.Clamp(-vt * 1.2f, -6, 6); if (Mathf.Abs(vt) > Mathf.Abs(want) && vt * want > 0) acc *= .15f; }
            acc *= mu * AccScale; if (Grounded && legs == 0) acc *= .5f; var fv = tan * acc * total; pel.Rb.AddForce(fv * .5f); tor.Rb.AddForce(fv * .5f); if (Grounded && GroundRb && !GroundRb.isKinematic) GroundRb.AddForceAtPosition(-Vector2.ClampMagnitude(fv, GroundRb.mass * 9), GroundP);
            // staying upright
            float lean = -Mathf.Clamp(rel.x * 1.5f + acc * .22f, -22, 22); if (Sliding) lean = 34 * Mathf.Sign(rel.x); lean -= crouchK * 16 * Facing * (Sliding ? 0 : 1); if (!Grounded) lean = -Mathf.Clamp(Vel.x * 1.1f, -14, 14); lean += Sway * 6; float up = mu * (Grounded ? 1 : .55f) * (legs == 0 ? 0 : legs == 1 ? .5f : 1);
            Upright(pel, lean * .55f, 1700 * up, 76); Upright(tor, lean, 1500 * up, 70); tor.Pull(Mathf.DeltaAngle(0, lean * .45f), .25f + .75f * Muscle);
            float el = Mathf.Atan2(Aim.y - HeadPos.y, Mathf.Abs(Aim.x - HeadPos.x) + .3f) * Mathf.Rad2Deg; if (Has(Limb.Head)) this[Limb.Head].PullWorld(Mathf.Clamp(el * .7f, -38, 45) * Facing + lean * .3f, Muscle);
        }
        protected bool cutJump = true, CanClimb; float grab, edgeT; protected Vector2 Edge; protected virtual void OnGrab() { } protected float Sway, AccScale = 1;
        static void Upright(Part p, float target, float k, float d) { float e = Mathf.DeltaAngle(p.Angle, target) * Mathf.Deg2Rad; p.Rb.AddTorque(0, 0, k * e - d * Mathf.Min(1, k / 300) * p.Rb.angularVelocity.z, ForceMode.Acceleration); }
        /// <summary>Changes the speed of the whole body at once.</summary>
        public void Push(Vector2 dv) { foreach (var p in P) if (p && !p.Off) p.Rb.AddForce(dv, ForceMode.VelocityChange); if (Gun && Gun.Rb) Gun.Rb.AddForce(dv, ForceMode.VelocityChange); }

        // ---------------------------------------------------------------- legs: where should each foot be?
        void Legs(float dt)
        {
            float vx = Vel.x - GroundVel.x, av = Mathf.Abs(vx), run = Mathf.InverseLerp(2.5f, 6, av / Mathf.Sqrt(S)), half = Mathf.Clamp(.2f + .085f * av / Mathf.Sqrt(S), .2f, .7f) * S, duty = Mathf.Lerp(.6f, .42f, run), walk = Mathf.Clamp01((av - .25f) / .8f); int legs = Legs2;
            float old = phase; if (Grounded) phase = Mathf.Repeat(phase + av * duty / (2 * half) * dt, 1); if (Grounded && walk > .3f && (Mathf.Floor(old * 2) != Mathf.Floor(phase * 2))) { stepSide = -stepSide; OnStep(av); }
            var hip = this[Limb.Pelvis].Rb.position + this[Limb.Pelvis].Rb.rotation * new Vector3(0, -.02f * S);
            for (int i = 0; i < 2; i++)
            {
                var th = P[(int)(i == 0 ? Limb.ThighR : Limb.ThighL)]; var sh = P[(int)(i == 0 ? Limb.ShinR : Limb.ShinL)]; var ft = P[(int)(i == 0 ? Limb.FootR : Limb.FootL)]; if (!th || th.Off) continue; Vector2 t; float foot = 0, k = Muscle;
                if (Grounded && !Sliding)
                {
                    float q = Mathf.Repeat(phase + i * .5f, 1), dir = Mathf.Sign(vx), x, lift = 0; if (q < duty) { x = half * (1 - 2 * q / duty); foot = q > duty * .7f ? -Mathf.InverseLerp(duty * .7f, duty, q) * 35 * run : 0; } else { float u = (q - duty) / (1 - duty); float e = u * u * (3 - 2 * u); x = half * (-1 + 2 * e); lift = Mathf.Sin(u * Mathf.PI) * (.1f + .22f * run) * S * (u < .5f ? 1.25f : 1); foot = Mathf.Lerp(-50 * run - 10, 16, u); }
                    float idle = (i == 0 ? -1 : 1) * (.13f + .07f * crouchK) * S * Facing; x = Mathf.Lerp(idle, x * dir + vx * .035f, walk); lift *= walk; foot *= walk * (dir == Facing ? 1 : -.4f);
                    float gx = hip.x + x, gy = GroundP.y; if (Physics.Raycast(new Vector3(gx, hip.y, 0), Vector3.down, out var h, LegLen + .35f * S, Mats.Solid, QueryTriggerInteraction.Ignore)) gy = Mathf.Max(h.point.y, GroundP.y - .4f * S); else gy -= .1f * S;
                    t = new Vector2(gx, gy + Ankle * S + lift);
                }
                else if (Sliding) { t = (Vector2)hip + new Vector2(Mathf.Sign(vx) * (i == 0 ? .72f : .5f), i == 0 ? -.28f : -.36f) * S; foot = 30 * (Mathf.Sign(vx) == Facing ? 1 : -1); }
                else { float r = Mathf.InverseLerp(-6, 5, Vel.y), fwd = Facing * (i == 0 ? -1 : 1); float sp = Mathf.Clamp(av / 6, .25f, 1); t = (Vector2)hip + Vector2.Lerp(new Vector2(fwd * .16f + vx * .012f, i == 0 ? -.76f : -.7f), new Vector2(fwd > 0 == Facing > 0 ? Facing * .3f * sp : -Facing * .3f * sp, i == 0 ? -.62f : -.42f), r) * S; foot = -25 * r; k *= .7f; }
                Solve(hip, t, L1 * S, L2 * S, Facing, out float a, out float b); th.PullWorld(a, k); if (sh && !sh.Off) sh.Pull(b, k); if (ft && !ft.Off) ft.PullWorld(foot * Facing + (Grounded ? Mathf.Atan2(-groundN.x, groundN.y) * Mathf.Rad2Deg : 0), k);
            }
        }
        /// <summary>Two bones, one target: returns the world angle of the first and the bend of the second (0 = hanging straight down).</summary>
        static void Solve(Vector2 from, Vector2 to, float l1, float l2, int bend, out float a, out float b)
        {
            Vector2 d = to - from; float r = Mathf.Clamp(d.magnitude, Mathf.Abs(l1 - l2) + .02f, (l1 + l2) * .998f); float line = Mathf.Atan2(d.x, -d.y) * Mathf.Rad2Deg; float A = Mathf.Acos(Mathf.Clamp((l1 * l1 + r * r - l2 * l2) / (2 * l1 * r), -1, 1)) * Mathf.Rad2Deg, B = Mathf.Acos(Mathf.Clamp((l1 * l1 + l2 * l2 - r * r) / (2 * l1 * l2), -1, 1)) * Mathf.Rad2Deg; a = line + bend * A; b = -bend * (180 - B);
        }

        // ---------------------------------------------------------------- arms: hold the gun where you are looking
        protected virtual void Arms(float dt)
        {
            ArmKick = Mathf.MoveTowards(ArmKick, 0, dt * 5); var tor = this[Limb.Torso].Rb; Vector2 sh = tor.position + tor.rotation * new Vector3(0, Shoulder * S); float mus = Muscle * Mathf.Lerp(1, .35f, ArmKick); float ph = phase * Mathf.PI * 2, sw = Mathf.Clamp01(Mathf.Abs(Vel.x) / 4);
            if (Has(Limb.ArmR) && Gun && Gun.Rb)
            {
                Vector2 d = (Aim - sh).normalized; float reach = Gun.D.Reach * S; Vector2 hand = sh + d * reach + Vector2.down * .05f * S; Solve(sh, hand, UA * S, FA * S, -Facing, out float a, out float b); this[Limb.ArmR].PullWorld(a, mus); if (Has(Limb.ForeR)) { this[Limb.ForeR].Pull(b, mus); Gun.Point(Mathf.Atan2(Aim.y - Gun.Rb.position.y, Aim.x - Gun.Rb.position.x) * Mathf.Rad2Deg, mus); }
            }
            else if (Has(Limb.ArmR)) Swing(Limb.ArmR, Limb.ForeR, ph, sw, mus);
            if (!Has(Limb.ArmL)) return; edgeT -= dt; if (edgeT > 0 && Has(Limb.ForeL)) { Solve(sh, Edge, UA * S, FA * S, -Facing, out float ea, out float eb); this[Limb.ArmL].PullWorld(ea, 1.4f); this[Limb.ForeL].Pull(eb, 1.4f); return; }
            if (TwoHands && Has(Limb.ForeR) && Has(Limb.ForeL) && Gun && Gun.Rb) { Vector2 hand = Gun.Rb.position + Gun.Rb.rotation * new Vector3(Gun.D.Fore * S, -.03f * S); Solve(sh, hand, UA * S, FA * S, -Facing, out float a, out float b); this[Limb.ArmL].PullWorld(a, mus * .6f); this[Limb.ForeL].Pull(b, mus * .6f); }
            else Swing(Limb.ArmL, Limb.ForeL, ph + Mathf.PI, sw, mus);
        }
        void Swing(Limb up, Limb fo, float ph, float sw, float mus)
        {
            float a, b; if (!Grounded) { a = Mathf.Lerp(-35, 100, Mathf.InverseLerp(4, -9, Vel.y)) * -Facing * (up == Limb.ArmL ? 1 : -1); b = 35 * Facing; } else { a = Mathf.Lerp(6, Mathf.Sin(ph) * 48, sw) * Facing * Mathf.Sign(Vel.x * Facing + .01f); b = Mathf.Lerp(18, 82, sw) * Facing; }
            this[up].PullWorld(a, mus * .5f); if (Has(fo)) this[fo].Pull(b, mus * .5f);
        }

        // ---------------------------------------------------------------- being hit
        public virtual void OnHit(Part p, Hit h) { }
        public virtual void OnBump(Part p, Collision c) { }
        protected virtual void OnStep(float speed) { } protected virtual void OnJump() { } protected virtual void OnLand(float v) { } protected virtual void OnSlide() { }
        /// <summary>Tears a limb off. It keeps its own physics and everything that hangs on it.</summary>
        public void Detach(Limb id, Vector2 push)
        {
            var p = this[id]; if (!p || p.Off || !p.J) return; Destroy(p.J); p.J = null; if (Gun && (id is Limb.ArmR or Limb.ForeR)) DropGun();
            foreach (var q in P) if (q && !q.Off) { var r = q; while (r && r != p) r = r.Parent; if (r) { q.Off = true; q.gameObject.layer = Mats.LDebris; q.Col.sharedMaterial = Mats.Grip; if (q.J) q.J.angularXDrive = new JointDrive { positionDamper = q.D * .1f, maximumForce = 1e6f }; q.Rb.constraints = RigidbodyConstraints.FreezePositionZ; q.Rb.constraints = q.J ? RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY : RigidbodyConstraints.None; q.Rb.AddForce(push * Random.Range(.6f, 1.2f), ForceMode.VelocityChange); q.Rb.AddTorque(Fx.Rnd(9), ForceMode.VelocityChange); } }
        }
        public void Kicked(float a) => ArmKick = Mathf.Min(1, ArmKick + a);
        public void DropGun() { if (Gun) { Gun.Drop(); Gun = null; } }
        protected virtual void Update()
        {
            yaw = Mathf.MoveTowards(yaw, Facing > 0 ? 0 : 180, Time.deltaTime * 900); var q = Quaternion.Euler(0, yaw, 0); foreach (var p in P) if (p && !p.Off) p.Yaw.localRotation = q; if (Gun) Gun.Roll(yaw);
        }
        /// <summary>Moves the whole body somewhere else, keeping its pose.</summary>
        public void Teleport(Vector2 feet) { Vector3 d = new Vector3(feet.x, feet.y + LegLen, 0) - this[Limb.Pelvis].Rb.position; foreach (var p in P) if (p) { p.Rb.position += d; p.transform.position += d; p.Rb.linearVelocity = Vector3.zero; p.Rb.angularVelocity = Vector3.zero; } if (Gun && Gun.Rb) { Gun.Rb.position += d; Gun.transform.position += d; Gun.Rb.linearVelocity = Vector3.zero; } Physics.SyncTransforms(); }
    }
}
