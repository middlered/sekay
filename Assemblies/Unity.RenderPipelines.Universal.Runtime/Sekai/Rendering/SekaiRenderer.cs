// Sekai.Rendering.SekaiRenderer
namespace Sekai.Rendering;

class SekaiRenderer
{
    static SekaiRenderer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        CallConstructor<UnityEngine.Rendering.ShaderTagId>(/* … */);
        if (x19 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public SekaiRenderer(SekaiRendererData data)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<UnityEngine.Rendering.Universal.ScriptableRenderer>(/* … */);
        UnityEngine.Rendering.Universal.PlatformAutoDetect.Initialize(/* … */);
        if (x20 == 0) goto B71;
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B71;
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B71;
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B71;
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B71;
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B71;
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B71;
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Rendering.StencilState.defaultValue;
        if (x8 == 0) goto B71;
        UnityEngine.Rendering.StencilState.set_enabled(/* … */);
        if (x8 == 0) goto B71;
        UnityEngine.Rendering.StencilState.SetCompareFunction(/* … */);
        if (x8 == 0) goto B71;
        UnityEngine.Rendering.StencilState.SetPassOperation(/* … */);
        if (x8 == 0) goto B71;
        UnityEngine.Rendering.StencilState.SetFailOperation(/* … */);
        if (x8 == 0) goto B71;
        UnityEngine.Rendering.StencilState.SetZFailOperation(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        CallConstructor<Rendering.SekaiBuffer>(/* … */);

    B22:
        UnresolvedCall();
        if (w8 == 0) goto B25;
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
        if (x0 != 0) goto B74;
        goto B36;

    B25:
        UnresolvedCall();
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
        if (x0 == 0) goto B36;

    B74:
        // cmp w8, #1
        if (ArmCondition.NE) goto B36;
        UnityEngine.Rendering.Universal.LightCookieManager.Settings.Create(/* … */);
        if (w8 == 0) goto B31;
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
        if (w8 == 0) goto B32;

    B29:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B33;
        goto B35;

    B31:
        UnresolvedCall();
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
        if (w8 != 0) goto B29;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B35;

    B33:
        if (x23 == 0) goto B71;
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset.additionalLightsCookieFormat;
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset.additionalLightsCookieResolution;

    B35:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Universal.LightCookieManager>(/* … */);
        UnresolvedCall();

    B36:
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        // cmp w8, #2
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Universal.Internal.ForwardLights>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        _ = UnityEngine.SystemInfo.graphicsDeviceType;
        // cmp w0, #8
        goto B40;

    B21:

    B40:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Universal.XROcclusionMeshPass>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Universal.Internal.CopyDepthPass>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        _ = UnityEngine.Rendering.RenderQueueRange.opaque;
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Universal.Internal.DepthOnlyPass>(/* … */);
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Universal.Internal.CopyDepthPass>(/* … */);
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        _ = UnityEngine.Rendering.RenderQueueRange.opaque;
        if (x8 == 0) goto B71;
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Universal.Internal.DrawObjectsWithRenderingLayersPass>(/* … */);
        UnresolvedCall();
        // cmp w25, #1
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnityEngine.Rendering.Universal.RenderingUtils.MultisampleDepthResolveSupported(/* … */);
        UnresolvedCall();
        // cmp w25, #1
        CallConstructor<UnityEngine.Rendering.Universal.Internal.CopyDepthPass>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Universal.DrawSkyboxPass>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Universal.InvokeOnRenderObjectCallbackPass>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Universal.DrawScreenSpaceUIPass>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Universal.DrawScreenSpaceUIPass>(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.Universal.PostProcessParams.Create(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B53;
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
        if (w8 == 0) goto B54;

    B51:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B55;
        goto B59;

    B53:
        UnresolvedCall();
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
        if (w8 != 0) goto B51;

    B54:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B59;

    B55:
        if (x21 == 0) goto B71;
        if (w9 != 0) goto B79;
        UnresolvedCall();

    B79:
        UnityEngine.Rendering.Universal.UniversalRenderPipeline.MakeRenderTextureGraphicsFormat(/* … */);

    B59:
        CallConstructor<UnityEngine.Rendering.Universal.PostProcessPasses>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Universal.CapturePass>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Universal.Internal.FinalBlitPass>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();

    B61:
        CallConstructor<System.Object>(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.Universal.ScriptableRenderer.RenderingFeatures>(/* … */);
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B68;
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        if (x8 == 0) goto B71;
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();

    B68:
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        UnityEngine.Rendering.LensFlareCommonSRP.Initialize(/* … */);
        UnityEngine.Rendering.GraphicsSettings.HasShaderDefine(/* … */);
        return Result();

    B71:
        UnresolvedCall();
    }

    private bool CanCopyDepth(ref CameraData cameraData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.SystemInfo.copyTextureSupport;
        if (w8 == 0) goto B6;
        UnityEngine.Rendering.Universal.RenderingUtils.SupportsRenderTextureFormat(/* … */);
        // cmp w21, #2
        if (ArmCondition.GE) goto B7;

    B4:
        _ = UnityEngine.SystemInfo.graphicsDeviceType;
        // cmp w0, #8
        if (ArmCondition.EQ) goto B8;

    B5:
        _ = UnityEngine.SystemInfo.graphicsDeviceType;
        // cmp w0, #0xb
        goto B10;

    B6:
        UnresolvedCall();
        UnityEngine.Rendering.Universal.RenderingUtils.SupportsRenderTextureFormat(/* … */);
        // cmp w21, #2
        if (ArmCondition.LT) goto B4;

    B7:
        _ = UnityEngine.SystemInfo.supportsMultisampledTextures;
        // cmp w0, #0
        _ = UnityEngine.SystemInfo.graphicsDeviceType;
        // cmp w0, #8
        if (ArmCondition.NE) goto B5;

    B8:

    B10:
        // cmp w21, #2
        // cmp w19, #0
        // cmp w22, #0
        // cmp w9, #0
        return Result();
    }

    private void CreateCameraRenderTarget(ScriptableRenderContext context, ref RenderTextureDescriptor descriptor, bool primedDepth, CommandBuffer cmd, ref CameraData cameraData)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if (x23 == 0) goto B50;
        if (x8 == 0) goto B8;
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        UnityEngine.Rendering.RenderTargetIdentifier.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (x23 == 0) goto B63;

    B8:
        Rendering.SekaiRenderTargetBufferSystem.ReAllocate(/* … */);
        UnresolvedCall();
        UnityEngine.Rendering.Universal.ScriptableRenderer.ConfigureCameraColorTarget(/* … */);
        if (x8 == 0) goto B52;
        if (x19 == 0) goto B53;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (x8 == 0) goto B54;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);

    B12:
        if (x8 == 0) goto B14;
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        UnityEngine.Rendering.RenderTargetIdentifier.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;

    B14:
        UnityEngine.RenderTextureDescriptor.set_useMipMap(/* … */);
        UnityEngine.RenderTextureDescriptor.set_autoGenerateMips(/* … */);
        UnityEngine.RenderTextureDescriptor.set_bindMS(/* … */);
        // cmp w8, #2
        if (ArmCondition.LT) goto B29;
        _ = UnityEngine.SystemInfo.supportsMultisampledTextures;
        if (w0 == 0) goto B29;
        Rendering.SekaiRenderer.CanCopyDepth(/* … */);
        if (w0 == 0) goto B23;
        // cmp w9, #1
        // cmp w9, #2
        if (w9 == 0) goto B101;
        // cmp w10, #0
        // cmp w11, #0x10
        if (ArmCondition.NE) goto B102;
        goto B23;

    B101:
        // cmp w10, #0
        // cmp w11, #0x10
        if (ArmCondition.EQ) goto B23;

    B102:
        if (w8 == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.Rendering.Universal.RenderingUtils.MultisampleDepthResolveSupported(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        // cmp w8, #1
        goto B28;

    B27:

    B28:
        UnityEngine.RenderTextureDescriptor.set_bindMS(/* … */);

    B29:
        _ = UnityEngine.SystemInfo.graphicsDeviceType;
        // cmp w0, #8
        if (ArmCondition.EQ) goto B31;
        _ = UnityEngine.SystemInfo.graphicsDeviceType;
        // cmp w0, #0xb
        if (ArmCondition.NE) goto B32;

    B31:
        UnityEngine.RenderTextureDescriptor.set_bindMS(/* … */);

    B32:
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        if (x0 == 0) goto B55;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (x0 == 0) goto B59;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B60;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B62;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x8 == 0) goto B57;
        if (x19 == 0) goto B58;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);

    B45:
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B46:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (x19 == 0) goto B51;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        return;

    B50:
        UnresolvedCall();
        goto B64;

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        goto B64;

    B53:
        UnresolvedCall();
        goto B64;

    B54:
        UnresolvedCall();
        goto B64;

    B55:
        UnresolvedCall();
        goto B64;

    B56:
        UnresolvedCall();
        goto B64;

    B57:
        UnresolvedCall();
        goto B64;

    B58:
        UnresolvedCall();
        goto B64;

    B59:
        UnresolvedCall();
        goto B64;

    B60:
        UnresolvedCall();
        goto B64;

    B61:
        UnresolvedCall();
        goto B64;

    B62:
        UnresolvedCall();
        goto B64;

    B63:
        UnresolvedCall();

    B64:
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;

    B94:
        // cmp w1, #1
        if (ArmCondition.NE) goto B97;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x20 == 0) goto B46;
        UnresolvedCall();

    B97:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void Dispose(bool disposing)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        UnityEngine.Rendering.Universal.Internal.ForwardLights.Cleanup(/* … */);
        UnityEngine.Rendering.Universal.PostProcessPasses.Dispose(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Rendering.Universal.Internal.FinalBlitPass.Dispose(/* … */);

    B5:
        if (x0 == 0) goto B7;
        UnityEngine.Rendering.Universal.DrawScreenSpaceUIPass.Dispose(/* … */);

    B7:
        if (x0 == 0) goto B9;
        UnityEngine.Rendering.Universal.DrawScreenSpaceUIPass.Dispose(/* … */);

    B9:
        if (x0 == 0) goto B11;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B11:
        if (x21 == 0) goto B18;
        if (x8 == 0) goto B18;

    B14:
        // cmp x22, x9
        if (ArmCondition.GE) goto B18;
        if (x0 == 0) goto B17;
        UnityEngine.Rendering.RTHandle.Release(/* … */);
        if (x8 != 0) goto B14;

    B17:
        UnresolvedCall();

    B18:
        CallIndirect(x9);
        UnityEngine.Rendering.Universal.ScriptableRenderer.Dispose(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        UnityEngine.Rendering.CoreUtils.Destroy(/* … */);
        if (w8 == 0) goto B22;
        TailCall(UnityEngine.Rendering.LensFlareCommonSRP.Dispose);

    B22:
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.LensFlareCommonSRP.Dispose);
    }

    internal override void EnableSwapBufferMSAA(bool enable)
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.Rendering.SekaiRenderTargetBufferSystem.EnableMSAA);

    B5:
        UnresolvedCall();
    }

