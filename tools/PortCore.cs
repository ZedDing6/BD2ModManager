using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Mono.Cecil;
using Mono.Cecil.Cil;

// Local, deliberately limited port: preserve original licensing and mod format.
class PortCore {
 const string OldAsset="ὦὮὣὫὫὤὩὮὫὣὧ", NewAsset="ὠὩὦὠὮὬὬὯὣὥὮ";
 static Dictionary<string,string> types=new Dictionary<string,string>{
  {OldAsset,NewAsset},
  {"ὤὧὧὢὬὢὢὩὯὧὫ","ὫὦὤὥὣὤὪὩὬὡὩ"},
  {"gamfs.Thread.TimerManager/ὭὧὩὥὥὯὣὬὢὢὥ","gamfs.Thread.TimerManager/ὬὡὭὡὦὡὢὩὯὠὨ"},
  {"ὯὪὩὡὣὬὨὫὪὠὫ","ὧὠὪὦὯὣὭὨὨὮὥ"},
  {"Rhythm.SpineHandlerSerializable/ὤὤὤὦὧὤὥὪὭὢὥ","Rhythm.SpineHandlerSerializable/ὪὠὧὫὥὤὯὢὦὪὥ"},
  {"ὫὫὬὤὥὬὩὠὦὬὭ","ὢὨὠὫὪὪὭὡὩὤὢ"}
 };
 static Dictionary<string,string> methods=new Dictionary<string,string>{
  {OldAsset+"::ὧὧὪὠὦὣὩὧὯὯὪ","ὭὫὡὮὦὡὮὡὩὮὤ"},
  {OldAsset+"::ὠὩὣὮὬὣὤὭὮὮὪ","ὭὮὡὭὯὦὮὠὣὮὫ"},
  {OldAsset+"::ὫὪὭὨὫὢὬὢὤὦὠ","ὢὢὦὧὦὤὮὨὡὦὠ"},
  {OldAsset+"::ὡὫὥὢὨὧὩὡὥὨὤ","ὪὥὨὭὠὠὠὩὡὧὢ"},
  {"ὫὫὬὤὥὬὩὠὦὬὭ::ὣὯὢὨὬὡὡὫὭὬὮ","ὧὤὬὦὦὣὣὦὥὡὦ"},
  {"Rhythm.SpineHandlerSerializable::ὮὭὠὦὮὠὦὭὣὥὨ","ὫὩὡὪὡὠὧὠὮὢὯ"}
 };
 static Dictionary<string,string> fields=new Dictionary<string,string>{
  {"InventoryManageUI::ὧὮὤὢὠὢὦὣὬὠὧ","ὪὤὦὧὠὭὨὤὡὣὩ"},
  {"SpineInteractionHintController::ὡὭὫὦὯὮὡὢὣὠὨ","ὨὮὧὨὩὣὤὩὠὩὭ"},
  {"CharListLoopScrollItem::ὡὥὨὩὣὦὤὢὬὩὢ","ὨὭὥὠὮὧὦὪὣὯὧ"},
  {"Rhythm.RhythmHUD::ὧὭὬὨὯὮὦὣὥὫὮ","ὫὭὩὪὩὨὯὫὦὮὩ"},
  {"LoadingUI::ὬὬὯὥὪὠὡὧὢὮὢ","ὢὯὡὠὤὫὤὨὢὣὦ"},
  {"StoryMenuInfoBgIllustViewer::ὦὣὡὡὯὧὮὬὦὮὧ","ὣὥὩὯὩὢὢὪὤὫὬ"}
 };
 static void Require(bool value,string error){if(!value)throw new InvalidOperationException(error);}
 static MethodDefinition Method(ModuleDefinition p,string type,string name){return p.GetType(type).Methods.Single(m=>m.Name==name);}
 static bool HasString(MethodDefinition m,string part){return m.HasBody && m.Body.Instructions.Any(i=>i.OpCode==OpCodes.Ldstr && ((string)i.Operand).Contains(part));}
 static void CheckTargets(ModuleDefinition g){
  foreach(var s in types.Values)Require(g.GetType(s)!=null,"Missing mapped type: "+s);
  var asset=g.GetType(NewAsset);
  var standing=asset.Methods.Single(m=>m.Name==methods[OldAsset+"::ὧὧὪὠὦὣὩὧὯὯὪ"] && m.Parameters.Count==2 && m.Parameters[0].ParameterType.FullName=="System.String");
  var special=asset.Methods.Single(m=>m.Name==methods[OldAsset+"::ὠὩὣὮὬὣὤὭὮὮὪ"]);
  var dating=asset.Methods.Single(m=>m.Name==methods[OldAsset+"::ὫὪὭὨὫὢὬὢὤὦὠ"]);
  Func<MethodDefinition,string,bool> callsPath=(m,path)=>m.Body.Instructions.Any(i=>i.Operand is MethodReference && ((MethodReference)i.Operand).DeclaringType.FullName==NewAsset && asset.Methods.Where(x=>x.Name==((MethodReference)i.Operand).Name).Any(x=>HasString(x,path)));
  Require(callsPath(standing,"UI/Prefabs/Spine/IllustSpine/"),"Standing hook semantic check failed");
  Require(callsPath(special,"UI/Prefabs/Spine/IllustSpecial/"),"Special hook semantic check failed");
  Require(HasString(dating,"Char/Datingillust/"),"Dating hook semantic check failed");
  foreach(var m in new[]{standing,special,dating}) {
   Require(m.IsStatic && m.ReturnType.FullName=="UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle`1<UnityEngine.GameObject>","Asset return/static shape changed");
   Require(m.Parameters.Last().ParameterType.FullName=="System.Action`1<UnityEngine.GameObject>","Asset callback shape changed");
  }
  Console.WriteLine("PASS: three asset hooks verified by signatures and resource paths.");
 }
 static MethodDefinition Guard(ModuleDefinition p,MethodReference target,int index,MethodDefinition report){
  var owner=p.GetType(target.DeclaringType.FullName);
  var m=new MethodDefinition("LocalCompatGuard"+index,MethodAttributes.Assembly|MethodAttributes.Static,p.TypeSystem.Void);owner.Methods.Add(m);
  var il=m.Body.GetILProcessor();var begin=Instruction.Create(OpCodes.Call,target);var finish=Instruction.Create(OpCodes.Ret);var caught=Instruction.Create(OpCodes.Ldc_I4_1);
  il.Append(begin);il.Append(Instruction.Create(OpCodes.Leave,finish));
  il.Append(caught);il.Append(Instruction.Create(OpCodes.Call,report));il.Append(Instruction.Create(OpCodes.Leave,finish));il.Append(finish);
  m.Body.ExceptionHandlers.Add(new ExceptionHandler(ExceptionHandlerType.Catch){CatchType=p.ImportReference(typeof(Exception)),TryStart=begin,TryEnd=caught,HandlerStart=caught,HandlerEnd=finish});
  return m;
 }
 static void Main(string[] args){try{Run(args);}catch(Exception e){Console.Error.WriteLine("FAIL "+e.GetType().FullName+": "+e.Message);Environment.ExitCode=1;}}
 static void Run(string[] args){
  Console.OutputEncoding=new System.Text.UTF8Encoding(false);
  Require(args.Length==3,"Usage: PortCore plugin.dll Assembly-CSharp.dll output.dll");
  Require(!Path.GetFullPath(args[0]).Equals(Path.GetFullPath(args[2]),StringComparison.OrdinalIgnoreCase),"Never overwrite input");
  var resolver=new DefaultAssemblyResolver();resolver.AddSearchDirectory(Path.GetDirectoryName(args[1]));resolver.AddSearchDirectory(Path.GetDirectoryName(args[0]));
  var gameRoot=Directory.GetParent(Directory.GetParent(Path.GetDirectoryName(args[1])).FullName).FullName;
  resolver.AddSearchDirectory(Path.Combine(gameRoot,"BepInEx","core"));resolver.AddSearchDirectory(Path.Combine(gameRoot,"BepInEx","plugins","ConfigurationManager"));resolver.AddSearchDirectory(Path.Combine(gameRoot,"BepInEx","plugins","BrownDustX"));
  using(var g=ModuleDefinition.ReadModule(args[1],new ReaderParameters{AssemblyResolver=resolver}))using(var p=ModuleDefinition.ReadModule(args[0],new ReaderParameters{AssemblyResolver=resolver})){
   CheckTargets(g);
   Require(p.Assembly.Name.Version.ToString()=="2.40.15.1","Unexpected input version");
   var originalRefs=p.GetMemberReferences().ToArray();
   foreach(var r in originalRefs){
    string n;var key=r.DeclaringType.GetElementType().FullName+"::"+r.Name;
    if(r is MethodReference && methods.TryGetValue(key,out n)){Console.WriteLine("METHOD "+key+" -> "+n);r.Name=n;}
    if(r is FieldReference && fields.TryGetValue(key,out n)){Console.WriteLine("FIELD "+key+" -> "+n);r.Name=n;}
   }
   foreach(var r in p.GetTypeReferences().ToArray()){
    string n;if(r.Scope.Name=="Assembly-CSharp" && types.TryGetValue(r.FullName,out n)){Console.WriteLine("TYPE "+r.FullName+" -> "+n);r.Name=g.GetType(n).Name;r.Namespace=g.GetType(n).Namespace;}
   }
   var all=p.GetTypes().ToArray();
   // Generic member operands can be distinct Cecil objects from GetMemberReferences().
   foreach(var t in all)foreach(var m in t.Methods.Where(m=>m.HasBody))foreach(var i in m.Body.Instructions){
    var r=i.Operand as MethodReference;if(r==null)continue;var owner=r.DeclaringType.GetElementType().FullName;
    var previous=types.FirstOrDefault(kv=>kv.Value==owner);if(previous.Key!=null)owner=previous.Key;
    string renamed;if(methods.TryGetValue(owner+"::"+r.Name,out renamed))r.Name=renamed;
   }
   foreach(var t in all)foreach(var m in t.Methods.Where(x=>x.HasBody))foreach(var i in m.Body.Instructions)if(i.OpCode==OpCodes.Ldstr){
    var s=(string)i.Operand;
    if(t.FullName=="BrownDustX.HarmonyPatches.SpineReplacer" && m.Name=="Patch"){
     string n;if(methods.TryGetValue(OldAsset+"::"+s,out n))s=n;
    }
    i.Operand=s.Replace("2.40.15.1","2.40.16.1").Replace("2.40.15","2.40.16");
   }
   var report=Method(p,"BrownDustX.BrownDustX","ReportPc02");
   var patch=Method(p,"BrownDustX.BrownDustX","PatchAll");
   var keep=new HashSet<string>{"BrownDustX.HarmonyPatches.IntroUIUtils","BrownDustX.Tools.Obfuscated","BrownDustX.HarmonyPatches.ModInfo","BrownDustX.HarmonyPatches.SkillCutsceneTweaks"};
   int guards=0,skipped=0;
   foreach(var i in patch.Body.Instructions.ToArray()){
    var r=i.Operand as MethodReference;if(i.OpCode!=OpCodes.Call || r==null || r.Name!="Patch" || !r.DeclaringType.FullName.StartsWith("BrownDustX."))continue;
    Require(r.Parameters.Count==0 && r.ReturnType.FullName=="System.Void","Unexpected patch call");
    if(keep.Contains(r.DeclaringType.FullName)){if(r.DeclaringType.FullName!="BrownDustX.Tools.Obfuscated")i.Operand=Guard(p,r,guards++,report);}
    else {Console.WriteLine("DISABLED auxiliary patch: "+r.DeclaringType.FullName);i.OpCode=OpCodes.Nop;i.Operand=null;skipped++;}
   }
   // Initialization is structural reflection; log each failure without preventing later bindings.
   var init=Method(p,"BrownDustX.Tools.Obfuscated","Patch");
   foreach(var i in init.Body.Instructions.ToArray())if(i.OpCode==OpCodes.Call){var r=(MethodReference)i.Operand;Require(!r.HasThis && r.Parameters.Count==0 && r.ReturnType.FullName=="System.Void","Unexpected init call");i.Operand=Guard(p,r,guards++,report);}
   var enabledPlugins=new HashSet<string>{"BrownDustX.BrownDustX","BrownDustX.VolumeModManager","BrownDustX.HarmonyPatches.SkillCutsceneTweaks"};
   foreach(var t in all.Where(t=>!enabledPlugins.Contains(t.FullName)))foreach(var a in t.CustomAttributes.Where(a=>a.AttributeType.FullName=="BepInEx.BepInPlugin").ToArray()){
    Console.WriteLine("DISABLED auxiliary plugin: "+t.FullName);t.CustomAttributes.Remove(a);
   }
   foreach(var a in p.Assembly.CustomAttributes){if(a.AttributeType.FullName=="System.Reflection.AssemblyFileVersionAttribute" || a.AttributeType.FullName=="System.Reflection.AssemblyInformationalVersionAttribute")a.ConstructorArguments[0]=new CustomAttributeArgument(p.TypeSystem.String,"2.40.16.1");}
   var plugin=p.GetType("BrownDustX.BrownDustX").CustomAttributes.Single(a=>a.AttributeType.FullName=="BepInEx.BepInPlugin");
   plugin.ConstructorArguments[1]=new CustomAttributeArgument(p.TypeSystem.String,"BrownDustX Local Core (experimental)");
   plugin.ConstructorArguments[2]=new CustomAttributeArgument(p.TypeSystem.String,"2.40.16.1");
   var harmonyTargets=new Dictionary<string,string>{
    {"MenuUI::ὪὮὬὫὣὪὯὬὫὡὠ","ὫὯὭὥὨὦὮὩὪὡὤ"},
    {"LobbySettingPreviewUI::ὪὡὥὨὯὢὨὫὭὢὫ","ὢὮὨὠὤὦὭὮὭὨὤ"},
    {"LobbySettingUI::ὪὡὥὨὯὢὨὫὭὢὫ","ὢὮὨὠὤὦὭὮὭὨὤ"},
    {"LoadingUI::ὭὮὮὫὦὢὧὧὧὨὠ","ὨὦὮὮὭὡὤὯὢὣὩ"}
   };
   foreach(var m in p.GetType("BrownDustX.HarmonyPatches.SkillCutsceneTweaks").Methods)foreach(var a in m.CustomAttributes.Where(a=>a.AttributeType.FullName=="HarmonyLib.HarmonyPatch")){
    if(a.ConstructorArguments.Count<2 || !(a.ConstructorArguments[0].Value is TypeReference) || !(a.ConstructorArguments[1].Value is string))continue;
    var type=(TypeReference)a.ConstructorArguments[0].Value;var old=(string)a.ConstructorArguments[1].Value;string n;
    if(harmonyTargets.TryGetValue(type.FullName+"::"+old,out n)){
     var target=g.GetType(type.FullName).Methods.Single(x=>x.Name==n);
     if(m.Name=="LoadingUILoadBackground")Require(target.Parameters.Count==0 && target.ReturnType.FullName=="System.Collections.IEnumerator","Loading hook shape changed");
     else Require(target.Parameters.Count>=3 && target.Parameters[1].ParameterType.FullName=="System.String" && target.Parameters[2].ParameterType.FullName=="System.String","Wallpaper hook shape changed");
     a.ConstructorArguments[1]=new CustomAttributeArgument(p.TypeSystem.String,n);Console.WriteLine("HARMONY "+type.FullName+"::"+old+" -> "+n);
    }
   }
   foreach(var name in new[]{"BrownDustX.HarmonyPatches.IntroUIUtils","BrownDustX.HarmonyPatches.SkillCutsceneTweaks","BrownDustX.HarmonyPatches.ModInfo"})foreach(var m in p.GetType(name).Methods.Where(m=>m.HasBody))foreach(var h in m.Body.ExceptionHandlers.Where(h=>h.HandlerType==ExceptionHandlerType.Catch)){
    if(h.HandlerStart.OpCode==OpCodes.Pop){h.HandlerStart.OpCode=OpCodes.Ldc_I4_1;m.Body.GetILProcessor().InsertAfter(h.HandlerStart,Instruction.Create(OpCodes.Call,report));}
   }
   foreach(var t in all)foreach(var f in t.Fields)if(f.HasConstant && f.Constant is string)f.Constant=((string)f.Constant).Replace("2.40.15.1","2.40.16.1").Replace("2.40.15","2.40.16");
   p.Assembly.Name.Version=new Version(2,40,16,1);p.Mvid=Guid.NewGuid();
   var start=Method(p,"BrownDustX.BrownDustX","Start");var si=start.Body.GetILProcessor();var first=start.Body.Instructions[0];
   var logger=(MethodReference)start.Body.Instructions.Single(i=>i.Operand is MethodReference && ((MethodReference)i.Operand).Name=="get_Logger").Operand;
   var logInfo=(MethodReference)report.Body.Instructions.Single(i=>i.Operand is MethodReference && ((MethodReference)i.Operand).Name=="LogInfo").Operand;
   si.InsertBefore(first,Instruction.Create(OpCodes.Ldarg_0));si.InsertBefore(first,Instruction.Create(OpCodes.Call,logger));
   si.InsertBefore(first,Instruction.Create(OpCodes.Ldstr,"LOCAL CORE 2.40.16.1 EXPERIMENTAL: startup; equipment/minigame/support plugins disabled."));
   si.InsertBefore(first,Instruction.Create(OpCodes.Callvirt,logInfo));
   var opcodes=typeof(OpCodes).GetFields(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static).Where(f=>f.FieldType==typeof(OpCode)).Select(f=>(OpCode)f.GetValue(null)).ToDictionary(o=>o.Name);
   foreach(var t in p.GetTypes())foreach(var m in t.Methods.Where(m=>m.HasBody))foreach(var i in m.Body.Instructions)if(i.OpCode.OperandType==OperandType.ShortInlineBrTarget)i.OpCode=opcodes[i.OpCode.Name.Substring(0,i.OpCode.Name.Length-2)];
   Require(skipped>=20,"Auxiliary scope unexpectedly changed");
   p.Write(args[2]);Console.WriteLine("OUTPUT "+args[2]);Console.WriteLine("Guards="+guards+" DisabledAuxiliaryPatches="+skipped);
  }
 }
}
