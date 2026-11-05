using System.Reflection;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

using var stream = File.OpenRead(args[0]);
using var pe = new PEReader(stream);
var metadata = pe.GetMetadataReader();
var opcodes = typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static)
    .Where(f => f.FieldType == typeof(OpCode)).Select(f => (OpCode)f.GetValue(null)!)
    .ToDictionary(o => unchecked((ushort)o.Value));
var menus = new HashSet<string> { "MpPedCustomization", "SavedVehicles", "PlayerAppearance" };
int methods = 0, failures = 0;
foreach (var handle in metadata.TypeDefinitions)
{
    var type = metadata.GetTypeDefinition(handle);
    var root = type;
    while (!root.GetDeclaringType().IsNil) root = metadata.GetTypeDefinition(root.GetDeclaringType());
    if (!menus.Contains(metadata.GetString(root.Name))) continue;
    foreach (var mh in type.GetMethods())
    {
        var method = metadata.GetMethodDefinition(mh);
        if (method.RelativeVirtualAddress == 0) continue;
        methods++;
        var il = pe.GetMethodBody(method.RelativeVirtualAddress).GetILBytes()!;
        for (int i = 0; i < il.Length;)
        {
            ushort value = il[i++];
            if (value == 0xfe) value = (ushort)(0xfe00 | il[i++]);
            var opcode = opcodes[value];
            if (opcode.OperandType == OperandType.InlineMethod)
            {
                var target = MetadataTokens.EntityHandle(BitConverter.ToInt32(il, i));
                if (target.Kind == HandleKind.MemberReference)
                {
                    var member = metadata.GetMemberReference((MemberReferenceHandle)target);
                    if (member.Parent.Kind == HandleKind.TypeReference)
                    {
                        var owner = metadata.GetTypeReference((TypeReferenceHandle)member.Parent);
                        if (metadata.GetString(owner.Namespace) == "Microsoft.CSharp.RuntimeBinder")
                        {
                            Console.WriteLine($"FAIL {metadata.GetString(root.Name)}/{metadata.GetString(type.Name)}.{metadata.GetString(method.Name)} -> {metadata.GetString(member.Name)}");
                            failures++;
                        }
                    }
                }
            }
            i += opcode.OperandType switch
            {
                OperandType.InlineNone => 0,
                OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
                OperandType.InlineVar => 2,
                OperandType.InlineI8 or OperandType.InlineR => 8,
                OperandType.InlineSwitch => 4 + BitConverter.ToInt32(il, i) * 4,
                _ => 4
            };
        }
    }
}
Console.WriteLine($"Checked {methods} compiled methods across three menus and generated handlers; binder calls: {failures}");
return failures == 0 && methods > 0 ? 0 : 1;