    public override void FinishRendering(CommandBuffer cmd)
    {
        if (x8 == 0) goto B2;
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    internal override RTHandle GetCameraColorBackBuffer(CommandBuffer cmd)
    {
        if (x19 == 0) goto B2;
        Rendering.SekaiRenderTargetBufferSystem.ReAllocate(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    internal override RTHandle GetCameraColorFrontBuffer(CommandBuffer cmd)
    {
        if (x19 == 0) goto B2;
        Rendering.SekaiRenderTargetBufferSystem.ReAllocate(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    private SekaiRenderer.RenderPassInputSummary GetRenderPassInputs(ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (x0 == 0) goto B15;
        goto B5;

    B16:
        // cmp w8, w19
        // cmp w11, #0
        // cmp w8, w9
        // cmp w10, #0
        // cmp w8, w9
        // cmp w10, #0
        if (x0 == 0) goto B15;

    B5:
        // cmp w22, w8
        if (ArmCondition.GE) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        // cmp w12, w11
        if (ArmCondition.LO) goto B16;
        // cmp x10, x9
        if (ArmCondition.NE) goto B16;
        goto B16;

    B10:
        UnityEngine.Rendering.Universal.CameraData.IsTemporalAAEnabled(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        goto B13;

    B18:
        if ((w28 & (1UL << 0)) == 0) goto B19;

    B13:

    B19:
        return Result();

    B15:
        UnresolvedCall();
    }

    private bool IsDepthPrimingEnabled(ref CameraData cameraData)
    {
        Rendering.SekaiRenderer.CanCopyDepth(/* … */);
        if (w0 == 0) goto B5;
        // cmp w9, #1
        // cmp w9, #2
        if (w10 == 0) goto B3;
        goto B8;

    B3:

    B8:
        // cmp w9, #0
        // cmp w11, #0x10

    B5:
        return Result();
    }

    private bool IsGLDevice()
    {
        _ = UnityEngine.SystemInfo.graphicsDeviceType;
        // cmp w0, #8
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        _ = UnityEngine.SystemInfo.graphicsDeviceType;
        // cmp w0, #0xb
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        _ = UnityEngine.SystemInfo.graphicsDeviceType;
        // cmp w0, #0x11
        return Result();
    }

    private bool IsGLESDevice()
    {
        _ = UnityEngine.SystemInfo.graphicsDeviceType;
        // cmp w0, #8
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        _ = UnityEngine.SystemInfo.graphicsDeviceType;
        // cmp w0, #0xb
        return Result();
    }

    private bool IsWebGL()
    {
        return Result();
    }

    private bool PlatformRequiresExplicitMsaaResolve()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = UnityEngine.SystemInfo.supportsMultisampleAutoResolve;
        if (w0 == 0) goto B8;
        if (w8 == 0) goto B7;
        _ = UnityEngine.Application.isMobilePlatform;
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        _ = UnityEngine.Application.isMobilePlatform;
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        _ = UnityEngine.SystemInfo.graphicsDeviceType;
        // cmp w0, #0x10
        return Result();
    }

    internal override void ReleaseRenderTargets()
    {
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B3;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B3:
        UnityEngine.Rendering.Universal.PostProcessPasses.ReleaseRenderTargets(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B5:
        if (x0 == 0) goto B7;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B7:
        if (x0 == 0) goto B9;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B9:
        if (x0 == 0) goto B11;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B11:
        if (x0 == 0) goto B13;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B13:
        if (x0 == 0) goto B15;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B15:
        if (x0 == 0) goto B17;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private bool RequiresIntermediateColorTexture(ref CameraData cameraData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B30;

    B4:
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B8:
        if (x0 == 0) goto B13;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B43;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B30;

    B13:
        _ = UnityEngine.Rendering.Universal.CameraData.isSceneViewCamera;
        // cmp w9, #0
        // cmp w25, #2
        // cmp w8, #2
        if (ArmCondition.GE) goto B32;

    B14:
        if (w8 != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnityEngine.Object.op_Inequality(/* … */);
        if (x0 == 0) goto B43;
        _ = UnityEngine.Experimental.Rendering.XRPass.enabled;
        if (w0 == 0) goto B46;
        if (x8 == 0) goto B43;
        // cmp w8, w25

    B46:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        _ = UnityEngine.Rendering.Universal.PostProcessPasses.isCreated;
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (w8 != 0) goto B48;

    B47:
        // cmp w8, #0
        if ((w8 & (1UL << 0)) != 0) goto B27;
        goto B31;

    B25:
        if (w8 == 0) goto B47;

    B48:
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B29:
        // cmp x26, #0
        if (w8 == 0) goto B39;

    B30:

    B31:
        return Result();

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = UnityEngine.SystemInfo.supportsMultisampleAutoResolve;
        if (w0 == 0) goto B41;
        if (w8 == 0) goto B40;
        _ = UnityEngine.Application.isMobilePlatform;
        if ((w0 & (1UL << 0)) != 0) goto B14;
        goto B41;

    B38:
        // cmp x26, #0
        if (w8 != 0) goto B30;

    B39:
        TailCall(UnityEngine.Rendering.Universal.CameraData.get_requireSrgbConversion);

    B40:
        UnresolvedCall();
        _ = UnityEngine.Application.isMobilePlatform;
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B41:
        _ = UnityEngine.SystemInfo.graphicsDeviceType;
        // cmp w0, #0x10
        if (w8 != 0) goto B16;
        goto B15;

    B43:
        UnresolvedCall();
    }

    public override void Setup(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        // Generated implementations: 2, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B518;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B518:
        if (x0 == 0) goto B505;
        UnityEngine.Rendering.Universal.Internal.ForwardLights.PreSetup(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Rendering.Universal.DebugHandler.IsActiveForCamera(/* … */);
        if (w0 == 0) goto B22;
        if (x0 == 0) goto B505;
        UnityEngine.Rendering.Universal.DebugHandler.WriteToDebugScreenTexture(/* … */);
        if (w0 == 0) goto B14;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Rendering.Universal.DebugHandler.ConfigureColorDescriptorForDebugScreen(/* … */);
        if (x0 == 0) goto B505;
        _ = UnityEngine.Rendering.Universal.DebugHandler.DebugScreenColorHandle;
        if (w9 != 0) goto B523;
        UnresolvedCall();

    B523:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        UnityEngine.Rendering.Universal.DebugHandler.ConfigureDepthDescriptorForDebugScreen(/* … */);
        if (x0 == 0) goto B505;
        _ = UnityEngine.Rendering.Universal.DebugHandler.DebugScreenDepthHandle;
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);

    B14:
        if (x0 == 0) goto B505;
        UnityEngine.Rendering.Universal.DebugHandler.HDRDebugViewIsActive(/* … */);
        if (w0 == 0) goto B22;
        if (x8 == 0) goto B505;
        if (x9 == 0) goto B505;
        if (x9 == 0) goto B505;
        if (x0 == 0) goto B505;
        UnityEngine.Rendering.Universal.HDRDebugViewPass.Setup(/* … */);
        if (x8 == 0) goto B505;
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);

    B22:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B524;

    B524:
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);
        _ = UnityEngine.Rendering.Universal.CameraData.isPreviewCamera;
        if (x8 == 0) goto B505;
        if (w8 == 0) goto B27;
        // cmp w8, #1
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B27:
        if (w8 == 0) goto B31;
        _ = UnityEngine.Application.isEditor;
        if (w0 == 0) goto B32;

    B29:
        goto B527;

    B30:
        goto B527;

    B31:
        UnresolvedCall();
        _ = UnityEngine.Application.isEditor;
        if (w0 != 0) goto B29;

    B32:

    B527:
        Rendering.SekaiRenderer.GetRenderPassInputs(/* … */);
        UnityEngine.Rendering.Universal.RenderingLayerUtils.RequireRenderingLayers(/* … */);
        _ = UnityEngine.SystemInfo.graphicsDeviceType;
        // cmp w0, #8
        if (ArmCondition.EQ) goto B46;
        _ = UnityEngine.SystemInfo.graphicsDeviceType;
        // cmp w0, #0xb
        if (ArmCondition.EQ) goto B46;
        _ = UnityEngine.SystemInfo.graphicsDeviceType;
        // cmp w0, #0x11
        // cmp w8, #1
        if (ArmCondition.NE) goto B46;
        // cmp w8, #1
        if (ArmCondition.NE) goto B99;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B99;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B99;

    B40:
        if (x0 == 0) goto B99;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B99;
        if (x8 == 0) goto B505;
        if ((w8 & (1UL << 0)) != 0) goto B99;
        // cmp w8, #1
        if (ArmCondition.NE) goto B99;
        goto B530;

    B46:

    B530:
        if (x0 == 0) goto B534;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.ResolveMixedLightingMode(/* … */);
        if (x8 == 0) goto B505;
        // cmp w9, #1
        // cmp w8, #1
        if (ArmCondition.NE) goto B534;
        if (x0 == 0) goto B505;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B52:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B62;
        if ((w9 & (1UL << 0)) != 0) goto B533;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B57;
        goto B58;

    B533:
        if ((w9 & (1UL << 0)) != 0) goto B58;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B506;
        // cmn w8, #0xb
        if (ArmCondition.LO) goto B52;
        if (x0 == 0) goto B508;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.DisableFramebufferFetchInput(/* … */);

    B62:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B534:
        if ((w8 & (1UL << 0)) == 0) goto B541;
        _ = UnityEngine.Rendering.Universal.PostProcessPasses.isCreated;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B542;

    B536:
        if ((w25 & (1UL << 0)) != 0) goto B543;

    B537:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B68;

    B75:
        _ = UnityEngine.Rendering.Universal.CameraData.isSceneViewCamera;
        if ((w0 & (1UL << 0)) != 0) goto B544;

    B538:
        _ = UnityEngine.Rendering.Universal.CameraData.isPreviewCamera;
        Rendering.SekaiRenderer.CanCopyDepth(/* … */);
        if (w0 != 0) goto B545;

    B539:
        if ((w8 & (1UL << 0)) != 0) goto B549;
        goto B548;

    B541:
        // cmp w8, #1
        if (ArmCondition.NE) goto B536;

    B542:
        _ = UnityEngine.Rendering.Universal.PostProcessPasses.isCreated;
        if ((w25 & (1UL << 0)) == 0) goto B537;

    B543:
        // cmp w8, #1
        if (ArmCondition.NE) goto B75;

    B68:
        _ = UnityEngine.Rendering.Universal.PostProcessPasses.isCreated;
        _ = UnityEngine.Rendering.Universal.CameraData.isSceneViewCamera;
        if ((w0 & (1UL << 0)) == 0) goto B538;

    B544:
        Rendering.SekaiRenderer.CanCopyDepth(/* … */);
        if (w0 == 0) goto B539;

    B545:
        // cmp w9, #1
        // cmp w9, #2
        if (w10 == 0) goto B79;
        goto B547;

    B79:

    B547:
        // cmp w9, #0
        // cmp w11, #0x10
        if ((w8 & (1UL << 0)) != 0) goto B549;

    B548:
        if ((w8 & (1UL << 0)) == 0) goto B551;

    B549:
        if (w8 == 0) goto B85;

    B550:
        Rendering.SekaiRenderer.CanCopyDepth(/* … */);
        // cmp w23, #2
        // cmp w22, #0
        goto B552;

    B551:
        // cmp w8, #2
        if (w8 != 0) goto B550;

    B85:

    B552:
        if (w23 == 0) goto B556;
        // cmp w8, #1
        if (ArmCondition.NE) goto B554;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B554;
        if (x0 == 0) goto B91;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B554;

    B91:
        if (x0 == 0) goto B554;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B554;
        if (x8 == 0) goto B505;
        if ((w8 & (1UL << 0)) == 0) goto B561;

    B554:
        if ((w22 & (1UL << 0)) == 0) goto B562;
        goto B557;

    B556:
        if ((w22 & (1UL << 0)) == 0) goto B562;

    B557:
        if (w10 == 0) goto B560;
        if (x10 == 0) goto B505;
        goto B564;

    B560:
        goto B565;

    B99:
        if (w8 == 0) goto B102;
        // cmp w8, #1
        if (ArmCondition.NE) goto B510;
        goto B530;

    B102:
        goto B530;

    B561:
        // cmp w26, #0
        // cmp w8, #1
        if ((w22 & (1UL << 0)) != 0) goto B557;

    B562:
        if (x10 == 0) goto B505;
        // cmp w11, #0x1f4
        // cmp w13, #1
        // tst w13, #1

    B564:

    B565:
        Rendering.SekaiRenderer.RequiresIntermediateColorTexture(/* … */);
        // cmp w8, #0
        // cmp w8, #0
        // cmp w8, #1
        if (ArmCondition.NE) goto B118;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B118;
        if (x0 == 0) goto B112;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B118;

    B112:
        if (x0 == 0) goto B118;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B118;
        if (x8 == 0) goto B505;
        if ((w8 & (1UL << 0)) != 0) goto B118;
        // cmp w8, #1
        if (ArmCondition.NE) goto B118;
        goto B568;

    B118:

    B568:
        if (x0 == 0) goto B505;
        _ = UnityEngine.Experimental.Rendering.XRPass.enabled;
        if (w8 != 0) goto B570;
        UnresolvedCall();

    B570:
        _ = UnityEngine.Rendering.RTHandles.rtHandleProperties;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B126;
        if (w8 != 0) goto B125;
        UnresolvedCall();

    B125:
        _ = UnityEngine.Rendering.RTHandles.rtHandleProperties;
        // fcmp s0, s1
        if (ArmCondition.EQ) goto B572;

    B126:

    B572:
        if (w8 != 0) goto B129;
        UnresolvedCall();

    B129:
        _ = UnityEngine.Rendering.RTHandles.rtHandleProperties;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B574;
        if (w8 != 0) goto B132;
        UnresolvedCall();

    B132:
        _ = UnityEngine.Rendering.RTHandles.rtHandleProperties;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B574;
        if ((w8 & (1UL << 0)) == 0) goto B575;
        goto B576;

    B574:
        if ((w8 & (1UL << 0)) != 0) goto B576;

    B575:
        // cmp w8, #1
        if (ArmCondition.NE) goto B577;

    B576:

    B577:
        UnityEngine.RenderTextureDescriptor.set_useMipMap(/* … */);
        UnityEngine.RenderTextureDescriptor.set_autoGenerateMips(/* … */);
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        if (x28 == 0) goto B505;
        if ((w8 & (1UL << 0)) != 0) goto B579;
        UnresolvedCall();

    B579:
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        // cmp w8, #2
        if (ArmCondition.LT) goto B580;
        Rendering.SekaiRenderTargetBufferSystem.EnableMSAA(/* … */);

    B580:
        if (w8 == 0) goto B583;
        if (x0 == 0) goto B505;
        UnityEngine.Component.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B505;
        _ = UnityEngine.Rendering.Universal.UniversalAdditionalCameraData.scriptableRenderer;
        if (x0 == 0) goto B505;
        // cmp x8, x1
        if (ArmCondition.NE) goto B507;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B153;
        if (x8 == 0) goto B505;
        if (x0 == 0) goto B152;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B152:
        UnresolvedCall();

    B153:
        if (x8 == 0) goto B505;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B176;
        goto B505;

    B583:
        if (x0 == 0) goto B505;
        _ = UnityEngine.Camera.sceneViewFilterMode;
        // cmp w21, #0
        // ccmp w0, #1, #4, ne
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        if (x0 == 0) goto B505;
        _ = UnityEngine.Experimental.Rendering.XRPass.enabled;
        if (w0 == 0) goto B159;
        if (x8 == 0) goto B505;

    B159:
        if (x8 == 0) goto B169;
        UnityEngine.Rendering.RenderTargetIdentifier.op_Inequality(/* … */);
        if (w0 == 0) goto B588;
        UnityEngine.Rendering.RTHandleStaticHelpers.SetRTHandleUserManagedWrapper(/* … */);
        if ((w22 & (1UL << 0)) != 0) goto B589;
        goto B591;

    B588:
        if ((w22 & (1UL << 0)) == 0) goto B591;

    B589:
        if (w23 != 0) goto B173;
        goto B175;

    B169:
        if (w8 != 0) goto B590;
        UnresolvedCall();

    B590:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        UnresolvedCall();
        if ((w22 & (1UL << 0)) != 0) goto B589;

    B591:
        Rendering.SekaiRenderer.CreateCameraRenderTarget(/* … */);
        if (w23 == 0) goto B175;

    B173:
        if (x8 == 0) goto B505;

    B175:
        UnresolvedCall();
        // cmp w21, #0
        UnresolvedCall();
        if (x8 == 0) goto B505;

    B176:
        // cmp w8, #0
        if ((w8 & (1UL << 0)) != 0) goto B179;
        if (x8 == 0) goto B505;
        UnityEngine.Rendering.Universal.ScriptableRenderer.ConfigureCameraColorTarget(/* … */);

    B179:
        UnityEngine.Rendering.Universal.ScriptableRenderer.ConfigureCameraTarget(/* … */);
        if (w8 == 0) goto B593;
        if (x26 == 0) goto B184;

    B181:
        if (x24 != 0) goto B595;
        goto B505;

    B593:
        UnresolvedCall();
        if (x26 != 0) goto B181;

    B184:
        if (w9 != 0) goto B417;
        UnresolvedCall();

    B417:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B505;

    B595:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (w22 == 0) goto B598;
        if (x0 != 0) goto B602;
        goto B199;

    B598:
        if (w8 == 0) goto B601;
        if (x0 != 0) goto B602;
        goto B199;

    B601:
        if (x0 == 0) goto B199;

    B602:
        UnityEngine.Rendering.Universal.DebugHandler.IsActiveForCamera(/* … */);
        if (w0 == 0) goto B199;
        if (x0 == 0) goto B505;
        UnityEngine.Rendering.Universal.DebugHandler.TryGetFullscreenDebugMode(/* … */);
        if (x0 == 0) goto B505;
        // cmp w8, #1
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsLightingActive;
        if ((w8 & (1UL << 0)) == 0) goto B389;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B195;
        goto B199;

    B389:
        // cmp w8, #1
        if (ArmCondition.NE) goto B199;

    B195:
        if (x0 == 0) goto B505;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsRenderPassSupported;

    B199:
        if (x8 == 0) goto B505;
        // cmp w8, #1
        if (ArmCondition.NE) goto B210;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B210;
        if (x0 == 0) goto B204;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B210;

    B204:
        if (x0 == 0) goto B210;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B210;
        if (x8 == 0) goto B505;
        if ((w8 & (1UL << 0)) != 0) goto B210;
        // cmp w8, #1
        if (ArmCondition.NE) goto B210;
        goto B143;

    B210:

    B143:
        if (w8 == 0) goto B234;
        if ((w22 & (1UL << 0)) == 0) goto B222;
        // cmp w8, #1
        if (ArmCondition.NE) goto B226;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B226;
        if (x0 == 0) goto B217;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B226;

    B217:
        if (x0 == 0) goto B226;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B226;
        if (x8 == 0) goto B505;
        if ((w8 & (1UL << 0)) != 0) goto B226;
        // cmp w8, #1
        if (ArmCondition.NE) goto B226;

    B222:
        if (w8 == 0) goto B225;
        UnityEngine.Rendering.Universal.RenderingUtils.SupportsGraphicsFormat(/* … */);
        if (w0 == 0) goto B226;

    B224:
        goto B227;

    B225:
        UnresolvedCall();
        UnityEngine.Rendering.Universal.RenderingUtils.SupportsGraphicsFormat(/* … */);
        if (w0 != 0) goto B224;

    B226:

    B227:
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        if (w8 != 0) goto B229;
        UnresolvedCall();

    B229:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x8 == 0) goto B505;
        if (x23 == 0) goto B505;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (w8 != 0) goto B233;
        UnresolvedCall();

    B233:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);

    B234:
        if ((w9 & (1UL << 0)) == 0) goto B264;

    B235:
        // cmp w8, #1
        if (ArmCondition.NE) goto B615;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B615;
        if (x0 == 0) goto B239;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B615;

    B239:
        if (x0 == 0) goto B615;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B615;
        if (x0 == 0) goto B505;
        if ((w8 & (1UL << 0)) != 0) goto B615;
        // cmp w8, #1
        if (ArmCondition.NE) goto B615;
        _ = UnityEngine.Rendering.Universal.Internal.DeferredLights.UseRenderingLayers;
        if (w0 == 0) goto B615;
        if (x0 == 0) goto B505;
        _ = UnityEngine.Rendering.Universal.Internal.DeferredLights.GBufferRenderingLayers;
        if (x22 == 0) goto B505;
        // cmp w0, w8
        if (ArmCondition.HS) goto B511;
        if (x8 == 0) goto B505;

    B615:
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B252;

    B252:
        // cmp w8, #1
        if (ArmCondition.NE) goto B275;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B275;
        if (x0 == 0) goto B256;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B275;

    B256:
        if (x0 == 0) goto B275;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B275;
        if (x0 == 0) goto B505;
        if ((w8 & (1UL << 0)) != 0) goto B275;
        // cmp w8, #1
        if (ArmCondition.NE) goto B275;
        _ = UnityEngine.Rendering.Universal.Internal.DeferredLights.UseRenderingLayers;
        if (w0 == 0) goto B275;
        if (x8 == 0) goto B505;
        _ = UnityEngine.Rendering.Universal.Internal.DeferredLights.GBufferRenderingLayers;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.GetGBufferFormat(/* … */);
        goto B276;

    B264:
        // cmp w8, #1
        if (ArmCondition.NE) goto B623;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B623;
        if (x0 == 0) goto B268;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B623;

    B268:
        if (x0 == 0) goto B623;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B623;
        if (x0 == 0) goto B505;
        if ((w8 & (1UL << 0)) != 0) goto B623;
        // cmp w8, #1
        if (ArmCondition.NE) goto B623;
        _ = UnityEngine.Rendering.Universal.Internal.DeferredLights.UseRenderingLayers;
        if (w0 == 0) goto B623;
        goto B235;

    B275:
        UnityEngine.Rendering.Universal.RenderingLayerUtils.GetFormat(/* … */);

    B276:
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B288;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B288;
        if (x0 == 0) goto B280;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B288;

    B280:
        if (x0 == 0) goto B288;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B288;
        if (x0 == 0) goto B505;
        if ((w8 & (1UL << 0)) != 0) goto B288;
        // cmp w8, #1
        if (ArmCondition.NE) goto B288;
        _ = UnityEngine.Rendering.Universal.Internal.DeferredLights.UseRenderingLayers;
        if (w0 == 0) goto B288;
        if (x27 == 0) goto B505;
        _ = UnityEngine.Rendering.Universal.Internal.DeferredLights.GBufferRenderingLayers;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.ReAllocateGBufferIfNeeded(/* … */);
        goto B291;

    B288:
        if (w8 != 0) goto B290;
        UnresolvedCall();

    B290:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);

    B291:
        if (x8 == 0) goto B505;
        if (x23 == 0) goto B505;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        UnityEngine.Rendering.Universal.RenderingLayerUtils.SetupProperties(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B622;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B622;
        if (x0 == 0) goto B297;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B622;

    B297:
        if (x0 == 0) goto B622;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B622;
        if (x8 == 0) goto B505;
        if ((w8 & (1UL << 0)) != 0) goto B622;
        // cmp w8, #1
        if (ArmCondition.NE) goto B622;
        if (x8 == 0) goto B505;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);

    B622:
        if (w8 != 0) goto B306;
        UnresolvedCall();

    B306:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);

    B623:
        if ((w8 & (1UL << 0)) == 0) goto B363;
        // cmp w8, #1
        if (ArmCondition.NE) goto B627;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B627;
        if (x0 == 0) goto B312;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B627;

    B312:
        if (x0 == 0) goto B627;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B627;
        if (x0 == 0) goto B505;
        if ((w8 & (1UL << 0)) != 0) goto B627;
        // cmp w8, #1
        if (ArmCondition.NE) goto B627;
        _ = UnityEngine.Rendering.Universal.Internal.DeferredLights.GBufferNormalSmoothnessIndex;
        if (x22 == 0) goto B505;
        // cmp w0, w8
        if (ArmCondition.HS) goto B511;
        if (x8 == 0) goto B505;

    B627:
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        // cmp w8, #0
        // cmp w8, #1
        if (ArmCondition.NE) goto B331;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B331;
        if (x0 == 0) goto B325;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B331;

    B325:
        if (x0 == 0) goto B331;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B331;
        if (x24 == 0) goto B505;
        if ((w8 & (1UL << 0)) != 0) goto B331;
        // cmp w8, #1
        if (ArmCondition.NE) goto B331;
        _ = UnityEngine.Rendering.Universal.Internal.DeferredLights.GBufferNormalSmoothnessIndex;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.GetGBufferFormat(/* … */);
        goto B334;

    B331:
        if (w8 != 0) goto B333;
        UnresolvedCall();

    B333:
        UnityEngine.Rendering.Universal.Internal.DepthNormalOnlyPass.GetGraphicsFormat(/* … */);

    B334:
        UnityEngine.RenderTextureDescriptor.set_graphicsFormat(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B344;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B344;
        if (x0 == 0) goto B338;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B344;

    B338:
        if (x0 == 0) goto B344;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B344;
        if (x24 == 0) goto B505;
        if ((w8 & (1UL << 0)) != 0) goto B344;
        // cmp w8, #1
        if (ArmCondition.NE) goto B344;
        _ = UnityEngine.Rendering.Universal.Internal.DeferredLights.GBufferNormalSmoothnessIndex;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.ReAllocateGBufferIfNeeded(/* … */);
        goto B347;

    B344:
        if (w8 != 0) goto B346;
        UnresolvedCall();

    B346:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);

    B347:
        if (x8 == 0) goto B505;
        if (x23 == 0) goto B505;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B360;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B360;
        if (x0 == 0) goto B353;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B360;

    B353:
        if (x0 == 0) goto B360;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B360;
        if (x8 == 0) goto B505;
        if ((w8 & (1UL << 0)) != 0) goto B360;
        // cmp w8, #1
        if (ArmCondition.NE) goto B360;
        if (x8 == 0) goto B505;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);

    B360:
        if (w8 != 0) goto B636;
        UnresolvedCall();

    B636:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);

    B363:
        if ((w8 & (1UL << 0)) != 0) goto B638;
        // cmp w8, #1
        if (ArmCondition.NE) goto B373;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B373;
        if (x0 == 0) goto B368;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B373;

    B368:
        if (x0 == 0) goto B373;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B373;
        if (x8 == 0) goto B505;
        if ((w8 & (1UL << 0)) != 0) goto B373;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B638;

    B373:
        if (x0 == 0) goto B505;
        UnityEngine.Rendering.Universal.Internal.DepthOnlyPass.Setup(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);

    B638:
        // cmp w8, #1
        if (ArmCondition.NE) goto B378;
        if (x0 == 0) goto B505;
        UnityEngine.Rendering.Universal.Internal.CopyDepthPass.Setup(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);

    B378:
        if (w8 == 0) goto B384;
        if (x0 == 0) goto B505;
        UnityEngine.Rendering.Universal.Internal.ColorGradingLutPass.ConfigureDescriptor(/* … */);
        if (w8 != 0) goto B641;
        UnresolvedCall();

    B641:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if (x0 == 0) goto B505;
        UnityEngine.Rendering.Universal.Internal.ColorGradingLutPass.Setup(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);

    B384:
        if (x0 == 0) goto B505;
        _ = UnityEngine.Experimental.Rendering.XRPass.hasValidOcclusionMesh;
        if (w0 == 0) goto B387;
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);

