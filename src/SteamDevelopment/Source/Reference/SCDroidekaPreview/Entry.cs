using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Path = System.IO.Path;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.ObjectSystem;
namespace SCDroidekaPreview {
public sealed class Entry : MBSubModuleBase {
static string[] parts; static float[] pose; static bool logged;
static readonly ConditionalWeakTable<AgentVisuals,object> tableaux=new ConditionalWeakTable<AgentVisuals,object>();
static readonly string root=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(Entry).Assembly.Location),"..","..","ModuleData"));
static void Log(string s) { Debug.Print("[SC Preview and Banners] "+s,0,(Debug.DebugColor)12,17592186044416ul); }
static void Error(Exception e) { if(!logged){logged=true;Log(e.ToString());} }
protected override void OnSubModuleLoad(){
 base.OnSubModuleLoad();
 var h=new Harmony("separatistcrisis.droideka.tableau");
 try{
 LoadPose();
 h.Patch(AccessTools.Method(typeof(AgentVisuals),"Create",new[]{typeof(AgentVisualsData),typeof(string),typeof(bool),typeof(bool),typeof(bool)}),postfix:new HarmonyMethod(typeof(Entry),nameof(VisualPostfix)));
 h.Patch(AccessTools.Method(typeof(AgentVisuals),"Refresh",new[]{typeof(bool),typeof(AgentVisualsData),typeof(bool)}),postfix:new HarmonyMethod(typeof(Entry),nameof(RefreshPostfix)));
 h.Patch(AccessTools.Method(AccessTools.TypeByName("TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails.CharacterThumbnailCache"),"FillEntityWithPose"),postfix:new HarmonyMethod(typeof(Entry),nameof(ThumbnailPostfix)));
 Log("Installed create, refresh and thumbnail hooks.");
 }catch(Exception e){Log("Preview hooks: "+e);}
 try {
 var t=AccessTools.TypeByName("SeparatistCrisis.Behaviors.SCFactionIdentityBehavior");
 var c=AccessTools.TypeByName("SeparatistCrisis.GUI.SCBannerCatalog");
 h.Patch(AccessTools.Method(t,"ApplyIdentity"),prefix:new HarmonyMethod(typeof(Entry),nameof(KingdomPrefix)));
 h.Patch(AccessTools.Method(t,"ApplyClanIdentity"),prefix:new HarmonyMethod(typeof(Entry),nameof(ClanPrefix)));
 h.Patch(AccessTools.Method(c,"EnsureLoaded"),postfix:new HarmonyMethod(typeof(Entry),nameof(CatalogPostfix)){priority=Priority.Last});
 ReadIdentities(); Log("Faction-specific banners loaded: "+identities.Count);
 }catch(Exception e){Log("Banner hooks: "+e);}
}
static void LoadPose(){
 bool idle=false;
 foreach(var line in File.ReadLines(Path.Combine(root,"dka_droideka_anim.txt"))){
 var a=line.Split(new[]{' ','\t'},StringSplitOptions.RemoveEmptyEntries);
 if(a.Length<2)continue;
 if(a[0]=="parts"){int n=int.Parse(a[1],CultureInfo.InvariantCulture); if(a.Length!=n+2)throw new InvalidDataException("part count");parts=new string[n];Array.Copy(a,2,parts,0,n);}
 else if(a[0]=="clip")idle=a[1]=="idle";
 else if(idle&&a[0]=="f"){if(parts==null||a.Length!=1+parts.Length*7)throw new InvalidDataException("idle pose");pose=new float[a.Length-1];for(int i=1;i<a.Length;i++)pose[i-1]=float.Parse(a[i],CultureInfo.InvariantCulture);break;}
 }
 if(parts==null||pose==null)throw new InvalidDataException("Missing idle pose");
}
static bool IsDroideka(Equipment eq){return eq!=null&&eq[(EquipmentIndex)6].Item?.StringId=="dka_frame";}
public static void VisualPostfix(AgentVisualsData data,string name,AgentVisuals __result){
 if(name!="CharacterTableau"||__result==null||data==null)return;
 try{tableaux.GetValue(__result,k=>new object()); Update(__result,data);}catch(Exception e){Error(e);}
}
public static void RefreshPostfix(AgentVisuals __instance,AgentVisualsData data){
 if(__instance==null||data==null||!tableaux.TryGetValue(__instance,out _))return;
 try{Update(__instance,data);}catch(Exception e){Error(e);}
}
static void Update(AgentVisuals v,AgentVisualsData data){
 var parent=v.GetEntity();if(parent==null)return;
 bool d=IsDroideka(data.EquipmentData);
 for(int i=parent.ChildCount-1;i>=0;i--){var ch=parent.GetChild(i); if(ch!=null&&ch.Name=="sc_droideka_tableau_preview"){if(d)return;ch.Remove(100);}}
 if(d)Attach(parent,data.SceneData,1.05f);
}
public static void ThumbnailPostfix(CharacterCode characterCode,Scene scene,GameEntity __result){
 try{if(__result!=null&&!characterCode.IsEmpty&&IsDroideka(characterCode.CalculateEquipment()))Attach(__result,scene,1.05f);}catch(Exception e){Error(e);}
}
static void Attach(GameEntity parent,Scene scene,float scale){
 if(parent==null||scene==null||parts==null||pose==null)return;
 GameEntity holder=null;
 try{
 holder=GameEntity.CreateEmpty(scene,false,false,false);holder.Name="sc_droideka_tableau_preview";parent.AddChild(holder,false);MatrixFrame id=MatrixFrame.Identity;holder.SetFrame(ref id,true);
 for(int i=0;i<parts.Length;i++){
 var mesh=MetaMesh.GetCopy("sw_dk2_"+parts[i],false,true);if(mesh==null)throw new InvalidDataException("Missing mesh "+parts[i]);
 var child=GameEntity.CreateEmpty(scene,false,false,false);holder.AddChild(child,false);child.AddMultiMesh(mesh,true);
 int j=i*7;float a=pose[j],b=pose[j+1],c=pose[j+2],d=pose[j+3];
 Vec3 x=new Vec3(1-2*(b*b+c*c),2*(a*b+c*d),2*(a*c-b*d),-1)*scale;
 Vec3 y=new Vec3(2*(a*b-c*d),1-2*(a*a+c*c),2*(b*c+a*d),-1)*scale;
 Vec3 z=new Vec3(2*(a*c+b*d),2*(b*c-a*d),1-2*(a*a+b*b),-1)*scale;
 Mat3 mat=new Mat3(ref x,ref y,ref z);Vec3 pos=new Vec3(pose[j+4],pose[j+5],pose[j+6],-1)*scale;
 MatrixFrame fr=new MatrixFrame(ref mat,ref pos);child.SetFrame(ref fr,true);
 }
 Log("Attached "+parts.Length+" idle parts.");
 }catch{if(holder!=null)holder.Remove(100);throw;}
}
sealed class Identity {public uint Color,Secondary;public int Palette,Icon,Sigil;public string Code;}
static readonly Dictionary<string,Identity> identities=new Dictionary<string,Identity>();
static void ReadIdentities(){
 var doc=new XmlDocument();doc.Load(Path.Combine(root,"sc_faction_identities.xml"));
 foreach(XmlElement e in doc.DocumentElement.SelectNodes("Faction")){
 var v=new Identity{Color=uint.Parse(e.GetAttribute("color"),NumberStyles.HexNumber),Secondary=uint.Parse(e.GetAttribute("secondary"),NumberStyles.HexNumber),Palette=int.Parse(e.GetAttribute("palette")),Icon=int.Parse(e.GetAttribute("icon")),Sigil=int.Parse(e.GetAttribute("sigil")),Code=e.GetAttribute("banner")};
 identities.Add(e.GetAttribute("id"),v);
 }
}
static bool Registered(Identity v){
 return BannerManager.Instance!=null&&BannerManager.GetColor(v.Palette)==v.Color&&BannerManager.GetColor(v.Sigil)==v.Secondary;
}
static void Set(object owner,string name,object value){var p=owner.GetType().GetProperty(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);if(p==null||p.GetSetMethod(true)==null)throw new MissingMemberException(name);p.SetValue(owner,value,null);}
static bool Lookup(Clan c,out Identity v){
 v=null;if(c==null)return false;
 if(identities.TryGetValue("clan:"+c.StringId,out v))return true;
 return c.Kingdom!=null&&identities.TryGetValue(c.Kingdom.StringId,out v);
}
static void ApplyClan(Clan c,Identity v){
 Set(c,"Color",v.Color);Set(c,"Color2",v.Secondary);c.UpdateBannerColor(v.Color,v.Secondary);Set(c,"Banner",new Banner(v.Code));
 foreach(var p in c.WarPartyComponents)p.Party.SetVisualAsDirty();
}
public static bool KingdomPrefix(Kingdom kingdom,Clan playerClan){
 try{
 if(kingdom==null||(playerClan!=null&&kingdom.RulingClan==playerClan)||!identities.TryGetValue(kingdom.StringId,out var v)||!Registered(v))return true;
 Set(kingdom,"Color",v.Color);Set(kingdom,"Color2",v.Secondary);Set(kingdom,"PrimaryBannerColor",v.Color);Set(kingdom,"SecondaryBannerColor",v.Secondary);Set(kingdom,"Banner",new Banner(v.Code));
 foreach(var c in kingdom.Clans)if(c!=playerClan){if(!Lookup(c,out var cv)||!Registered(cv))cv=v;ApplyClan(c,cv);}
 return false;
 }catch(Exception e){Log("Kingdom banner: "+e);return true;}
}
public static bool ClanPrefix(Clan clan,Clan playerClan,CultureObject hostCulture){
 try{if(clan==null||clan==playerClan||!Lookup(clan,out var v)||!Registered(v))return true;ApplyClan(clan,v);return false;}catch(Exception e){Log("Clan banner: "+e);return true;}
}
static bool catalogError;
public static void CatalogPostfix(BannerManager manager){
 try{
 if(manager==null)return;
 if(BannerManager.GetColor(9010)!=0xff183b70u){var doc=new XmlDocument();doc.Load(Path.Combine(root,"sc_faction_banner_colors.xml"));AccessTools.Method(typeof(BannerManager),"LoadBannerIconsFromXml").Invoke(manager,new object[]{doc});}
 int count=0;
 foreach(var group in manager.BannerIconGroups){
 if(group.IsPattern)continue;
 var avail=(IDictionary)AccessTools.Field(typeof(BannerIconGroup),"_availableIcons").GetValue(group);
 if(group.Id!=90&&group.Id!=91&&group.Id!=93&&group.Id!=94&&group.Id!=95)avail.Clear();
 count+=avail.Count;
 }
 if(count>0)AccessTools.Field(typeof(BannerManager),"_availableIconCount").SetValue(manager,count);
 }catch(Exception e){if(!catalogError){catalogError=true;Log("Banner picker: "+e);}}
}
}
}



