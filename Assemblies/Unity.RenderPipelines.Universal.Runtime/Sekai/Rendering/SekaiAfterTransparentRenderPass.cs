// Sekai.Rendering.SekaiAfterTransparentRenderPass
namespace Sekai.Rendering;

class SekaiAfterTransparentRenderPass
{
    public SekaiAfterTransparentRenderPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<UnityEngine.Rendering.Universal.ScriptableRenderPass>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        TailCall(Unresolved);
    }

    public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
    {
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B5;
        if (w10 == 0) goto B6;
        UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureTarget(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.IsExistInstance;
        if (w0 == 0) goto B16;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        Rendering.LensFlareManager.UpdateFlareElements(/* … */);
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        Rendering.LensFlareManager.ComputeFlareOcclusion(/* … */);
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        Rendering.LensFlareManager.DrawFlares(/* … */);
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (x19 == 0) goto B17;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B21;

    B19:
        UnresolvedCall();
        goto B21;

    B20:
        UnresolvedCall();

    B21:
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsAvailableLensFlare()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Rendering.LensFlareManager.IsAvailable(/* … */);
        if (w0 == 0) goto B6;

    B3:
        TailCall(Sekai.Rendering.Utility.System.SingletonMonoBehaviour<object>.get_IsExistInstance);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Rendering.LensFlareManager.IsAvailable(/* … */);
        if (w0 != 0) goto B3;

    B6:
        return Result();
    }

    public void Setup(SekaiBuffer buffer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B7;
        UnresolvedCall();
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.IsExistInstance;
        if (w0 == 0) goto B7;
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Unresolved);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

}
