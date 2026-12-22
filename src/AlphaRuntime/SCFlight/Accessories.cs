using System;
using Helpers;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Bannerlord.UIExtenderEx;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.ViewModels;
using Bannerlord.UIExtenderEx.Prefabs2;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.Tableaus;
using TaleWorlds.ObjectSystem;
namespace SWTC.Sound {
 internal sealed class AccessoryCampaign : CampaignBehaviorBase {
  internal readonly Dictionary<Hero,EquipmentElement> slots=new Dictionary<Hero,EquipmentElement>();
  public override void RegisterEvents() {}
  public override void SyncData(IDataStore store) {
   int n=slots.Count;
   store.SyncData("sc_pack_count_v1",ref n);
   if(store.IsLoading) slots.Clear();
   var entries=slots.ToArray();
   for(int i=0;i<n;i++){
    Hero h=store.IsLoading?null:entries[i].Key;
    EquipmentElement e=store.IsLoading?default(EquipmentElement):entries[i].Value;
    store.SyncData("sc_pack_owner_"+i,ref h);
    store.SyncData("sc_pack_item_"+i,ref e);
    if(store.IsLoading && h!=null && Packs.IsPack(e)) slots[h]=e;
   }
  }
 }
 internal static class Packs {
  internal static AccessoryCampaign Save;
  internal static UIExtender UI;
  internal static readonly ConditionalWeakTable<InventoryLogic,Dictionary<Hero,EquipmentElement>> Pending=new ConditionalWeakTable<InventoryLogic,Dictionary<Hero,EquipmentElement>>();
  internal static readonly ConditionalWeakTable<SPInventoryVM,AccessoryVM> Views=new ConditionalWeakTable<SPInventoryVM,AccessoryVM>();
  internal static WeakReference<AccessoryVM> Current;
  internal static readonly ConditionalWeakTable<SPItemVM,AccessoryVM> DragOwners=new ConditionalWeakTable<SPItemVM,AccessoryVM>();
  internal static bool IsPack(EquipmentElement e) => e.Item?.StringId=="sw_jet_mando" || e.Item?.StringId=="sw_jet_clone";
  internal static void Error(Exception e){try{File.AppendAllText(System.IO.Path.Combine(Swtc.ModuleDir,"sc_accessories.log"),e+Environment.NewLine);}catch{}}
  internal static EquipmentElement Read(Hero hero,InventoryLogic logic=null){
   EquipmentElement value;
   if(hero!=null && Save!=null){
    if(logic!=null && Pending.TryGetValue(logic,out var edits) && edits.TryGetValue(hero,out value)) return value;
    if(Save.slots.TryGetValue(hero,out value))return value;
   }
   return default(EquipmentElement);
  }
  internal static EquipmentElement Troop(string id){
   if(id!="sc_hemp_mando_fettelite")return default(EquipmentElement);
   var item=MBObjectManager.Instance.GetObject<ItemObject>("sw_jet_mando");
   return item==null?default(EquipmentElement):new EquipmentElement(item);
  }
  internal static void Draw(MBAgentVisuals v,EquipmentElement e){
   if(v==null || !IsPack(e))return;
   var mesh=MetaMesh.GetCopy(e.Item.MultiMeshName,false,true);
   if(mesh==null)return;
   try{v.AddMultiMesh(mesh,MBAgentVisuals.GetBodyMeshIndex(EquipmentIndex.Cape));}
   finally{mesh.ManualInvalidate();}
  }
  internal static string ForAgent(Agent a,Equipment eq){
   if(eq.IsCivilian || eq.IsStealth || IsPack(eq[EquipmentIndex.Cape]))return null;
   var c=a.Character as CharacterObject;
   var el=c!=null && c.IsHero?Read(c.HeroObject):Troop(a.Character?.StringId);
   if(!IsPack(el))return null;
   try{if(!rebuildHook)Draw(a.AgentVisuals,el);}catch(Exception ex){Error(ex);}
   return el.Item.StringId;
  }
  // Track only the actual spawn object. Do not change the engine's array length.
  sealed class Extra {internal EquipmentElement Item;}
  static readonly ConditionalWeakTable<Equipment,Extra> Attached=new ConditionalWeakTable<Equipment,Extra>();
  static void BeforeStats(Agent __0,Equipment __1){
   try {
    if(__1==null || __0==null || !__0.IsHuman)return;
    Attached.Remove(__1);
    if(__1.IsCivilian || __1.IsStealth || IsPack(__1[EquipmentIndex.Cape]))return;
    var c=__0.Character as CharacterObject;
    var e=c!=null && c.IsHero?Read(c.HeroObject):Troop(__0.Character?.StringId);
    if(IsPack(e))Attached.Add(__1,new Extra{Item=e});
   }catch(Exception e){Error(e);}
  }
  static void ExtraArmor(Equipment __instance,ref float __result){
   if(Attached.TryGetValue(__instance,out var extra))__result+=extra.Item.GetModifiedBodyArmor();
  }
  static void ExtraWeight(Equipment __instance,bool __0,ref float __result){
   if(__0 && Attached.TryGetValue(__instance,out var extra))__result+=extra.Item.GetEquipmentElementWeight();
  }
  static void ArmorLabel(SPInventoryVM __instance){
   if(__instance.IsBattleMode && Views.TryGetValue(__instance,out var vm) && IsPack(vm.Selected))
    __instance.CurrentCharacterBodyArmor+=vm.Selected.GetModifiedBodyArmor();
  }
  static void WeightLabel(SPInventoryVM __instance){
   if(__instance.IsBattleMode && Views.TryGetValue(__instance,out var vm) && IsPack(vm.Selected)
    && float.TryParse(__instance.CurrentCharacterTotalEncumbrance,out var total))
    __instance.CurrentCharacterTotalEncumbrance=(total+vm.Selected.GetEquipmentElementWeight()).ToString("0.0");
  }
  // The tableau alternates between two cached visuals. Keep both identities
  // current and invalidate the render only when the accessory or hero changes.
  sealed class PreviewState { public string Id; public int Revision; }
  static readonly ConditionalWeakTable<CharacterTableau,PreviewState> Previews=new ConditionalWeakTable<CharacterTableau,PreviewState>();
  static int revision;
  internal static void Invalidate(){unchecked{revision++;}}
  static void PreviewTick(CharacterTableau __instance,string ____charStringId,AgentVisuals ____agentVisuals,AgentVisuals ____oldAgentVisuals,ref bool ____isVisualsDirty){
   try{
    if(____agentVisuals==null && ____oldAgentVisuals==null)return;
    var state=Previews.GetOrCreateValue(__instance);
    if(state.Id==____charStringId && state.Revision==revision)return;
    bool stale=state.Revision!=revision;
    bool changed=state.Id!=____charStringId;
    state.Id=____charStringId;
    state.Revision=revision;
    if(changed){
     if(____agentVisuals!=null && ____agentVisuals.GetCharacterObjectID()!=state.Id){
      ____agentVisuals.SetCharacterObjectID(state.Id);
      ____isVisualsDirty=true;
     }
     if(____oldAgentVisuals!=null && ____oldAgentVisuals.GetCharacterObjectID()!=state.Id){
      ____oldAgentVisuals.SetCharacterObjectID(state.Id);
      ____isVisualsDirty=true;
     }
    }
    if(stale && !string.IsNullOrEmpty(state.Id))
     ____isVisualsDirty=true;
   }catch(Exception e){Error(e);}
  }
  // Called after Bannerlord repopulates the agent's armor. Flight registration
  // is independent: rebuilding a mesh must never reset fuel or create another jet.
  static bool rebuildHook;
  static void Equipped(Agent __instance){
   try{
    if(__instance==null || !__instance.IsHuman || __instance.SpawnEquipment==null)return;
    var eq=__instance.SpawnEquipment;
    BeforeStats(__instance,eq);
    if(Attached.TryGetValue(eq,out var pack))Draw(__instance.AgentVisuals,pack.Item);
   }catch(Exception e){Error(e);}
  }
  internal static void Init(){
   var harmony=new Harmony("SeparatistCrisis.Core.Accessories");
   void Hook(Type type,string name,string method,bool pre=false){
    var patch=new HarmonyMethod(typeof(Packs),method);
    harmony.Patch(AccessTools.Method(type,name),pre?patch:null,pre?null:patch);
   }
   Hook(typeof(InventoryLogic),"DoneLogic",nameof(Done));
   Hook(typeof(InventoryLogic),"ResetLogic",nameof(Reset),true);
   Hook(typeof(InventoryLogic),"IsThereAnyChanges",nameof(Changed));
   Hook(typeof(SPInventoryVM),"UpdateCharacterEquipment",nameof(Refresh));
   Hook(typeof(SPInventoryVM),"EquipEquipment",nameof(Equip),true);
   Hook(typeof(SPInventoryVM),"ExecuteTransferWithParameters",nameof(Drop),true);
   UI=UIExtender.Create("SeparatistCrisis.Accessories");
   UI.Register(new Type[]{typeof(AccessoryVM),typeof(AccessorySlot)});UI.Enable();
   Hook(typeof(AgentVisuals),"AddArmorMultiMeshesToAgentEntity",nameof(Preview));
   Hook(typeof(AgentDrivenProperties),"InitializeDrivenProperties",nameof(BeforeStats),true);
   Hook(typeof(Equipment),"GetHumanBodyArmorSum",nameof(ExtraArmor));
   Hook(typeof(Equipment),"GetTotalWeightOfArmor",nameof(ExtraWeight));
   Hook(typeof(SPInventoryVM),"UpdateCharacterArmorValues",nameof(ArmorLabel));
   Hook(typeof(SPInventoryVM),"RefreshCharacterTotalWeight",nameof(WeightLabel));
   Hook(typeof(Agent),"EquipItemsFromSpawnEquipment",nameof(Equipped));
   rebuildHook=true;
   Hook(typeof(CharacterTableau),"OnTick",nameof(PreviewTick),true);
  }
  static void Preview(AgentVisuals __instance,AgentVisualsData ____data){
   try{
    var eq=____data?.EquipmentData;
    if(eq==null || eq.IsCivilian || eq.IsStealth || IsPack(eq[EquipmentIndex.Cape]))return;
    string id=__instance.GetCharacterObjectID();
    var pack=Troop(id);
    if(Current!=null && Current.TryGetTarget(out var vm) && vm.Matches(id,eq)) pack=vm.Selected;
    else if(!string.IsNullOrEmpty(id) && Save!=null && Save.slots.Count>0){
     var c=MBObjectManager.Instance.GetObject<CharacterObject>(id);
     if(c!=null && c.IsHero)pack=Read(c.HeroObject);
    }
    if(IsPack(pack))Draw(____data.AgentVisuals,pack);
   }catch(Exception e){Error(e);}
  }
  static void Done(InventoryLogic __instance,bool __result){
   if(!__result || Save==null || !Pending.TryGetValue(__instance,out var edits))return;
   foreach(var entry in edits)
    if(IsPack(entry.Value))Save.slots[entry.Key]=entry.Value;else Save.slots.Remove(entry.Key);
   Pending.Remove(__instance);Invalidate();
  }
  static void Reset(InventoryLogic __instance){Pending.Remove(__instance);Invalidate();}
  static void Changed(InventoryLogic __instance,ref bool __result){
   if(Pending.TryGetValue(__instance,out var edits)&&edits.Count>0)__result=true;
  }
  static void Refresh(SPInventoryVM __instance){
   if(Views.TryGetValue(__instance,out var vm))vm.OnRefresh();
  }
  // Accessory drags use a private tag and VM identity, never a native equipment index.
  static bool Drop(SPInventoryVM __instance,SPItemVM __0,int __1,string __2){
   if(!Views.TryGetValue(__instance,out var vm))return __2!="SCAccessory";
   if(__0!=null && DragOwners.TryGetValue(__0,out var dragOwner)){
    if(__2=="PlayerInventory" && ReferenceEquals(dragOwner,vm) && vm.IsAccessoryDrag(__0))vm.Apply(default(EquipmentElement));
    return false;
   }
   if(__2!="SCAccessory")return true;
   if(__0!=null && __0.InventorySide==InventoryLogic.InventorySide.PlayerInventory
       && Packs.IsPack(__0.ItemRosterElement.EquipmentElement) && __0.IsTransferable)
    vm.Apply(__0.ItemRosterElement.EquipmentElement);
   else AccessoryVM.Note("Drag a jetpack from your party inventory.");
   return false;
  }
  static bool Equip(SPInventoryVM __instance,SPItemVM __0){
   if(__0==null || !IsPack(__0.ItemRosterElement.EquipmentElement) || !Views.TryGetValue(__instance,out var vm))return true;
   if(Packs.DragOwners.TryGetValue(__0,out var dragOwner))return false;
   if(__0.InventorySide==InventoryLogic.InventorySide.PlayerInventory)vm.Apply(__0.ItemRosterElement.EquipmentElement);
   else AccessoryVM.Note("Move the jetpack to your inventory first.");
   return false;
  }
 }
 [PrefabExtension("Inventory","//Widget[@Id='LeftMenu']/Children/InventoryEquippedItemSlot[@Parameter.DropTag='Equipment_7']")]
 public sealed class AccessorySlot : PrefabExtensionInsertPatch {
  public override InsertType Type=>InsertType.Prepend;
  [PrefabExtensionText]
  public string Content()=>@"<ButtonWidget Id=""SCAccessorySlot"" MarginLeft=""5"" MarginTop=""505"" SuggestedWidth=""130"" SuggestedHeight=""65"" WidthSizePolicy=""Fixed"" HeightSizePolicy=""Fixed"" Brush=""SC.Inventory.Panel"" IsVisible=""@IsBattleMode"" Command.Click=""ExecuteAccessory"" AcceptDrop=""true"" Command.Drop=""ExecuteTransferWithParameters"" CommandParameter.Drop=""SCAccessory"" GamepadNavigationIndex=""5"">
  <Children>
    <TextWidget WidthSizePolicy=""StretchToParent"" HeightSizePolicy=""Fixed"" SuggestedHeight=""25"" MarginTop=""2"" Brush=""SC.Inventory.HeaderFont"" Brush.FontSize=""15"" Brush.TextHorizontalAlignment=""Center"" Text=""ACCESSORIES"" DoNotAcceptEvents=""true"" />
    <InventoryEquippedItemSlotWidget Id=""AccessoryDrag"" DataSource=""{AccessoryItem}"" WidthSizePolicy=""Fixed"" HeightSizePolicy=""Fixed"" SuggestedWidth=""80"" SuggestedHeight=""34"" HorizontalAlignment=""Center"" MarginTop=""18"" TargetEquipmentIndex=""-1"" ItemType=""@TypeName"" AcceptDrag=""true"" DoNotPassEventsToChildren=""true"" ImageIdentifier=""ImageIdentifier"">
      <Children><ImageIdentifierWidget Id=""ImageIdentifier"" DataSource=""{ImageIdentifier}"" WidthSizePolicy=""StretchToParent"" HeightSizePolicy=""StretchToParent"" ImageId=""@Id"" AdditionalArgs=""@AdditionalArgs"" TextureProviderName=""@TextureProviderName"" /></Children>
    </InventoryEquippedItemSlotWidget>
    <TextWidget WidthSizePolicy=""StretchToParent"" HeightSizePolicy=""Fixed"" SuggestedHeight=""26"" MarginTop=""43"" Brush=""SC.Inventory.GoldFont"" Brush.FontSize=""17"" Brush.TextHorizontalAlignment=""Center"" Text=""@AccessoryLabel"" DoNotAcceptEvents=""true"" />
  </Children>
</ButtonWidget>";
 }
 [ViewModelMixin]
 public sealed class AccessoryVM:BaseViewModelMixin<SPInventoryVM>{
  public AccessoryVM(SPInventoryVM vm):base(vm){
   Packs.Views.Remove(vm);Packs.Views.Add(vm,this);
   Packs.Current=new WeakReference<AccessoryVM>(this);
  }
  InventoryLogic Logic=>(InventoryLogic)AccessTools.Field(typeof(SPInventoryVM),"_inventoryLogic").GetValue(ViewModel);
  CharacterObject Character=>(CharacterObject)AccessTools.Field(typeof(SPInventoryVM),"_currentCharacter").GetValue(ViewModel);
  Hero Owner=>Character?.HeroObject;
  internal EquipmentElement Selected=>Packs.Read(Owner,Logic);
  internal bool Matches(string id,Equipment eq){
   var c=Character;
   return ViewModel!=null && ViewModel.IsBattleMode && c!=null && (id==c.StringId || ReferenceEquals(eq,c.FirstBattleEquipment));
  }
  [DataSourceProperty] public string AccessoryLabel {
   get {
    if(ViewModel==null || Character==null)return "+ Equip";
    if(ViewModel.IsBattleMode && Packs.IsPack(Character.FirstBattleEquipment[EquipmentIndex.Cape]))return "Move pack";
    string id=Selected.Item?.StringId;
    return id=="sw_jet_mando"?"Mando pack":id=="sw_jet_clone"?"Clone pack":"+ Equip";
   }
  }
  SPItemVM accessoryItem=new SPItemVM();
  EquipmentElement displayed;
  [DataSourceProperty] public SPItemVM AccessoryItem=>accessoryItem;
  internal bool IsAccessoryDrag(SPItemVM item)=>ReferenceEquals(item,accessoryItem) && Packs.IsPack(displayed);
  public override void OnRefresh(){
   if(ViewModel==null)return;
   try{
    var selected=ViewModel.IsBattleMode && Character!=null ? Selected : default(EquipmentElement);
    if(!displayed.IsEqualTo(selected) || displayed.CosmeticItem!=selected.CosmeticItem){
     var newVM=selected.IsEmpty?new SPItemVM():new SPItemVM(Logic,Character.IsFemale,true,
       InventoryScreenHelper.GetActiveInventoryState()?.InventoryMode??InventoryScreenHelper.InventoryMode.Default,
       new ItemRosterElement(selected,1),InventoryLogic.InventorySide.BattleEquipment,0,EquipmentIndex.Cape);
     if(!selected.IsEmpty)Packs.DragOwners.Add(newVM,this); displayed=selected;accessoryItem=newVM;OnPropertyChanged(nameof(AccessoryItem));
    }
   }catch(Exception e){Packs.Error(e);}
   OnPropertyChanged(nameof(AccessoryLabel));
  }
  public override void OnFinalize(){
   if(ViewModel!=null)Packs.Views.Remove(ViewModel);
   if(Packs.Current!=null && Packs.Current.TryGetTarget(out var vm) && vm==this)Packs.Current=null;
   base.OnFinalize();
  }
  internal static void Note(string s){InformationManager.DisplayMessage(new InformationMessage(s));}
  bool Allowed(){
   if(ViewModel==null || !ViewModel.IsBattleMode || Packs.Save==null || Owner==null || Logic==null || Logic.IsPreviewingItem || Logic.RightMemberRoster==null ||
      Logic.OwnerParty!=MobileParty.MainParty || Logic.RightMemberRoster.FindIndexOfTroop(Character)<0){
    Note("Select a hero in your party and switch to battle equipment.");return false;
   }
   return true;
  }
  [DataSourceMethod]
  public void ExecuteAccessory(){
   try{
    if(!Allowed())return;
    var hero=Owner;
    var list=new List<InquiryElement>();
    if(Packs.IsPack(Selected))list.Add(new InquiryElement(EquipmentElement.Invalid,"Unequip accessory",null));
    foreach(var row in Logic.GetElementsInRoster(InventoryLogic.InventorySide.PlayerInventory)){
     var e=row.EquipmentElement;
     if(row.Amount>0 && Packs.IsPack(e) && !e.IsQuestItem)
      list.Add(new InquiryElement(e,e.GetModifiedItemName().ToString()+"  ×"+row.Amount,null));
    }
    if(Packs.IsPack(Character.FirstBattleEquipment[EquipmentIndex.Cape])){
     var legacy=Character.FirstBattleEquipment[EquipmentIndex.Cape];
     if(legacy.IsQuestItem || Packs.IsPack(Selected)){Note("Remove the existing pack from the cloak slot first.");return;}
     AccessTools.Method(typeof(SPInventoryVM),"UnequipEquipment").Invoke(ViewModel,new object[]{ViewModel.CharacterCloakSlot});
     if(!Packs.IsPack(Character.FirstBattleEquipment[EquipmentIndex.Cape]))Apply(legacy);
     return;
    }
    if(list.Count==0){Note("No jetpacks in party inventory. Choose a Clone or Mandalorian Jetpack.");return;}
    MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData("Accessories",
      hero.Name+"  /  "+(Selected.Item?.Name?.ToString()??"Empty"),list,true,1,1,"Apply","Cancel",
      choices=>{if(choices.Count==1 && ViewModel!=null && Owner==hero)Apply((EquipmentElement)choices[0].Identifier);},null));
   }catch(Exception e){Packs.Error(e);Note("Could not open Accessories.");}
  }
  internal void Apply(EquipmentElement next){
   try{
    if(!Allowed())return;
    var hero=Owner;var logic=Logic;var old=Selected;
    if(!next.IsEmpty && (!Packs.IsPack(next)||next.IsQuestItem))return;
    if(!next.IsEmpty && Packs.IsPack(Character.FirstBattleEquipment[EquipmentIndex.Cape])){
     Note("Remove the jetpack from the cloak slot first.");return;
    }
    if(old.IsEqualTo(next) && old.CosmeticItem==next.CosmeticItem)return;
    var roster=AccessTools.Field(typeof(InventoryLogic),"_rosters").GetValue(logic) as ItemRoster[];
    var bag=roster[(int)InventoryLogic.InventorySide.PlayerInventory];
    if(!next.IsEmpty && !(logic.FindItemFromSide(InventoryLogic.InventorySide.PlayerInventory,next)?.Amount>0)){
     Note("This pack is no longer available.");return;
    }
    var edits=Packs.Pending.GetOrCreateValue(logic);
    if(!next.IsEmpty)bag.AddToCounts(next,-1);
    try{if(!old.IsEmpty)bag.AddToCounts(old,1);}
    catch{if(!next.IsEmpty)bag.AddToCounts(next,1);throw;}
    if(Packs.Read(hero).IsEqualTo(next) && Packs.Read(hero).CosmeticItem==next.CosmeticItem)edits.Remove(hero);else edits[hero]=next;
    Packs.Invalidate();
    OnRefresh();
    AccessTools.Method(typeof(SPInventoryVM),"AfterReset").Invoke(ViewModel,new object[]{logic,false});
   }catch(Exception e){Packs.Error(e);Note("Accessory update failed. Cancel inventory to reset.");}
  }
 }
}
