using System;
using System.Collections.Generic;
using System.Linq;
namespace UniversalPaperclipsXbox.Ascent
{
 public static partial class CampaignMenus
 {
  public static List<MenuEntry> StrategyRows(CampaignEngine e)
  {
   var rows=new List<MenuEntry>();
   rows.Add(new MenuEntry("Volume · paperclips, staples, nails","Volume · trombones, agrafes, clous","route:1:0"){DetailEn="Low investment and forgiving quality. Buy wire or recover it; helpers and operators run small batches. Bounded market demand means a second line needs another customer or product. Keep working capital for wire and wages.",DetailFr="Petit investissement et qualité accessible. Achetez ou récupérez du fil; aides et opérateurs fabriquent de petits lots. Le marché est limité : une deuxième ligne exige un autre client ou produit. Gardez de quoi payer fil et salaires."});
   rows.Add(new MenuEntry("Precision · finished hooks, then screws","Précision · crochets soignés, puis vis","route:7:0"){DetailEn="Tool-shop customers pay 50% more for hooks at quality 94. Inspection gives +5 quality but slows work by 15%. High drive speed and worn equipment hurt quality. Later, lathes need bar stock, power and operators; precision screw orders reward stable quality. Failed promises reduce future demand.",DetailFr="Les clients paient 50 % de plus pour des crochets de qualité 94. L'inspection ajoute 5 points mais ralentit de 15 %. Vitesse et usure nuisent à la qualité. Plus tard, les tours exigent barres, énergie et opérateurs; les commandes de vis récompensent une qualité stable. Les retards réduisent la demande future."});
   rows.Add(new MenuEntry("Industrial supply · ore to rolled stock","Approvisionnement · du minerai aux profilés","route:8:0"){DetailEn="Electrification opens mines and preparation; drives open refining, casting and rolling. Buy intermediate stock while constructing your own chain. Fuel, waste, hauls, spare parts and several trades tie up more cash. The independent wire-mill customer buys 40 kg of rod; make it reliably before accepting. Older downstream factories remain useful customers of your material.",DetailFr="L'électricité ouvre mines et préparation; les variateurs ouvrent affinage, coulée et laminage. Achetez du stock pendant la construction de votre chaîne. Combustible, résidus, transport, pièces et métiers immobilisent davantage d'argent. La tréfilerie achète 40 kg de fil machine : assurez la production avant de promettre. Vos anciennes usines utilisent toujours ces matériaux."});
   return rows;
  }
 }
 public sealed partial class CampaignEngine
 {
  public string InvestmentPreview(BuildingDef b,bool fr)
  {
   decimal available=State.Assets.Where(a=>(a.Kind=="plot"||a.Kind=="warehouse")&&a.Road&&!a.Isolated&&a.Construction==0).Select(a=>Get(a.Stock,b.MaterialId)).DefaultIfEmpty(0).Max();
   decimal missing=Math.Max(0,b.Material-available),purchase=missing*Content.Item[b.MaterialId].Buy;
   decimal estimate=b.Cost+purchase;
   return (fr?"ESTIMATION · construire et acheter le métal manquant : ":"ESTIMATE · build plus missing material purchase: ")+CustomerMenu.Money(estimate,fr)+"\n"+(fr?"Argent restant estimé : ":"Estimated cash afterward: ")+CustomerMenu.Money(State.Cash-estimate,fr)+"\n"+(fr?"Réserve + provision salariale protégée par les plans : ":"Reserve + wage allowance protected by plans: ")+CustomerMenu.Money(ProtectedCash,fr)+"\n"+(fr?"Hypothèses : tarif courant; plus grand stock accessible dans un seul dépôt. Aucun transport, salaire supplémentaire, énergie, entretien ou revenu futur inclus. Matériaux déjà présents : aucun nouvel achat. La confirmation vérifie le vrai stock local; cette estimation ne réserve rien.":"Assumes current catalog prices and the largest accessible single depot stock. Excludes road connections, extra wages, energy, maintenance and future revenue. Existing materials require no new purchase. Confirmation checks real local stock; this estimate reserves nothing.");
  }
  public string DecisionFinance(bool fr)
  {
   decimal deliveries=State.Shipments.Where(x=>x.From<0).Sum(x=>x.Amount*Content.Item[x.Item].Buy);
   decimal promises=State.CustomerOrders.Sum(o=>o.Quantity*Content.Item[o.Product].Sell*o.Premium);
   return (fr?"Argent disponible : ":"Cash available: ")+CustomerMenu.Money(State.Cash,fr)+"\n"+(fr?"Réserve de maintenance : ":"Maintenance reserve: ")+CustomerMenu.Money(State.MaintenanceReserve,fr)+"\n"+(fr?"Salaires estimés pour 5 min actives : ":"Estimated wages for 5 active min: ")+CustomerMenu.Money(PayrollPerHour/12,fr)+"\n"+(fr?"Achats déjà payés en route (valeur au tarif courant) : ":"Already-paid incoming purchases (current catalog value): ")+CustomerMenu.Money(deliveries,fr)+"\n"+(fr?"Ventes promises, non encore encaissées : ":"Promised sales, not yet cash: ")+CustomerMenu.Money(promises,fr)+"\n"+(fr?"Réputation : ":"Reputation: ")+State.Reputation+" / 100 · "+State.DeliveredOrders+(fr?" livraisons, ":" deliveries, ")+State.MissedOrders+(fr?" retards depuis cette mise à jour.":" missed deadlines since this update.")+"\n\n"+(fr?"Estimation des salaires : équipe actuelle et heures supplémentaires inchangées. Les matériaux livrés sont déjà payés; ne les déduisez pas deux fois. Les promesses ne sont pas du bénéfice. À réputation 60, demande normale; de 0 à 100, de 70 % à 120 %, avant variations du marché.":"Wage estimate assumes current staffing and overtime. Deliveries are already paid; do not subtract them twice. Promises are not profit. Reputation 60 gives normal demand; 0–100 gives 70–120%, before market variation.");
  }
 }
}
