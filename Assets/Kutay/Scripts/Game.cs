using System.Collections.Generic;
using UnityEngine;

namespace Kutay
{
    /// <summary>The whole game: title, playing, falling, getting up, winning.</summary>
    public class Game : MonoBehaviour
    {
        public enum Mode { Title, Story, Play, Pause, Win } public static Mode State; static Game I; public static bool God, Easy; public static Material DeadMat;
        public class Tally { public int Kills, Deaths, Limbs, Shots, Hits, Broken, Score; public float Time; } public static Tally Stats = new Tally(); public static float HitMark; static float stop; static string say; static float sayT; static int check; static List<GunDef> guns; static Dictionary<string, int> ammo = new Dictionary<string, int>(); static int cur;
        struct Pop { public Vector2 p; public string s; public float t; } static readonly List<Pop> pops = new List<Pop>(); float t, winT, storyT, thunder = 6, fade = 1, combo; int chain, menu; static bool fell; Vector2 look; bool reloading; static readonly Color32 White = new Color32(244, 246, 255, 255), Dim = new Color32(135, 146, 174, 255), Pink = new Color32(232, 56, 138, 255), Cyan = new Color32(92, 200, 242, 255), Gold = new Color32(255, 195, 107, 255), Red = new Color32(199, 48, 58, 255), Green = new Color32(47, 196, 156, 255), Dark = new Color32(13, 11, 30, 200);
        void Awake()
        {
            I = this; Application.targetFrameRate = Application.platform == RuntimePlatform.WebGLPlayer ? -1 : 120; QualitySettings.vSyncCount = 1; Physics.gravity = new Vector3(0, -22, 0); Time.fixedDeltaTime = .01f; Time.maximumDeltaTime = .05f; Physics.defaultSolverIterations = 10; Physics.defaultSolverVelocityIterations = 3; Physics.defaultMaxDepenetrationVelocity = 6; Physics.sleepThreshold = .01f; Physics.bounceThreshold = 1.2f;
            Lang.Tr = PlayerPrefs.GetInt("tr", 1) == 1; Easy = PlayerPrefs.GetInt("easy", 0) == 1; Mats.Init(); DeadMat = new Material(Mats.Actor); DeadMat.SetFloat("_Glow", .06f); DeadMat.SetFloat("_Rim", .4f); DeadMat.SetFloat("_Lift", 1.2f); Light(); Pixels.Create(); Hud.Create(Pixels.I.Root); Snd.Create(); Fx.Create(); Shots.Create(); Casings.Create(); GameInput.Init(); City.Build(null); State = Mode.Title; check = 0; guns = null; Stats = new Tally(); Make(); Pixels.I.Snap(new Vector3(1.6f, 3.6f, 0)); Snd.Music("title"); foreach (var a in System.Environment.GetCommandLineArgs()) if (a == "-bot") gameObject.AddComponent<Bot>();
        }
        void Light()
        {
            var s = new GameObject("Moon").AddComponent<Light>(); s.type = LightType.Directional; s.transform.rotation = Quaternion.Euler(48, -38, 0); s.color = new Color(.55f, .62f, 1); s.intensity = .62f; s.shadows = LightShadows.Hard; s.shadowStrength = .8f; RenderSettings.sun = s; RenderSettings.fog = false;
            void V(string n, uint h, float k = 1) { Color c = ((Color)Mb.Hex(h)).linear * k; Shader.SetGlobalVector(n, c); } V("_K_AmbTop", 0x4b4f9a, .62f); V("_K_AmbMid", 0x4a2f7a, .5f); V("_K_AmbLow", 0x8a2f70, .42f); V("_K_Fog", 0x2a2468, .5f); V("_K_SkyLow", 0xa03080, .5f); V("_K_SkyMid", 0x35308a, .42f); V("_K_SkyTop", 0x0d1236, .7f); Shader.SetGlobalVector("_K_FogParams", new Vector4(3, 70, .72f, -2.5f));
        }
        void Make() { pops.Clear(); Level.Build(check); if (Player.I) Destroy(Player.I.gameObject); Player.Spawn(Level.Spawns[check], guns, ammo, cur); look = Vector2.zero; Pixels.I.Snap(Cam(0)); Pixels.I.Hurt = 0; }
        public static void Reach(int i, Vector2 p) { if (i <= check) return; check = i; Save(); Player.I.Heal(25); Say(Lang.T("check")); Snd.Music("play"); }
        static void Save() { guns = new List<GunDef>(Player.I.Guns); ammo = new Dictionary<string, int>(Player.I.Ammo); cur = Player.I.Cur; foreach (var g in guns) if (g.Ammo > 0) ammo[g.Id] = Mathf.Max(ammo.GetValueOrDefault(g.Id), g.Ammo / 2); }
        public static void Blink() => I.fade = 1;
        public static void Say(string s, float d = 2.2f) { say = s; sayT = d; } public static void HitStop(float d) => stop = Mathf.Max(stop, d);
        public static void Kill(Vector2 p, int score) { I.chain = I.combo > 0 ? I.chain + 1 : 1; I.combo = 2.6f; score *= I.chain; Stats.Score += score; pops.Add(new Pop { p = p + Vector2.up * .6f, s = "+" + score + (I.chain > 1 ? " ×" + I.chain : ""), t = 1.1f }); }
        public static void Win() { State = Mode.Win; I.winT = 0; Snd.Music("title"); Snd.Play("win", Player.I.Chest, .9f, 1, true); int b = PlayerPrefs.GetInt("best", 0); Stats.Score += Mathf.Max(0, 12000 - (int)(Stats.Time * 12)); if (Stats.Score > b) PlayerPrefs.SetInt("best", Stats.Score); PlayerPrefs.Save(); }
        /// <summary>For tests: start at a checkpoint with all guns.</summary>
        public static void Debug(int c, bool all = true) { check = c; guns = all ? new List<GunDef> { GunDef.Pistol, GunDef.Smg, GunDef.Shotgun, GunDef.Rocket } : null; ammo = new Dictionary<string, int> { { "smg", 300 }, { "shotgun", 36 }, { "rocket", 12 } }; cur = 0; Time.timeScale = 1; I.Make(); State = Mode.Play; I.fade = 1; Snd.Music("play"); }
        /// <summary>The web page calls this for ?lang=en.</summary>
        public void UseEnglish() => Lang.Tr = false;
        /// <summary>Lets the test pilot play in the browser: kutay.SendMessage('Kutay (press Play)', 'Pilot', 5).</summary>
        public void Pilot(int checkpoint) { if (!GetComponent<Bot>()) gameObject.AddComponent<Bot>(); Debug(checkpoint, checkpoint > 1); }
        void Begin() { check = 0; Boss.Tries = 0; guns = null; ammo.Clear(); cur = 0; Stats = new Tally(); Make(); State = Mode.Play; fade = 1; Snd.Music("play"); }
        Vector3 Cam(float dt)
        {
            var p = Player.I; Vector2 c = p.Pos + new Vector2(0, 1.5f); Vector2 a = p.Dead ? Vector2.zero : Vector2.ClampMagnitude((p.Aim - p.Pos) * .22f, 2.1f) + new Vector2(Mathf.Clamp(p.Vel.x * .16f, -1.4f, 1.4f), Mathf.Clamp(p.Vel.y * .05f, -.8f, .3f)); look = dt <= 0 ? a : Vector2.Lerp(look, a, 1 - Mathf.Exp(-dt * 3.4f)); Vector2 f = c + look; Pixels.I.View = 9.8f; if (Level.BossOn) { Pixels.I.View = 12.6f; if (Boss.I) { f = Vector2.Lerp(f, new Vector2(Mathf.Lerp(p.Pos.x, Boss.I.Pos.x, .4f), Level.BossY + 4.9f), .6f); } } f.y = Mathf.Max(f.y, p.Pos.x > 114 && p.Pos.x < 125 ? -1 : 1.4f); f.x = Mathf.Max(f.x, -4.5f); return f;
        }
        void Update()
        {
            float dt = Clock.Dt; dt = Mathf.Min(dt, .05f); t += dt; var pl = Player.I; if (!pl) return; GameInput.Read(pl.Chest); if (GameInput.Mute) Snd.Mute(!Snd.Muted); if (GameInput.Full) Full(); if (GameInput.Language && State != Mode.Play) Lang.Set(!Lang.Tr);
            thunder -= dt; if (thunder < 0) { thunder = Random.Range(9f, 22); Pixels.I.Lightning(Random.Range(.4f, 1)); Snd.Play("thunder", Pixels.I.Focus, Random.Range(.25f, .5f), Random.Range(.8f, 1.1f), true); }
            switch (State)
            {
                case Mode.Title: Title(); break; case Mode.Story: Story(dt); break; case Mode.Play: Play(dt); break; case Mode.Pause: Paused(); break; case Mode.Win: Won(dt); break;
            }
            float slow = State == Mode.Play ? (pl.Dead ? .35f : pl.Slowing ? .28f : 1) : State == Mode.Pause ? 0 : 1; stop -= dt; if (State != Mode.Pause && stop > 0) slow = .04f; Time.timeScale = slow <= .05f ? slow : Mathf.MoveTowards(Mathf.Max(.05f, Time.timeScale), slow, dt * 7); Pixels.I.Slow = Mathf.MoveTowards(Pixels.I.Slow, State == Mode.Play && pl.Slowing ? 1 : 0, dt * 5); Pixels.I.Hurt = Mathf.MoveTowards(Pixels.I.Hurt, pl.Hp < 30 && State == Mode.Play ? .32f + .12f * Mathf.Sin(t * 6) : 0, dt * 1.6f); if (!reloading) fade = Mathf.MoveTowards(fade, 0, dt * 1.6f); Pixels.I.Fade = fade; HitMark = Mathf.Max(0, HitMark - dt * 6);
            if (State != Mode.Title) { var f = Cam(dt); if (State == Mode.Win && Cat.I) { f = Vector2.Lerp(pl.Pos, Cat.I.transform.position, .5f) + new Vector2(winT > 2.6f ? 2.6f : 0, 2.2f); Pixels.I.View = 8; } Pixels.I.Focus = Vector3.Lerp(Pixels.I.Focus, f, 1 - Mathf.Exp(-dt * (State == Mode.Win ? 2 : 9))); }
            Cursor(); if (Hud.I.W < Hud.I.Ht * .95f) { Hud.I.Panel(Hud.I.W / 2 - 84, Hud.I.Ht - 60, 168, 26); Hud.I.Text(Lang.T("rotate"), Hud.I.W / 2, Hud.I.Ht - 50, Gold, .5f); }
        }
        static void Full() { Screen.fullScreen = !Screen.fullScreen; }
        void Title()
        {
            var h = Hud.I; float cx = h.W / 2f; Player.I.Move = 0; Player.I.Aim = Player.I.Chest + new Vector2(4, 1.2f + Mathf.Sin(t * .7f)); Pixels.I.View = 10.2f; Pixels.I.Focus = new Vector3(1.6f + Mathf.Sin(t * .23f) * .5f, 3.75f, 0); bool touch = GameInput.Mode == GameInput.Kind.Touch;
            h.Rect(0, 0, h.W, 62, new Color32(7, 6, 15, 150)); h.Text(Lang.T("tag"), cx, 44, White, .5f); if (Mathf.Repeat(t, 1.2f) < .85f) h.Text(Lang.T(touch ? "press_t" : "press"), cx, 26, Gold, .5f); h.Text("L: " + (Lang.Tr ? "ENGLISH" : "Türkçe"), 8, 8, Dim); h.Text("M: " + Lang.T("sound") + " " + Lang.T(Snd.Muted ? "off" : "on"), h.W - 8, 8, Dim, 1); int b = PlayerPrefs.GetInt("best", 0); if (b > 0) h.Text(Lang.T("best") + " " + b, cx, 8, Cyan, .5f);
            if (GameInput.Clicked(0, 0, 90, 20)) { Lang.Set(!Lang.Tr); return; } if (GameInput.Clicked(h.W - 90, 0, 90, 20)) { Snd.Mute(!Snd.Muted); return; } if (t > .6f && (GameInput.Click || GameInput.Ok)) { State = Mode.Story; storyT = 0; Snd.Play("start", Vector2.zero, .8f, 1, true); }
        }
        void Story(float dt)
        {
            storyT += dt; var h = Hud.I; Player.I.Move = 0; h.Rect(0, 0, h.W, h.Ht, new Color32(7, 6, 15, (byte)(Mathf.Clamp01(storyT * 2) * 235))); for (int i = 0; i < 3; i++) { float a = Mathf.Clamp01((storyT - .5f - i * 1.7f) * 2); if (a > 0) { Color32 c = i == 2 ? Pink : White; c.a = (byte)(a * 255); h.Wrap(Lang.T("story" + (i + 1)), h.W / 2f, h.Ht * .66f - i * 34, h.W - 60, c); } }
            if (storyT > 7 || storyT > .5f && (GameInput.Click || GameInput.Ok)) Begin();
        }
        void Play(float dt)
        {
            var p = Player.I; if (!p.Dead) { Stats.Time += Time.deltaTime; Level.Tick(Time.deltaTime); } if (combo > 0) combo -= Time.deltaTime; if (GameInput.Pause) { State = Mode.Pause; menu = 0; Snd.Play("swap", p.Chest, .5f, 1, true); return; } sayT -= dt; Bars(p);
            if (p.Dead) { if (p.DeadT > .5f) { int k = Stats.Deaths % 3; Hud.I.Text(Lang.T(k == 0 ? "dead" : k == 1 ? "dead2" : "dead3"), Hud.I.W / 2, Hud.I.Ht * .6f, White, .5f, 2); } if (p.DeadT > 1.5f) { reloading = true; fade = Mathf.MoveTowards(fade, 1, dt * 3); if (fade >= 1) { reloading = false; Make(); Snd.Music("play"); } } } else reloading = false;
            if (GameInput.Mode == GameInput.Kind.Touch) Touch();
        }
        void Bars(Player p)
        {
            var h = Hud.I; float y = h.Ht - 16; h.Icon("tea", 7, y - 3, p.Hp < 30 && Mathf.Repeat(t, .4f) < .2f ? Red : new Color32(255, 143, 74, 255)); Bar(20, y, 82, 7, p.Hp / 100, p.Hp < 30 ? Red : Green); h.Icon("clock", 7, y - 14, Cyan); Bar(20, y - 11, 56, 5, p.Focus, Cyan);
            float x = 7, gy = y - 30; for (int i = 0; i < p.Guns.Count; i++) { var g = p.Guns[i]; bool on = i == p.Cur; if (on) h.Rect(x - 2, gy - 3, 20, 14, new Color32(75, 47, 138, 190)); h.Icon(g.Id, x, gy, on ? White : new Color32(91, 103, 133, 255)); x += 22; } if (p.Gun && p.Gun.D.Ammo > 0) { int n = p.Ammo.GetValueOrDefault(p.Gun.D.Id); h.Text(n.ToString(), x + 3, gy + 1, n == 0 ? Red : Gold); }
            h.Text(Stats.Score.ToString(), h.W - 30, y, White, 1); h.Icon("menu", h.W - 18, y, White); if (GameInput.Clicked(h.W - 28, y - 10, 28, 26)) { State = Mode.Pause; menu = 0; } if (combo > 0 && chain > 1) h.Text("×" + chain, h.W - 30, y - 16, Pink, 1, 2);
            if (Boss.I && !p.Dead && Boss.I.Alive) { float w = Mathf.Min(220, h.W - 230), bx = (h.W - w) / 2; h.Text(Lang.T("bossname"), h.W / 2f, h.Ht - 14, Pink, .5f); Bar(bx, h.Ht - 25, w, 7, Boss.I.Core / Boss.I.Max, Pink); }
            float low = GameInput.Mode == GameInput.Kind.Touch ? h.Ht - 58 : 18; string hk = Level.HintAt(p.Pos.x); if (sayT > 0 && !string.IsNullOrEmpty(say)) h.Text(say, h.W / 2f, h.Ht * .74f, Gold, .5f, h.W > 420 ? 2 : 1); if (hk != null && !p.Dead && !Level.BossOn) { if (GameInput.Mode == GameInput.Kind.Touch && Lang.Has("ht" + hk.Substring(1))) hk = "ht" + hk.Substring(1); string s = Lang.T(hk); float w = Mathf.Min(PixelFont.Width(PixelFont.Upper(s, Lang.Tr)) + 16, h.W - 40); bool two = PixelFont.Width(PixelFont.Upper(s, Lang.Tr)) > h.W - 56; h.Rect(h.W / 2f - w / 2, low - 6, w, two ? 31 : 18, Dark); h.Wrap(s, h.W / 2f, low, h.W - 56, White, .5f, true); }
            for (int i = pops.Count - 1; i >= 0; i--) { var q = pops[i]; q.t -= dt2; q.p.y += dt2 * .9f; if (q.t <= 0) { pops.RemoveAt(i); continue; } pops[i] = q; var v = Pixels.I.ToView(q.p); Color32 c = Gold; c.a = (byte)(255 * Mathf.Clamp01(q.t * 3)); h.Text(q.s, v.x * h.W, v.y * h.Ht, c, .5f); }
        }
        static float dt2 => Clock.Dt;
        void Bar(float x, float y, float w, float hh, float k, Color32 c) { var h = Hud.I; h.Rect(x - 1, y - 1, w + 2, hh + 2, new Color32(7, 6, 15, 220)); h.Rect(x, y, w, hh, new Color32(39, 44, 66, 230)); k = Mathf.Clamp01(k); h.Rect(x, y, w * k, hh, c); h.Rect(x, y + hh - 2, w * k, 1, new Color32(255, 255, 255, 110)); }
        void Touch() { GameInput.Layout(); var h = Hud.I; Color32 a = new Color32(244, 246, 255, 80), b = new Color32(244, 246, 255, 170); void Pad(Vector2 o, Vector2 n, bool on) { h.Icon("ring", o.x - 22, o.y - 22, on ? b : a, 4, false); h.Rect(n.x - 5, n.y - 5, 10, 10, on ? Gold : b); } Pad(GameInput.LBase, GameInput.LNow, GameInput.LOn); Pad(GameInput.RBase, GameInput.RNow, GameInput.ROn); foreach (var q in GameInput.Buttons) { int s = q.R > 17 ? 3 : 2; h.Icon("ring", q.P.x - 5.5f * s, q.P.y - 5.5f * s, q.Held ? Gold : b, s, false); var z = h.IconSize(q.Icon); h.Icon(q.Icon, q.P.x - z.x / 2, q.P.y - z.y / 2, White); } }
        bool Item(int i, string s, float y) { var h = Hud.I; float w = 150, x = h.W / 2f - w / 2; if (GameInput.Over(x, y - 5, w, 17)) menu = i; bool on = menu == i; h.Rect(x, y - 5, w, 17, on ? new Color32(75, 47, 138, 255) : new Color32(22, 18, 51, 235)); h.Text(s, h.W / 2f, y, on ? White : Dim, .5f); return GameInput.Clicked(x, y - 5, w, 17) || on && GameInput.Ok; }
        void Paused()
        {
            var h = Hud.I; h.Rect(0, 0, h.W, h.Ht, new Color32(7, 6, 15, 170)); float y = h.Ht * .5f + 84; h.Text(Lang.T("pause"), h.W / 2f, y, Pink, .5f, 2); if (GameInput.Down) menu = (menu + 1) % 6; if (GameInput.Up) menu = (menu + 5) % 6; y -= 26; bool back = GameInput.Pause;
            if (Item(0, Lang.T("resume"), y)) back = true; if (Item(1, Lang.T("sound") + ": " + Lang.T(Snd.Muted ? "off" : "on"), y - 20)) Snd.Mute(!Snd.Muted); if (Item(2, Lang.T("language"), y - 40)) Lang.Set(!Lang.Tr); if (Item(3, Lang.T("assist") + ": " + Lang.T(Easy ? "on" : "off"), y - 60)) { Easy = !Easy; PlayerPrefs.SetInt("easy", Easy ? 1 : 0); } if (Item(4, Lang.T("full"), y - 80)) Full(); if (Item(5, Lang.T("restart"), y - 100)) { Time.timeScale = 1; Begin(); return; } h.Wrap(Lang.T(GameInput.Mode == GameInput.Kind.Touch ? "keys_t" : "keys"), h.W / 2f, y - 126, h.W - 10, Dim); if (back) State = Mode.Play;
        }
        void Won(float dt)
        {
            winT += dt; var h = Hud.I; var p = Player.I; p.Move = 0; if (Cat.I) p.Aim = (Vector2)Cat.I.transform.position + Vector2.up * .3f; if (winT < 2) return; float x = h.W / 2f, y = h.Ht - 34; h.Text(Lang.T("win"), x, y, Pink, .5f, 2); h.Text(Lang.T("win2"), x, y - 18, White, .5f); if (winT < 3.2f) return; float w = 168, bx = h.W - w - 12, by = 44; h.Panel(bx, by, w, 88); int m = (int)(Stats.Time / 60), s = (int)(Stats.Time % 60);
            var rows = new[] { ("time", m + ":" + s.ToString("00")), ("kills", Stats.Kills.ToString()), ("limbs", Stats.Limbs.ToString()), ("deaths", Stats.Deaths.ToString()), ("score", Stats.Score.ToString()), ("best", PlayerPrefs.GetInt("best", 0).ToString()) }; for (int i = 0; i < rows.Length; i++) { if (winT < 3.4f + i * .25f) break; float yy = by + 74 - i * 13; h.Text(Lang.T(rows[i].Item1), bx + 8, yy, i == 4 ? Gold : Dim); h.Text(rows[i].Item2, bx + w - 8, yy, i == 4 ? Gold : White, 1); }
            if (winT > 5.4f) { if (Mathf.Repeat(t, 1.2f) < .85f) h.Text(Lang.T("again"), x, 14, Gold, .5f); if (GameInput.Click || GameInput.Ok) Begin(); }
        }
        void Cursor()
        {
            bool game = State == Mode.Play && GameInput.Mode == GameInput.Kind.Mouse; UnityEngine.Cursor.visible = !game && GameInput.Mode != GameInput.Kind.Touch; var h = Hud.I; if (State != Mode.Play || Player.I.Dead) return; if (game && !GameInput.Bot) { var p = GameInput.Pointer / h.Scale; var g = Player.I.Gun; Color32 c = HitMark > 0 ? Red : g && g.D.Ammo > 0 && Player.I.Ammo.GetValueOrDefault(g.D.Id) == 0 ? Dim : White; h.Icon("cross", Mathf.Round(p.x) - 5, Mathf.Round(p.y) - 5, c); } else { var v = Pixels.I.ToView(Player.I.Chest + (Player.I.Aim - Player.I.Chest).normalized * 3.2f); h.Icon("dot", v.x * h.W - 1, v.y * h.Ht - 1, HitMark > 0 ? Red : Gold); }
        }
        void OnApplicationFocus(bool f) { if (!f && State == Mode.Play && !Application.isEditor && !GameInput.Bot) State = Mode.Pause; }
    }

