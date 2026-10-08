namespace UniversalPaperclipsXbox.Input
{
 public enum GameAction { Make, Activate, Back, Pause, Diagnostics, Previous, Next, Left, Right, PreviousTab, NextTab, Details, FrameCamera }
 public static class ActionEdges
 {
  // A single sample can dispatch at most one edge. Closing/opening a modal must
  // never send the same A/X event to the newly exposed gameplay menu.
  public static GameAction? Select(bool menu,bool back,bool previous,bool next,bool details,bool view,bool manual,bool activate)
  {
   if(menu)return GameAction.Pause;if(back)return GameAction.Back;
   if(previous)return GameAction.PreviousTab;if(next)return GameAction.NextTab;
   if(details)return GameAction.Details;if(view)return GameAction.Diagnostics;
   if(manual)return GameAction.Make;if(activate)return GameAction.Activate;return null;
  }
 }
}
