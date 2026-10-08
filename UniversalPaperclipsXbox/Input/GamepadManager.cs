using System;
using Windows.Gaming.Input;

namespace UniversalPaperclipsXbox.Input
{
    public enum GameAction { Make, Activate, Back, Pause, Diagnostics, Previous, Next, Left, Right, PreviousTab, NextTab, Details }

    // Owns controller input, suppressing XAML's parallel gamepad key path in MainPage.
    public sealed class GamepadManager : IDisposable
    {
        private readonly object sync = new object();
        private Gamepad pad;
        private GamepadButtons previous;
        private bool primed;
        private int lastDirection;
        private readonly NavigationRepeat navigation = new NavigationRepeat();
        public event Action<GameAction> Action;
        public double CameraX {get;private set;} public double CameraY {get;private set;} public double Zoom {get;private set;}
        public bool Connected { get { lock (sync) return pad != null; } }
        public GamepadManager()
        {
            Gamepad.GamepadAdded += Added;
            Gamepad.GamepadRemoved += Removed;
            lock (sync) { if (Gamepad.Gamepads.Count > 0) pad = Gamepad.Gamepads[0]; }
        }
        private void Added(object sender, Gamepad value) { lock (sync) { if (pad == null) { pad = value; primed = false; } } }
        private void Removed(object sender, Gamepad value)
        {
            lock (sync)
            {
                if (pad != value) return;
                pad = null;
                foreach (var candidate in Gamepad.Gamepads) if (candidate != value) { pad = candidate; break; }
                primed = false;
            }
        }
        public void Reset() { lock (sync) { primed = false; lastDirection = 0; navigation.Reset(); CameraX=CameraY=Zoom=0; } }
        public void Poll(double now)
        {
            GamepadReading reading;
            lock (sync)
            {
                if (pad == null) return;
                try { reading = pad.GetCurrentReading(); }
                catch (Exception) { primed = false; return; }
                if (!primed) { previous = reading.Buttons; lastDirection = ReadDirection(reading); navigation.Prime(lastDirection, now); primed = true; return; }
            }
            var buttons = reading.Buttons;
            CameraX=Math.Abs(reading.RightThumbstickX)>.2?reading.RightThumbstickX:0;
            CameraY=Math.Abs(reading.RightThumbstickY)>.2?reading.RightThumbstickY:0;
            Zoom=reading.LeftTrigger-reading.RightTrigger;
            var pressed = buttons & ~previous;
            previous = buttons;
            // Modal-changing actions consume the entire sample, preventing A/X fall-through.
            if ((pressed & GamepadButtons.Menu) != 0) { Emit(GameAction.Pause); return; }
            if ((pressed & GamepadButtons.B) != 0) { Emit(GameAction.Back); return; }
            if ((pressed & GamepadButtons.LeftShoulder) != 0) { Emit(GameAction.PreviousTab); return; }
            if ((pressed & GamepadButtons.RightShoulder) != 0) { Emit(GameAction.NextTab); return; }
            if ((pressed & GamepadButtons.Y) != 0) { Emit(GameAction.Details); return; }
            if ((pressed & GamepadButtons.View) != 0) Emit(GameAction.Diagnostics);
            if ((pressed & GamepadButtons.A) != 0) { Emit(GameAction.Make); return; }
            if ((pressed & GamepadButtons.X) != 0) { Emit(GameAction.Activate); return; }

            int direction = ReadDirection(reading);
            lastDirection = direction;
            if (navigation.Step(direction, now))
                Emit(direction == 1 ? GameAction.Previous : direction == 2 ? GameAction.Next : direction == 3 ? GameAction.Left : GameAction.Right);
        }
        private int ReadDirection(GamepadReading r) => NavigationRepeat.Direction(
            (r.Buttons & GamepadButtons.DPadUp) != 0, (r.Buttons & GamepadButtons.DPadDown) != 0,
            (r.Buttons & GamepadButtons.DPadLeft) != 0, (r.Buttons & GamepadButtons.DPadRight) != 0,
            r.LeftThumbstickX, r.LeftThumbstickY, lastDirection);
        private void Emit(GameAction action) => Action?.Invoke(action);
        public void Dispose() { Gamepad.GamepadAdded -= Added; Gamepad.GamepadRemoved -= Removed; }
    }
}
