using System.Collections.Generic;
using UnityEngine;

namespace Kutay
{
    /// <summary>Sounds from Resources/Audio, all made by tools/sound.py. Slow motion lowers their pitch.</summary>
    public class Snd : MonoBehaviour
    {
        static Snd I; readonly List<AudioSource> pool = new List<AudioSource>(); readonly List<float> pitch = new List<float>(); readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>(); readonly Dictionary<string, float> last = new Dictionary<string, float>(); AudioSource music, next, rain; int k; public static bool Muted; string now; float bend = 1; readonly List<(AudioSource s, float v)> loops = new List<(AudioSource, float)>();
        public static void Create() { var g = new GameObject("Sound"); I = g.AddComponent<Snd>(); for (int i = 0; i < 26; i++) { var a = g.AddComponent<AudioSource>(); a.playOnAwake = false; I.pool.Add(a); I.pitch.Add(1); } I.music = g.AddComponent<AudioSource>(); I.next = g.AddComponent<AudioSource>(); I.rain = g.AddComponent<AudioSource>(); I.music.loop = I.next.loop = I.rain.loop = true; I.music.volume = I.next.volume = 0; I.rain.clip = I.Clip("rain"); I.rain.volume = .2f; if (I.rain.clip) I.rain.Play(); Mute(PlayerPrefs.GetInt("mute", 0) == 1); }
        AudioClip Clip(string n) { if (!clips.TryGetValue(n, out var c)) clips[n] = c = Resources.Load<AudioClip>("Audio/" + n); return c; }
        public static void Play(string n, Vector2 at, float vol = 1, float pitch = 1, bool flat = false)
        {
            if (!I) return; var c = I.Clip(n); if (!c) return; if (I.last.TryGetValue(n, out float t) && Time.unscaledTime - t < .028f) return; I.last[n] = Time.unscaledTime; var f = Pixels.I ? (Vector2)Pixels.I.Focus : at; Vector2 d = at - f; float far = flat ? 1 : Mathf.Clamp01(1.25f - d.magnitude / 19); if (far <= .02f) return;
            int b = -1; for (int i = 0; i < I.pool.Count; i++) { int q = (I.k + i) % I.pool.Count; if (!I.pool[q].isPlaying) { b = q; break; } } if (b < 0) b = I.k; I.k = (b + 1) % I.pool.Count; var s = I.pool[b]; s.clip = c; s.volume = vol * far; s.panStereo = flat ? 0 : Mathf.Clamp(d.x / 11, -.8f, .8f); I.pitch[b] = flat ? 0 : pitch; s.pitch = pitch * (flat ? 1 : I.bend); s.Play();
        }
        public static AudioSource Loop(string n, Transform t, float vol) { if (!I) return null; var g = new GameObject("loop " + n); g.transform.SetParent(t, false); var a = g.AddComponent<AudioSource>(); a.clip = I.Clip(n); a.loop = true; a.volume = 0; if (a.clip) a.Play(); I.loops.Add((a, vol)); return a; }
        public static void Music(string n) { if (!I || I.now == n) return; I.now = n; (I.music, I.next) = (I.next, I.music); I.music.clip = n == null ? null : I.Clip(n); I.music.volume = 0; if (I.music.clip) I.music.Play(); }
        public static void Mute(bool m) { Muted = m; AudioListener.volume = m ? 0 : 1; PlayerPrefs.SetInt("mute", m ? 1 : 0); }
        void Update()
        {
            float dt = Clock.Dt; bend = Mathf.Lerp(bend, Mathf.Lerp(.45f, 1, Mathf.Clamp01(Time.timeScale)), dt * 9); if (Time.timeScale == 0) bend = 1; for (int i = 0; i < pool.Count; i++) if (pitch[i] > 0 && pool[i].isPlaying) pool[i].pitch = pitch[i] * bend; bool q = Game.State == Game.Mode.Pause; music.volume = Mathf.MoveTowards(music.volume, now == null ? 0 : q ? .16f : .5f, dt * .5f); music.pitch = Mathf.Lerp(.8f, 1, (bend - .45f) / .55f); next.volume = Mathf.MoveTowards(next.volume, 0, dt * .6f); if (next.volume <= 0 && next.isPlaying) next.Stop();
            for (int i = loops.Count - 1; i >= 0; i--) { var (s, v) = loops[i]; if (!s) { loops.RemoveAt(i); continue; } float d = Vector2.Distance(s.transform.position, Pixels.I.Focus); s.volume = v * Mathf.Clamp01(1.1f - d / 13); s.pitch = bend; }
        }
    }
}
