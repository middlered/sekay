// Sekai.Core.CharacterModel.MaterialData
namespace Sekai.Core;

class CharacterModel.MaterialData
{
    public MaterialData(Material material)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        Core.CharacterModel.MaterialData.SetMaterialType(/* … */);
        return Result();
    }

    public void Release()
    {
        TailCall(Unresolved);
    }

    private CharacterMaterialType SetMaterialType(Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B23;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B23;
        System.String.ToLower(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return Result();

    B10:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        return Result();

    B12:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        return Result();

    B14:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        return Result();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        System.Text.RegularExpressions.Regex.IsMatch(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        return Result();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        System.Text.RegularExpressions.Regex.IsMatch(/* … */);
        // cmp w0, #0
        return Result();

    B23:
        UnresolvedCall();
    }

    public Material get_SharedMaterial()
    {
        return Result();
    }

    private void set_SharedMaterial(Material value)
    {
        TailCall(Unresolved);
    }

}
