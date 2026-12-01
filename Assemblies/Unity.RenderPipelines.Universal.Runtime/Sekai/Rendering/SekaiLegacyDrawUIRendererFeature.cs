// Sekai.Rendering.SekaiLegacyDrawUIRendererFeature
namespace Sekai.Rendering;

class SekaiLegacyDrawUIRendererFeature
{
    public SekaiLegacyDrawUIRendererFeature()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.LayerMask.op_Implicit(/* … */);
        UnityEngine.LayerMask.op_Implicit(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = UnityEngine.Rendering.RenderQueueRange.all;
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.Universal.ScriptableRendererFeature..ctor);
    }

    private void AddDefaultCameraPass(ScriptableRenderer renderer)
    {
        if (x1 == 0) goto B5;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B5:
        UnresolvedCall();
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B14;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B14:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        UnityEngine.Rendering.Universal.SekaiCameraExtensions.GetSekaiAdditionalCameraData(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x19 == 0) goto B13;
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);
        goto B12;

    B11:
        if (x19 == 0) goto B13;

    B12:
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B13:
        UnresolvedCall();
    }

    private void AddUICameraPass(ScriptableRenderer renderer)
    {
        if (x1 == 0) goto B2;
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B2:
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

    B2:
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (x22 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);

    B10:
        if (x24 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CallConstructor<UnityEngine.Rendering.Universal.ScriptableRenderPass>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<Rendering.SekaiDrawUIPass>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Rendering.SekaiUIBlurPass>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<Rendering.SekaiDrawUIPass>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<Rendering.SekaiCopyPass>(/* … */);
        TailCall(Unresolved);
    }

    protected override void Dispose(bool disposing)
    {
        UnityEngine.Rendering.Universal.ScriptableRendererFeature.Dispose(/* … */);
        if (x19 == 0) goto B4;
        if (x8 == 0) goto B3;
        Rendering.SekaiUIBuffer.Dispose(/* … */);

    B3:
        TailCall(Unresolved);

    B4:
        return;
    }

    private void SetupDefaultCameraPass(SekaiRenderer sekaiRenderer, in RTHandle cameraColorRTHandle, in RTHandle cameraDepthRTHandle)
    {
        if (x1 == 0) goto B7;
        if (x9 == 0) goto B7;
        if (x12 == 0) goto B7;
        if (x0 == 0) goto B7;
        if (x11 == 0) goto B7;
        if (x8 == 0) goto B7;
        Rendering.SekaiDrawUIPass.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B10;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        goto B21;

    B6:

    B21:
        System.String.Concat(/* … */);
        if (w9 == 0) goto B23;
        TailCall(UnityEngine.Debug.LogWarning);

    B23:
        UnresolvedCall();
        TailCall(UnityEngine.Debug.LogWarning);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        UnityEngine.Rendering.Universal.SekaiCameraExtensions.GetSekaiAdditionalCameraData(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraColorTargetHandle;
        // cmp w22, #1
        if (ArmCondition.NE) goto B18;
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraDepthTargetHandle;
        TailCall(Sekai.Rendering.SekaiLegacyDrawUIRendererFeature.SetupUICameraPass);

    B17:
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraColorTargetHandle;
        goto B19;

    B18:

    B19:
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraDepthTargetHandle;
        Rendering.SekaiLegacyDrawUIRendererFeature.SetupDefaultCameraPass(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private void SetupUICameraPass(SekaiRenderer seskaiRenderer, RTHandle cameraColorTargetHandle, RTHandle cameraDepthTargetHandle)
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x24 == 0) goto B30;
        if (x8 == 0) goto B30;
        UnresolvedCall();
        if (x23 == 0) goto B30;
        if (x20 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RenderTexture.descriptor;
        if (x19 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RenderTexture.descriptor;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        Rendering.SekaiUIBuffer.TryGetRTHandle(/* … */);

    B11:
        if (x23 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B30;
        if (x23 == 0) goto B30;
        UnityEngine.LayerMask.op_Implicit(/* … */);
        if (x8 == 0) goto B30;
        UnityEngine.LayerMask.op_Implicit(/* … */);
        UnityEngine.LayerMask.op_Implicit(/* … */);
        if (x8 == 0) goto B30;
        if (x9 == 0) goto B30;
        Rendering.SekaiDrawUIPass.Setup(/* … */);
        if (x23 == 0) goto B26;
        if (x9 == 0) goto B30;
        if (x24 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B30;
        if (x23 == 0) goto B30;
        UnityEngine.LayerMask.op_Implicit(/* … */);
        if (x8 == 0) goto B30;
        UnityEngine.LayerMask.op_Implicit(/* … */);
        UnityEngine.LayerMask.op_Implicit(/* … */);
        if (x8 == 0) goto B30;
        if (x9 == 0) goto B30;
        Rendering.SekaiDrawUIPass.Setup(/* … */);
        goto B29;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Debug.LogError(/* … */);

    B29:
        return;

    B30:
        UnresolvedCall();
    }

}
