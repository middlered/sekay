// Sekai.Rendering.Mysekai.MysekaiCommonSetupFeature
namespace Sekai.Rendering.Mysekai;

class MysekaiCommonSetupFeature
{
    public MysekaiCommonSetupFeature()
    {
        TailCall(UnityEngine.Rendering.Universal.ScriptableRendererFeature..ctor);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        if (w8 != 0) goto B31;
        if (w8 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B6:
        if (w8 == 0) goto B29;

    B33:
        goto B35;

    B10:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = Rendering.Mysekai.MysekaiRenderSettings.ScreenRenderScale;

    B35:
        _ = UnityEngine.Screen.width;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        // fcmp s0, s1
        _ = UnityEngine.Screen.height;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        // fcmp s0, s1
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Rendering.RTHandles.SetReferenceSize(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;

    B21:
        return;

    B22:
        if (x1 == 0) goto B30;
        if (x19 == 0) goto B30;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B29:
        UnresolvedCall();
        goto B33;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Create()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Rendering.Mysekai.MysekaiCommonSetupPass>(/* … */);
        TailCall(Unresolved);
    }

}
