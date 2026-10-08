using UniversalPaperclipsXbox.Input;
partial class Program
{
 static void DesktopTests()
 {
  Test("A hidden management panel consumes the first activation without purchasing",()=>{
   var dock=new ManagementDock();dock.Set(true,false);int purchases=0;
   if(!dock.ConsumeReveal(GameAction.Activate,false))purchases++;
   Check(!dock.IsDocked&&purchases==0);
   if(!dock.ConsumeReveal(GameAction.Activate,false))purchases++;
   Check(purchases==1);
  });
  Test("Dock reveal preserves manual work and consumes directional wake",()=>{
   var dock=new ManagementDock();dock.Set(true,false);
   Check(!dock.ConsumeReveal(GameAction.Make,false)&&dock.IsDocked);
   Check(dock.ConsumeReveal(GameAction.Next,false)&&!dock.IsDocked);
   Check(!dock.ConsumeReveal(GameAction.Next,false));
  });
  Test("Modal and real pause controls cannot be hidden by docking",()=>{
   var dock=new ManagementDock();dock.Set(true,true);Check(!dock.IsDocked);
   dock.Set(true,false);Check(!dock.ConsumeReveal(GameAction.Pause,false));
   Check(!dock.ConsumeReveal(GameAction.Activate,true)&&!dock.IsDocked);
  });
 }
}
