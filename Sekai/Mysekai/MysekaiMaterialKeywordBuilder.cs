// Sekai.Mysekai.MysekaiMaterialKeywordBuilder
namespace Sekai.Mysekai;

class MysekaiMaterialKeywordBuilder
{
    private static void SetKeywordActive(Material material, string keyword, bool active, ref bool isModified)
    {
        if (w2 == 0) goto B3;
        if (x21 == 0) goto B5;
        UnityEngine.Material.IsKeywordEnabled(/* … */);
        TailCall(UnityEngine.Material.EnableKeyword);

    B3:
        if (x21 == 0) goto B5;
        UnityEngine.Material.IsKeywordEnabled(/* … */);
        TailCall(UnityEngine.Material.DisableKeyword);

    B5:
        UnresolvedCall();
    }

    private static void SetShadowKeyword(Material material, ref bool isModified)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if (x20 == 0) goto B9;

    B3:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        TailCall(Sekai.Mysekai.MysekaiMaterialKeywordBuilder.SetKeywordActive);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:
        return;
    }

    private static void SetUsageKeyword(Material material, ObjectShaderUsage usage, ref bool isModified)
    {
        _ = Mysekai.MysekaiObjectShaderKeyword.ObjectShaderUsageKeywords;
        if (x0 == 0) goto B10;
        // cmp w8, w21
        if (ArmCondition.LS) goto B11;
        if (x20 == 0) goto B10;
        UnityEngine.Material.IsKeywordEnabled(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        _ = Mysekai.MysekaiObjectShaderKeyword.ObjectShaderUsageKeywords;
        if (x0 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B8:
        UnityEngine.Material.IsKeywordEnabled(/* … */);
        UnityEngine.Material.DisableKeyword(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B8;

    B9:
        UnityEngine.Material.IsKeywordEnabled(/* … */);
        TailCall(UnityEngine.Material.EnableKeyword);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public static void UpdateShaderKeyword(Material material, out bool isModified)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B22;
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Material.GetInt(/* … */);
        Mysekai.MysekaiMaterialKeywordBuilder.SetUsageKeyword(/* … */);
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B9;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        Mysekai.MysekaiMaterialKeywordBuilder.SetKeywordActive(/* … */);

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B13;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        Mysekai.MysekaiMaterialKeywordBuilder.SetKeywordActive(/* … */);

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B17;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        Mysekai.MysekaiMaterialKeywordBuilder.SetKeywordActive(/* … */);

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B21;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        Mysekai.MysekaiMaterialKeywordBuilder.SetKeywordActive(/* … */);

    B21:
        TailCall(Sekai.Mysekai.MysekaiMaterialKeywordBuilder.SetShadowKeyword);

    B22:
        UnresolvedCall();
    }

}
