using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using UniversalPaperclipsXbox.Game;

namespace UniversalPaperclipsXbox.Persistence
{
    public static class SaveCodec
    {
        public static string Encode(GameState state)
        {
            Validate(state);
            using (var stream = new MemoryStream())
            {
                new DataContractJsonSerializer(typeof(GameState)).WriteObject(stream, state);
                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }
        public static GameState Decode(string json)
        {
            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                var state = (GameState)new DataContractJsonSerializer(typeof(GameState)).ReadObject(stream);
                Validate(state);
                return state;
            }
        }
        private static bool Finite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);
        public static void Validate(GameState s)
        {
            if (s == null || s.Version != 1 || s.Clips < 0 || s.Clips > 1000000000000000L ||
                s.Wire < 0 || s.Wire > 1000000000000L || s.Inventory < 0 || s.Sold < 0 ||
                s.Inventory > s.Clips || s.Sold != s.Clips - s.Inventory ||
                s.Funds < 0 || s.Funds > 1000000000000000m ||
                s.Price < Economy.MinPrice || s.Price > Economy.MaxPrice || decimal.Round(s.Price, 2) != s.Price ||
                s.AutoClippers < 0 || s.AutoClippers > 200 || !Finite(s.ElapsedSeconds) || s.ElapsedSeconds < 0 ||
                !Finite(s.ProductionRemainder) || s.ProductionRemainder < 0 || s.ProductionRemainder >= 1 ||
                !Finite(s.SalesRemainder) || s.SalesRemainder < 0 || s.SalesRemainder >= 1)
                throw new SerializationException("Unsupported or invalid save data.");
        }
    }
}
