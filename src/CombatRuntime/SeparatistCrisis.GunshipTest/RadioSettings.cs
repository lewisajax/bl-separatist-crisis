using System;
using System.IO;
using System.Xml;
using System.Globalization;
namespace SeparatistCrisis.GunshipTest {
 public sealed class RadioSettings {
  public string Name,TransportTroop,PassengerTroop;
  public float MinDistance,MaxDistance,Cooldown;
  public int PassengerCount,AgentReserve;
  static XmlDocument Read(string file){
   var d=new XmlDocument();d.XmlResolver=null;
   using(var r=XmlReader.Create(file,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null}))d.Load(r);
   return d;
  }
  static string Attr(XmlNode n,string k){var a=n.Attributes[k];if(a==null||String.IsNullOrWhiteSpace(a.Value))throw new InvalidDataException("Missing "+k);return a.Value;}
  static int Int(XmlNode n,string k){int v;if(!Int32.TryParse(Attr(n,k),NumberStyles.Integer,CultureInfo.InvariantCulture,out v))throw new InvalidDataException(k);return v;}
  static float Float(XmlNode n,string k){float v;if(!Single.TryParse(Attr(n,k),NumberStyles.Float,CultureInfo.InvariantCulture,out v)||Single.IsNaN(v)||Single.IsInfinity(v))throw new InvalidDataException(k);return v;}
  public static RadioSettings Load(string folder){
   var a=Read(Path.Combine(folder,"swsc_abilitytemplates.xml")).SelectNodes("/AbilityTemplates/AbilityTemplate[@Id='laat_reinforcements']");
   if(a.Count!=1)throw new InvalidDataException("Expected one reinforcement ability");
   var node=a[0];var effect=Attr(node,"EffectId");
   var effects=Read(Path.Combine(folder,"swsc_triggeredeffects.xml")).SelectNodes("/TriggeredEffects/TriggeredEffect");
   XmlNode e=null;foreach(XmlNode n in effects)if(Attr(n,"Id")==effect){if(e!=null)throw new InvalidDataException("Duplicate effect");e=n;}
   if(e==null||Attr(e,"Kind")!="GunshipTransport")throw new InvalidDataException("Transport effect missing");
   var s=new RadioSettings{Name=Attr(node,"Name"),Cooldown=Float(node,"Cooldown"),MinDistance=Float(node,"MinDistance"),MaxDistance=Float(node,"MaxDistance"),TransportTroop=Attr(e,"TransportTroop"),PassengerTroop=Attr(e,"PassengerTroop"),PassengerCount=Int(e,"PassengerCount"),AgentReserve=Int(e,"AgentReserve")};
   if(s.PassengerCount!=6||s.Cooldown<10||s.Cooldown>120||s.MinDistance<2||s.MaxDistance<s.MinDistance||s.MaxDistance>250||s.AgentReserve<100||s.AgentReserve>500)throw new InvalidDataException("Unsupported transport configuration");
   return s;
  }
  public bool HasCapacity(int current,int max){return current>=0&&max>AgentReserve&&current<=max-AgentReserve-PassengerCount-3;}
 }
}


