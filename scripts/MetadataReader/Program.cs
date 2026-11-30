using System.Globalization;
using System.Reflection;
using System.Text.Json;

var directory = args[0];
var resolver = new DumpResolver(directory);
using var context = new MetadataLoadContext(resolver, "mscorlib");

var rows = new List<object>();
const BindingFlags declared = BindingFlags.DeclaredOnly | BindingFlags.Public |
    BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
foreach (var file in Directory.GetFiles(directory, "*.dll").Order())
    foreach (var type in context.LoadFromAssemblyPath(file).GetTypes())
    {
        string owner = type.FullName!.Replace('+', '.');
        if (type.Namespace?.StartsWith("Sekai", StringComparison.Ordinal) != true) continue;
        foreach (MethodBase m in type.GetMethods(declared).Cast<MethodBase>().Concat(type.GetConstructors(declared)))
        {
            var attr = m.GetCustomAttributesData().FirstOrDefault(a => a.AttributeType.FullName == "Il2CppDummyDll.AddressAttribute");
            var rva = attr?.NamedArguments.FirstOrDefault(a => a.MemberName == "RVA").TypedValue.Value as string;
            var generics = m is MethodInfo mi && mi.IsGenericMethod ? mi.GetGenericArguments() : Type.EmptyTypes;
            string access = (m.Attributes & MethodAttributes.MemberAccessMask) switch
            {
                MethodAttributes.Public => "public",
                MethodAttributes.Family => "protected",
                MethodAttributes.Assembly => "internal",
                MethodAttributes.FamORAssem => "protected internal",
                MethodAttributes.FamANDAssem => "private protected",
                _ => "private"
            };
            string modifiers = m.Name == ".cctor" ? "static " : access + " " + (m.IsStatic ? "static " : "");
            if (m.IsVirtual && !type.IsInterface)
            {
                if ((m.Attributes & MethodAttributes.NewSlot) == 0) modifiers += m.IsFinal ? "sealed override " : "override ";
                else if (!m.IsFinal) modifiers += m.IsAbstract ? "abstract " : "virtual ";
            }
            string head = m is MethodInfo method ? TypeName(method.ReturnType) + " " + m.Name : type.Name.Split('`')[0];
            if (generics.Length != 0) head += "<" + string.Join(", ", generics.Select(t => t.Name)) + ">";
            string signature = modifiers + head + "(" + string.Join(", ", m.GetParameters().Select(Parameter)) + ")";
            rows.Add(new { owner, ns = type.Namespace, dll = Path.GetFileNameWithoutExtension(file), name = m.Name, arity = generics.Length, rva, signature });
        }
    }
File.WriteAllText(args[1], JsonSerializer.Serialize(rows));

static string Parameter(ParameterInfo p)
{
    var t = p.ParameterType;
    var prefix = t.IsByRef ? (p.IsOut ? "out " : p.IsIn ? "in " : "ref ") : "";
    var result = prefix + TypeName(t.IsByRef ? t.GetElementType()! : t) + " " + p.Name;
    if (!p.HasDefaultValue) return result;
    var value = p.RawDefaultValue;
    string literal = value switch
    {
        null => t.IsValueType ? "default" : "null",
        string s => JsonSerializer.Serialize(s),
        char c => "(char)" + (int)c,
        bool b => b ? "true" : "false",
        _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? "default"
    };
    if (t.IsEnum && value != null) literal = "(" + TypeName(t) + ")" + literal;
    return result + " = " + literal;
}

static string TypeName(Type t)
{
    if (t.IsGenericParameter) return t.Name;
    if (t.IsArray) return TypeName(t.GetElementType()!) + "[" + new string(',', t.GetArrayRank() - 1) + "]";
    if (t.IsByRef || t.IsPointer) return (t.IsByRef ? "ref " : "") + TypeName(t.GetElementType()!) + (t.IsPointer ? "*" : "");
    var alias = t.FullName switch
    {
        "System.Void" => "void",
        "System.Boolean" => "bool",
        "System.String" => "string",
        "System.Object" => "object",
        "System.Byte" => "byte",
        "System.SByte" => "sbyte",
        "System.Int16" => "short",
        "System.UInt16" => "ushort",
        "System.Int32" => "int",
        "System.UInt32" => "uint",
        "System.Int64" => "long",
        "System.UInt64" => "ulong",
        "System.Single" => "float",
        "System.Double" => "double",
        "System.Char" => "char",
        "System.Decimal" => "decimal",
        _ => null
    };
    if (alias != null) return alias;
    var name = t.Name.Split('`')[0];
    var enclosing = t.DeclaringType;
    if (enclosing != null) name = TypeName(enclosing) + "." + name;
    var args = t.IsGenericType ? t.GetGenericArguments().Skip(enclosing?.GetGenericArguments().Length ?? 0).ToArray() : Type.EmptyTypes;
    return args.Length == 0 ? name : name + "<" + string.Join(", ", args.Select(TypeName)) + ">";
}

// Dummy DLL references can retain the original strong name after the dump strips its token.
sealed class DumpResolver(string directory) : MetadataAssemblyResolver
{
    public override Assembly? Resolve(MetadataLoadContext context, AssemblyName name)
    {
        var path = Path.Combine(directory, Path.GetFileName(name.Name) + ".dll");
        return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
    }
}

