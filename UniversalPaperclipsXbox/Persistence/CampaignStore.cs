using System;
using System.Threading;
using System.Threading.Tasks;
using Windows.Storage;
using UniversalPaperclipsXbox.Ascent;
namespace UniversalPaperclipsXbox.Persistence
{
 public sealed class CampaignStore
 {
  readonly StorageFolder folder;
  public CampaignStore(StorageFolder testFolder=null){folder=testFolder??ApplicationData.Current.LocalFolder;}
  readonly SemaphoreSlim gate=new SemaphoreSlim(1,1);
  public string Status="";
  public bool ReadOnly;
  public async Task<CampaignState> LoadAsync(bool checkpoint=false)
  {
   await gate.WaitAsync();try{
   foreach(string name in checkpoint?new[]{CampaignCodec.CheckpointFile}:new[]{CampaignCodec.SaveFile,CampaignCodec.BackupFile}){
    var file=await folder.TryGetItemAsync(name) as StorageFile;if(file==null)continue;
    try{
     string json=await FileIO.ReadTextAsync(file);var s=CampaignCodec.Decode(json);
     if(!ReadOnly&&(!json.Contains("\"GuideRevision\":1")||!json.Contains("\"ActivityRevision\":1")||!json.Contains("\"PlayRevision\":2")||!json.Contains("\"PeopleRevision\":1")||!json.Contains("\"AuthorityRevision\":1"))){
      // Keep exact pre-upgrade bytes permanently, separately from the rotating backup.
      await file.CopyAsync(folder,"pre-playability-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff")+"-"+name,NameCollisionOption.GenerateUniqueName);
     }
     Status=name==CampaignCodec.BackupFile?"Backup recovered / Copie récupérée":"Restored / Restauré";return s;
    }catch(Exception ex){Status="Save retained / Sauvegarde conservée: "+ex.Message;}
   }return null;
   }finally{gate.Release();}
  }
  public async Task ArchiveAsync(){await gate.WaitAsync();try{foreach(string name in new[]{CampaignCodec.SaveFile,CampaignCodec.BackupFile,CampaignCodec.CheckpointFile}){var f=await folder.TryGetItemAsync(name) as StorageFile;if(f!=null)await f.CopyAsync(folder,"archive-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff")+"-"+name,NameCollisionOption.GenerateUniqueName);}}finally{gate.Release();}}
  public async Task<bool> SaveAsync(CampaignState state,bool checkpoint=false)
  {
   if(ReadOnly){Status="Validation scene: progress is not saved / Scène de validation : progression non sauvegardée";return false;}
   string json;try{json=CampaignCodec.Encode(state);}catch(Exception e){Status=e.Message;return false;}
   await gate.WaitAsync();try{
    string name=checkpoint?CampaignCodec.CheckpointFile:CampaignCodec.SaveFile;
    var previous=await folder.TryGetItemAsync(name) as StorageFile;
    if(checkpoint&&previous!=null){
     CampaignState existing=null;try{existing=CampaignCodec.Decode(await FileIO.ReadTextAsync(previous));}catch(System.Runtime.Serialization.SerializationException){}
     if(CampaignCodec.SameCampaign(existing,state)){Status="Checkpoint already preserved / Point déjà préservé";return true;}
     await previous.CopyAsync(folder,"archive-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff")+"-"+name,NameCollisionOption.GenerateUniqueName);
    }
    var temp=await folder.CreateFileAsync(name+".pending",CreationCollisionOption.ReplaceExisting);await FileIO.WriteTextAsync(temp,json);
    if(previous!=null&&!checkpoint){try{CampaignCodec.Decode(await FileIO.ReadTextAsync(previous));await previous.CopyAsync(folder,CampaignCodec.BackupFile,NameCollisionOption.ReplaceExisting);}catch(System.Runtime.Serialization.SerializationException){}}
    await temp.RenameAsync(name,NameCollisionOption.ReplaceExisting);Status="Saved / Sauvegardé "+DateTime.Now.ToString("HH:mm:ss");return true;
   }catch(Exception e){Status="Save failed / Échec: "+e.Message;return false;}finally{gate.Release();}
  }
 }
}
