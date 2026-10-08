using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
namespace UniversalPaperclipsXbox.Ascent
{
 public static class CampaignCodec
 {
  public const string SaveFile="ascent-v1.json",BackupFile="ascent-v1.backup.json",CheckpointFile="ascent-pre-takeover.json";
  public static string Encode(CampaignState s){Validate(s);using(var m=new MemoryStream()){new DataContractJsonSerializer(typeof(CampaignState)).WriteObject(m,s);return Encoding.UTF8.GetString(m.ToArray());}}
  public static CampaignState Decode(string json){using(var m=new MemoryStream(Encoding.UTF8.GetBytes(json))){var s=(CampaignState)new DataContractJsonSerializer(typeof(CampaignState)).ReadObject(m);Upgrade(s);Validate(s);return s;}}
  static void Upgrade(CampaignState s){if(s?.Format!="industrial-ascent"||s.Version!=1)return;s.Version=2;if(string.IsNullOrEmpty(s.RunId))s.RunId="prototype-"+s.Random+"-"+s.Ticks;}
  static void Need(bool ok){if(!ok)throw new SerializationException("Invalid or unsupported Industrial Ascent save. Original retained.");}
  public static void Validate(CampaignState s)
  {
   Need(s!=null&&s.Format=="industrial-ascent"&&s.Version==2&&!string.IsNullOrEmpty(s.RunId)&&s.Tech>=0&&s.Tech<=8&&s.Phase>=0&&s.Phase<=6&&s.Ticks>=0&&s.Random!=0);
   Need(s.Cash>=0&&s.Income>=0&&s.Expense>=0&&s.Cash==s.Income-s.Expense);
   Need(s.Assets!=null&&s.Assets.Count>0&&s.Assets.Count<=60&&s.Assets[0].Id==0&&s.Assets[0].Kind=="plot"&&s.Assets.Select(a=>a.Id).Distinct().Count()==s.Assets.Count);
   Need(s.Workers!=null&&s.Shipments!=null&&s.Maintenance!=null&&s.Journal!=null&&s.Produced!=null&&s.MarketSold!=null&&s.ChapterTicks!=null&&s.Technologies!=null&&s.InstalledTechnologies!=null&&s.Technologies.All(TechnologyTree.ById.ContainsKey)&&s.InstalledTechnologies.All(s.Technologies.Contains));
   foreach(var a in s.Assets){Need(Content.Building.ContainsKey(a.Kind)&&a.Stock!=null&&a.Site>=0&&a.Site<60&&a.Queue>=0&&a.Queue<=100&&a.Progress>=0&&!double.IsInfinity(a.Progress)&&!double.IsNaN(a.Progress)&&a.Condition>=0&&a.Condition<=100&&a.Construction>=0&&a.Speed>=.5&&a.Speed<=2);Need(a.Pending==""||Content.Recipe.ContainsKey(a.Pending));foreach(var kv in a.Stock)Need(Content.Item.ContainsKey(kv.Key)&&kv.Value>=0);Need(Content.Mass(a.Stock)<=Content.Building[a.Kind].Capacity);}
   foreach(var w in s.Workers)Need(Content.Role.ContainsKey(w.Role)&&(w.Assignment==-1||s.Assets.Any(a=>a.Id==w.Assignment))&&w.Fatigue>=0&&w.Fatigue<=100&&w.Arrival>=0);
   Need(s.Workers.Select(w=>w.Id).Distinct().Count()==s.Workers.Count);
   foreach(var sh in s.Shipments)Need(Content.Item.ContainsKey(sh.Item)&&sh.Amount>0&&sh.Remaining>=0&&s.Assets.Any(a=>a.Id==sh.To)&&(sh.From==-1||s.Assets.Any(a=>a.Id==sh.From)));
   var e=new CampaignEngine(s);foreach(var a in s.Assets)Need(e.Free(a)>=0);
   Need(s.Books.Balanced&&s.Books.Get("cash")==s.Cash&&s.Books.Get("debt")==-s.Debt&&s.Books.Get("investment")==s.Treasury&&s.Treasury>=0&&s.MaintenanceReserve>=0);
   Need(Math.Abs(s.Books.Get("inventory")-s.Books.InventoryCost.Values.Sum()-s.Assets.Sum(a=>a.PendingCost))<.000001m);
   foreach(var m in s.Maintenance)Need(s.Assets.Any(a=>a.Id==m.AssetId)&&Content.Role.ContainsKey(m.Trade)&&Content.Item.ContainsKey(m.Part));
  }
  public static decimal AccountedMass(CampaignState s)=>s.Assets.Sum(a=>Content.Mass(a.Stock)+(a.Pending==""?0:Content.Mass(Content.Recipe[a.Pending].Output)))+s.Shipments.Sum(x=>Content.Item[x.Item].Mass*x.Amount)+s.UsedMass+s.SoldMass;
  public static bool SameCampaign(CampaignState a,CampaignState b)=>a!=null&&b!=null&&a.RunId==b.RunId;
 }
}
