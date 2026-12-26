using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Kutay
{
    /// <summary>Everything flat on the screen. Call Text, Rect or Icon during Update; it is all drawn as one mesh in whole pixels. Origin is the lower left corner.</summary>
    public class Hud : MaskableGraphic
    {
        public static Hud I; Texture2D atlas; readonly Dictionary<char, Rect> where = new Dictionary<char, Rect>(); readonly Dictionary<string, Rect> icons = new Dictionary<string, Rect>(); Rect white;
        struct Q { public Rect r, u; public Color32 c; } readonly List<Q> q = new List<Q>(1500); int frame = -1;
        public int Scale { get; private set; } = 4; public int W { get; private set; } = 480; public int Ht { get; private set; } = 270;
        public override Texture mainTexture => atlas ? atlas : Texture2D.whiteTexture;
        public static void Create(RectTransform root)
        {
            var g = new GameObject("Hud", typeof(RectTransform), typeof(CanvasRenderer)); g.transform.SetParent(root, false); I = g.AddComponent<Hud>(); var r = I.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; r.pivot = Vector2.zero; I.raycastTarget = false; I.Atlas();
        }
        // . empty  # drawn  o half bright
        static readonly Dictionary<string, string> art = new Dictionary<string, string> {
            { "cross", "....#....|....#....|.........|.........|##..#..##|.........|.........|....#....|....#...." },
            { "dot", "##|##" },
            { "ring", "....###....|..##...##..|.#.......#.|.#.......#.|#.........#|#.........#|#.........#|.#.......#.|.#.......#.|..##...##..|....###...." },
            { "pistol", "..............|.############.|.############.|.#oooooooo##..|....####......|...###........|...###........|..............|.............." },
            { "smg", "......#.......|.############..|.#############.|###oooo####...|#.##.###......|...#.##.......|.....##.......|.....##.......|.............." },
            { "shotgun", "..............|..............|...###########|#####ooooooo..|###.#######....|#..##.........|..............|..............|.............." },
            { "rocket", "..............|##.#########..|#############.|##ooooooooo###|#############.|##..##..#.....|...##...#.....|..............|.............." },
            { "tea", ".#####.|.#ooo#.|.#ooo#.|..#o#..|..#o#..|.#ooo#.|.#ooo#.|.#####.|#######" },
            { "robot", "..#...|..#...|######|#o##o#|######|.####.|######" }, { "skull", ".#####.|#######|#o###o#|#oo#oo#|#######|.#####.|.#.#.#." },
            { "clock", ".#####.|#..#..#|#..#..#|#..###.|#.....#|#.....#|.#####." }, { "menu", "#######|.......|#######|.......|#######" }, { "cat", "#...#.|##.##.|#####.|#o#o#.|#####.|.###..|" },
            { "jump", "...#...|..###..|.#####.|#######|..###..|..###..|..###.." }, { "swap", ".#####.|#.....#|#...#.#|...###.|.#####.|...#..#|.#####." }, { "full", "###.###|#.....#|#.....#|.......|#.....#|#.....#|###.###" }, { "wave", "...#...|..#.#..|.#...#.|#..#..#|.#...#.|..#.#..|...#..." }
        };
        void Atlas()
        {
            const int N = 256; atlas = new Texture2D(N, N, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "font" }; var px = new Color32[N * N]; for (int i = 0; i < 9; i++) px[i % 3 + i / 3 * N] = Color.white; white = new Rect(1f / N, 1f / N, 1f / N, 1f / N);
            int x = 5, y = 1, rowH = 13;
            Rect Stamp(string[] rows) { int w = rows[0].Length, h = rows.Length; if (x + w + 1 >= N) { x = 1; y += rowH; } for (int j = 0; j < h; j++) for (int i = 0; i < rows[j].Length; i++) { char ch = rows[j][i]; if (ch != '.') px[x + i + (y + h - 1 - j) * N] = ch == 'o' ? new Color32(105, 105, 125, 255) : new Color32(255, 255, 255, 255); } var r = new Rect((float)x / N, (float)y / N, (float)w / N, (float)h / N); x += w + 1; return r; }
            foreach (var k in PixelFont.Glyph) where[k.Key] = Stamp(PixelFont.Of(k.Key)); foreach (var k in art) { var rows = new List<string>(k.Value.Split('|')); rows.RemoveAll(s => s == ""); icons[k.Key] = Stamp(rows.ToArray()); }
            atlas.SetPixels32(px); atlas.Apply(false, true); SetMaterialDirty();
        }
        void Fresh() { if (frame == Time.frameCount) return; frame = Time.frameCount; q.Clear(); int s = Mathf.Max(1, Mathf.RoundToInt(Mathf.Min(Screen.height / 270f, Screen.width / 400f))); Scale = s; W = Screen.width / s; Ht = Screen.height / s; SetVerticesDirty(); }
        void Update() => Fresh();
        public void Rect(float x, float y, float w, float h, Color32 c) { Fresh(); q.Add(new Q { r = new Rect(Mathf.Round(x), Mathf.Round(y), Mathf.Round(w), Mathf.Round(h)), u = white, c = c }); }
        public void Frame(float x, float y, float w, float h, Color32 c) { Rect(x, y, w, 1, c); Rect(x, y + h - 1, w, 1, c); Rect(x, y + 1, 1, h - 2, c); Rect(x + w - 1, y + 1, 1, h - 2, c); }
        public void Panel(float x, float y, float w, float h) { Rect(x, y, w, h, new Color32(13, 11, 30, 215)); Frame(x, y, w, h, new Color32(75, 47, 138, 255)); }
        public Vector2 IconSize(string n) { var u = icons[n]; return new Vector2(u.width * 256, u.height * 256); }
        public void Icon(string n, float x, float y, Color32 c, int s = 1, bool shadow = true) { Fresh(); var u = icons[n]; float w = Mathf.Round(u.width * 256) * s, h = Mathf.Round(u.height * 256) * s; x = Mathf.Round(x); y = Mathf.Round(y); if (shadow) q.Add(new Q { r = new Rect(x + 1, y - 1, w, h), u = u, c = new Color32(7, 6, 15, (byte)(c.a * .8f)) }); q.Add(new Q { r = new Rect(x, y, w, h), u = u, c = c }); }
        /// <summary>align: 0 left, .5 centre, 1 right. y is the foot of the letters.</summary>
        public float Text(string s, float x, float y, Color32 c, float align = 0, int size = 1, bool shadow = true)
        {
            Fresh(); s = PixelFont.Upper(s, Lang.Tr); float w = PixelFont.Width(s) * size; x = Mathf.Round(x - w * align); y = Mathf.Round(y) - 2 * size; var dark = new Color32(7, 6, 15, (byte)(c.a * .85f));
            for (int pass = shadow ? 0 : 1; pass < 2; pass++) { float p = x; foreach (char ch in s) { if (!where.TryGetValue(ch, out var u)) { p += 4 * size; continue; } float gw = Mathf.Round(u.width * 256) * size; q.Add(new Q { r = new Rect(p + (pass == 0 ? 1 : 0) * Mathf.Max(1, size / 2), y - (pass == 0 ? 1 : 0) * Mathf.Max(1, size / 2), gw, PixelFont.Rows * size), u = u, c = pass == 0 ? dark : c }); p += gw + size; } }
            return w;
        }
        /// <summary>Text broken into lines no wider than max. Returns the height used.</summary>
        public float Wrap(string s, float x, float y, float max, Color32 c, float align = .5f, bool bottomUp = false)
        {
            var lines = new List<string>(); foreach (var para in s.Split('\n')) { string cur = ""; foreach (var word in para.Split(' ')) { string t = cur == "" ? word : cur + " " + word; if (PixelFont.Width(PixelFont.Upper(t, Lang.Tr)) > max && cur != "") { lines.Add(cur); cur = word; } else cur = t; } lines.Add(cur); }
            if (bottomUp) y += (lines.Count - 1) * 13; foreach (var l in lines) { Text(l, x, y, c, align); y -= 13; } return lines.Count * 13;
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear(); int n = Mathf.Min(q.Count, 16000); float s = Scale;
            for (int i = 0; i < n; i++) { var a = q[i]; float x0 = a.r.x * s, y0 = a.r.y * s, x1 = a.r.xMax * s, y1 = a.r.yMax * s; int k = i * 4; vh.AddVert(new Vector3(x0, y0), a.c, new Vector2(a.u.x, a.u.y)); vh.AddVert(new Vector3(x0, y1), a.c, new Vector2(a.u.x, a.u.yMax)); vh.AddVert(new Vector3(x1, y1), a.c, new Vector2(a.u.xMax, a.u.yMax)); vh.AddVert(new Vector3(x1, y0), a.c, new Vector2(a.u.xMax, a.u.y)); vh.AddTriangle(k, k + 1, k + 2); vh.AddTriangle(k, k + 2, k + 3); }
        }
    }
}
