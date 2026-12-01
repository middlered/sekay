// Sekai.Mysekai.MysekaiMaterialUtility
namespace Sekai.Mysekai;

class MysekaiMaterialUtility
{
    public static Material CloneMaterial(Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x19 == 0) goto B9;
        _ = UnityEngine.Material.shader;
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        _ = UnityEngine.Material.renderQueue;
        if (x20 == 0) goto B9;
        UnityEngine.Material.set_renderQueue(/* … */);
        UnityEngine.Object.set_hideFlags(/* … */);
        UnityEngine.Material.CopyPropertiesFromMaterial(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static void ReplaceMaterialShader(Material material, Shader newShader)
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
        _ = UnityEngine.Material.renderQueue;
        UnityEngine.Material.set_shader(/* … */);
        TailCall(UnityEngine.Material.set_renderQueue);

    B12:
        UnresolvedCall();
    }

    public static void SetupFor3DPreview(GameObject fixtureObject, bool duplicateMaterial = false, bool editorOverrideShader = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B59:
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;
        goto B7;

    B63:
        // cmp x25, x8
        if (ArmCondition.GE) goto B39;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Renderer.materials;
        goto B12;

    B10:
        if (x0 == 0) goto B40;
        _ = UnityEngine.Renderer.sharedMaterials;

    B12:
        if (x0 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B63;
        goto B16;

    B44:
        // cmp x19, x8
        if (ArmCondition.GE) goto B63;

    B16:
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;
        goto B45;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;

    B45:
        if (x23 == 0) goto B40;
        _ = UnityEngine.Material.shader;
        if (w9 == 0) goto B66;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;
        goto B25;

    B66:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;

    B25:
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B40;
        System.String.Equals(/* … */);
        if (w0 == 0) goto B50;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B50;
        Mysekai.MysekaiMaterialExtension.SetPhenomenaLighting(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Material.SetInt(/* … */);
        goto B35;

    B50:
        Mysekai.MysekaiMaterialExtension.SetPhenomenaLighting(/* … */);

    B35:
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B40;
        System.String.Equals(/* … */);
        if (w0 == 0) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B44;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #0xf
        if (ArmCondition.EQ) goto B44;
        UnityEngine.Material.SetInt(/* … */);
        goto B44;

    B39:
        return;

    B40:
        UnresolvedCall();
    }

    public static void SetupForFixtureIcon(GameObject fixtureObject, bool duplicateMaterial = false, bool editorOverrideShader = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B59:
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;
        goto B7;

    B63:
        // cmp x25, x8
        if (ArmCondition.GE) goto B39;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Renderer.materials;
        goto B12;

    B10:
        if (x0 == 0) goto B40;
        _ = UnityEngine.Renderer.sharedMaterials;

    B12:
        if (x0 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B63;
        goto B16;

    B44:
        // cmp x19, x8
        if (ArmCondition.GE) goto B63;

    B16:
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;
        goto B45;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;

    B45:
        if (x23 == 0) goto B40;
        _ = UnityEngine.Material.shader;
        if (w9 == 0) goto B66;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;
        goto B25;

    B66:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;

    B25:
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B40;
        System.String.Equals(/* … */);
        if (w0 == 0) goto B50;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B50;
        Mysekai.MysekaiMaterialExtension.SetPhenomenaLighting(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Material.SetInt(/* … */);
        goto B35;

    B50:
        Mysekai.MysekaiMaterialExtension.SetPhenomenaLighting(/* … */);

    B35:
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B40;
        System.String.Equals(/* … */);
        if (w0 == 0) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B44;
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #0xf
        if (ArmCondition.EQ) goto B44;
        UnityEngine.Material.SetInt(/* … */);
        goto B44;

    B39:
        return;

    B40:
        UnresolvedCall();
    }

    public static void SetupSampleCustomFixtureAttach(GameObject attachObject, MysekaiCustomFixtureType fixtureType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B39;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;

    B6:
        if (x20 == 0) goto B33;
        if (w8 == 0) goto B11;

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B39;

    B33:
        Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;

    B12:
        if (x19 == 0) goto B29;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;
        goto B35;

    B16:
        // cmp w24, w8
        if (ArmCondition.GE) goto B39;

    B35:
        if (x0 == 0) goto B29;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B23;

    B36:
        // cmp x26, x8
        if (ArmCondition.GE) goto B16;

    B23:
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;
        goto B27;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;

    B27:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        Mysekai.MysekaiMaterialExtension.SetDitherAlpha(/* … */);
        goto B36;

    B39:
        return;

    B29:
        UnresolvedCall();
    }

}
