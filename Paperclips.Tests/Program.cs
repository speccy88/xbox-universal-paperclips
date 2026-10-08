using System;
using UniversalPaperclipsXbox.Input;
using UniversalPaperclipsXbox.Game;
using UniversalPaperclipsXbox.Persistence;

internal static class Program
{
    private static int passed, failed;
    private static void Check(bool condition, string message = "Assertion failed") { if (!condition) throw new Exception(message); }
    private static void Test(string name, Action action)
    {
        try { action(); passed++; Console.WriteLine("PASS " + name); }
        catch (Exception ex) { failed++; Console.WriteLine("FAIL " + name + ": " + ex.Message); }
    }
    private static void Step(GameEngine game, double seconds, double dt = .1)
    { for (int i = 0; i < (int)Math.Round(seconds / dt); i++) game.Advance(dt); }
    private static void MustReject(Action action)
    { bool rejected = false; try { action(); } catch (Exception) { rejected = true; } Check(rejected); }
    private static int Main()
    {
        Test("Manual clip consumes exactly one wire", () => { var g = new GameEngine(); g.MakePaperclip(); Check(g.State.Wire == 999); });
        Test("Manual clip increments total and inventory", () => { var g = new GameEngine(); g.MakePaperclip(); Check(g.State.Clips == 1 && g.State.Inventory == 1); });
        Test("Rapid discrete presses produce one clip each", () => { var g = new GameEngine(); for (int i=0;i<500;i++) g.MakePaperclip(); Check(g.State.Clips == 500 && g.State.Wire == 500); });
        Test("Empty wire cannot produce", () => { var g = new GameEngine(new GameState { Wire = 0 }); Check(!g.MakePaperclip() && g.State.Clips == 0); });
        Test("AutoClippers generate one clip per second each", () => { var g = new GameEngine(new GameState { AutoClippers = 3 }); Step(g, 10); Check(g.State.Clips == 30 && g.State.Wire == 970); });
        Test("Automatic production stops at wire limit", () => { var g = new GameEngine(new GameState { AutoClippers = 10, Wire = 3 }); Step(g, 10); Check(g.State.Clips == 3 && g.State.Wire == 0 && g.State.ProductionRemainder == 0); });
        Test("Wire purchase deducts money and supplies wire", () => { var g = new GameEngine(new GameState { Funds = 25 }); Check(g.BuyWire()); Check(g.State.Funds == 5 && g.State.Wire == 2000); });
        Test("Insufficient funds rejects wire purchase", () => { var g = new GameEngine(new GameState { Funds = 19.99m }); Check(!g.BuyWire() && g.State.Funds == 19.99m && g.State.Wire == 1000); });
        Test("First AutoClipper costs $5, next $6.10", () => { var g = new GameEngine(new GameState { Funds = 20 }); Check(g.BuyClipper() && g.State.Funds == 15 && g.ClipperCost == 6.10m); });
        Test("AutoClipper affordability uses current increasing cost", () => { var g = new GameEngine(new GameState { Funds = 5, AutoClippers = 1 }); Check(!g.BuyClipper() && g.State.AutoClippers == 1 && g.State.Funds == 5); });
        Test("Price changes by one cent", () => { var g = new GameEngine(); g.AdjustPrice(1); Check(g.State.Price == .26m); g.AdjustPrice(-1); Check(g.State.Price == .25m); });
        Test("Price is bounded at $0.01 and $1", () => { var g = new GameEngine(); for(int i=0;i<200;i++)g.AdjustPrice(-1); Check(g.State.Price == .01m); for(int i=0;i<200;i++)g.AdjustPrice(1); Check(g.State.Price == 1m); });
        Test("Raising price lowers demand", () => { var g = new GameEngine(); double before = g.Demand; g.AdjustPrice(1); Check(g.Demand < before); });
        Test("Sales transfer inventory into exact funds", () => { var g = new GameEngine(new GameState { Clips = 100, Inventory = 100 }); Step(g, 10); Check(g.State.Sold == 6 && g.State.Inventory == 94 && g.State.Funds == 1.50m); });
        Test("Sales never exceed inventory", () => { var g = new GameEngine(new GameState { Clips = 1, Inventory = 1, Price = .01m }); Step(g, 10); Check(g.State.Sold == 1 && g.State.Funds == .01m && g.State.Inventory == 0); });
        Test("No accumulated sales while inventory empty", () => { var g = new GameEngine(); Step(g, 100); g.MakePaperclip(); g.Advance(.1); Check(g.State.Inventory == 1); });
        Test("Pause blocks progression and purchases", () => { var g = new GameEngine(new GameState { Funds = 50, AutoClippers = 1 }) { Paused = true }; Step(g, 5); Check(!g.MakePaperclip() && !g.BuyWire() && !g.BuyClipper()); g.AdjustPrice(1); Check(g.State.Clips == 0 && g.State.ElapsedSeconds == 0 && g.State.Price == .25m); });
        Test("Long stall bounded to 250 ms", () => { var g = new GameEngine(new GameState { AutoClippers = 4 }); g.Advance(86400); Check(g.State.Clips == 1 && g.State.ElapsedSeconds == .25); });
        Test("Invalid clock deltas ignored", () => { var g = new GameEngine(); g.Advance(double.NaN); g.Advance(double.PositiveInfinity); g.Advance(-1); Check(g.State.ElapsedSeconds == 0); });
        Test("Equivalent tick sizes conserve resources", () => { var a = new GameEngine(new GameState { AutoClippers = 3 }); var b = new GameEngine(new GameState { AutoClippers = 3 }); Step(a, 10, .1); Step(b, 10, .02); Check(a.State.Clips == b.State.Clips && a.State.Sold == b.State.Sold && a.State.Funds == b.State.Funds); });
        Test("Save roundtrip preserves every progression field", () => { var g = new GameEngine(new GameState { Funds = 50, AutoClippers = 2 }); g.MakePaperclip(); g.AdjustPrice(-1); Step(g, 3.3); var encoded = SaveCodec.Encode(g.State); Check(SaveCodec.Encode(SaveCodec.Decode(encoded)) == encoded); });
        Test("Restored fractional progress continues identically", () => { var a = new GameEngine(new GameState { AutoClippers = 3 }); Step(a, .3); var b = new GameEngine(SaveCodec.Decode(SaveCodec.Encode(a.State))); Step(a, 10); Step(b, 10); Check(SaveCodec.Encode(a.State) == SaveCodec.Encode(b.State)); });
        Test("Corrupt save rejected", () => MustReject(() => SaveCodec.Decode("{bad")));
        Test("Unsupported save version rejected", () => MustReject(() => SaveCodec.Encode(new GameState { Version = 2 })));
        Test("Negative resources rejected", () => MustReject(() => SaveCodec.Encode(new GameState { Wire = -1 })));
        Test("Impossible inventory rejected", () => MustReject(() => SaveCodec.Encode(new GameState { Clips = 1, Inventory = 2 })));
        Test("Invalid elapsed time rejected", () => MustReject(() => SaveCodec.Encode(new GameState { ElapsedSeconds = double.NaN })));
        Test("Playable first automation purchase", () => { var g = new GameEngine(); for(int i=0;i<25;i++)g.MakePaperclip(); Step(g, 35); Check(g.BuyClipper()); long before = g.State.Clips; Step(g, 5); Check(g.State.Clips == before + 5); });
        Test("Holding navigation never repeats", () => { var n = new NavigationRepeat(); Check(n.Step(2,0)); for(int i=1;i<10000;i++)Check(!n.Step(2,i/10.0)); });
        Test("Navigation release permits next discrete press", () => { var n = new NavigationRepeat(); Check(n.Step(1,0)); Check(!n.Step(0,.01)); Check(n.Step(1,.02)); });
        Test("Direction changes require neutral before another move", () => { var n = new NavigationRepeat(); Check(n.Step(1,0)); Check(!n.Step(2,1)); Check(!n.Step(3,2)); Check(!n.Step(0,3)); Check(n.Step(4,4)); });
        Test("Priming held navigation ignores it until release", () => { var n = new NavigationRepeat(); n.Prime(3,10); Check(!n.Step(3,100)); Check(!n.Step(0,101)); Check(n.Step(3,102)); });
        Test("Stick drift and threshold chatter do not retrigger", () => { Check(NavigationRepeat.Direction(false,false,false,false,.4,.1,0)==0); Check(NavigationRepeat.Direction(false,false,false,false,.8,.1,0)==4); Check(NavigationRepeat.Direction(false,false,false,false,.5,.1,4)==4); Check(NavigationRepeat.Direction(false,false,false,false,.2,.1,4)==0); });
        Test("Diagonal uses one axis and D-pad has priority", () => { Check(NavigationRepeat.Direction(false,false,false,false,.9,.8,0)==4); Check(NavigationRepeat.Direction(true,false,false,false,.9,0,0)==1); });
        Console.WriteLine($"\n{passed} passed, {failed} failed.");
        return failed == 0 ? 0 : 1;
    }
}
