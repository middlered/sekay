using Mono.Cecil;
using System.Text.Json;

var rows = new List<object>();
foreach (var path in Directory.GetFiles(args[0], "*.dll"))
{
    using var module = ModuleDefinition.ReadModule(path);
    foreach (var type in module.GetTypes().Where(type => type.FullName.StartsWith("Sekai.", StringComparison.Ordinal)))
    {
        foreach (var method in type.Methods)
        {
            foreach (var attribute in method.CustomAttributes.Where(a => a.AttributeType.Name == "AsyncStateMachineAttribute"))
            {
                if (attribute.ConstructorArguments.FirstOrDefault().Value is not TypeReference state)
                    continue;

                var address = method.CustomAttributes.FirstOrDefault(a => a.AttributeType.Name == "AddressAttribute");
                rows.Add(new
                {
                    dll = module.Name,
                    owner = type.FullName,
                    name = method.Name,
                    state = state.FullName,
                    rva = address?.Fields.FirstOrDefault(field => field.Name == "RVA").Argument.Value as string
                });
            }
        }

        if (type.Interfaces.Any(i => i.InterfaceType.FullName == "System.Runtime.CompilerServices.IAsyncStateMachine"))
            rows.Add(new { dll = module.Name, machine = type.FullName });
    }
}

File.WriteAllText(args[1], JsonSerializer.Serialize(rows));
