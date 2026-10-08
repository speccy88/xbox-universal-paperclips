using System;
using Windows.Gaming.Input;

namespace UniversalPaperclipsXbox.Input
{
    public enum GameAction { Make, Activate, Back, Pause, Diagnostics, Previous, Next, Left, Right }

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
        public void Reset() { lock (sync) { primed = false; lastDirection = 0; navigation.Reset(); } }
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
            var pressed = buttons & ~previous;
            previous = buttons;
            if ((pressed & GamepadButtons.Menu) != 0) Emit(GameAction.Pause);
            if ((pressed & GamepadButtons.View) != 0) Emit(GameAction.Diagnostics);
            if ((pressed & GamepadButtons.B) != 0) Emit(GameAction.Back);
            if ((pressed & GamepadButtons.A) != 0) Emit(GameAction.Make);
            if ((pressed & GamepadButtons.X) != 0) Emit(GameAction.Activate);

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
