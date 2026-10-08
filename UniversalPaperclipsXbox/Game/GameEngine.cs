using System;

namespace UniversalPaperclipsXbox.Game
{
    public sealed class GameEngine
    {
        public GameState State { get; }
        public bool Paused { get; set; }
        public double Demand => Economy.Demand(State.Price);
        public double ClipsPerSecond => State.Wire > 0 ? State.AutoClippers : 0;
        public double MarketCapacity => Economy.SalesPerSecond(State.Price);
        public decimal ClipperCost => Economy.ClipperCost(State.AutoClippers);

        public GameEngine(GameState state = null) { State = state ?? new GameState(); }
        public bool MakePaperclip() => !Paused && Production.Make(State, 1) == 1;
        public bool BuyWire()
        {
            if (Paused || State.Funds < Economy.WireCost || State.Wire > 1000000000000L - Economy.WireBundle) return false;
            State.Funds -= Economy.WireCost;
            State.Wire += Economy.WireBundle;
            return true;
        }
        public bool BuyClipper()
        {
            if (Paused || State.AutoClippers >= 200 || State.Funds < ClipperCost) return false;
            State.Funds -= ClipperCost;
            State.AutoClippers++;
            return true;
        }
        public void AdjustPrice(int direction)
        {
            if (!Paused) State.Price = Math.Max(Economy.MinPrice, Math.Min(Economy.MaxPrice,
                State.Price + Math.Sign(direction) * 0.01m));
        }
        public void Advance(double elapsedSeconds)
        {
            if (Paused || double.IsNaN(elapsedSeconds) || double.IsInfinity(elapsedSeconds) || elapsedSeconds <= 0) return;
            // No offline progress. Bound delays from debugging, stalls and resume to 250 ms.
            double dt = Math.Min(0.25, elapsedSeconds);
            State.ElapsedSeconds += dt;
            if (State.Wire > 0)
            {
                State.ProductionRemainder += State.AutoClippers * dt;
                long requested = (long)Math.Floor(State.ProductionRemainder + 1e-9);
                Production.Make(State, requested);
                State.ProductionRemainder = Math.Max(0, State.ProductionRemainder - requested);
            }
            if (State.Wire == 0) State.ProductionRemainder = 0;
            if (State.Inventory > 0)
            {
                State.SalesRemainder += MarketCapacity * dt;
                long requested = (long)Math.Floor(State.SalesRemainder + 1e-9);
                long sold = Math.Min(requested, State.Inventory);
                State.Inventory -= sold;
                State.Sold += sold;
                State.Funds += sold * State.Price;
                State.SalesRemainder = Math.Max(0, State.SalesRemainder - requested);
            }
            if (State.Inventory == 0) State.SalesRemainder = 0;
        }
    }
}
