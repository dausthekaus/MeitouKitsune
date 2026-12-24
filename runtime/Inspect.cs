using System;
using System.Reflection;
using System.Linq;
class Look{
 static void Main(string[] args){
 var flags=(BindingFlags)62;
 foreach(var lib in new[]{"MeitouClient","Meitou.Data"}){
 var a=Assembly.Load(lib);
 foreach(var name in args){
 var type=a.GetType(name.Contains(".")?name:"Meitou.Game.Rendering.Characters."+name);
 if(type==null)continue;
 Console.WriteLine(type.FullName);
 foreach(var f in type.GetFields(flags))Console.WriteLine(f.FieldType.Name+" "+f.Name);
 foreach(var m in type.GetMethods(flags).Where(m=>m.DeclaringType==type))Console.WriteLine(m);
 }
 }
 }
}
