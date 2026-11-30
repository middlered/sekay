// Sekai.Rendering.SekaiDrawObjectsRendererFeature
namespace Sekai.Rendering;

class SekaiDrawObjectsRendererFeature
{
    public SekaiDrawObjectsRendererFeature()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.Universal.ScriptableRendererFeature..ctor);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (x1 == 0) goto B7;
        if (x8 == 0) goto B7;
        goto B4;

    B3:
        if (x8 == 0) goto B8;

    B4:
        // cmp x21, x9
        if (ArmCondition.GE) goto B7;
        if (x1 == 0) goto B3;
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);
        goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override void Create()
    {
        TailCall(Sekai.Rendering.SekaiDrawObjectsRendererFeature.CreatePasses);
    }

    protected void CreatePasses(in SekaiDrawObjectsRendererFeature.SekaiDrawObjectsSettings settings, out SekaiDrawObjectsPass[] passes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #0
        if (ArmCondition.LE) goto B11;
        _ = UnityEngine.Object.name;
        if (x8 == 0) goto B32;
        if (w9 == 0) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CallConstructor<UnityEngine.Rendering.RenderQueueRange>(/* … */);
        if (x8 != 0) goto B20;
        goto B32;

    B11:
        TailCall(Unresolved);

    B12:
        if (w25 == 0) goto B17;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = UnityEngine.Rendering.RenderQueueRange.transparent;
        if (x8 != 0) goto B20;
        goto B32;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = UnityEngine.Rendering.RenderQueueRange.opaque;
        if (x8 == 0) goto B32;

    B20:
        if (x8 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w23, #1
        if (ArmCondition.LT) goto B31;

    B23:
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        // cmp x28, x9
        if (ArmCondition.HS) goto B33;
        // cmp w25, #0
        UnresolvedCall();
        CallConstructor<Rendering.SekaiDrawObjectsPass>(/* … */);
        if (x27 == 0) goto B32;
        if (x23 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B29:
        // cmp x28, x8
        if (ArmCondition.HS) goto B33;
        UnresolvedCall();
        // cmp x21, x28
        if (ArmCondition.NE) goto B23;

    B31:
        return;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected void EnqueuePasses(in SekaiDrawObjectsPass[] passes, ScriptableRenderer renderer)
    {
        if (x8 == 0) goto B11;
        if (x2 == 0) goto B7;
        goto B4;

    B3:
        if (x8 == 0) goto B12;

    B4:
        // cmp x21, x9
        if (ArmCondition.GE) goto B11;
        if (x1 == 0) goto B3;
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);
        goto B3;

    B7:
        // cmp w9, #1
        if (ArmCondition.LT) goto B11;

    B9:
        if (x11 != 0) goto B12;
        // cmp w10, w9
        if (ArmCondition.LT) goto B9;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void SetupRenderPass<T>(in SekaiDrawObjectsRendererFeature.SekaiDrawObjectsSettings settings, in SekaiDrawObjectsPass[] passes, T renderer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x20 == 0) goto B8;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B12;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        goto B9;

    B8:

    B9:
        System.String.Concat(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(UnityEngine.Debug.LogWarning);

    B12:
        if (w10 == 0) goto B20;
        if (x9 == 0) goto B27;
        if (x24 == 0) goto B22;

    B15:
        goto B17;

    B16:
        if (x8 == 0) goto B27;

    B17:
        // cmp x25, x9
        if (ArmCondition.GE) goto B26;
        if (x0 == 0) goto B16;
        Rendering.SekaiDrawObjectsPass.Setup(/* … */);
        goto B16;

    B20:
        if (x9 == 0) goto B27;
        if (x24 != 0) goto B15;

    B22:
        // cmp w9, #1
        if (ArmCondition.LT) goto B26;

    B24:
        if (x11 != 0) goto B27;
        // cmp w10, w9
        if (ArmCondition.LT) goto B24;

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return;

    B5:
        TailCall(Sekai.Rendering.SekaiDrawObjectsRendererFeature.SetupRenderPass<object>);
    }

    protected SekaiDrawObjectsPass[] get_Passes()
    {
        return Result();
    }

    protected SekaiDrawObjectsRendererFeature.SekaiDrawObjectsSettings get_Settings()
    {
        return Result();
    }

}
