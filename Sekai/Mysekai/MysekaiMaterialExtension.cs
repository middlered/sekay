// Sekai.Mysekai.MysekaiMaterialExtension
namespace Sekai.Mysekai;

class MysekaiMaterialExtension
{
    public static void EnableAlphaClip(Material material, bool on)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        if ((w21 & (1UL << 0)) == 0) goto B10;

    B3:
        if (x19 == 0) goto B15;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B7;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B7;
        UnityEngine.Material.SetInt(/* … */);

    B7:
        TailCall(UnityEngine.Material.EnableKeyword);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        if ((w21 & (1UL << 0)) != 0) goto B3;

    B10:
        if (x19 == 0) goto B15;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B14;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B14;
        UnityEngine.Material.SetInt(/* … */);

    B14:
        TailCall(UnityEngine.Material.DisableKeyword);

    B15:
        UnresolvedCall();
    }

    public static void EnableAlphaClip(MaterialPropertyBlock propertyBlock, bool on)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 == 0) goto B6;

    B3:
        TailCall(UnityEngine.MaterialPropertyBlock.SetInt);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static float GetDitherAlpha(Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if (x19 == 0) goto B9;

    B3:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(UnityEngine.Material.GetFloat);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:
        return Result();
    }

    private static string GetShaderName(Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Material.shader;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B7:
        if (x19 == 0) goto B9;
        TailCall(UnityEngine.Object.get_name);

    B9:
        UnresolvedCall();
    }

    public static bool HasItemShader(Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        _ = UnityEngine.Material.shader;
        if (w9 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B5:

    B18:
        return Result();

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B8:
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B14;
        System.String.Equals(/* … */);
        if (w0 == 0) goto B18;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #4
        // ccmp w0, #0xd, #4, ne
        return Result();

    B14:
        UnresolvedCall();
    }

    public static void ResetDither(Material material)
    {
        TailCall(Sekai.Mysekai.MysekaiMaterialExtension.SetDitherAlpha);
    }

    public static void SetCameraDitherActive(Material material, bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w21 & (1UL << 0)) == 0) goto B9;

    B3:
        if (x19 == 0) goto B15;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B14;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B14;
        goto B13;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w21 & (1UL << 0)) != 0) goto B3;

    B9:
        if (x19 == 0) goto B15;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B14;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B14;

    B13:
        TailCall(UnityEngine.Material.SetInt);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public static void SetColorMask(Material material, ColorWriteMask colorWriteMask)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x20 == 0) goto B8;

    B3:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B5;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w19
        if (ArmCondition.NE) goto B9;

    B5:
        return;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B8:
        UnresolvedCall();

    B9:
        TailCall(UnityEngine.Material.SetInt);
    }

    public static void SetDitherActive(Material material, bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w21 & (1UL << 0)) == 0) goto B9;

    B3:
        if (x19 == 0) goto B15;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B14;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B14;
        goto B13;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w21 & (1UL << 0)) != 0) goto B3;

    B9:
        if (x19 == 0) goto B15;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B14;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B14;

    B13:
        TailCall(UnityEngine.Material.SetInt);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public static void SetDitherAlpha(Material material, float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // fcmp s8, s0
        if (ArmCondition.LE) goto B12;
        if (x19 == 0) goto B29;
        UnityEngine.Material.EnableKeyword(/* … */);
        UnityEngine.Material.DisableKeyword(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B9;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B9;
        UnityEngine.Material.SetInt(/* … */);

    B9:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B22;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B22;
        goto B21;

    B12:
        if (x19 == 0) goto B29;
        UnityEngine.Material.DisableKeyword(/* … */);
        UnityEngine.Material.EnableKeyword(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B18;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B18;
        UnityEngine.Material.SetInt(/* … */);

    B18:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B22;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B22;

    B21:
        UnityEngine.Material.SetInt(/* … */);

    B22:
        if (w8 == 0) goto B27;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B28;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        TailCall(Sekai.Mysekai.MysekaiMaterialExtension.TrySetFloat);

    B27:
        UnresolvedCall();
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 != 0) goto B24;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public static void SetFixtureProperty(Material material, int propertyId, int value)
    {
        if (x0 == 0) goto B5;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B3;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w19
        if (ArmCondition.NE) goto B4;

    B3:
        return;

    B4:
        TailCall(UnityEngine.Material.SetInt);

    B5:
        UnresolvedCall();
    }

    public static void SetFixtureShaderBlendMode(Material material, FixtureObjectBlendMode blendMode)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x20 == 0) goto B8;

    B3:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B5;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w19
        if (ArmCondition.NE) goto B9;

    B5:
        return;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B8:
        UnresolvedCall();

    B9:
        TailCall(UnityEngine.Material.SetInt);
    }

    public static void SetLocalMapping(Material material, bool on)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B6;
        if (x19 == 0) goto B18;
        UnityEngine.Material.EnableKeyword(/* … */);
        if (w8 != 0) goto B9;
        goto B8;

    B6:
        if (x19 == 0) goto B18;
        UnityEngine.Material.DisableKeyword(/* … */);
        if (w8 != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnityEngine.Material.HasProperty(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B13;
        if (w0 == 0) goto B17;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B17;
        goto B16;

    B13:
        if (w0 == 0) goto B17;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B17;

    B16:
        TailCall(UnityEngine.Material.SetInt);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public static void SetLocalMapping(MaterialPropertyBlock material, bool on)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 == 0) goto B6;

    B3:
        TailCall(UnityEngine.MaterialPropertyBlock.SetInt);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void SetManualEmission(Material material, bool on)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w21 & (1UL << 0)) == 0) goto B9;

    B3:
        if (x19 == 0) goto B15;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B14;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B14;
        goto B13;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w21 & (1UL << 0)) != 0) goto B3;

    B9:
        if (x19 == 0) goto B15;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B14;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B14;

    B13:
        TailCall(UnityEngine.Material.SetInt);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public static void SetMysekaiEmissionOverride(Material material, MysekaiPhenomenaEmissionOverrideMode mode)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x20 == 0) goto B8;

    B3:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B5;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w19
        if (ArmCondition.NE) goto B9;

    B5:
        return;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B8:
        UnresolvedCall();

    B9:
        TailCall(UnityEngine.Material.SetInt);
    }

    public static void SetPhenomenaLighting(Material material, bool on)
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
        if (x19 == 0) goto B49;
        _ = UnityEngine.Material.shader;
        if (w9 == 0) goto B52;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B48;

    B52:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;

    B7:
        UnityEngine.Material.IsKeywordEnabled(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B15;
        if (w0 == 0) goto B10;
        UnityEngine.Material.DisableKeyword(/* … */);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B23;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B23;
        goto B22;

    B15:
        if ((w0 & (1UL << 0)) != 0) goto B17;
        UnityEngine.Material.EnableKeyword(/* … */);

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B23;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B23;

    B22:
        UnityEngine.Material.SetInt(/* … */);

    B23:
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Material.HasProperty(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B38;
        if (w0 == 0) goto B42;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B42;
        goto B41;

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnityEngine.Material.HasProperty(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B45;

    B35:
        if (w0 == 0) goto B48;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B48;
        TailCall(UnityEngine.Material.SetInt);

    B38:
        if (w0 == 0) goto B42;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B42;

    B41:
        UnityEngine.Material.SetInt(/* … */);

    B42:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnityEngine.Material.HasProperty(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B35;

    B45:
        if (w0 == 0) goto B48;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B48;
        TailCall(UnityEngine.Material.SetInt);

    B48:
        return;

    B49:
        UnresolvedCall();
    }

    public static void SetRareType(Material material, TreeRarityType rarityType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B2:
        if (x19 == 0) goto B16;

    B3:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B6;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w20
        if (ArmCondition.EQ) goto B6;
        UnityEngine.Material.SetInt(/* … */);

    B6:
        if (w20 == 0) goto B17;
        // cmp w20, #2
        if (ArmCondition.HI) goto B23;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B13;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B13;
        UnityEngine.Material.SetInt(/* … */);

    B13:
        TailCall(UnityEngine.Material.EnableKeyword);

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B15:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B22;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B22;
        UnityEngine.Material.SetInt(/* … */);

    B22:
        TailCall(UnityEngine.Material.DisableKeyword);

    B23:
        return;
    }

    public static void TryDisableKeyword(Material material, string keyword)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Material.IsKeywordEnabled(/* … */);
        if (w0 == 0) goto B3;
        TailCall(UnityEngine.Material.DisableKeyword);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public static void TryEnableKeyword(Material material, string keyword)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Material.IsKeywordEnabled(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        TailCall(UnityEngine.Material.EnableKeyword);

    B4:
        UnresolvedCall();
    }

    public static bool TryGetFloat(Material material, int nameId, out float value)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B7;
        UnityEngine.Material.GetInt(/* … */);

    B7:
        return Result();

    B4:
        UnresolvedCall();
    }

    public static bool TryGetInt(Material material, int nameId, out int value)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B3;
        UnityEngine.Material.GetInt(/* … */);
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public static void TrySetFloat(Material material, int nameId, float value)
    {
        if (x0 == 0) goto B7;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B5;
        UnityEngine.Material.GetFloat(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s1
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.PL) goto B6;

    B5:
        return;

    B6:
        TailCall(UnityEngine.Material.SetFloat);

    B7:
        UnresolvedCall();
    }

    public static void TrySetInt(Material material, int nameId, int value)
    {
        if (x0 == 0) goto B5;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B3;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w19
        if (ArmCondition.NE) goto B4;

    B3:
        return;

    B4:
        TailCall(UnityEngine.Material.SetInt);

    B5:
        UnresolvedCall();
    }

    public static void TrySetInt(Material material, string name, int value)
    {
        if (x0 == 0) goto B5;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B3;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w19
        if (ArmCondition.NE) goto B4;

    B3:
        return;

    B4:
        TailCall(UnityEngine.Material.SetInt);

    B5:
        UnresolvedCall();
    }

    public static void TrySetTexture(Material material, int nameId, Texture value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B8;
        UnityEngine.Material.GetTexture(/* … */);
        if (w9 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B12:
        return;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B14:
        TailCall(UnityEngine.Material.SetTexture);

    B8:
        UnresolvedCall();
    }

    public static void TrySetVector(Material material, int nameId, Vector3 value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B6;
        UnityEngine.Material.GetVector(/* … */);
        // fcmp s0, s1
        if (ArmCondition.LS) goto B6;
        TailCall(UnityEngine.Material.SetVector);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

}