    /// <summary>The test pilot: plays the game by itself so that every roof is checked by physics and not by hope.</summary>
    public class Bot : MonoBehaviour
    {
        float stuck, jumpHold, lastX, log; public static string Report = ""; public static float Far;
        float total, limit = 420; bool headless; int wins;
        void Start()
        {
            GameInput.Bot = true; var a = System.Environment.GetCommandLineArgs(); int c = -1; for (int i = 0; i < a.Length; i++) { if (a[i] == "-bot") headless = true; if (a[i] == "-god") Game.God = true; if (a[i] == "-easy") Game.Easy = true; if (a[i] == "-check") c = int.Parse(a[i + 1]); if (a[i] == "-limit") limit = float.Parse(a[i + 1]); if (a[i] == "-seed") Random.InitState(int.Parse(a[i + 1])); }
            if (headless) { QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; Time.captureDeltaTime = 1 / 60f; } if (headless) Game.Debug(Mathf.Max(0, c), c > 1);
        }
        void LateUpdate() { if (!headless) return; total += Clock.Dt; if (Game.State == Game.Mode.Win) wins++; if (wins > 60 || total > limit) { headless = false; UnityEngine.Debug.Log("PILOT " + (wins > 0 ? "WON" : "STOPPED") + " at x " + Player.I.Pos.x.ToString("0") + " far " + Far.ToString("0") + " time " + Game.Stats.Time.ToString("0") + " deaths " + Game.Stats.Deaths + " kills " + Game.Stats.Kills + " limbs " + Game.Stats.Limbs + "\n" + Report); Application.Quit(); } }
        void OnDestroy() { GameInput.Bot = false; }
        void Update()
        {
            var p = Player.I; if (!p || Game.State != Game.Mode.Play || p.Dead) return; IFoe best = null; float bd = 12.5f; foreach (var f in Foes.All) { if (!(f as Object) || !f.Alive) continue; float d = Vector2.Distance(f.At, p.Chest); if (d < bd && Foes.Sees(p.HeadPos, f.At)) { bd = d; best = f; } } Vector2 pos = p.Pos; float ground = p.GroundP.y; GameInput.BotCrouch = false; GameInput.BotSlow = best != null && bd < 5 && p.Focus > .5f;
            if (best != null) { GameInput.BotAim = best.At + Random.insideUnitCircle * .15f; GameInput.BotFire = true; if (p.Guns.Count > 1) { int w = best is Boss && bd > 4 && p.Ammo.GetValueOrDefault("rocket") > 0 ? p.Guns.IndexOf(GunDef.Rocket) : bd < 5 && p.Ammo.GetValueOrDefault("shotgun") > 0 ? p.Guns.IndexOf(GunDef.Shotgun) : p.Ammo.GetValueOrDefault("smg") > 0 ? p.Guns.IndexOf(GunDef.Smg) : 0; if (w >= 0) p.Pick(w); } } else { GameInput.BotFire = false; GameInput.BotAim = pos + new Vector2(6, .6f); }
            float mv = best == null ? 1 : bd > 7.5f ? .7f : bd < 3.5f ? -1 : Mathf.Sin(Time.time * 1.4f); bool ahead = false; for (int i = 0; i < 2; i++) { var o = new Vector3(pos.x, ground + .3f + i * .7f, 0); if (Physics.Raycast(o, Vector3.right, out var h, 1.1f, Mats.Solid)) { ahead = true; var t = Shots.Find(h.collider); if (t is Crate && best == null) { GameInput.BotAim = h.point + Vector3.right * .2f; GameInput.BotFire = true; } } }
            bool edge = p.Grounded && !Physics.Raycast(new Vector3(pos.x + .55f, ground + .4f, 0), Vector3.down, 1.6f, Mats.Solid); if (edge && best != null && mv > 0) mv = 0; if (mv < 0 && !Physics.Raycast(new Vector3(pos.x - .8f, ground + .4f, 0), Vector3.down, 1.6f, Mats.Solid)) mv = 0; if (edge && best == null) { bool land = false; for (float x = 1.5f; x < 6.4f; x += .4f) if (Physics.Raycast(new Vector3(pos.x + x, ground + 2.4f, 0), Vector3.down, out var h, 9.5f, Mats.Solid) && h.normal.y > .7f) { land = true; break; } if (land) { GameInput.BotJump = true; jumpHold = .5f; } else mv = 0; } if (ahead && p.Grounded && mv > .2f) { GameInput.BotJump = true; jumpHold = .45f; }
            if (pos.x > 117.5f && pos.x < 124.6f && pos.y < 7.6f) mv = Mathf.Clamp((pos.y > 7 ? 124.8f : 121.3f) - pos.x, -1, 1); if (best is Boss && p.Grounded && Random.value < Time.deltaTime * 1.6f) { GameInput.BotJump = true; jumpHold = .4f; } if (p.Hp < 45 && best is Boss) { foreach (var q in FindObjectsByType<Pickup>()) if (Mathf.Abs(q.transform.position.x - pos.x) > .4f) { mv = Mathf.Sign(q.transform.position.x - pos.x); break; } } jumpHold -= Time.deltaTime; GameInput.BotJumpHeld = jumpHold > 0; GameInput.BotMove = mv; if (Mathf.Abs(pos.x - lastX) > .6f) { lastX = pos.x; stuck = 0; } else stuck += Time.deltaTime; if (stuck > 3.5f && best == null) { GameInput.BotJump = true; jumpHold = .5f; stuck = 2; } Far = Mathf.Max(Far, pos.x); log -= Time.deltaTime; if (log < 0) { log = 2; Report += $"{Game.Stats.Time:0} x{pos.x:0.0} y{pos.y:0.0} hp{p.Hp:0} k{Game.Stats.Kills} d{Game.Stats.Deaths} foes{Foes.Living}\n"; }
        }
    }
}
