using System;
using System.IO;
using Path = System.IO.Path;
using TaleWorlds.Engine;
using TaleWorlds.Engine.Options;

namespace SCRegionalClones {
 internal static class BoltForwardRender {
  static readonly string[] Names = {
   "blaster_bolt_short_red","blaster_bolt_short_green","blaster_bolt_short_blue",
   "blaster_bolt_medium_red","blaster_bolt_medium_green","blaster_bolt_medium_blue",
   "blaster_bolt_long_red","blaster_bolt_long_green","blaster_bolt_long_blue",
   "blaster_bolt_stun"
  };
  static readonly string LogPath = Path.Combine(Path.GetTempPath(),"SC_BoltForwardRender.log");
  static void Log(string s) {
   try { File.AppendAllText(LogPath,DateTime.Now.ToString("s")+" "+s+Environment.NewLine); } catch {}
  }
  internal static void Apply(TaleWorlds.MountAndBlade.Mission mission) {
   try {
    var marker=Path.Combine(Path.GetDirectoryName(typeof(BoltForwardRender).Assembly.Location)??"", "SC_BoltForwardRender.disabled");
    if(File.Exists(marker)){Log("Disabled by local marker; original materials retained.");return;}
    string scene="<unknown>"; try { scene=mission?.Scene?.GetName()??scene; } catch {} Log("Mission="+scene+" shaderQuality="+NativeOptions.GetConfig(NativeOptions.NativeOptionsType.ShaderQuality)+" SSS="+NativeOptions.GetConfig(NativeOptions.NativeOptionsType.SSSSS)+" tessellation="+NativeOptions.GetConfig(NativeOptions.NativeOptionsType.Tesselation)+" terrain="+NativeOptions.GetConfig(NativeOptions.NativeOptionsType.TerrainQuality)+" foliage="+NativeOptions.GetConfig(NativeOptions.NativeOptionsType.FoliageQuality));
    int changed=0,already=0,skipped=0;
    foreach(string name in Names) {
     try {
      var material=Material.GetFromResource(name);
      if(material==null||!string.Equals(material.Name,name,StringComparison.OrdinalIgnoreCase)){skipped++;Log(name+" missing or unexpected name");continue;}
      var old=material.Flags;
      if((old&MaterialFlags.RequiresForwardRendering)!=0 && (old&MaterialFlags.MultiPassAlpha)==0){already++;continue;}
      if((old&MaterialFlags.MultiPassAlpha)==0){skipped++;Log(name+" unexpected flags "+old+"; not changed");continue;}
      var blend=material.GetAlphaBlendMode();
      var shaderFlags=material.GetShaderFlags();
      var desired=(old&~MaterialFlags.MultiPassAlpha)|MaterialFlags.RequiresForwardRendering;
      material.Flags=desired;
      if(material.Flags!=desired||material.GetAlphaBlendMode()!=blend||material.GetShaderFlags()!=shaderFlags) {
       material.Flags=old;
       skipped++;Log(name+" verification failed; original flags restored");continue;
      }
      changed++;Log(name+" "+old+" -> "+material.Flags+" blend="+blend);
     } catch(Exception e){skipped++;Log(name+" failed: "+e);}
    }
    string result="Forward-pass audit scene="+scene+" changed="+changed+" already="+already+" skipped="+skipped+"; invisible holder material not modified."; Log(result); try { TaleWorlds.Library.Debug.Print("[SC Shader] "+result); } catch {}
   } catch(Exception e){Log("Guard failed: "+e);}
  }
 }
}

