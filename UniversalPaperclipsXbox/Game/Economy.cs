using System;

namespace UniversalPaperclipsXbox.Game
{
    public static class Economy
    {
        public const decimal WireCost = 20m;
        public const long WireBundle = 1000;
        public const decimal MinPrice = 0.01m;
        public const decimal MaxPrice = 1m;
        // Original early-game demand curve; marketing remains level one.
        public static double Demand(decimal price) => Math.Min(100, 0.8 / (double)price);
        // Expected sales of the original 10 Hz probabilistic market, made deterministic.
        public static double SalesPerSecond(decimal price)
        {
            double demand = Demand(price);
            return 10 * (demand / 100) * Math.Floor(0.7 * Math.Pow(demand, 1.15));
        }
        public static decimal ClipperCost(int count) => count == 0 ? 5m :
            Math.Round((decimal)Math.Pow(1.1, count) + 5m, 2, MidpointRounding.AwayFromZero);
    }
}
