using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Kutay
{
    /// <summary>The camera. It draws the 3D world into a picture 270 pixels high and puts that on the screen in big square pixels.
    /// The camera only ever moves by whole pixels; the rest of the movement is done when the picture is shown, so nothing crawls.</summary>
    public class Pixels : MonoBehaviour
    {
        public static Pixels I; public const int H = 270; const float Pitch = 4.6f, Fov = 24f; const int Border = 2;
        public Camera Cam; public RectTransform Root; RenderTexture rt; RawImage img; Material disp, postA, postB; Bloom bloom;
        public Vector3 Focus; public float View = 9.8f; float view = 9.8f; Vector2 shake; float trauma; int w; Transform sky; float skyFlash;
        public float Hurt, Slow, Fade = 1; public Vector2 PixelOffset;
        public static Pixels Create()
        {
            var g = new GameObject("Pixel camera"); I = g.AddComponent<Pixels>(); I.Setup(); return I;
        }
        void Setup()
        {
            Cam = new GameObject("World camera").AddComponent<Camera>(); Cam.transform.SetParent(transform); Cam.nearClipPlane = 4; Cam.farClipPlane = 420; Cam.clearFlags = CameraClearFlags.SolidColor; Cam.backgroundColor = Color.black; Cam.allowHDR = true; Cam.allowMSAA = false; Cam.gameObject.AddComponent<AudioListener>();
            var d = Cam.GetUniversalAdditionalCameraData(); d.renderPostProcessing = true; d.antialiasing = AntialiasingMode.None; d.renderShadows = true; d.requiresDepthTexture = true;
            var back = new GameObject("Screen clear").AddComponent<Camera>(); back.transform.SetParent(transform); back.cullingMask = 0; back.clearFlags = CameraClearFlags.SolidColor; back.backgroundColor = Color.black; back.depth = -10; back.GetUniversalAdditionalCameraData().renderShadows = false;
            postA = Resources.Load<Material>("PostA"); postB = Resources.Load<Material>("PostB"); if (postB) postB.SetTexture("_K_Pal", Palette.Build()); if (postB) postB.SetFloat("_K_Dither", .07f); Shader.SetGlobalFloat("_K_Outline", .85f);
            var vol = new GameObject("Bloom").AddComponent<UnityEngine.Rendering.Volume>(); vol.transform.SetParent(transform); vol.isGlobal = true; vol.priority = 50; var pr = ScriptableObject.CreateInstance<UnityEngine.Rendering.VolumeProfile>(); vol.sharedProfile = pr;
            bloom = pr.Add<Bloom>(true); bloom.intensity.Override(3.6f); bloom.threshold.Override(.95f); bloom.scatter.Override(.62f); bloom.maxIterations.Override(4); bloom.highQualityFiltering.Override(true);
            var tm = pr.Add<Tonemapping>(true); tm.mode.Override(TonemappingMode.Neutral); var ca = pr.Add<ColorAdjustments>(true); ca.postExposure.Override(.35f); ca.contrast.Override(10); ca.saturation.Override(14);
            pr.Add<Vignette>(true).intensity.Override(0); pr.Add<MotionBlur>(true).intensity.Override(0); pr.Add<DepthOfField>(true).mode.Override(DepthOfFieldMode.Off); pr.Add<FilmGrain>(true).intensity.Override(0); pr.Add<ChromaticAberration>(true).intensity.Override(0);
            var cv = new GameObject("Screen").AddComponent<Canvas>(); cv.transform.SetParent(transform); cv.renderMode = RenderMode.ScreenSpaceOverlay; cv.sortingOrder = 0; Root = (RectTransform)cv.transform;
            img = new GameObject("Picture").AddComponent<RawImage>(); img.transform.SetParent(cv.transform, false); var r = img.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; img.raycastTarget = false; disp = new Material(Mats.Sh("Display")); img.material = disp;
            var s = new Mb(); s.Quad(new Vector3(-1, -1, 0), new Vector3(-1, 1, 0), new Vector3(1, 1, 0), new Vector3(1, -1, 0)); var so = s.Make("Sky", Cam.transform, Mats.Sky, false); sky = so.transform; sky.localPosition = Vector3.forward * 410; sky.localScale = new Vector3(400, 120, 1);
            Resize();
        }
        void Resize()
        {
            float a = Mathf.Clamp((float)Screen.width / Mathf.Max(1, Screen.height), 1f, 2.5f); int nw = Mathf.RoundToInt(H * a / 2) * 2; if (rt && nw == w) return; w = nw;
            if (rt) { Cam.targetTexture = null; rt.Release(); Destroy(rt); }
            rt = new RenderTexture(w + Border * 2, H + Border * 2, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { filterMode = FilterMode.Bilinear, name = "pixels" }; rt.Create(); Cam.targetTexture = rt; img.texture = rt; Cam.aspect = (float)rt.width / rt.height;
        }
        public float Aspect => (float)w / H; public int W => w;
        public void Shake(float a) => trauma = Mathf.Min(1.2f, trauma + a);
        public void Lightning(float a) => skyFlash = a;
        public void Snap(Vector3 p) { Focus = p; view = View; Place(); }
        void LateUpdate() { Resize(); Place(); }
        void Place()
        {
            float dt = Clock.Dt; view = Mathf.Lerp(view, View, 1 - Mathf.Exp(-dt * 2.2f)); trauma = Mathf.Max(0, trauma - dt * 1.7f); float tt = Time.unscaledTime * 23; float am = trauma * trauma * .55f; shake = new Vector2(Mathf.PerlinNoise(tt, 1) - .5f, Mathf.PerlinNoise(2, tt) - .5f) * 2 * am;
            float narrow = Mathf.Max(1, 1.45f / Aspect); float vh = view * narrow; // a tall window sees the same width
            float dist = vh / (2 * Mathf.Tan(Fov * Mathf.Deg2Rad / 2)), up = vh / H; var rot = Quaternion.Euler(Pitch, 0, 0); Vector3 R = rot * Vector3.right, U = rot * Vector3.up, F = rot * Vector3.forward;
            Vector3 f = Focus + (Vector3)shake; f.z = 0; float x = Vector3.Dot(f, R) / up, y = Vector3.Dot(f, U) / up; float sx = Mathf.Round(x), sy = Mathf.Round(y); PixelOffset = new Vector2(sx, sy);
            f += R * ((sx - x) * up) + U * ((sy - y) * up); Cam.transform.SetPositionAndRotation(f - F * dist, rot); Cam.fieldOfView = 2 * Mathf.Rad2Deg * Mathf.Atan(Mathf.Tan(Fov * Mathf.Deg2Rad / 2) * (H + Border * 2f) / H);
            Cam.nearClipPlane = Mathf.Max(1, dist - 12); img.uvRect = new Rect((Border + x - sx) / rt.width, (Border + y - sy) / rt.height, (float)w / rt.width, (float)H / rt.height);
            skyFlash = Mathf.Max(0, skyFlash - dt * 3.5f); Shader.SetGlobalFloat("_K_Flashy", skyFlash);
            if (postB) { postB.SetFloat("_K_Hurt", Hurt); postB.SetFloat("_K_Slow", Slow); postB.SetFloat("_K_Fade", Fade); postB.SetVector("_K_PixOff", new Vector4(Mathf.Repeat(sx, 8), 0)); }
            Lamps.Push(Cam.transform.position + F * dist);
        }
        /// <summary>Where a point on the screen (0..1) touches the plane the game is played on.</summary>
        public Vector2 ToWorld(Vector2 vp)
        {
            var r = img.uvRect; vp = new Vector2(r.x + vp.x * r.width, r.y + vp.y * r.height); var ray = Cam.ViewportPointToRay(vp); float k = -ray.origin.z / ray.direction.z; return ray.origin + ray.direction * k;
        }
        public Vector2 ToView(Vector3 p) { var v = Cam.WorldToViewportPoint(p); var r = img.uvRect; return new Vector2((v.x - r.x) / r.width, (v.y - r.y) / r.height); }
        public bool Sees(Vector3 p, float m = .1f) { var v = Cam.WorldToViewportPoint(p); return v.x > -m && v.x < 1 + m && v.y > -m && v.y < 1 + m; }
        void OnDestroy() { if (rt) rt.Release(); }
    }

    /// <summary>All colours the game may use.</summary>
    public static class Palette
    {
        static readonly uint[] P = {
            0x07060f,0x0d0b1e,0x161233,0x231a4a,0x35246b,0x4b2f8a,0x6b3fa8,0x9560d0,0xc49af0, 0x0b1730,0x14234f,0x1c3a78,0x2560a8,0x2f93d6,0x5cc8f2,0xb4f0ff,
            0x08222b,0x0f3b42,0x165f5e,0x1b8f82,0x2fc49c,0x8af5cc, 0x2a0d30,0x4a1550,0x7a1c66,0xb0267a,0xe8388a,0xff74b0,0xffc0dc, 0x2c0c18,0x561425,0x8c1f30,0xc7303a,0xf2583e,0xff8f4a,0xffc36b,0xffecb0,
            0xb58a2a,0xf0d040, 0x122a1e,0x24552e,0x4a8f3a,0x94d354, 0x20131a,0x452830,0x74422f,0xab6a45,0xdc9f70,0xf6d2a6, 0x171a29,0x272c42,0x3d4560,0x5b6785,0x8792ae,0xb8c2d8,0xf4f6ff };
        public static Texture3D Build()
        {
            const int N = 32; var px = new Color32[N * N * N]; var lab = new Vector3[P.Length]; for (int i = 0; i < P.Length; i++) { Color c = Mb.Hex(P[i]); lab[i] = Lab(c.r, c.g, c.b); }
            for (int b = 0; b < N; b++) for (int g = 0; g < N; g++) for (int r = 0; r < N; r++) { var q = Lab(r / 31f, g / 31f, b / 31f); float best = 1e9f; int k = 0; for (int i = 0; i < P.Length; i++) { float d = (lab[i] - q).sqrMagnitude; if (d < best) { best = d; k = i; } } px[r + N * (g + N * b)] = Mb.Hex(P[k]); }
            var t = new Texture3D(N, N, N, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; t.SetPixels32(px); t.Apply(false, true); return t;
        }
        static float L(float x) => x <= .04045f ? x / 12.92f : Mathf.Pow((x + .055f) / 1.055f, 2.4f);
        static Vector3 Lab(float r, float g, float b) // Oklab
        {
            r = L(r); g = L(g); b = L(b); float l = Mathf.Pow(.4122f * r + .5363f * g + .0515f * b, 1f / 3), m = Mathf.Pow(.2119f * r + .6807f * g + .1074f * b, 1f / 3), s = Mathf.Pow(.0883f * r + .2817f * g + .63f * b, 1f / 3);
            return new Vector3((.2105f * l + .7936f * m - .0041f * s) * .9f, 1.978f * l - 2.4286f * m + .4506f * s, .0259f * l + .7828f * m - .8087f * s);
        }
    }

    /// <summary>Point lights: the 32 that matter most are given to the shader every frame, so every shot and spark can light the world.</summary>
    public class Lamp { public Vector3 P; public Color C; public float R, Life = -1, Max, Flicker; public Transform Follow; public Vector3 Off; public bool On = true; public float Power = 1; }
    public static class Lamps
    {
        static readonly List<Lamp> all = new List<Lamp>(); static readonly List<(float d, Lamp l)> near = new List<(float, Lamp)>(); static readonly Vector4[] pos = new Vector4[32], col = new Vector4[32];
        public static void Clear() => all.Clear();
        public static Lamp Add(Vector3 p, uint hex, float power, float radius, float flicker = 0) { var l = new Lamp { P = p, C = ((Color)Mb.Hex(hex)).linear * power, R = radius, Flicker = flicker }; all.Add(l); return l; }
        public static Lamp Flash(Vector3 p, uint hex, float power, float radius, float life) { var l = Add(p, hex, power, radius); l.Life = l.Max = life; return l; }
        public static void Remove(Lamp l) => all.Remove(l);
        public static void Push(Vector3 focus)
        {
            near.Clear(); float dt = Time.deltaTime;
            for (int i = all.Count - 1; i >= 0; i--)
            {
                var l = all[i]; if (l.Life >= 0) { l.Life -= dt; if (l.Life <= 0) { all.RemoveAt(i); continue; } }
                if (!l.On) continue; if (!ReferenceEquals(l.Follow, null)) { if (!l.Follow) { all.RemoveAt(i); continue; } l.P = l.Follow.TransformPoint(l.Off); }
                float d = (l.P - focus).magnitude - l.R; if (d < 24) near.Add((d - (l.Max > 0 ? 20 : 0), l));
            }
            near.Sort((a, b) => a.d.CompareTo(b.d)); int n = Mathf.Min(32, near.Count);
            for (int i = 0; i < n; i++) { var l = near[i].l; float k = l.Power * (l.Max > 0 ? l.Life / l.Max : 1); if (l.Flicker > 0 && Mathf.PerlinNoise(Time.time * 9, l.P.x * 3.7f) < l.Flicker) k *= .25f; pos[i] = new Vector4(l.P.x, l.P.y, l.P.z, 1 / (l.R * l.R)); col[i] = l.C * k; }
            Shader.SetGlobalVectorArray("_KL_Pos", pos); Shader.SetGlobalVectorArray("_KL_Col", col); Shader.SetGlobalFloat("_KL_Count", n);
        }
    }
}
