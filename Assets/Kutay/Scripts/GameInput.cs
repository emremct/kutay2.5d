using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Tch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace Kutay
{
    /// <summary>Keyboard and mouse, gamepad, and thumbs on glass, all turned into the same few wishes.</summary>
    public static class GameInput
    {
        public static float Move; public static bool Jump, JumpHeld, Crouch, Fire, FireDown, Slow, Limp, Pause, Click, AnyKey, Full, Mute, Language, Restart, Up, Down, Ok; public static int Slot, Wheel; public static Vector2 Pointer; public static Vector2 AimWorld; public static bool Touching; public enum Kind { Mouse, Pad, Touch } public static Kind Mode = Kind.Mouse;
        public static bool Bot; public static float BotMove; public static bool BotJump, BotJumpHeld, BotFire, BotCrouch, BotSlow; public static Vector2 BotAim; // the test pilot
        static Vector2 padAim = Vector2.right; static bool fireWas, stickUp; static int lf = -1, rf = -1; public static Vector2 LBase, LNow, RBase, RNow; public static bool LOn, ROn; static Vector2 touchAim = Vector2.right;
        public struct Btn { public string Id, Icon; public Vector2 P; public float R; public bool Held; } public static readonly Btn[] Buttons = { new Btn { Id = "jump", Icon = "jump" }, new Btn { Id = "slow", Icon = "clock" }, new Btn { Id = "swap", Icon = "swap" }, new Btn { Id = "crouch", Icon = "wave" } };
        static bool jumpBtn, slowBtn, swapBtn, crouchBtn;
        public static void Init() { if (!EnhancedTouchSupport.enabled) EnhancedTouchSupport.Enable(); Bot = false; lf = rf = -1; }
        public static void Read(Vector2 chest)
        {
            Jump = Crouch = Fire = Slow = Limp = Pause = Click = AnyKey = Full = Mute = Language = Restart = Up = Down = Ok = false; JumpHeld = false; Move = 0; Slot = -1; Wheel = 0; var k = Keyboard.current; var m = Mouse.current; var g = Gamepad.current;
            if (k != null)
            {
                if (k.aKey.isPressed || k.leftArrowKey.isPressed) Move -= 1; if (k.dKey.isPressed || k.rightArrowKey.isPressed) Move += 1; Jump = k.spaceKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame; JumpHeld = k.spaceKey.isPressed || k.wKey.isPressed || k.upArrowKey.isPressed; Crouch = k.sKey.isPressed || k.downArrowKey.isPressed; Slow = k.leftShiftKey.isPressed || k.rightShiftKey.isPressed; Limp = k.cKey.isPressed;
                if (k.digit1Key.wasPressedThisFrame) Slot = 0; if (k.digit2Key.wasPressedThisFrame) Slot = 1; if (k.digit3Key.wasPressedThisFrame) Slot = 2; if (k.digit4Key.wasPressedThisFrame) Slot = 3; if (k.eKey.wasPressedThisFrame) Wheel = 1; if (k.qKey.wasPressedThisFrame) Wheel = -1; Pause = k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame; Full = k.fKey.wasPressedThisFrame; Mute = k.mKey.wasPressedThisFrame; Language = k.lKey.wasPressedThisFrame; Restart = k.rKey.wasPressedThisFrame; Up = k.upArrowKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame; Down = k.downArrowKey.wasPressedThisFrame || k.sKey.wasPressedThisFrame; Ok = k.enterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame; AnyKey = k.anyKey.wasPressedThisFrame; if (AnyKey && Mode == Kind.Touch) Mode = Kind.Mouse;
            }
            bool touch = Tch.activeTouches.Count > 0; if (touch) Mode = Kind.Touch;
            if (m != null && !touch) { if (Mode != Kind.Touch && (m.delta.ReadValue().sqrMagnitude > 2 || m.leftButton.isPressed)) Mode = Kind.Mouse; else if (Mode == Kind.Touch && m.leftButton.wasPressedThisFrame && Touchscreen.current == null) Mode = Kind.Mouse; if (Mode == Kind.Mouse) { Pointer = m.position.ReadValue(); Fire |= m.leftButton.isPressed; Slow |= m.rightButton.isPressed; Click = m.leftButton.wasPressedThisFrame; float w = m.scroll.ReadValue().y; if (w > .1f) Wheel = -1; else if (w < -.1f) Wheel = 1; } }
            if (g != null) { var l = g.leftStick.ReadValue(); var r = g.rightStick.ReadValue(); if (l.magnitude > .3f || r.magnitude > .3f || g.buttonSouth.isPressed || g.startButton.isPressed) Mode = Kind.Pad; if (Mode == Kind.Pad) { if (Mathf.Abs(l.x) > .2f) Move = Mathf.Clamp(l.x * 1.2f, -1, 1); if (r.magnitude > .3f) padAim = r.normalized; else if (Mathf.Abs(l.x) > .3f && r.magnitude < .1f) padAim = new Vector2(Mathf.Sign(l.x), 0); Crouch |= l.y < -.6f; Jump |= g.buttonSouth.wasPressedThisFrame || g.leftShoulder.wasPressedThisFrame; JumpHeld |= g.buttonSouth.isPressed || g.leftShoulder.isPressed; Fire |= g.rightTrigger.isPressed || g.rightShoulder.isPressed; Slow |= g.leftTrigger.isPressed; if (g.buttonNorth.wasPressedThisFrame || g.dpad.right.wasPressedThisFrame) Wheel = 1; if (g.dpad.left.wasPressedThisFrame) Wheel = -1; Limp |= g.buttonEast.isPressed; Pause |= g.startButton.wasPressedThisFrame; Ok |= g.buttonSouth.wasPressedThisFrame; Up |= g.dpad.up.wasPressedThisFrame; Down |= g.dpad.down.wasPressedThisFrame; AnyKey |= g.buttonSouth.wasPressedThisFrame; } }
            if (Mode == Kind.Touch) Thumbs();
            if (Mode == Kind.Mouse) AimWorld = Pixels.I.ToWorld(new Vector2(Pointer.x / Screen.width, Pointer.y / Screen.height)); else AimWorld = chest + (Mode == Kind.Pad ? padAim : touchAim) * 5.5f;
            if (Bot) { Move = BotMove; Jump = BotJump; BotJump = false; JumpHeld = BotJumpHeld; Fire = BotFire; Crouch = BotCrouch; Slow = BotSlow; AimWorld = BotAim; Limp = false; }
            FireDown = Fire && !fireWas; fireWas = Fire;
        }
        public static void Layout() { float w = Hud.I.W; Buttons[0].P = new Vector2(w - 27, 118); Buttons[0].R = 20; Buttons[1].P = new Vector2(w - 27, 163); Buttons[1].R = 15; Buttons[2].P = new Vector2(w - 66, 132); Buttons[2].R = 15; Buttons[3].P = new Vector2(27, 118); Buttons[3].R = 16; if (!LOn) LBase = LNow = new Vector2(66, 58); if (!ROn) RBase = RNow = new Vector2(w - 72, 58); }
        static void Thumbs()
        {
            Layout(); float s = Hud.I.Scale; bool j = false, sl = false, sw = false, cr = false; LOn = ROn = false; bool l = false, r = false; for (int i = 0; i < Buttons.Length; i++) Buttons[i].Held = false;
            foreach (var t in Tch.activeTouches)
            {
                Vector2 p = t.screenPosition / s, st = t.startScreenPosition / s; bool began = t.phase == UnityEngine.InputSystem.TouchPhase.Began, end = t.phase is UnityEngine.InputSystem.TouchPhase.Ended or UnityEngine.InputSystem.TouchPhase.Canceled; if (began) { Click = true; AnyKey = true; } Pointer = t.screenPosition; if (end) { if (t.touchId == lf) lf = -1; if (t.touchId == rf) rf = -1; continue; }
                int b = -1; for (int i = 0; i < Buttons.Length; i++) if ((st - Buttons[i].P).magnitude < Buttons[i].R + 5) b = i; if (b >= 0) { Buttons[b].Held = true; if (b == 0) j = true; if (b == 1) sl = true; if (b == 2) sw = true; if (b == 3) cr = true; continue; }
                if (st.y > Hud.I.Ht * .82f) continue; if (st.x < Hud.I.W * .45f) { if (lf != t.touchId) { lf = t.touchId; LBase = st; } LNow = p; if ((LNow - LBase).magnitude > 34) LBase = LNow - (LNow - LBase).normalized * 34; LOn = l = true; } else { if (rf != t.touchId) { rf = t.touchId; RBase = st; } RNow = p; if ((RNow - RBase).magnitude > 38) RBase = RNow - (RNow - RBase).normalized * 38; ROn = r = true; }
            }
            if (l) { var d = (LNow - LBase) / 24; if (Mathf.Abs(d.x) > .22f) Move = Mathf.Clamp(d.x * 1.3f, -1, 1); bool u = d.y > .85f; if (u && !stickUp) Jump = true; stickUp = u; JumpHeld |= u; Crouch |= d.y < -.9f; } else { lf = -1; stickUp = false; }
            if (r) { var d = RNow - RBase; if (d.magnitude > 7) { touchAim = d.normalized; Fire = d.magnitude > 13; } } else { rf = -1; if (Mathf.Abs(Move) > .3f) touchAim = Vector2.Lerp(touchAim, new Vector2(Mathf.Sign(Move), .05f), .2f).normalized; }
            if (j && !jumpBtn) Jump = true; JumpHeld |= j; jumpBtn = j; Slow |= sl; if (sw && !swapBtn) Wheel = 1; swapBtn = sw; Crouch |= cr;
        }
        public static bool Clicked(float x, float y, float w, float h) { var p = Pointer / Hud.I.Scale; return Click && p.x >= x && p.x <= x + w && p.y >= y && p.y <= y + h; }
        public static bool Over(float x, float y, float w, float h) { var p = Pointer / Hud.I.Scale; return Mode != Kind.Touch && p.x >= x && p.x <= x + w && p.y >= y && p.y <= y + h; }
    }
}
