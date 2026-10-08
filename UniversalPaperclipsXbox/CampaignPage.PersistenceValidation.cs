using System;
using System.Linq;
using System.Threading.Tasks;
using Windows.Storage;
using UniversalPaperclipsXbox.Ascent;
using UniversalPaperclipsXbox.Persistence;
namespace UniversalPaperclipsXbox
{
 public sealed partial class CampaignPage
 {
  async Task ValidatePersistenceAsync(bool reopen)
  {
   options=true;engine.Paused=true;BuildMenu();
   // A dedicated test folder exercises the real store without any personal slot.
   var folder=await ApplicationData.Current.LocalFolder.CreateFolderAsync("AscentValidation",CreationCollisionOption.OpenIfExists);
   var fixtureStore=new CampaignStore(folder);
   if(reopen){
    var expected=await FileIO.ReadTextAsync(await folder.GetFileAsync("expected.json"));var restored=await fixtureStore.LoadAsync();
    bool equal=restored!=null&&CampaignCodec.Encode(restored)==expected;
    if(equal)engine=new CampaignEngine(restored){Paused=true};
    await WriteValidationResult("ascent-relaunch-checks.json",new[]{"restored_exactly_without_offline_progress"},new[]{equal});
    feedback=equal?"Packaged save/relaunch restored the exact test factory.":"Save/relaunch check failed.";
    return;
   }
   string initial=CampaignCodec.Encode(engine.State);bool first=await fixtureStore.SaveAsync(engine.State);
   engine.Paused=false;engine.Tick();engine.Paused=true;bool second=await fixtureStore.SaveAsync(engine.State);
   var primary=await folder.GetFileAsync(CampaignCodec.SaveFile);await FileIO.WriteTextAsync(primary,"deliberately invalid validation fixture");
   var recovered=await fixtureStore.LoadAsync();bool backup=recovered!=null&&CampaignCodec.Encode(recovered)==initial;
   string old=initial.Replace("\"AuthorityRevision\":1","\"AuthorityRevision\":0");await FileIO.WriteTextAsync(primary,old);var upgraded=await fixtureStore.LoadAsync();
   var archives=(await folder.GetFilesAsync()).Where(f=>f.Name.StartsWith("pre-playability-"));bool retained=false;
   foreach(var archived in archives)if(await FileIO.ReadTextAsync(archived)==old){retained=true;break;}
   bool migrated=upgraded!=null&&upgraded.AuthorityRevision==1&&retained;
   engine=new CampaignEngine(CampaignCodec.Decode(initial)){Paused=true};bool saved=await fixtureStore.SaveAsync(engine.State);
   var expectedFile=await folder.CreateFileAsync("expected.json",CreationCollisionOption.ReplaceExisting);await FileIO.WriteTextAsync(expectedFile,initial);
   fixtureStore.ReadOnly=true;bool protectedSlot=!await fixtureStore.SaveAsync(engine.State)&&await FileIO.ReadTextAsync(await folder.GetFileAsync(CampaignCodec.SaveFile))==initial;
   await WriteValidationResult("ascent-storage-checks.json",new[]{"first_save","rotating_backup","backup_recovery","migration_archives_original","final_save","read_only_prevents_write"},new[]{first,second,backup,migrated,saved,protectedSlot});
   bool ready=renderer.Ready;renderer.Recreate();renderer.Draw(lowQuality);bool recreated=ready&&renderer.Ready&&CampaignCodec.Encode(engine.State)==initial;
   await WriteValidationResult("ascent-renderer-checks.json",new[]{"explicit_device_recreation_preserves_simulation"},new[]{recreated});
   feedback="Packaged storage checks recorded in a separate validation folder. Personal slots untouched.";
  }
  async Task WriteValidationResult(string name,string[] keys,bool[] values)
  {
   string json="{\"version\":\"2.3.4\",\"configuration\":\""+BuildConfiguration+"\",\"isolated_test_folder\":true,"+string.Join(",",keys.Select((key,i)=>"\""+key+"\":"+values[i].ToString().ToLowerInvariant()))+"}";
   var file=await ApplicationData.Current.LocalFolder.CreateFileAsync(name,CreationCollisionOption.ReplaceExisting);await FileIO.WriteTextAsync(file,json);
  }
 }
}
