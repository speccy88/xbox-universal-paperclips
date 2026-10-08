using System;
using System.Threading;
using System.Threading.Tasks;
using Windows.Storage;
using UniversalPaperclipsXbox.Game;

namespace UniversalPaperclipsXbox.Persistence
{
    public sealed class SaveManager
    {
        private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
        public string Status { get; private set; } = "Not saved yet";
        private readonly StorageFolder folder = ApplicationData.Current.LocalFolder;
        public async Task<GameState> LoadAsync()
        {
            bool damaged = false;
            foreach (string name in new[] { "save.json", "save.backup.json" })
            {
                try
                {
                    var file = await folder.TryGetItemAsync(name) as StorageFile;
                    if (file == null) continue;
                    var state = SaveCodec.Decode(await FileIO.ReadTextAsync(file));
                    Status = name == "save.json" ? "Save restored" : "Recovered backup save";
                    return state;
                }
                catch (Exception) { damaged = true; }
            }
            Status = damaged ? "Save unreadable; new session started" : "New session · autosave every 15s";
            return new GameState();
        }
        public async Task<bool> SaveAsync(GameState state)
        {
            // Snapshot on the UI thread before awaiting: no live state races with reset or ticks.
            string json;
            try { json = SaveCodec.Encode(state); }
            catch (Exception ex) { Status = "Save failed: " + ex.Message; return false; }
            await gate.WaitAsync();
            try
            {
                var temp = await folder.CreateFileAsync("save.pending.json", CreationCollisionOption.ReplaceExisting);
                await FileIO.WriteTextAsync(temp, json);
                var previous = await folder.TryGetItemAsync("save.json") as StorageFile;
                if (previous != null)
                {
                    // Never overwrite the backup with a corrupt primary save.
                    try
                    {
                        SaveCodec.Decode(await FileIO.ReadTextAsync(previous));
                        await previous.CopyAsync(folder, "save.backup.json", NameCollisionOption.ReplaceExisting);
                    }
                    catch (System.Runtime.Serialization.SerializationException) { }
                }
                await temp.RenameAsync("save.json", NameCollisionOption.ReplaceExisting);
                Status = "Saved " + DateTime.Now.ToString("HH:mm:ss");
                return true;
            }
            catch (Exception ex) { Status = "Save failed: " + ex.Message; return false; }
            finally { gate.Release(); }
        }
    }
}
