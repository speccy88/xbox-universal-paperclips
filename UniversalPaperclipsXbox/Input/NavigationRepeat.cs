namespace UniversalPaperclipsXbox.Input
{
    // Exactly one move per gesture. No timed repeat; all axes must return to neutral.
    public sealed class NavigationRepeat
    {
        private bool latched;
        public void Reset() { latched = false; }
        public void Prime(int direction, double now) { latched = direction != 0; }
        public bool Step(int direction, double now)
        {
            if (direction == 0) { latched = false; return false; }
            if (latched) return false;
            latched = true;
            return true;
        }
        public static int Direction(bool up, bool down, bool left, bool right, double x, double y, int previous)
        {
            if (up || down || left || right)
                return up && !down ? 1 : down && !up ? 2 : left && !right ? 3 : right && !left ? 4 : 0;
            double threshold = previous == 0 ? .75 : .25;
            if (System.Math.Max(System.Math.Abs(x), System.Math.Abs(y)) < threshold) return 0;
            if (System.Math.Abs(y) >= System.Math.Abs(x)) return y > 0 ? 1 : 2;
            return x < 0 ? 3 : 4;
        }
    }
}
