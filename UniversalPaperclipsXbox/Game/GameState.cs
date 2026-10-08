using System.Runtime.Serialization;

namespace UniversalPaperclipsXbox.Game
{
    [DataContract]
    public sealed class GameState
    {
        [DataMember] public int Version { get; set; } = 1;
        [DataMember] public long Clips { get; set; }
        [DataMember] public long Wire { get; set; } = 1000;
        [DataMember] public long Inventory { get; set; }
        [DataMember] public decimal Funds { get; set; }
        [DataMember] public decimal Price { get; set; } = 0.25m;
        [DataMember] public int AutoClippers { get; set; }
        [DataMember] public long Sold { get; set; }
        [DataMember] public double ElapsedSeconds { get; set; }
        [DataMember] public double ProductionRemainder { get; set; }
        [DataMember] public double SalesRemainder { get; set; }
    }
}
