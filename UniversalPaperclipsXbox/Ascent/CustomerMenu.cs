using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
namespace UniversalPaperclipsXbox.Ascent
{
 public static partial class CustomerMenu
 {
  public static string Money(decimal n,bool fr)=>n.ToString("C2",CultureInfo.GetCultureInfo(fr?"fr-CA":"en-US"));
  public static string RowLabel(CampaignEngine e,MenuEntry row,bool fr)
  {
   if(row.Action=="sellclips"){
    decimal n=CampaignMenus.ClipsToSell(e);
    return n>0?(fr?"Vente immédiate : ":"Sell now: ")+n+" · "+Money(CampaignMenus.ClipSaleValue(e),fr)
      :e.PromisedClips>0?(fr?"Vente immédiate · stock promis au client":"Sell now · keeping stock for customer"):(fr?"Vente immédiate · aucun trombone prêt":"Sell now · no clips ready yet");
   }
   if(row.Command?.Kind==CommandKind.FulfillOrder){
    var order=e.State.CustomerOrders.FirstOrDefault(x=>x.Id==row.Command.Key);
    if(order==null)return fr?"Commande terminée":"Order completed";
    decimal ready=Math.Min(e.ReadyClips,order.Quantity);int seconds=(int)Math.Ceiling(Math.Max(0,order.Deadline-e.State.Ticks)/4.0);
    return (fr?"Livrer ":"Deliver ")+ready+" / "+order.Quantity+" · "+Money(order.Quantity*Content.Item[order.Product].Sell*order.Premium,fr)+" · "+seconds+" s";
   }
   return fr?row.Fr:row.En;
  }
  public static List<MenuEntry> Rows(CampaignEngine e)
  {
   var rows=new List<MenuEntry>{new MenuEntry("Sell now","Vente immédiate","sellclips")};
   foreach(var order in e.State.CustomerOrders.Where(x=>x.Product=="clips"))rows.Add(new MenuEntry("Deliver customer order","Livrer la commande",command:new Command{Kind=CommandKind.FulfillOrder,Key=order.Id}){DetailEn="Delivery uses finished clips in the yard. The quick-sale shortcut keeps promised stock aside. You must choose Deliver before the deadline.",DetailFr="La livraison utilise les trombones terminés dans la cour. La vente rapide garde le stock promis. Choisissez Livrer avant l'échéance."});
   if(e.State.CustomerOrders.All(x=>x.Product!="clips"))foreach(var offer in CommerceCatalog.Offers.Where(x=>x.Product=="clips"&&e.OfferAvailable(x)))rows.Add(CampaignMenus.OfferRow(offer));
   rows.Add(new MenuEntry("Back to work","Revenir au travail","back"));return rows;
  }
  public static string Advice(CampaignEngine e,bool fr)
  {
   var order=e.State.CustomerOrders.FirstOrDefault(x=>x.Product=="clips");
   if(order!=null)return e.ReadyClips>=order.Quantity?(fr?"Commande prête : livrez pour être payé. Le travail continue.":"Order ready: deliver to get paid. Your work keeps going."):(fr?"Gardez ":"Keep ")+order.Quantity+(fr?" trombones pour le client. Vous pouvez vendre le surplus.":" clips for your customer. You can sell any surplus.");
   return fr?"Vendre maintenant pour avoir de l'argent, ou garder du stock pour une commande mieux payée? Le travail continue ici.":"Cash now, or hold stock for a better-paying customer order? Work continues while you choose.";
  }
 }
 public static partial class CampaignMenus
 {
  public static MenuEntry OfferRow(OfferDef offer)
  {
   decimal value=offer.Quantity*Content.Item[offer.Product].Sell*offer.Premium;
   return new MenuEntry(offer.En+" · "+offer.Quantity+" · "+CustomerMenu.Money(value,false),offer.Fr+" · "+offer.Quantity+" · "+CustomerMenu.Money(value,true),"order:"+offer.Id){DetailEn="Deliver "+offer.Quantity+" "+Content.Item[offer.Product].En+" within "+offer.Seconds+" active seconds for "+CustomerMenu.Money(value,false)+". Minimum quality "+offer.Quality+". Miss it: lose 5% of the price and some reputation. No money is paid upfront. You can keep working while choosing.",DetailFr="Livrez "+offer.Quantity+" "+Content.Item[offer.Product].Fr+" sous "+offer.Seconds+" secondes actives pour "+CustomerMenu.Money(value,true)+". Qualité minimale : "+offer.Quality+". Retard : frais de 5 % et baisse de réputation. Aucun paiement d'avance. Le travail peut continuer."};
  }
 }
}
