using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.ScreenSystem;
namespace SCRegionalClones {
 public sealed class EventPopupModel : ViewModel {
  readonly List<InquiryElement> choices;
  internal EventPopupModel(string title,string desc,List<InquiryElement> list){Title=title;Description=desc;choices=list;}
  [DataSourceProperty] public string Title {get;}
  [DataSourceProperty] public string Description {get;}
  [DataSourceProperty] public string First => choices[0].Title;
  [DataSourceProperty] public string Second => choices[1].Title;
  [DataSourceProperty] public string FirstHint => choices[0].Hint??"";
  [DataSourceProperty] public string SecondHint => choices[1].Hint??"";
  [DataSourceProperty] public bool FirstEnabled => choices[0].IsEnabled;
  [DataSourceProperty] public bool SecondEnabled => choices[1].IsEnabled;
  public void ExecuteFirst(){if(FirstEnabled)EventPopup.Choose(choices[0]);}
  public void ExecuteSecond(){if(SecondEnabled)EventPopup.Choose(choices[1]);}
  public void ExecuteLeave()=>EventPopup.Choose(null);
 }
 internal static class EventPopup {
  static GauntletLayer layer; static GauntletMovieIdentifier movie; static ScreenBase screen;
  static Action<InquiryElement> callback; static CampaignTimeControlMode previous;
  internal static bool Active=>layer!=null;
  internal static bool TryShow(string title,string desc,string id,List<InquiryElement> choices,Action<InquiryElement> done){
   if(Active||choices.Count!=3||ScreenManager.TopScreen==null)return false;
   try{
    screen=ScreenManager.TopScreen;layer=new GauntletLayer("SC Travel Event",250,false);
    movie=layer.LoadMovie("SCTravelEventPopup",new EventPopupModel(title,desc,choices));
    var art=HudArt.Load(id,"EventArt")??HudArt.Load("cargo","EventArt");
    var widget=movie.Movie.RootWidget.FindChild("EventArt",true);
    if(widget!=null&&art!=null)widget.Sprite=art;
    callback=done;previous=Campaign.Current.TimeControlMode;
    Campaign.Current.TimeControlMode=CampaignTimeControlMode.Stop;
    screen.AddLayer(layer);layer.InputRestrictions.SetInputRestrictions();layer.IsFocusLayer=true;ScreenManager.TrySetFocus(layer);
    return true;
   }catch{Clear();return false;}
  }
  internal static void Choose(InquiryElement choice){
   var done=callback;var mode=previous;Clear();
   if(Campaign.Current!=null)Campaign.Current.TimeControlMode=mode;
   done?.Invoke(choice);
  }
  internal static void Clear(){
   try{if(layer!=null){ScreenManager.TryLoseFocus(layer);layer.InputRestrictions.ResetInputRestrictions();screen?.RemoveLayer(layer);if(movie!=null)layer.ReleaseMovie(movie);}}catch{}
   layer=null;movie=null;screen=null;callback=null;
  }
 }
}
