// Sekai.Rendering.SekaiCharacterEye
namespace Sekai.Rendering;

class SekaiCharacterEye
{
    static SekaiCharacterEye()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

    public SekaiCharacterEye()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (x20 != 0) goto B9;
        goto B6;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        UnresolvedCall();

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ApplyEmissionColor()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Material.SetColor);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void ApplyEyebrowTransparent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s1, s0
        // fcmp s2, s0
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x22 == 0) goto B11;
        UnityEngine.Material.SetInt(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Material.SetInt(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Material.SetInt(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Material.SetInt(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Material.SetInt(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Material.SetInt);

    B11:
        UnresolvedCall();
    }

    private void ApplyLightInfluence()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Material.SetFloat);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void ApplyLightInfluenceForHighlight()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Material.SetFloat);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void ApplyTiling(SekaiEyeTiling tiling, Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (w21 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (w21 == 0) goto B8;

    B6:
        if (w8 == 0) goto B8;
        goto B11;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:

    B11:
        if (x19 == 0) goto B13;
        TailCall(UnityEngine.Material.SetTextureOffset);

    B13:
        UnresolvedCall();
    }

    private void ApplyTintColor()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B8;

    B6:
        UnityEngine.Material.SetColor(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Material.SetColor);

    B8:
        UnresolvedCall();
    }

    private void GetBlendShapeValue()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B30;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B31;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B31;

    B10:
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B13;

    B12:
        // cmp x22, x8
        if (ArmCondition.GE) goto B16;

    B13:
        if (x0 == 0) goto B31;
        UnityEngine.SkinnedMeshRenderer.GetBlendShapeWeight(/* … */);
        // fcmp s1, s0
        if (ArmCondition.PL) goto B12;
        goto B12;

    B16:
        if (x20 == 0) goto B31;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B24;
        goto B31;

    B23:
        CallIndirect(x8);
        if (x0 == 0) goto B31;

    B24:
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        goto B27;

    B26:
        // cmp x21, x8
        if (ArmCondition.GE) goto B30;

    B27:
        if (x0 == 0) goto B31;
        UnityEngine.SkinnedMeshRenderer.GetBlendShapeWeight(/* … */);
        // fcmp s1, s0
        if (ArmCondition.PL) goto B26;
        goto B26;

    B30:
        return;

    B31:
        UnresolvedCall();
    }

    private void GetMaterials(SkinnedMeshRenderer renderer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B25;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        goto B8;

    B6:
        UnresolvedCall();

    B7:
        // cmp x23, x8
        if (ArmCondition.GE) goto B24;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B12:
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B19;

    B14:
        if (x21 == 0) goto B25;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B25;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B20;
        UnresolvedCall();
        goto B20;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;

    B19:
        if (x21 == 0) goto B25;

    B20:
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        System.String.op_Equality(/* … */);
        if (w8 != 0) goto B6;
        goto B7;

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    public void Setup(IBlendShapeIndexTable blendShapeIndexTable, SetupType.Setup3DType setup3DType)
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
        UnresolvedCall();
        Rendering.SekaiCharacterEye.TryGetRenderer(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(UnityEngine.Debug.LogError);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B8:
        Rendering.SekaiCharacterEye.GetMaterials(/* … */);
        // cmp w8, #6
        if (ArmCondition.HI) goto B18;
        // tst w9, w10
        if (ArmCondition.NE) goto B15;
        // tst w9, w10
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B23;
        // cmp x9, x1
        if (ArmCondition.NE) goto B14;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B24;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Debug.LogWarning(/* … */);

    B18:
        return;

    B19:
        if (w8 != 0) goto B18;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(UnityEngine.Debug.LogWarning);

    B23:

    B24:
        TailCall(Unresolved);
    }

    private void TryGetRenderer(ref SkinnedMeshRenderer eyeRenderer)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    private void Update()
    {
        Rendering.SekaiCharacterEye.GetBlendShapeValue(/* … */);
        Rendering.SekaiCharacterEye.ApplyTiling(/* … */);
        Rendering.SekaiCharacterEye.ApplyTiling(/* … */);
        Rendering.SekaiCharacterEye.ApplyTintColor(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B19;

    B6:
        UnityEngine.Material.SetColor(/* … */);
        Rendering.SekaiCharacterEye.ApplyEyebrowTransparent(/* … */);
        if (x8 == 0) goto B19;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B9:
        if (x20 != 0) goto B13;
        goto B19;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        if (x20 == 0) goto B19;

    B13:
        UnityEngine.Material.SetFloat(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B15:
        if (x20 == 0) goto B19;

    B16:
        TailCall(UnityEngine.Material.SetFloat);

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B18:
        UnresolvedCall();
        if (x20 != 0) goto B16;

    B19:
        UnresolvedCall();
    }

    private void UpdateLightInfluenceShaderParams()
    {
        return;
    }

}
