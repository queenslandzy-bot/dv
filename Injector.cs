using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class Program
{
    static void Main()
    {
        var resolver = new DefaultAssemblyResolver();
        resolver.AddSearchDirectory(".");
        var readerParams = new ReaderParameters { AssemblyResolver = resolver };

        var gameAsm = AssemblyDefinition.ReadAssembly("Assembly-CSharp.dll", readerParams);
        var menuAsm = AssemblyDefinition.ReadAssembly("GfxMenu.dll", readerParams);

        var menuType = menuAsm.MainModule.GetType("GfxMenu");
        var initMethod = menuType.Methods.First(m => m.Name == "Init");
        var importedInit = gameAsm.MainModule.ImportReference(initMethod);

        var targetMethod = gameAsm.MainModule.Types
            .SelectMany(t => t.Methods)
            .FirstOrDefault(m => (m.Name == "Start" || m.Name == "Awake") && m.HasBody && !m.IsStatic);

        if (targetMethod != null)
        {
            var il = targetMethod.Body.GetILProcessor();
            var firstInstruction = targetMethod.Body.Instructions[0];
            il.InsertBefore(firstInstruction, il.Create(OpCodes.Call, importedInit));
            Console.WriteLine("Berhasil disuntikkan ke: " + targetMethod.DeclaringType.Name + "." + targetMethod.Name);
        }

        gameAsm.Write("Assembly-CSharp_new.dll");
    }
}
