using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
namespace UniversalPaperclipsXbox.Ascent
{
 [DataContract] public sealed class CustomerOrder
 {
  [DataMember] public string Id,Product;
  [DataMember] public decimal Quantity,Premium,MinimumQuality;
  [DataMember] public long Deadline;
 }
 public sealed class OfferDef
 {
  public string Id,En,Fr,Product;public int Era;public decimal Quantity,Premium,Quality;
 }
 public static class CommerceCatalog
 {
  public static readonly OfferDef[] Offers={
   new OfferDef{Id="stationery",En="Stationery distributor",Fr="Distributeur de papeterie",Product="clips",Era=0,Quantity=500,Premium=1.15m,Quality=80},
   new OfferDef{Id="builder",En="Construction customer",Fr="Client du bâtiment",Product="nails",Era=1,Quantity=500,Premium=1.2m,Quality=85},
   new OfferDef{Id="precision",En="Precision fastener order",Fr="Commande de vis de précision",Product="screws",Era=3,Quantity=400,Premium=1.4m,Quality=94},
   new OfferDef{Id="structural",En="Structural contractor",Fr="Entrepreneur en structures",Product="girder",Era=4,Quantity=4,Premium=1.35m,Quality=92},
   new OfferDef{Id="controls",En="Industrial controls customer",Fr="Client en commande industrielle",Product="cabinet",Era=5,Quantity=3,Premium=1.4m,Quality=95}
  };
 }
 public sealed partial class CampaignEngine
 {
  public decimal MarketDemand(ItemDef item)
  {
   decimal variation=new[]{1m,.85m,1.15m,.95m}[(State.Ticks/1200)%4];
   return Math.Floor(item.Demand*variation*(1+(Installed("sales")?.1m:0)+(Installed("marketing")?.15m:0)));
  }
  public static decimal Quality(Asset a,string item)
  {
   decimal q=Get(a.Stock,item);return q<=0?90:a.QualityTotals!=null&&a.QualityTotals.ContainsKey(item)?Get(a.QualityTotals,item)/q:90;
  }
  void PutStock(Asset a,string item,decimal amount,decimal quality=90)
  {
   if(a.QualityTotals==null)a.QualityTotals=new Dictionary<string,decimal>();
   decimal points=Quality(a,item)*Get(a.Stock,item);Add(a.Stock,item,amount);a.QualityTotals[item]=points+amount*quality;
  }
  void RemoveStock(Asset a,string item,decimal amount)
  {
   if(a.QualityTotals==null)a.QualityTotals=new Dictionary<string,decimal>();decimal quality=Quality(a,item);Add(a.Stock,item,-amount);a.QualityTotals[item]=Get(a.Stock,item)*quality;
  }
  Dictionary<string,decimal> BatchOutput(RecipeDef r)
  {
   var output=new Dictionary<string,decimal>(r.Output);decimal recover=(Installed("quality")?.2m:0)+(Installed("lean")?.1m:0)+(Installed("sixsigma")?.1m:0);
   if(recover>0&&output.ContainsKey("scrap")&&r.Output.Count>1){var primary=r.Output.First(x=>x.Key!="scrap");var item=Content.Item[primary.Key];decimal extra=output["scrap"]*recover/item.Mass;if(item.Unit=="pc")extra=Math.Floor(extra);output[primary.Key]+=extra;output["scrap"]-=extra*item.Mass;}
   return output;
  }
  decimal BatchQuality(Asset a,RecipeDef r)
  {
   double quality=90+TechnologyOperations.Quality(State)-Math.Max(0,a.Speed-1)*(Installed("controltheory")?8:18)-Math.Max(0,75-a.Condition)*.2;
   if(a.InspectQuality)quality+=5;return (decimal)Math.Max(30,Math.Min(99,quality));
  }
  Result CommerceCommand(Command c,Asset a)
  {
   switch(c.Kind){
    case CommandKind.InspectQuality:if(a==null)return Result.No("Select a production asset","Choisissez un équipement");a.InspectQuality=!a.InspectQuality;return Result.Yes("Inspection +5 quality, 15% slower processing","Inspection : qualité +5, fabrication ralentie de 15 %");
    case CommandKind.AcceptOrder:
     var offer=CommerceCatalog.Offers.FirstOrDefault(o=>o.Id==c.Key&&o.Era<=State.Tech);
     if(offer==null||State.CustomerOrders.Count>=3||State.CustomerOrders.Any(o=>o.Id==c.Key)||State.AcceptedOffers.Contains(c.Key))return Result.No("Offer unavailable or three customer orders already active","Offre indisponible ou trois commandes déjà actives");
     State.AcceptedOffers.Add(c.Key);State.CustomerOrders.Add(new CustomerOrder{Id=offer.Id,Product=offer.Product,Quantity=offer.Quantity,Premium=offer.Premium,MinimumQuality=offer.Quality,Deadline=State.Ticks+1200});return Result.Yes("Order accepted. Deliver within five active minutes, or pay a 5% cancellation charge.","Commande acceptée. Livraison sous cinq minutes actives, sinon frais d'annulation de 5 %.");
    case CommandKind.FulfillOrder:
     var order=State.CustomerOrders.FirstOrDefault(o=>o.Id==c.Key);
     if(order==null||a==null||!a.Road||a.Isolated||Get(a.Stock,order.Product)<order.Quantity||Quality(a,order.Product)<order.MinimumQuality)return Result.No("Local stock, route or required quality missing","Stock local, route ou qualité requise insuffisants");
     ExpenseMaterial(a,order.Product,order.Quantity,"cogs");State.SoldMass+=order.Quantity*Content.Item[order.Product].Mass;Earn(order.Quantity*Content.Item[order.Product].Sell*order.Premium);State.CustomerOrders.Remove(order);State.Orders++;State.Reputation=Math.Min(100,State.Reputation+5);return Result.Yes();
    case CommandKind.DisposeWaste:
     if(a==null||(c.Key!="tailings"&&c.Key!="slag")||!a.Road||c.Amount<=0||Get(a.Stock,c.Key)<c.Amount||!Pay(c.Amount*.05m,"utilities"))return Result.No("Need accessible waste, haul capacity and disposal funding","Résidus accessibles, transport et financement requis");
     ExpenseMaterial(a,c.Key,c.Amount,"utilities");State.UsedMass+=c.Amount;return Result.Yes();
   }
   return null;
  }
  void AdvanceCustomers()
  {
   foreach(var order in State.CustomerOrders.Where(o=>o.Deadline<=State.Ticks).ToArray()){
    decimal charge=Math.Min(State.Cash,Math.Round(order.Quantity*Content.Item[order.Product].Sell*order.Premium*.05m,2));Pay(charge,"administration");State.Reputation=Math.Max(0,State.Reputation-8);State.CustomerOrders.Remove(order);Log("Customer deadline missed / Échéance client manquée: "+order.Id);
   }
  }
 }
}
