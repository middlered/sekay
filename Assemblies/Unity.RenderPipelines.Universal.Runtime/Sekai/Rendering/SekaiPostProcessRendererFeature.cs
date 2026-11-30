// Sekai.Rendering.SekaiPostProcessRendererFeature
namespace Sekai.Rendering;

class SekaiPostProcessRendererFeature
{
    public SekaiPostProcessRendererFeature()
    {
        TailCall(UnityEngine.Rendering.Universal.ScriptableRendererFeature..ctor);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B10;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        goto B7;

    B6:

    B7:
        System.String.Concat(/* … */);
        if (w8 == 0) goto B9;
        TailCall(UnityEngine.Debug.LogWarning);

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Debug.LogWarning);

    B10:
        if (w8 == 0) goto B13;
        if (x1 == 0) goto B13;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public override void Create()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
        CallConstructor<Rendering.PostPrcessV2.SekaiPostProcessPass>(/* … */);
        TailCall(Unresolved);
    }

    protected override void Dispose(bool disposing)
    {
        if (x0 == 0) goto B2;
        Rendering.PostPrcessV2.SekaiPostProcessPass.Dispose(/* … */);

    B2:
        TailCall(Unresolved);
    }

    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return;

    B5:
        if (w8 == 0) goto B4;
        if (x0 == 0) goto B4;
        Rendering.PostPrcessV2.SekaiPostProcessPass.Setup(/* … */);
        return;
    }

}
