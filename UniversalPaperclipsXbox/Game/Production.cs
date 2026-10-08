using System;

namespace UniversalPaperclipsXbox.Game
{
    public static class Production
    {
        public static long Make(GameState state, long requested)
        {
            long count = Math.Min(Math.Max(0, requested), state.Wire);
            state.Wire -= count;
            state.Clips += count;
            state.Inventory += count;
            return count;
        }
    }
}
