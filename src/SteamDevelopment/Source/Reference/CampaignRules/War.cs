using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
public static class RemovePermanentWar {
 public static void Run(string source,string dest) {
  using(var mod=ModuleDefinition.ReadModule(source)){
   var t=mod.GetType("SeparatistCrisis.Behaviors.SCPermanentWar");
   if(t==null)throw new Exception("War type missing");
   foreach(var name in new[]{"Install","EnsureWar"}){
    var method=t.Methods.Single(x=>x.Name==name && x.IsStatic && x.Parameters.Count==0);
    var calls=(from type in mod.GetTypes() from m in type.Methods where m.HasBody from i in m.Body.Instructions where i.OpCode==OpCodes.Call && i.Operand is MethodReference && ((MethodReference)i.Operand).FullName==method.FullName select i).ToArray();
    if(calls.Length!=1)throw new Exception("Unexpected call count: "+name);
    calls[0].OpCode=OpCodes.Nop;calls[0].Operand=null;
    method.Body=new MethodBody(method);method.Body.GetILProcessor().Emit(OpCodes.Ret);
   }
   mod.Write(dest);
  }
 }
}