    B387:
        if (x0 == 0) goto B642;
        Rendering.SekaiBuffer.Setup(/* … */);

    B642:
        // cmp w8, #1
        if (ArmCondition.NE) goto B398;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B398;
        if (x0 == 0) goto B393;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B398;

    B393:
        if (x0 == 0) goto B398;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B398;
        if (x8 == 0) goto B505;
        if ((w8 & (1UL << 0)) != 0) goto B398;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B648;

    B398:
        if (x0 == 0) goto B505;
        _ = UnityEngine.Experimental.Rendering.XRPass.enabled;
        if (w0 == 0) goto B26;
        if (x8 == 0) goto B505;

    B26:
        // cmp w8, #1
        // cmp w8, #1
        if (ArmCondition.NE) goto B407;
        if (w8 == 0) goto B405;
        UnityEngine.Rendering.Universal.RenderingUtils.MultisampleDepthResolveSupported(/* … */);
        if (w0 != 0) goto B406;
        goto B407;

    B405:
        UnresolvedCall();
        UnityEngine.Rendering.Universal.RenderingUtils.MultisampleDepthResolveSupported(/* … */);
        if (w0 == 0) goto B407;

    B406:
        if (x8 == 0) goto B505;

    B407:
        if (w8 == 0) goto B410;
        if (x0 == 0) goto B505;
        UnityEngine.Rendering.Universal.Internal.DrawObjectsWithRenderingLayersPass.Setup(/* … */);

