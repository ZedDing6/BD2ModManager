using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Mono.Cecil;
using Mono.Cecil.Cil;
class ValidateCore {
 static int errors,refs,hooks,methods;
 static HashSet<string> core=new HashSet<string>{"BrownDustX.BrownDustX","BrownDustX.Conf","BrownDustX.Utils","BrownDustX.ModManager","BrownDustX.VolumeModManager","BrownDustX.SpineModConverter","BrownDustX.HarmonyPatches.IntroUIUtils","BrownDustX.HarmonyPatches.ModInfo","BrownDustX.HarmonyPatches.SpineReplacer","BrownDustX.HarmonyPatches.SkillCutsceneTweaks","BrownDustX.HarmonyPatches.LateUpdater"};
 static bool Active(TypeDefinition t){return core.Contains(t.FullName.Split('/')[0]) || t.FullName.StartsWith("BrownDustX.Tools.");}
 static void Error(string s){Console.WriteLine("FAIL "+s);errors++;}
 static void Check(TypeReference t,string site){
  if(t==null)return;var gi=t as GenericInstanceType;if(gi!=null)foreach(var a in gi.GenericArguments)Check(a,site);
  var e=t.GetElementType();if(e.Scope!=null && e.Scope.Name=="Assembly-CSharp"){refs++;try{if(e.Resolve()==null)Error(site+" TYPE "+e.FullName);}catch(Exception){Error(site+" TYPE "+e.FullName);}}
 }
 static void Main(string[] args){
  Console.OutputEncoding=new System.Text.UTF8Encoding(false);try{Run(args);}catch(Exception e){Error(e.GetType().Name+": "+e.Message);}Environment.ExitCode=errors==0?0:1;
 }
 static void Run(string[] args){
  var resolver=new DefaultAssemblyResolver();resolver.AddSearchDirectory(Path.GetDirectoryName(args[1]));resolver.AddSearchDirectory(Path.GetDirectoryName(args[0]));
  var gameRoot=Directory.GetParent(Directory.GetParent(Path.GetDirectoryName(args[1])).FullName).FullName;
  resolver.AddSearchDirectory(Path.Combine(gameRoot,"BepInEx","core"));resolver.AddSearchDirectory(Path.Combine(gameRoot,"BepInEx","plugins","ConfigurationManager"));resolver.AddSearchDirectory(Path.Combine(gameRoot,"BepInEx","plugins","BrownDustX"));
  using(var p=ModuleDefinition.ReadModule(args[0],new ReaderParameters{AssemblyResolver=resolver}))using(var old=ModuleDefinition.ReadModule(args[2],new ReaderParameters{AssemblyResolver=resolver})){
   if(p.Assembly.Name.Version.ToString()!="2.40.16.1")Error("Assembly version");
   foreach(var t in p.GetTypes().Where(Active)){
    foreach(var f in t.Fields)Check(f.FieldType,t.FullName+" FIELD "+f.Name);
    foreach(var m in t.Methods){
     methods++;Check(m.ReturnType,m.FullName);foreach(var v in m.Parameters)Check(v.ParameterType,m.FullName);
     if(m.HasBody){foreach(var v in m.Body.Variables)Check(v.VariableType,m.FullName);
      if(m.Name.StartsWith("LocalCompatGuard")){
       var body=m.Body.Instructions;var target=body[0].Operand as MethodReference;
       if(body.Count!=6 || target==null || target.DeclaringType.FullName!=t.FullName || target.HasThis || target.Parameters.Count!=0 || target.ReturnType.FullName!="System.Void" || !m.IsAssembly || m.Body.ExceptionHandlers.Count!=1 || m.Body.ExceptionHandlers[0].HandlerStart!=body[2] || body[2].OpCode!=OpCodes.Ldc_I4_1 || body[3].OpCode!=OpCodes.Call)Error("Guard shape/access "+m.FullName);
      }
      foreach(var i in m.Body.Instructions){
       var tr=i.Operand as TypeReference;if(tr!=null)Check(tr,m.FullName);
       var mr=i.Operand as MemberReference;if(mr==null || mr.DeclaringType==null)continue;
       Check(mr.DeclaringType,m.FullName);
       if(mr.DeclaringType.GetElementType().Scope.Name=="Assembly-CSharp"){
        refs++;try{
         var method=mr as MethodReference;var field=mr as FieldReference;
         if(method!=null && method.Resolve()==null)Error(m.FullName+" METHOD "+mr.FullName);
         if(field!=null && field.Resolve()==null)Error(m.FullName+" FIELD "+mr.FullName);
        }catch(Exception){Error(m.FullName+" MEMBER "+mr.FullName);}
       }
      }
     }
     foreach(var a in m.CustomAttributes.Where(a=>a.AttributeType.FullName=="HarmonyLib.HarmonyPatch")){
      if(a.ConstructorArguments.Count<2 || !(a.ConstructorArguments[0].Value is TypeReference) || !(a.ConstructorArguments[1].Value is string))continue;
      var rt=((TypeReference)a.ConstructorArguments[0].Value).Resolve();var name=(string)a.ConstructorArguments[1].Value;hooks++;
      if(!rt.Methods.Any(x=>x.Name==name) && !rt.Properties.Any(x=>x.Name==name))Error("Harmony "+rt.FullName+"::"+name);
     }
    }
   }
   foreach(var name in new[]{"WarmUpWebRequests","WarmUpPatchCache"}){
    var a=p.GetType("BrownDustX.Utils").Methods.Single(x=>x.Name==name);var b=old.GetType("BrownDustX.Utils").Methods.Single(x=>x.Name==name);
    if(!a.Body.Instructions.Select(i=>i.OpCode.Name+" "+i.Operand).SequenceEqual(b.Body.Instructions.Select(i=>i.OpCode.Name+" "+i.Operand))) {
     // Branch expansion only changes encoded form and printed offsets.
     Func<Instruction,string> norm=i=>i.OpCode.Name.Replace(".s","")+" "+(i.Operand is Instruction ? "branch" : i.Operand==null ? "" : i.Operand.ToString());
     if(!a.Body.Instructions.Select(norm).SequenceEqual(b.Body.Instructions.Select(norm)))Error("Original guard changed: "+name);
    }
   }
   var ps=p.GetTypes().Where(t=>t.CustomAttributes.Any(a=>a.AttributeType.FullName=="BepInEx.BepInPlugin")).Select(t=>t.FullName).ToArray();
   Console.WriteLine("Enabled plugins: "+String.Join(", ",ps));
   if(ps.Length!=3)Error("Unexpected enabled plugin count");
   Console.WriteLine("Checked core methods="+methods+" game references="+refs+" Harmony declarations="+hooks+" errors="+errors);
   Console.WriteLine("This is static validation only. Unity runtime and visible replacement require testing in game.");
  }
 }
}
