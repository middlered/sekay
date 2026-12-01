// Sekai.Core.Streaming.MaterialChangeController
namespace Sekai.Core.Streaming;

class MaterialChangeController
{
    static MaterialChangeController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

    public MaterialChangeController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ApplyCachedColor(int rendererIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        // cmp w9, w19
        if (ArmCondition.LS) goto B24;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B22;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B8:
        if (x8 == 0) goto B23;
        // cmp w9, w19
        if (ArmCondition.LS) goto B24;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x21 == 0) goto B23;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B22;
        if (x8 == 0) goto B23;
        // cmp w9, w19
        if (ArmCondition.LS) goto B24;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x8 == 0) goto B23;
        // cmp w9, w19
        if (ArmCondition.LS) goto B24;
        if (x21 == 0) goto B23;
        TailCall(UnityEngine.Material.SetColor);

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    private void CacheColor(int rendererIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        // cmp w9, w19
        if (ArmCondition.LS) goto B18;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 == 0) goto B17;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B17;
        // cmp w9, w19
        if (ArmCondition.LS) goto B18;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B17;
        UnityEngine.Material.GetColor(/* … */);
        if (x21 == 0) goto B17;
        // cmp w8, w19
        if (ArmCondition.LS) goto B18;

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    public void ChangeMaterialToAllRenderer(Material material)
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w21, w8
        if (ArmCondition.GE) goto B5;
        Core.Streaming.MaterialChangeController.ChangeMaterialToRenderer(/* … */);
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B5:
        return;
    }

    public void ChangeMaterialToRenderer(int rendererIndex, Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B13;
        if (x8 == 0) goto B13;
        if ((w20 & (1UL << 31)) != 0) goto B14;
        // cmp w9, w20
        if (ArmCondition.LE) goto B14;
        // cmp w8, w20
        if (ArmCondition.LE) goto B14;
        if (x8 == 0) goto B26;
        // cmp w9, w20
        if (ArmCondition.LS) goto B27;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        Core.Streaming.MaterialChangeController.SetMaterial(/* … */);
        Core.Streaming.MaterialChangeController.CacheColor(/* … */);

    B13:
        return;

    B14:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TailCall(CP.LogUtility.LogError);

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    public void ResetMaterial()
    {
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        if (x9 == 0) goto B10;

    B4:
        // cmp x20, x8
        if (ArmCondition.GE) goto B9;
        if (x8 == 0) goto B8;
        // cmp x20, x9
        if (ArmCondition.HS) goto B11;
        Core.Streaming.MaterialChangeController.SetMaterial(/* … */);
        if (x8 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void SetMaterial(int rendererIndex, Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B22;
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Object.name;
        UnityEngine.Shader.Find(/* … */);
        UnityEngine.Material.set_shader(/* … */);
        Core.Streaming.MaterialChangeController.ApplyCachedColor(/* … */);
        if (x23 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        // cmp w8, w19
        if (ArmCondition.LS) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B22;
        // cmp w9, w19
        if (ArmCondition.LS) goto B23;
        if (x9 == 0) goto B22;
        // cmp w10, w19
        if (ArmCondition.LS) goto B23;
        if (x0 == 0) goto B22;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        if (x8 == 0) goto B22;
        // cmp w9, w19
        if (ArmCondition.LS) goto B23;
        if (w9 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B16:
        if (x8 == 0) goto B22;
        // cmp w9, w19
        if (ArmCondition.LS) goto B23;
        if (x0 == 0) goto B22;
        TailCall(Sekai.Core.ShaderProperty.OnUpdate);

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B21:
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B32;

    B7:
        // cmp w24, w1
        if (ArmCondition.GE) goto B28;
        if (x0 == 0) goto B32;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (x27 == 0) goto B32;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B12:
        // cmp w24, w8
        if (ArmCondition.HS) goto B34;
        UnresolvedCall();
        if (x8 == 0) goto B32;
        // cmp w24, w9
        if (ArmCondition.HS) goto B34;
        if (x27 == 0) goto B32;
        if (x22 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B18:
        // cmp w24, w8
        if (ArmCondition.HS) goto B34;
        UnresolvedCall();
        if (x8 == 0) goto B32;
        // cmp w24, w9
        if (ArmCondition.HS) goto B34;
        if (x0 == 0) goto B32;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x27 == 0) goto B32;
        if (x22 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B25:
        // cmp w24, w8
        if (ArmCondition.HS) goto B34;
        UnresolvedCall();
        if (x8 != 0) goto B7;
        goto B32;

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B32;

    B30:
        // cmp w20, w8
        if (ArmCondition.GE) goto B33;
        Core.Streaming.MaterialChangeController.CacheColor(/* … */);
        if (x8 != 0) goto B30;

    B32:
        UnresolvedCall();

    B33:
        return;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_IsChanged()
    {
        return Result();
    }

    public Renderer[] get_Renderers()
    {
        return Result();
    }

    private void set_IsChanged(bool value)
    {
        return;
    }

}