    B410:
        if (w8 == 0) goto B646;
        if (x24 == 0) goto B415;

    B645:
        if (x23 != 0) goto B418;
        goto B505;

    B646:
        UnresolvedCall();
        if (x24 != 0) goto B645;

    B415:
        if (w9 != 0) goto B647;
        UnresolvedCall();

    B647:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B505;

    B418:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);

    B648:
        if (x23 == 0) goto B505;
        _ = UnityEngine.Camera.clearFlags;
        // cmp w0, #1
        if (ArmCondition.NE) goto B656;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B656;
        _ = UnityEngine.RenderSettings.skybox;
        if (w9 == 0) goto B652;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B426;
        goto B431;

    B652:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B431;

    B426:
        UnityEngine.Component.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B656;
        if (x0 == 0) goto B505;
        _ = UnityEngine.Skybox.material;
        if (w9 != 0) goto B655;
        UnresolvedCall();

    B655:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B656;

    B431:
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);

    B656:
        if ((w26 & (1UL << 0)) == 0) goto B659;
        // cmp w8, #1
        if (ArmCondition.NE) goto B444;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B444;
        if (x0 == 0) goto B437;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B444;

    B437:
        if (x0 == 0) goto B444;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B444;
        if (x8 == 0) goto B505;
        if ((w8 & (1UL << 0)) != 0) goto B444;
        // cmp w8, #1
        if (ArmCondition.NE) goto B444;
        // cmp w8, #1
        if (ArmCondition.NE) goto B444;
        if ((w8 & (1UL << 0)) == 0) goto B660;

    B444:
        if (x0 == 0) goto B505;
        UnityEngine.Rendering.Universal.Internal.CopyDepthPass.Setup(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);
        goto B660;

    B659:
        // cmp w8, #0
        if ((w8 & (1UL << 0)) != 0) goto B660;
        _ = UnityEngine.SystemInfo.usesReversedZBuffer;
        if ((w0 & (1UL << 0)) == 0) goto B449;
        _ = UnityEngine.Texture2D.blackTexture;
        goto B450;

    B449:
        _ = UnityEngine.Texture2D.whiteTexture;

    B450:
        UnityEngine.Shader.SetGlobalTexture(/* … */);

    B660:
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);
        _ = UnityEngine.Rendering.Universal.CameraData.rendersOverlayUI;
        _ = UnityEngine.Rendering.Universal.CameraData.isHDROutputActive;
        if (w21 == 0) goto B662;
        if (w22 == 0) goto B662;
        if (x0 == 0) goto B505;
        UnityEngine.Rendering.Universal.DrawScreenSpaceUIPass.Setup(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);

    B662:
        // cmp x8, #0
        // tst w8, w9
        if (ArmCondition.EQ) goto B669;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B663;
        // cmp w8, #1
        if (ArmCondition.NE) goto B461;
        if (w8 == 0) goto B461;

    B663:
        if ((w26 & (1UL << 0)) != 0) goto B670;

    B664:
        // cmp x8, #0
        if (x0 == 0) goto B671;

    B665:
        UnityEngine.Rendering.Universal.DebugHandler.HDRDebugViewIsActive(/* … */);
        if ((w25 & (1UL << 0)) == 0) goto B672;

    B666:
        if ((w8 & (1UL << 0)) == 0) goto B504;
        Rendering.SekaiRenderer.SetupFinalPassDebug(/* … */);
        if (w23 != 0) goto B478;
        goto B480;

    B461:
        UnityEngine.Rendering.Universal.CameraData.IsTemporalAAEnabled(/* … */);
        if (w0 == 0) goto B669;
        // fcmp s0, #0.0
        if ((w26 & (1UL << 0)) != 0) goto B670;
        goto B664;

    B669:
        if ((w26 & (1UL << 0)) == 0) goto B664;

    B670:
        if (x0 != 0) goto B665;

    B671:
        if ((w25 & (1UL << 0)) != 0) goto B666;

    B672:
        _ = UnityEngine.RenderTextureDescriptor.graphicsFormat;
        if (w8 != 0) goto B673;
        UnresolvedCall();

    B673:
        UnityEngine.Rendering.Universal.PostProcessPass.GetCompatibleDescriptor(/* … */);
        if (w8 != 0) goto B674;
        UnresolvedCall();

    B674:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B501;
        Rendering.SekaiRenderer.SetupFinalPassDebug(/* … */);
        if (x0 == 0) goto B505;
        UnityEngine.Rendering.Universal.PostProcessPass.Setup(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);
        if (w23 == 0) goto B480;

    B478:
        if (x0 == 0) goto B505;
        UnityEngine.Rendering.Universal.PostProcessPass.SetupFinalPass(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);

    B480:
        if (x8 == 0) goto B677;
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);

    B677:
        if ((w23 & (1UL << 0)) != 0) goto B679;
        // cmp x8, #0
        if ((w8 & (1UL << 0)) == 0) goto B679;
        if (x8 == 0) goto B505;
        if (x9 == 0) goto B505;
        UnityEngine.Rendering.RenderTargetIdentifier.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B679;
        if (x0 == 0) goto B505;
        UnityEngine.Rendering.Universal.Internal.FinalBlitPass.Setup(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);

    B679:
        if ((w8 & (1UL << 0)) != 0) goto B491;
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);

    B491:
        if (x0 == 0) goto B505;
        _ = UnityEngine.Experimental.Rendering.XRPass.enabled;
        if (w0 == 0) goto B504;
        if (x8 == 0) goto B505;
        if (x9 == 0) goto B505;
        UnityEngine.Rendering.RenderTargetIdentifier.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B504;
        if (x8 == 0) goto B505;
        // cmp w8, #1
        if (ArmCondition.NE) goto B504;
        if (x0 == 0) goto B505;
        UnityEngine.Rendering.Universal.Internal.CopyDepthPass.Setup(/* … */);
        if (x1 == 0) goto B505;
        goto B503;

    B501:
        if (x0 == 0) goto B505;
        UnityEngine.Rendering.Universal.PostProcessPass.Setup(/* … */);

    B503:
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);

    B504:
        return;

    B505:
        UnresolvedCall();

    B506:
        UnresolvedCall();
        goto B509;

    B507:
        UnresolvedCall();

    B508:
        UnresolvedCall();

    B509:

    B510:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B511:
        UnresolvedCall();
        goto B514;
        goto B514;
        goto B514;

    B514:
        // cmp w1, #1
        if (ArmCondition.NE) goto B517;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 == 0) goto B534;
        UnresolvedCall();

    B517:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void SetupCullingParameters(ref ScriptableCullingParameters cullingParameters, ref CameraData cameraData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B6:
        if (x0 == 0) goto B15;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B70;
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B11:
        // cmp w8, #2
        if (ArmCondition.NE) goto B15;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = UnityEngine.Rendering.ScriptableCullingParameters.cullingOptions;
        UnityEngine.Rendering.ScriptableCullingParameters.set_cullingOptions(/* … */);

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
        if (x0 == 0) goto B70;
        if ((w8 & (1UL << 0)) == 0) goto B42;
        if ((w8 & (1UL << 0)) != 0) goto B74;

    B20:
        UnresolvedCall();

    B74:
        // fcmp s0, s2
        // fcmp s1, s0
        if (w8 == 0) goto B25;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        _ = UnityEngine.Rendering.ScriptableCullingParameters.cullingOptions;
        UnityEngine.Rendering.ScriptableCullingParameters.set_cullingOptions(/* … */);

    B25:
        // cmp w8, #1
        if (ArmCondition.NE) goto B51;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B33;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B33;

    B29:
        if (x0 == 0) goto B33;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B33;
        if (x8 == 0) goto B70;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B33:
        // cmp w8, #1
        if (ArmCondition.NE) goto B51;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B56;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B56;

    B37:
        if (x0 == 0) goto B56;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B56;
        if (x8 == 0) goto B70;
        if ((w8 & (1UL << 0)) != 0) goto B56;
        goto B51;

    B42:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
        if (x0 == 0) goto B70;
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B74;

    B47:
        // cmp w8, #1
        if (ArmCondition.NE) goto B51;
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        goto B59;

    B51:
        // cmp w8, #2
        if (ArmCondition.NE) goto B56;
        if (w8 == 0) goto B68;
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxVisibleAdditionalLights;
        if (w8 == 0) goto B69;

    B54:
        UnityEngine.Rendering.ScriptableCullingParameters.set_maximumVisibleLights(/* … */);
        UnityEngine.Rendering.ScriptableCullingParameters.set_reflectionProbeSortingCriteria(/* … */);
        if (w8 != 0) goto B61;
        goto B60;

    B56:
        if (w8 == 0) goto B66;
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxVisibleAdditionalLights;
        if (w8 == 0) goto B67;

    B58:

    B59:
        UnityEngine.Rendering.ScriptableCullingParameters.set_maximumVisibleLights(/* … */);
        if (w8 != 0) goto B61;

    B60:
        UnresolvedCall();

    B61:
        UnityEngine.Rendering.ScriptableCullingParameters.set_shadowDistance(/* … */);
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
        if (x0 == 0) goto B70;
        UnityEngine.Rendering.ScriptableCullingParameters.set_conservativeEnclosingSphere(/* … */);
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
        if (x0 == 0) goto B70;
        TailCall(UnityEngine.Rendering.ScriptableCullingParameters.set_numIterationsEnclosingSphere);

    B66:
        UnresolvedCall();
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxVisibleAdditionalLights;
        if (w8 != 0) goto B58;

    B67:
        UnresolvedCall();
        goto B58;

    B68:
        UnresolvedCall();
        _ = UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxVisibleAdditionalLights;
        if (w8 != 0) goto B54;

    B69:
        UnresolvedCall();
        goto B54;

    B70:
        UnresolvedCall();
    }

    private void SetupFinalPassDebug(ref CameraData cameraData)
    {
        if (x0 == 0) goto B20;
        UnityEngine.Rendering.Universal.DebugHandler.IsActiveForCamera(/* … */);
        if (w0 == 0) goto B20;
        if (x0 == 0) goto B24;
        UnityEngine.Rendering.Universal.DebugHandler.TryGetFullscreenDebugMode(/* … */);
        if (w0 == 0) goto B18;
        // cmp w8, #4
        if (ArmCondition.NE) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;

    B6:
        if (x20 == 0) goto B24;
        _ = UnityEngine.Camera.pixelWidth;
        _ = UnityEngine.Camera.pixelHeight;
        // fcmp s0, s12
        // fcmp s0, #0.0
        // cmp w8, #4
        if (ArmCondition.NE) goto B13;
        if (x8 == 0) goto B24;
        if (x20 == 0) goto B24;
        CallIndirect(x9);
        CallIndirect(x9);
        // fcmp s0, s9
        if (ArmCondition.LE) goto B12;
        CallIndirect(x9);
        CallIndirect(x9);

    B12:

    B13:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B21;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.Rendering.Universal.DebugHandler.SetDebugRenderTarget(/* … */);
        goto B20;

    B18:
        if (x0 == 0) goto B24;
        UnityEngine.Rendering.Universal.DebugHandler.ResetDebugRenderTarget(/* … */);

    B20:
        return;

    B21:
        if (x8 == 0) goto B24;
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        if (x19 == 0) goto B24;
        UnityEngine.Rendering.Universal.DebugHandler.SetDebugRenderTarget(/* … */);
        goto B20;

    B24:
        UnresolvedCall();
    }

    public override void SetupLights(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if (x0 == 0) goto B12;
        UnityEngine.Rendering.Universal.Internal.ForwardLights.Setup(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B5:
        if (x0 == 0) goto B11;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        TailCall(UnityEngine.Rendering.Universal.Internal.DeferredLights.SetupLights);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public override int SupportedCameraStackingTypes()
    {
        // cmp w8, #2
        if (ArmCondition.HI) goto B2;
        return Result();

    B2:
        return Result();
    }

    internal override void SwapColorBuffer(CommandBuffer cmd)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        UnityEngine.Debug.LogWarning(/* … */);
        if (x8 != 0) goto B9;
        goto B20;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        UnityEngine.Debug.LogWarning(/* … */);
        if (x8 == 0) goto B20;

    B9:
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        UnityEngine.Rendering.RenderTargetIdentifier.op_Inequality(/* … */);
        if (w0 == 0) goto B13;
        if (x21 == 0) goto B20;
        Rendering.SekaiRenderTargetBufferSystem.ReAllocate(/* … */);
        if (x8 == 0) goto B20;
        UnityEngine.Rendering.Universal.ScriptableRenderer.ConfigureCameraTarget(/* … */);
        goto B15;

    B13:
        if (x21 == 0) goto B20;
        Rendering.SekaiRenderTargetBufferSystem.ReAllocate(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderer.ConfigureCameraColorTarget(/* … */);

    B15:
        if (x21 == 0) goto B20;
        Rendering.SekaiRenderTargetBufferSystem.ReAllocate(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x19 == 0) goto B20;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (x8 == 0) goto B20;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    internal RTHandle get_ActiveCameraColorAttachment()
    {
        return Result();
    }

    internal bool get_ApplySekaiPostProcess()
    {
        return Result();
    }

    internal Material get_BlitMaterial()
    {
        return Result();
    }

    internal SekaiRendererData get_Data()
    {
        return Result();
    }

    internal StencilState get_DefaultStencilState()
    {
        return Result();
    }

    internal SekaiBuffer get_SekaiBuffer()
    {
        return Result();
    }

    internal SekaiUIBuffer get_SekaiUIBuffer()
    {
        return Result();
    }

    internal StencilStateData get_StencilData()
    {
        return Result();
    }

    internal bool get_accurateGbufferNormals()
    {
        if (x8 == 0) goto B2;

    B2:
        return Result();
    }

    internal RTHandle get_colorGradingLut()
    {
        return Result();
    }

    internal ColorGradingLutPass get_colorGradingLutPass()
    {
        return Result();
    }

    internal DeferredLights get_deferredLights()
    {
        return Result();
    }

    public DepthPrimingMode get_depthPrimingMode()
    {
        return Result();
    }

    internal PostProcessPass get_finalPostProcessPass()
    {
        return Result();
    }

    internal PostProcessPass get_postProcessPass()
    {
        return Result();
    }

    internal RenderingMode get_renderingModeActual()
    {
        // cmp w0, #1
        if (ArmCondition.NE) goto B3;
        _ = UnityEngine.GL.wireframe;
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return Result();

    B4:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Rendering.Universal.DebugHandler.IsActiveModeUnsupportedForDeferred;
        if ((w0 & (1UL << 0)) == 0) goto B7;
        return Result();

    B7:
        if (x0 == 0) goto B3;
        UnityEngine.Rendering.Universal.Internal.DeferredLights.IsRuntimeSupportedThisFrame(/* … */);
        if (w0 == 0) goto B3;
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    internal RenderingMode get_renderingModeRequested()
    {
        return Result();
    }

    public void set_depthPrimingMode(DepthPrimingMode value)
    {
        return;
    }

}
