using System;
using System.Linq;
using System.Collections.Generic;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Imaging;
using Windows.UI.Xaml.Shapes;
using UniversalPaperclipsXbox.Ascent;
namespace UniversalPaperclipsXbox
{
 public sealed partial class CampaignPage
 {
  void PreviousMenu(object sender,RoutedEventArgs e){CycleTab(-1);}
  void NextMenu(object sender,RoutedEventArgs e){CycleTab(1);}
  void ShowTree()
  {
   tree=true;details=false;MenuWindow.Visibility=Visibility.Collapsed;TechnologyWindow.Visibility=Visibility.Visible;
   var branches=TechnologyTree.Nodes.Select(n=>n.Branch).Distinct().ToArray();string branch=branches[treeBranch%branches.Length];var nodes=TechnologyTree.Nodes.Where(n=>n.Branch==branch).ToArray();
   TreeHeading.Text=T("RESEARCH / ","RECHERCHE / ")+BranchName(branch)+" · "+Money(engine.State.Cash);
   TreeHelp.Text=T("□ Locked   ○ Available   ✓ Researched. Lines are prerequisites. X: funding and tradeoffs. Y: detail. B: back. Research uses a lab, qualified scientists and engineers; commissioning costs extra.","□ Verrouillé   ○ Disponible   ✓ Recherché. Traits : prérequis. X : financement et compromis. Y : détails. B : retour. Laboratoire et personnel qualifié requis; mise en service payante.");
   TreeCanvas.Children.Clear();buttons.Clear();entries=new List<MenuEntry>{new MenuEntry("Next branch →","Branche suivante →","branch"),new MenuEntry("Back to research","Retour à la recherche","back")};
   var columns=new Dictionary<string,int>();Func<TechnologyNode,int> depth=null;depth=n=>{if(columns.TryGetValue(n.Id,out int value))return value;var parents=nodes.Where(p=>n.Parents.Contains(p.Id)).ToArray();int d=parents.Length==0?0:parents.Max(depth)+1;columns[n.Id]=d;return d;};
   var counts=new Dictionary<int,int>();var positions=new Dictionary<string,Windows.Foundation.Point>();foreach(var n in nodes){int col=depth(n);int row=counts.ContainsKey(col)?counts[col]:0;counts[col]=row+1;positions[n.Id]=new Windows.Foundation.Point(12+col*430,104+row*208);}
   TreeCanvas.Width=Math.Max(1000,columns.Values.DefaultIfEmpty(0).Max()*430+414);TreeCanvas.Height=Math.Max(480,counts.Values.DefaultIfEmpty(1).Max()*208+104);
   foreach(var n in nodes)foreach(string parent in n.Parents)if(positions.ContainsKey(parent)){var p=positions[parent];var q=positions[n.Id];TreeCanvas.Children.Add(new Line{X1=p.X+398,Y1=p.Y+82,X2=q.X,Y2=q.Y+82,Stroke=new SolidColorBrush(Colors.DarkGray),StrokeThickness=2});}
   AddTreeButton(0,12,8,350,70);AddTreeButton(1,386,8,350,70);
   foreach(var n in nodes){string status=engine.State.Technologies.Contains(n.Id)?"✓":TechnologyTree.Eligible(engine.State,n)?"○":"□";entries.Add(new MenuEntry(status+" "+n.En+"\n$"+n.Funding+" · era "+n.Era,status+" "+n.Fr+"\n$"+n.Funding+" · ère "+n.Era,"research:"+n.Id){DetailEn=TechnologyOperations.Detail(n,false)+"\n"+n.Tradeoff+"\nRequires: "+string.Join(", ",n.Parents.Select(id=>TechnologyTree.ById[id].En))+"\n"+n.Work+" scientist-seconds; qualification "+n.Education,DetailFr=TechnologyOperations.Detail(n,true)+"\n"+n.TradeoffFr+"\nPrérequis : "+string.Join(", ",n.Parents.Select(id=>TechnologyTree.ById[id].Fr))+"\n"+n.Work+" secondes-scientifique; qualification "+n.Education});var pos=positions[n.Id];AddTreeButton(entries.Count-1,pos.X,pos.Y,398,178);}
   selected=Math.Min(selected,entries.Count-1);Focus();RefreshDesktop();
  }
  void AddTreeButton(int index,double x,double y,double width,double height)
  {
   var content=new Grid();content.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});content.ColumnDefinitions.Add(new ColumnDefinition());
   if(entries[index].Action.StartsWith("research:")){
    string id=entries[index].Action.Substring(9);
    content.Children.Add(new Image{Source=new SvgImageSource(new Uri("ms-appx:///Assets/Tech/"+id+".svg")),Width=72,Height=72,Margin=new Thickness(0,0,10,0),VerticalAlignment=VerticalAlignment.Center});
   }
   var label=new TextBlock{Text=french?entries[index].Fr:entries[index].En,TextWrapping=TextWrapping.Wrap,FontSize=32,FontFamily=new FontFamily("ms-appx:///Assets/VT323-Regular.ttf#VT323"),VerticalAlignment=VerticalAlignment.Center};Grid.SetColumn(label,1);content.Children.Add(label);
   var b=new Button{Content=content,Width=width,Height=height,Padding=new Thickness(8),BorderThickness=new Thickness(2),BorderBrush=new SolidColorBrush(Colors.Black),Foreground=new SolidColorBrush(Colors.Black),Background=new SolidColorBrush(Colors.LightGray),HorizontalContentAlignment=HorizontalAlignment.Stretch};
   Windows.UI.Xaml.Automation.AutomationProperties.SetName(b,french?entries[index].Fr:entries[index].En);
   b.Click+=(s,e)=>{selected=index;Activate();};b.GotFocus+=(s,e)=>{if(!pad.Connected)selected=index;};Canvas.SetLeft(b,x);Canvas.SetTop(b,y);TreeCanvas.Children.Add(b);buttons.Add(b);
  }
  string BranchName(string name){if(!french)return name;switch(name){case "Motors":return "Moteurs";case "Energy":return "Énergie";case "Grid":return "Réseau électrique";case "Electronics":return "Électronique";case "Thermal":return "Thermique";case "Software":return "Logiciels";case "AI":return "IA";case "Education":return "Éducation";case "Business":return "Gestion";case "Computing":return "Informatique";case "Networks":return "Communications";case "Storage":return "Stockage";case "Science":return "Sciences";default:return name;}}
 }
}
