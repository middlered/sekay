// Sekai.Mysekai.MysekaiMaterialBuilder
namespace Sekai.Mysekai;

class MysekaiMaterialBuilder
{
    public MysekaiMaterialBuilder()
    {
        CallConstructor<System.Object>(/* … */);
        Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource(/* … */);
        TailCall(Unresolved);
    }

    public MysekaiMaterialBuilder(MysekaiGraphicsConfig config)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void BuildMaterial(Material material)
    {
        TailCall(Sekai.Mysekai.MysekaiMaterialBuilder.BuildMaterial);
    }

    public void BuildMaterial(Material material, ref bool isShaderReplaced)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x19 == 0) goto B12;
        _ = UnityEngine.Material.shader;
        if (w9 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        return;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        Mysekai.MysekaiMaterialBuilder.GetAttribute(/* … */);
        TailCall(Sekai.Mysekai.MysekaiMaterialBuilder.BuildMaterialCore);

    B12:
        UnresolvedCall();
    }

    private void BuildMaterialCore(Material material, ShaderAttribute shaderAttribute)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B75;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B75;

    B6:
        if (x0 == 0) goto B81;
        Mysekai.Data.MysekaiGraphicsConfig.GetMaterialRenderingSettings(/* … */);
        if (x0 == 0) goto B75;
        if (x19 == 0) goto B81;
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B81;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B81;
        System.String.StartsWith(/* … */);
        if (w0 == 0) goto B75;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B14;
        Mysekai.MysekaiMaterialBuilder.Set_HeightFade(/* … */);

    B14:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B16;
        Mysekai.MysekaiMaterialBuilder.Set_TreeHeightFade(/* … */);

    B16:
        Mysekai.MysekaiMaterialBuilder.Set_RealtimeShadow(/* … */);
        if (w8 == 0) goto B76;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 != 0) goto B77;

    B18:
        if (w8 == 0) goto B80;

    B103:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B106;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B106;
        UnityEngine.Material.SetInt(/* … */);

    B106:
        Mysekai.MysekaiMaterialKeywordBuilder.UpdateShaderKeyword(/* … */);
        Mysekai.MysekaiMaterialBuilder.SetRenderQueue(/* … */);
        if (x23 == 0) goto B81;
        // cmp w8, #1
        if (ArmCondition.LT) goto B75;
        goto B26;

    B108:
        Mysekai.MysekaiMaterialBuilder.Set_ShowRenderPriority(/* … */);
        // cmp w24, w8
        if (ArmCondition.GE) goto B75;

    B26:
        if (x27 == 0) goto B81;
        if (w8 != 0) goto B109;
        UnresolvedCall();

    B109:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B112;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w20
        if (ArmCondition.EQ) goto B112;
        UnityEngine.Material.SetInt(/* … */);

    B112:
        if (x21 == 0) goto B81;
        // cmp w8, #1
        if (ArmCondition.NE) goto B122;
        if (w8 != 0) goto B114;
        UnresolvedCall();

    B114:
        UnityEngine.Material.HasProperty(/* … */);
        if ((w22 & (1UL << 0)) == 0) goto B118;
        if (w0 == 0) goto B122;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B122;
        goto B121;

    B118:
        if (w0 == 0) goto B122;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B122;

    B121:
        UnityEngine.Material.SetInt(/* … */);

    B122:
        // cmp w8, #1
        if (ArmCondition.NE) goto B126;
        if (w8 != 0) goto B123;
        UnresolvedCall();

    B123:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B126;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w21
        if (ArmCondition.EQ) goto B126;
        UnityEngine.Material.SetInt(/* … */);

    B126:
        if (w8 != 0) goto B128;
        UnresolvedCall();

    B128:
        if (x20 == 0) goto B81;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B132;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w22
        if (ArmCondition.EQ) goto B132;
        UnityEngine.Material.SetInt(/* … */);

    B132:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B135;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w22
        if (ArmCondition.EQ) goto B135;
        UnityEngine.Material.SetInt(/* … */);

    B135:
        if (x27 == 0) goto B81;
        Mysekai.Data.StencilDefineData.GetStencilId(/* … */);
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B139;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w22
        if (ArmCondition.EQ) goto B139;
        UnityEngine.Material.SetInt(/* … */);

    B139:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B142;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w22
        if (ArmCondition.EQ) goto B142;
        UnityEngine.Material.SetInt(/* … */);

    B142:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B145;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w22
        if (ArmCondition.EQ) goto B145;
        UnityEngine.Material.SetInt(/* … */);

    B145:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B148;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w22
        if (ArmCondition.EQ) goto B148;
        UnityEngine.Material.SetInt(/* … */);

    B148:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B108;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w22
        if (ArmCondition.EQ) goto B108;
        UnityEngine.Material.SetInt(/* … */);
        goto B108;

    B75:
        return;

    B76:
        UnresolvedCall();
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B18;

    B77:
        if (w8 != 0) goto B79;
        UnresolvedCall();

    B79:
        UnityEngine.Material.GetInt(/* … */);
        Mysekai.MysekaiMaterialBuilder.Set_ObjectShaderModule(/* … */);
        Mysekai.MysekaiMaterialBuilder.Set_UseVertexColorBlend(/* … */);
        Mysekai.MysekaiMaterialBuilder.Set_UseVertexAlphaOpacity(/* … */);
        Mysekai.MysekaiMaterialBuilder.Set_BaseOpacity(/* … */);
        Mysekai.MysekaiMaterialBuilder.Set_MainTextureUV(/* … */);
        Mysekai.MysekaiMaterialBuilder.Set_Culling(/* … */);
        Mysekai.MysekaiMaterialBuilder.Set_AlphaClip(/* … */);
        if (w8 != 0) goto B103;

    B80:
        UnresolvedCall();
        goto B103;

    B81:
        UnresolvedCall();
    }

    public void BuildMaterialWithAttribte(Material material, ShaderAttribute shaderAttribute)
    {
        TailCall(Sekai.Mysekai.MysekaiMaterialBuilder.BuildMaterialCore);
    }

    public void BuildMaterialWithObjectUsage(Material material, ObjectShaderUsage usage, ref bool isShaderReplaced)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x19 == 0) goto B20;
        _ = UnityEngine.Material.shader;
        if (w9 == 0) goto B24;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        return;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B20;
        System.String.Equals(/* … */);
        if (w0 == 0) goto B19;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B19;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w21
        if (ArmCondition.EQ) goto B19;
        UnityEngine.Material.SetInt(/* … */);

    B19:
        Mysekai.MysekaiMaterialBuilder.GetAttribute(/* … */);
        TailCall(Sekai.Mysekai.MysekaiMaterialBuilder.BuildMaterialCore);

    B20:
        UnresolvedCall();
    }

    public void BuildMaterialWithPath(Material material, string materialPath, ref bool isShaderReplaced)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B8;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiMaterialBuilder.BuildMaterialCore);

    B5:
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiMaterialBuilder.BuildMaterialCore);

    B7:
        Mysekai.MysekaiMaterialBuilder.GetAttribute(/* … */);
        TailCall(Sekai.Mysekai.MysekaiMaterialBuilder.BuildMaterialCore);

    B8:
        UnresolvedCall();
    }

    private static ShaderAttribute GetAcrylicShaderAttribute(Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x19 == 0) goto B8;

    B3:
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B9;
        // cmp w0, #1
        if (ArmCondition.NE) goto B10;
        return Result();

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B8:
        UnresolvedCall();

    B9:
        return Result();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ShaderAttribute GetAttribute(Material material)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        if (x19 == 0) goto B81;
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B81;
        _ = UnityEngine.Object.name;
        <PrivateImplementationDetails>.ComputeStringHash(/* … */);
        // cmp w0, w8
        if (ArmCondition.HI) goto B11;
        // cmp w0, w8
        if (ArmCondition.HI) goto B17;
        // cmp w0, w8
        if (ArmCondition.HI) goto B27;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B47;
        // cmp w0, w8
        if (ArmCondition.NE) goto B75;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        return Result();

    B11:
        // cmp w0, w8
        if (ArmCondition.HI) goto B22;
        // cmp w0, w8
        if (ArmCondition.HI) goto B32;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B49;
        // cmp w0, w8
        if (ArmCondition.NE) goto B75;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        TailCall(Sekai.Mysekai.MysekaiMaterialBuilder.GetAcrylicShaderAttribute);

    B17:
        // cmp w0, w8
        if (ArmCondition.HI) goto B37;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B51;
        // cmp w0, w8
        if (ArmCondition.NE) goto B75;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        TailCall(Sekai.Mysekai.MysekaiMaterialBuilder.GetFieldObjectShaderAttribute);

    B22:
        // cmp w0, w8
        if (ArmCondition.HI) goto B42;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B53;
        // cmp w0, w8
        if (ArmCondition.NE) goto B75;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        return Result();

    B27:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B63;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B55;
        // cmp w0, w8
        if (ArmCondition.NE) goto B75;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        return Result();

    B32:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B65;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B57;
        // cmp w0, w8
        if (ArmCondition.NE) goto B75;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        return Result();

    B37:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B67;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B59;
        // cmp w0, w8
        if (ArmCondition.NE) goto B75;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        TailCall(Sekai.Mysekai.MysekaiMaterialBuilder.GetBasicFixtureShaderAttribute);

    B42:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B69;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B61;
        // cmp w0, w8
        if (ArmCondition.NE) goto B75;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        TailCall(Sekai.Mysekai.MysekaiMaterialBuilder.GetRugFixtureShaderAttribute);

    B47:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        return Result();

    B49:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        return Result();

    B51:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        return Result();

    B53:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        return Result();

    B55:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        return Result();

    B57:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        return Result();

    B59:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        TailCall(Sekai.Mysekai.MysekaiMaterialBuilder.GetGroundAttribute);

    B61:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        return Result();

    B63:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        return Result();

    B65:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        return Result();

    B67:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        return Result();

    B69:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #0xf
        if (ArmCondition.HI) goto B82;
        TailJumpIndirect(x10);
        return Result();

    B75:
        return Result();
        return Result();
        return Result();
        return Result();
        return Result();
        return Result();

    B81:
        UnresolvedCall();

    B82:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private static ShaderAttribute GetAttributeWithPath(Material material, string materialPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        return Result();

    B7:
        TailCall(Sekai.Mysekai.MysekaiMaterialBuilder.GetAttribute);

    B8:
        UnresolvedCall();
    }

    private static ShaderAttribute GetBasicFixtureShaderAttribute(Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B47;
        if (w8 == 0) goto B48;

    B43:
        if (x19 == 0) goto B49;

    B44:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B50;
        UnityEngine.Material.GetInt(/* … */);
        if (w8 != 0) goto B51;
        goto B10;

    B47:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B48:
        UnresolvedCall();
        if (x19 != 0) goto B44;

    B49:
        UnresolvedCall();

    B50:
        if (w8 != 0) goto B51;

    B10:
        UnresolvedCall();

    B51:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B53;
        UnityEngine.Material.GetInt(/* … */);

    B53:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B58;
        if (w20 != 0) goto B23;
        if (w0 == 0) goto B62;
        // cmp w0, #1
        if (ArmCondition.NE) goto B24;
        return Result();

    B58:
        if (w0 == 0) goto B61;
        // cmp w0, #1
        if (ArmCondition.NE) goto B24;
        return Result();

    B61:
        return Result();

    B62:
        return Result();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private static ShaderAttribute GetFieldObjectShaderAttribute(Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x19 == 0) goto B8;

    B3:
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B9;
        // cmp w0, #1
        if (ArmCondition.NE) goto B10;
        return Result();

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B8:
        UnresolvedCall();

    B9:
        return Result();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private static ShaderAttribute GetGroundAttribute(Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x19 == 0) goto B8;

    B3:
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B9;
        // cmp w0, #1
        if (ArmCondition.NE) goto B10;
        return Result();

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B8:
        UnresolvedCall();

    B9:
        return Result();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private static ShaderAttribute GetRugFixtureShaderAttribute(Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x19 == 0) goto B8;

    B3:
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B9;
        // cmp w0, #1
        if (ArmCondition.NE) goto B10;
        return Result();

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B8:
        UnresolvedCall();

    B9:
        return Result();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void SetModuleActive(Material material, ObjectShaderModule module, bool active)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        System.String.Format(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B20;
        if (x19 == 0) goto B26;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B25;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B25;
        goto B24;

    B20:
        if (x19 == 0) goto B26;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B25;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B25;

    B24:
        UnityEngine.Material.SetInt(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    private static void SetRenderQueue(Material material, MaterialRenderingSettings settings)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B12;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Material.GetInt(/* … */);

    B11:
        TailCall(UnityEngine.Material.set_renderQueue);

    B12:
        UnresolvedCall();
    }

    public void SetRenderQueue(Material material)
    {
        Mysekai.MysekaiMaterialBuilder.GetAttribute(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.Data.MysekaiGraphicsConfig.GetMaterialRenderingSettings(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiMaterialBuilder.SetRenderQueue);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void SetRenderQueue(Material material, ShaderAttribute shaderAttribute)
    {
        if (x0 == 0) goto B4;
        Mysekai.Data.MysekaiGraphicsConfig.GetMaterialRenderingSettings(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiMaterialBuilder.SetRenderQueue);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private static void Set_AlphaClip(Material material, ObjectShaderUsage usage)
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B2:
        if (x19 == 0) goto B16;

    B3:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B26;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        Mysekai.MysekaiMaterialExtension.TrySetFloat(/* … */);
        // cmp w20, #4
        if (ArmCondition.LE) goto B17;
        // cmp w20, #0xd
        if (ArmCondition.HI) goto B18;
        // tst w8, w9
        if (ArmCondition.EQ) goto B18;

    B9:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B26;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B26;
        TailCall(UnityEngine.Material.SetInt);

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B15:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B16:
        UnresolvedCall();

    B17:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B9;

    B18:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B41;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B41;
        UnityEngine.Material.SetInt(/* … */);

    B41:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B26;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B26;
        TailCall(UnityEngine.Material.SetInt);

    B26:
        return;
    }

    private void Set_BaseOpacity(Material material, ObjectShaderUsage usage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #0xf
        if (ArmCondition.HI) goto B19;
        // tst w8, w9
        if (ArmCondition.EQ) goto B11;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x19 == 0) goto B32;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B26;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B26;
        UnityEngine.Material.SetInt(/* … */);

    B26:
        TailCall(Sekai.Mysekai.MysekaiMaterialExtension.TrySetFloat);

    B11:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x19 == 0) goto B32;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B30;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B31;

    B30:
        return;

    B31:
        TailCall(UnityEngine.Material.SetInt);

    B32:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Set_Culling(Material material, ObjectShaderUsage usage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #0xe
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x19 == 0) goto B32;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B28;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B28;
        UnityEngine.Material.SetInt(/* … */);

    B28:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B13;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B31;

    B13:
        return;

    B31:
        TailCall(UnityEngine.Material.SetInt);

    B32:
        UnresolvedCall();
    }

    private void Set_HeightFade(Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        UnityEngine.Material.GetFloat(/* … */);
        UnityEngine.Material.GetFloat(/* … */);
        UnityEngine.Material.SetFloat(/* … */);
        TailCall(UnityEngine.Material.SetFloat);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void Set_MainTextureUV(Material material, ObjectShaderUsage usage)
    {
        // Generated implementations: 2, 420 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #0xe
        // cmp w20, #0xb
        // cmp w20, #2
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x19 == 0) goto B22;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B18;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w20
        if (ArmCondition.EQ) goto B18;
        UnityEngine.Material.SetInt(/* … */);

    B18:
        Mysekai.MysekaiMaterialBuilder.<Set_MainTextureUV>g__GetMainTextureUV|19_1(/* … */);
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B20;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, w20
        if (ArmCondition.NE) goto B21;

    B20:
        return;

    B21:
        TailCall(UnityEngine.Material.SetInt);

    B22:
        UnresolvedCall();
    }

    private void Set_ObjectShaderModule(Material material, ObjectShaderUsage usage)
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

    B2:
        if (x19 == 0) goto B55;
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B55;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B55;
        System.String.Equals(/* … */);
        if (w0 == 0) goto B103;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Mysekai.ObjectShaderModuleSettingsFactory.Get(/* … */);
        if (w8 != 0) goto B82;
        UnresolvedCall();

    B82:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B84;
        UnresolvedCall();

    B84:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B55;
        System.Array.GetEnumerator(/* … */);

    B93:
        if (x21 == 0) goto B50;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if (x21 == 0) goto B51;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if (x0 == 0) goto B52;
        // cmp x8, x9
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        Mysekai.MysekaiMaterialBuilder.SetModuleActive(/* … */);
        goto B93;

    B32:

    B33:
        UnresolvedCall();
        if (x0 == 0) goto B96;
        if (x9 == 0) goto B86;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B86:
        UnresolvedCall();
        goto B87;

    B39:

    B87:
        CallIndirect(x9);

    B96:
        if (x21 != 0) goto B56;
        // cmp w23, #5
        if (ArmCondition.EQ) goto B99;
        if (w23 != 0) goto B103;

    B99:
        if (x20 == 0) goto B55;
        if (x20 == 0) goto B55;
        // cmp w8, #1
        if (ArmCondition.LT) goto B103;

    B102:
        Mysekai.MysekaiMaterialBuilder.SetModuleActive(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B102;

    B103:
        return;

    B50:
        UnresolvedCall();
        goto B54;

    B51:
        UnresolvedCall();
        goto B54;

    B52:
        UnresolvedCall();
        goto B54;

    B53:
        UnresolvedCall();

    B54:

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;

    B88:
        // cmp w1, #1
        if (ArmCondition.NE) goto B90;
        UnresolvedCall();
        UnresolvedCall();
        goto B33;

    B90:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void Set_RealtimeShadow(Material material, ShaderAttribute attribute)
    {
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();

    B40:
        // cmp w20, #0x1c
        if (ArmCondition.HI) goto B47;
        // tst w8, w9
        if (ArmCondition.NE) goto B4;
        // tst w8, w9
        if (ArmCondition.EQ) goto B46;
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        if (x19 == 0) goto B33;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B24;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B24;

    B56:
        UnityEngine.Material.SetInt(/* … */);
        goto B69;

    B4:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        if (x19 == 0) goto B33;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B17;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B17;
        goto B65;

    B46:
        // cmp w20, #0x10
        if (ArmCondition.EQ) goto B27;

    B47:
        // cmp w20, #3
        if (ArmCondition.EQ) goto B49;
        // cmp w20, #1
        if (ArmCondition.NE) goto B26;

    B27:
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        if (x19 == 0) goto B33;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B17;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B17;

    B65:
        UnityEngine.Material.SetInt(/* … */);

    B17:
        goto B69;

    B49:
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        if (x19 == 0) goto B33;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B24;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B70;

    B24:

    B69:
        TailCall(UnityEngine.Material.SetShaderPassEnabled);

    B26:
        return;

    B70:
        goto B56;

    B33:
        UnresolvedCall();
    }

    private static void Set_ShowRenderPriority(Material material, PassBlendSettings blendSettings)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        if (w9 == 0) goto B26;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x19 == 0) goto B17;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B32;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B32;
        TailCall(UnityEngine.Material.SetInt);

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x19 == 0) goto B17;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B32;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B32;
        TailCall(UnityEngine.Material.SetInt);

    B32:
        return;

    B17:
        UnresolvedCall();
    }

    private void Set_TreeHeightFade(Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if (x19 == 0) goto B9;

    B3:
        UnityEngine.Material.GetFloat(/* … */);
        UnityEngine.Material.GetFloat(/* … */);
        // fcmp s10, #0.0
        if (ArmCondition.NE) goto B10;
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B10;
        if (w8 == 0) goto B11;

    B6:
        UnityEngine.Material.SetFloat(/* … */);
        TailCall(UnityEngine.Material.SetFloat);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        goto B6;
    }

    private void Set_UseVertexAlphaOpacity(Material material, ObjectShaderUsage usage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B34;
        // cmp w20, #0xd
        if (ArmCondition.EQ) goto B34;
        // cmp w20, #9
        if (ArmCondition.NE) goto B39;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x19 == 0) goto B46;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B34;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B34;
        UnityEngine.Material.SetInt(/* … */);

    B34:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x19 == 0) goto B46;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B45;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B45;
        TailCall(UnityEngine.Material.SetInt);

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x19 == 0) goto B46;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B45;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B45;
        TailCall(UnityEngine.Material.SetInt);

    B45:
        return;

    B46:
        UnresolvedCall();
    }

    private void Set_UseVertexColorBlend(Material material, ObjectShaderUsage usage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        // cmp w20, #8
        if (ArmCondition.LE) goto B30;
        // cmp w8, #2
        if (ArmCondition.LO) goto B42;
        // cmp w20, #0xe
        if (ArmCondition.EQ) goto B44;
        // cmp w20, #0xc
        if (ArmCondition.EQ) goto B42;
        goto B36;

    B30:
        if (w20 == 0) goto B42;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B36;
        // cmp w20, #8
        if (ArmCondition.EQ) goto B16;

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x19 == 0) goto B50;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B16;
        UnityEngine.Material.GetInt(/* … */);
        if (w0 == 0) goto B16;
        TailCall(UnityEngine.Material.SetInt);

    B42:
        if (w8 != 0) goto B45;
        UnresolvedCall();
        goto B45;

    B44:
        if (w8 == 0) goto B49;

    B45:
        if (x19 == 0) goto B50;

    B46:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B16;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B48;

    B16:
        return;

    B48:
        TailCall(UnityEngine.Material.SetInt);

    B49:
        UnresolvedCall();
        if (x19 != 0) goto B46;

    B50:
        UnresolvedCall();
    }

    public static MysekaiMaterialBuilder get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x8 == 0) goto B6;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
