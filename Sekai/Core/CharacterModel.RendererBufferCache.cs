// Sekai.Core.CharacterModel.RendererBufferCache
namespace Sekai.Core;

class CharacterModel.RendererBufferCache
{
    public RendererBufferCache(Renderer r)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B12;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B12;

    B18:
        // cmp x23, x8
        if (ArmCondition.GE) goto B23;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B12;
        // cmp x23, x8
        if (ArmCondition.HS) goto B14;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        Core.CharacterModel.MaterialData.SetMaterialType(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        // cmp x23, x8
        if (ArmCondition.HS) goto B14;
        UnresolvedCall();
        if (x25 != 0) goto B18;

    B12:
        UnresolvedCall();

    B23:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    public Material[] GetFaceMaterials(Material[] materials, int indexA, int indexB)
    {
        if (x1 == 0) goto B17;
        if ((w8 & (1UL << 31)) != 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        goto B22;

    B12:
        // cmp w8, w19
        if (ArmCondition.LS) goto B15;
        UnresolvedCall();

    B21:
        // cmp w26, w8
        if (ArmCondition.GE) goto B25;

    B22:
        // cmp w8, w19
        if (ArmCondition.LS) goto B21;
        // cmp w8, w21
        if (ArmCondition.LE) goto B21;
        if (x25 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B9:
        // cmp w8, w21
        if (ArmCondition.LS) goto B15;
        UnresolvedCall();
        if (x24 == 0) goto B12;
        UnresolvedCall();
        if (x0 != 0) goto B12;

    B16:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        return Result();

    B15:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    private static Shader LoadShader(string shaderName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.Find(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        goto B9;
    }

    private void OverrideShader(Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B6:
        if (x19 == 0) goto B17;
        _ = UnityEngine.Material.shader;
        if (w9 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B16;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B11:
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Object.name;
        Core.CharacterModel.RendererBufferCache.LoadShader(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B14:
        _ = UnityEngine.Material.renderQueue;
        UnityEngine.Material.set_shader(/* … */);
        TailCall(UnityEngine.Material.set_renderQueue);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void OverrideShader(Material[] materials)
    {
        if (x1 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void Release()
    {
        UnresolvedCall();
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B7;
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        TailCall(Unresolved);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public CharacterModel.MaterialData[] get_MaterialDatas()
    {
        return Result();
    }

    public Renderer get_renderer()
    {
        return Result();
    }

    private void set_MaterialDatas(CharacterModel.MaterialData[] value)
    {
        TailCall(Unresolved);
    }

    private void set_renderer(Renderer value)
    {
        TailCall(Unresolved);
    }

}
