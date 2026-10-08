using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
namespace UniversalPaperclipsXbox.Ascent
{
 // Positive balances are debits. Every posting has an equal credit. Inventory uses
 // pooled actual material cost; all labor is expensed in the period it is earned.
 [DataContract] public sealed class Ledger
 {
  [DataMember] public Dictionary<string,decimal> Balances=new Dictionary<string,decimal>();
  [DataMember] public Dictionary<string,decimal> InventoryCost=new Dictionary<string,decimal>();
  [DataMember] public Dictionary<string,decimal> Opening=new Dictionary<string,decimal>();
  [DataMember] public Dictionary<string,decimal> CashFlow=new Dictionary<string,decimal>();
  [DataMember] public List<StatementPeriod> Periods=new List<StatementPeriod>();
  [DataMember] public long Start;
  public decimal Get(string account)=>CampaignEngine.Get(Balances,account);
  public void Post(string debit,string credit,decimal amount,string activity="operating")
  {
   if(amount<0)throw new ArgumentOutOfRangeException(nameof(amount));
   if(amount==0)return;
   CampaignEngine.Add(Balances,debit,amount);CampaignEngine.Add(Balances,credit,-amount);
   if(debit=="cash")CampaignEngine.Add(CashFlow,activity,amount);
   if(credit=="cash")CampaignEngine.Add(CashFlow,activity,-amount);
  }
  public void Close(long tick)
  {
   var delta=Balances.ToDictionary(p=>p.Key,p=>p.Value-CampaignEngine.Get(Opening,p.Key));
   Periods.Add(new StatementPeriod{Start=Start,End=tick,Changes=delta,CashFlow=new Dictionary<string,decimal>(CashFlow)});
   if(Periods.Count>48)Periods.RemoveAt(0);
   Opening=new Dictionary<string,decimal>(Balances);CashFlow.Clear();Start=tick;
  }
  public static readonly string[] Costs={"cogs","wages","recruitment","training","research","maintenance","utilities","administration","interest","depreciation","disposal"};
  public decimal Profit=>-Get("sales")-Get("serviceincome")-Get("interestincome")-Costs.Sum(Get);
  public bool Balanced=>Balances.Values.Sum()==0;
 }
 [DataContract] public sealed class StatementPeriod
 {
  [DataMember] public long Start,End;
  [DataMember] public Dictionary<string,decimal> Changes,CashFlow;
 }
 public sealed partial class CampaignEngine
 {
  void InitializeBooks()
  {
   if(State.Books!=null)return;
   State.Books=new Ledger();
   State.Books.Post("cash","opening",State.Cash,"opening");
   if(State.Debt>0)State.Books.Post("opening","debt",State.Debt);
   decimal owed=State.Workers.Sum(w=>w.WagesAccrued);if(owed>0)State.Books.Post("opening","payable",owed);
   // Pre-ledger prototypes have no reliable historical costs. Carry them at zero,
   // disclose an opening adjustment, and never invent historical profits.
   State.Books.Opening=new Dictionary<string,decimal>(State.Books.Balances);
   State.Books.CashFlow.Clear();State.Books.Start=State.Ticks;
  }
  decimal Quantity(string id)=>State.Assets.Sum(a=>Get(a.Stock,id))+State.Shipments.Where(s=>s.Item==id).Sum(s=>s.Amount);
  decimal RemoveCost(string id,decimal amount)
  {
   decimal total=Quantity(id),cost=Get(State.Books.InventoryCost,id);
   decimal used=total<=0?0:Math.Min(cost,Math.Round(cost*amount/total,8));
   Add(State.Books.InventoryCost,id,-used);return used;
  }
  void ExpenseMaterial(Asset asset,string id,decimal quantity,string account)
  {
   decimal cost=RemoveCost(id,quantity);State.Books.Post(account,"inventory",cost);
   RemoveStock(asset,id,quantity);
  }
  decimal MaterialToCapital(Asset asset,string id,decimal quantity)
  {
   decimal cost=RemoveCost(id,quantity);State.Books.Post("plant","inventory",cost);
   RemoveStock(asset,id,quantity);return cost;
  }
  void BeginCost(Asset asset,RecipeDef recipe)
  {
   asset.PendingCost=recipe.Input.Sum(x=>RemoveCost(x.Key,x.Value));
  }
  void FinishCost(Asset asset,RecipeDef recipe)
  {
   var outputs=asset.PendingOutputs??recipe.Output;decimal remaining=asset.PendingCost,mass=Content.Mass(outputs);int index=0;
   foreach(var output in outputs){index++;decimal value=index==outputs.Count?remaining:Math.Round(asset.PendingCost*output.Value*Content.Item[output.Key].Mass/mass,8);Add(State.Books.InventoryCost,output.Key,value);remaining-=value;}
   asset.PendingCost=0;
  }
  void CloseAccounts()
  {
   if(State.Debt>0){decimal interest=Math.Round(State.Debt*.01m,2);State.Debt+=interest;State.Books.Post("interest","debt",interest);State.OwnerConfidence=Math.Max(0,State.OwnerConfidence-2);}
   if(State.Treasury>0)Earn(Math.Round(State.Treasury*.0025m,2),"interestincome","investing");
   foreach(var a in State.Assets){decimal depreciation=Math.Min(a.BookValue,Math.Round(a.AcquisitionCost/96m,8));a.BookValue-=depreciation;State.Books.Post("depreciation","plant",depreciation);}
   State.Books.Close(State.Ticks);
  }
  bool CapitalPay(decimal amount,string account="plant")=>State.Cash-amount>=State.MaintenanceReserve&&Pay(amount,account,account=="plant"||account=="investment"?"investing":"operating");
  public string FinancialReport(bool fr,bool latest=false)
  {
   var b=State.Books;var p=latest&&b.Periods.Count>0?b.Periods.Last():null;
   var changes=p?.Changes??b.Balances;Func<string,decimal> v=id=>Get(changes,id);
   Func<string,string,string> t=(en,f)=>fr?f:en;Func<decimal,string> money=n=>n.ToString("0.00",System.Globalization.CultureInfo.GetCultureInfo(fr?"fr-CA":"en-US"))+" $";
   var text=new StringBuilder();
   text.AppendLine(t("MANAGEMENT ACCOUNTS — ","COMPTABILITÉ DE GESTION — ")+(p==null?t("since opening","depuis l'ouverture"):TimeSpan.FromSeconds(p.Start/4)+" – "+TimeSpan.FromSeconds(p.End/4)));
   text.AppendLine(t("PROFIT AND LOSS","RÉSULTATS"));
   text.AppendLine(t("Sales / service revenue: ","Ventes / services : ")+money(-v("sales")-v("serviceincome")));
   text.AppendLine(t("Cost of materials sold: ","Coût des matières vendues : ")+money(v("cogs")));
   text.AppendLine(t("Gross material margin: ","Marge sur matières : ")+money(-v("sales")-v("serviceincome")-v("cogs")));
   string[] names=fr?new[]{"Salaires gagnés","Recrutement","Formation","Recherche","Maintenance","Énergie et services","Administration","Intérêts débiteurs","Amortissement","Sorties d'actifs"}:new[]{"Wages earned","Recruitment","Training","Research","Maintenance","Energy and services","Administration","Interest expense","Depreciation","Asset disposal loss"};
   for(int i=1;i<Ledger.Costs.Length;i++)text.AppendLine(names[i-1]+": "+money(v(Ledger.Costs[i])));
   decimal profit=-v("sales")-v("serviceincome")-v("interestincome")-Ledger.Costs.Sum(v);
   text.AppendLine(t("Interest earned: ","Intérêts créditeurs : ")+money(-v("interestincome")));
   text.AppendLine(t("Net result: ","Résultat net : ")+money(profit));
   text.AppendLine("\n"+t("BALANCE SHEET — CURRENT","BILAN — ACTUEL"));
   text.AppendLine(t("Cash: ","Trésorerie : ")+money(State.Cash));
   text.AppendLine(t("Inventory incl. transit/work in process: ","Stocks, transit et travaux en cours : ")+money(b.Get("inventory")));
   text.AppendLine(t("Plant, net book value: ","Immobilisations nettes : ")+money(b.Get("plant")));
   text.AppendLine(t("Treasury investment: ","Placement de trésorerie : ")+money(State.Treasury));
   decimal assets=State.Cash+b.Get("inventory")+b.Get("plant")+State.Treasury;
   decimal liabilities=State.Debt-b.Get("payable");decimal equity=-b.Get("opening")+b.Profit-b.Get("drawings");
   text.AppendLine(t("Assets = liabilities + equity: ","Actif = passif + capitaux propres : ")+money(assets)+" = "+money(liabilities)+" + "+money(equity));
   text.AppendLine(t("Loans: ","Emprunts : ")+money(State.Debt)+t("; wages payable: ","; salaires à payer : ")+money(-b.Get("payable")));
   text.AppendLine("\n"+t("CASH FLOW","FLUX DE TRÉSORERIE"));
   var flows=p?.CashFlow??b.CashFlow;
   text.AppendLine(t("Current/selected reporting period. Operations: ","Période courante/choisie. Exploitation : ")+money(Get(flows,"operating")));
   text.AppendLine(t("Investing: ","Investissement : ")+money(Get(flows,"investing"))+t("; financing: ","; financement : ")+money(Get(flows,"financing")));
   text.AppendLine(t("Maintenance cash reserve: ","Réserve de maintenance : ")+money(State.MaintenanceReserve));
   text.AppendLine(t("Capital available after reserve: ","Capital disponible après réserve : ")+money(Math.Max(0,State.Cash-State.MaintenanceReserve)));
   text.AppendLine("\n"+t("Five active minutes per statement. Game loan rate: 1% per statement, capitalized. Treasury yield: 0.25% per statement. Plant depreciates over 96 statements. These are simulation rules. Loans and repayments are not revenue or expenses. Labor is expensed; inventory carries actual pooled material cost. Recovered materials start at zero book cost. Earlier prototype activity is an opening balance, not reconstructed history.","Un état par cinq minutes actives. Emprunt : 1 % par état, capitalisé. Placement : 0,25 % par état. Amortissement sur 96 états. Règles de simulation. Emprunts et remboursements ne sont ni produits ni charges. Main-d'œuvre passée en charges; coût réel moyen des matières en stock. Récupération à coût comptable nul. Ancien prototype : solde d'ouverture, sans historique inventé."));
   return text.ToString();
  }
 }
}
