// Sekai.Rendering.SekaiBeforePostProcessRendererFeature
namespace Sekai.Rendering;

class SekaiBeforePostProcessRendererFeature
{
    public SekaiBeforePostProcessRendererFeature()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.Universal.ScriptableRendererFeature..ctor);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (x1 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B3:
        return;
    }

    public override void Create()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<UnityEngine.Rendering.Universal.ScriptableRenderPass>(/* … */);
        TailCall(Unresolved);
    }

    protected void SetupRenderPass<T>(in SekaiBeforePostProcessRendererFeature.SekaiBeforePostProcessSettings settings, T renderer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B32;
        if (x20 == 0) goto B33;
        _ = UnityEngine.Object.name;
        if (x8 == 0) goto B33;
        // cmp w9, #1
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CallConstructor<UnityEngine.Rendering.RenderQueueRange>(/* … */);
        if (x19 == 0) goto B24;

    B9:
        // cmp x9, x8
        if (ArmCondition.EQ) goto B17;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        goto B36;

    B12:
        if (w25 == 0) goto B21;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = UnityEngine.Rendering.RenderQueueRange.transparent;
        if (x19 != 0) goto B9;
        goto B24;

    B17:
        if (w25 == 0) goto B28;
        if (x8 == 0) goto B33;
        if (x9 != 0) goto B30;
        goto B33;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = UnityEngine.Rendering.RenderQueueRange.opaque;
        if (x19 != 0) goto B9;

    B24:

    B36:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnityEngine.Debug.LogWarning(/* … */);
        goto B32;

    B28:
        if (x8 == 0) goto B33;
        if (x9 == 0) goto B33;

    B30:
        if (x0 == 0) goto B33;
        // cmp w25, #0
        Rendering.SekaiMeshFlareParaPass.Setup(/* … */);

    B32:
        return;

    B33:
        UnresolvedCall();
    }

    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Rendering.SekaiBeforePostProcessRendererFeature.SetupRenderPass<object>);
    }

}
