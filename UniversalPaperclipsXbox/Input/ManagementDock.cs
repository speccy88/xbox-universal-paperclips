namespace UniversalPaperclipsXbox.Input
{
 // Revealing a hidden control surface consumes the event, so X can never buy
 // something the player could not see. Real pause/back routing stays above this.
 public sealed class ManagementDock
 {
  public bool IsDocked { get; private set; }
  public void Set(bool docked,bool modal){IsDocked=docked&&!modal;}
  public bool ConsumeReveal(GameAction action,bool modal)
  {
   if(modal){IsDocked=false;return false;}
   if(!IsDocked)return false;
   if(action==GameAction.Activate||action==GameAction.Previous||action==GameAction.Next||action==GameAction.Left||action==GameAction.Right){IsDocked=false;return true;}
   return false;
  }
 }
}
