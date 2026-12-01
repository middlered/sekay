// Sekai.Rendering.SekaiAfterTransparentRendererFeature
namespace Sekai.Rendering;

class SekaiAfterTransparentRendererFeature
{
    public SekaiAfterTransparentRendererFeature()
    {
        TailCall(UnityEngine.Rendering.Universal.ScriptableRendererFeature..ctor);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B10;

    B4:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        _ = Rendering.EffectDistortionManager.Instance;
        if (x0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B9:
        return;

    B10:
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B17;

    B14:
        Rendering.LensFlareManager.IsAvailable(/* … */);
        if (w0 == 0) goto B4;
        goto B18;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B17:
        UnresolvedCall();
        Rendering.LensFlareManager.IsAvailable(/* … */);
        if (w0 == 0) goto B4;

    B18:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.IsExistInstance;
        if (w0 == 0) goto B4;
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);
        goto B4;

    B20:
        UnresolvedCall();
    }

    public override void Create()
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
        CallConstructor<Rendering.SekaiAfterTransparentRenderPass>(/* … */);
        UnresolvedCall();
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(UnityEngine.Debug.LogWarning);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B8:
        UnresolvedCall();
        CallConstructor<Rendering.DistortedUvBufferPass>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Rendering.ApplyDistortionPass>(/* … */);
        TailCall(Unresolved);
    }

    protected override void Dispose(bool disposing)
    {
        UnityEngine.Rendering.Universal.ScriptableRendererFeature.Dispose(/* … */);
        if (x0 == 0) goto B2;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.Rendering.ApplyDistortionPass.Dispose);

    B6:
        return;
    }

    private void SetupRenderPass<T>(T renderer)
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
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Rendering.SekaiAfterTransparentRenderPass.Setup);

    B8:
        UnresolvedCall();
    }

    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x21 == 0) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B7:
        return;

    B8:
        Rendering.SekaiAfterTransparentRendererFeature.SetupRenderPass<object>(/* … */);
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B10:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B7;
        // cmp w8, #0x10
        if (ArmCondition.EQ) goto B7;
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_colorFormat(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x8 == 0) goto B17;
        UnresolvedCall();
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        UnityEngine.RenderTextureDescriptor.set_colorFormat(/* … */);
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x0 == 0) goto B17;
        Rendering.ApplyDistortionPass.Setup(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

}
