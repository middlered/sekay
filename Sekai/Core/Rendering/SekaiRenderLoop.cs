// Sekai.Core.Rendering.SekaiRenderLoop
namespace Sekai.Core.Rendering;

class SekaiRenderLoop
{
    public SekaiRenderLoop(SekaiRenderPipelineInstance pipelineInstance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<Core.Rendering.BloomPass>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<Core.Rendering.FlareLightPass>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    private void BlitCompositeToCameraTarget(ScriptableRenderContext context)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        CallConstructor<UnityEngine.Rendering.RenderTargetIdentifier>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B11;
        // cmp w9, #0xb
        if (ArmCondition.LS) goto B12;
        if (x9 == 0) goto B11;
        if (w9 == 0) goto B20;
        if (x0 == 0) goto B11;
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        if (w8 != 0) goto B19;

    B9:
        UnresolvedCall();

    B19:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        return;

    B20:
        if (x0 == 0) goto B11;
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        if (w8 != 0) goto B19;
        goto B9;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private void BlitLowToBase(ScriptableRenderContext context, Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B17;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B18;
        if (x20 == 0) goto B17;
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        if (x8 == 0) goto B17;
        // cmp w9, #4
        if (ArmCondition.LS) goto B18;
        if (x0 == 0) goto B17;
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        if (x8 == 0) goto B17;
        // cmp w9, #5
        if (ArmCondition.LS) goto B18;
        if (x0 == 0) goto B17;
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    private void CaptureScreenshot(ScriptableRenderContext context, RenderTexture screenShotRenderTexture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B18;
        if (w8 != 0) goto B3;
        if (x0 == 0) goto B18;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        CallConstructor<UnityEngine.Rendering.RenderTargetIdentifier>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x21 == 0) goto B18;
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        if (x21 == 0) goto B18;
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        if (x21 == 0) goto B18;
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private void ClearBaseRT(ScriptableRenderContext context, Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B51;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (x8 == 0) goto B51;
        // cmp w9, #1
        if (ArmCondition.NE) goto B24;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B51;
        // cmp w9, #3
        if (ArmCondition.LS) goto B52;
        // cmp w9, #5
        if (ArmCondition.LS) goto B52;
        if (x21 == 0) goto B51;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        if (x20 == 0) goto B51;
        _ = UnityEngine.Camera.clearFlags;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B14;
        _ = UnityEngine.Camera.clearFlags;
        // cmp w0, #1
        if (ArmCondition.NE) goto B45;

    B14:
        if (x0 == 0) goto B51;

    B16:
        UnityEngine.Rendering.CommandBuffer.ClearRenderTarget(/* … */);

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B51;
        // cmp w9, #4
        if (ArmCondition.LS) goto B52;
        goto B62;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x8 == 0) goto B51;
        if (w9 == 0) goto B52;
        // cmp w9, #2
        if (ArmCondition.LS) goto B52;
        if (x21 == 0) goto B51;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        if (x20 == 0) goto B51;
        _ = UnityEngine.Camera.clearFlags;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B33;
        _ = UnityEngine.Camera.clearFlags;
        // cmp w0, #1
        if (ArmCondition.NE) goto B48;

    B33:
        if (x0 == 0) goto B51;

    B35:
        UnityEngine.Rendering.CommandBuffer.ClearRenderTarget(/* … */);

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x8 == 0) goto B51;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B52;

    B62:
        if (x20 == 0) goto B51;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.Rendering.CommandBuffer.ClearRenderTarget(/* … */);
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        return;

    B45:
        _ = UnityEngine.Camera.clearFlags;
        // cmp w0, #2
        if (ArmCondition.NE) goto B17;
        _ = UnityEngine.Camera.backgroundColor;
        if (x21 == 0) goto B51;
        goto B16;

    B48:
        _ = UnityEngine.Camera.clearFlags;
        // cmp w0, #2
        if (ArmCondition.NE) goto B36;
        _ = UnityEngine.Camera.backgroundColor;
        if (x21 == 0) goto B51;
        goto B35;

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.DestroyImmediate(/* … */);

    B3:
        return;

    B8:
        UnresolvedCall();
    }

    private void DrawBlend(ScriptableRenderContext context, Camera camera, bool drawToComposite = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B51:
        CallConstructor<UnityEngine.Rendering.SortingSettings>(/* … */);
        UnityEngine.Rendering.SortingSettings.set_criteria(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        CallConstructor<UnityEngine.Rendering.DrawingSettings>(/* … */);
        UnityEngine.Rendering.DrawingSettings.set_enableInstancing(/* … */);
        UnityEngine.Rendering.DrawingSettings.set_enableDynamicBatching(/* … */);
        CallConstructor<UnityEngine.Rendering.RenderQueueRange>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x21 == 0) goto B48;
        _ = UnityEngine.Camera.cullingMask;
        CallConstructor<UnityEngine.Rendering.FilteringSettings>(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        if (x8 == 0) goto B48;
        // cmp w9, #0xb
        if (ArmCondition.LS) goto B49;
        if (x20 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        goto B82;

    B8:
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        // cmp w20, #1
        if (ArmCondition.NE) goto B60;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B48;
        // cmp w9, #2
        if (ArmCondition.LS) goto B49;
        // cmp w9, #0xa
        if (ArmCondition.LS) goto B49;
        if (x20 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        if (x8 == 0) goto B48;
        // cmp w9, #9
        if (ArmCondition.LS) goto B49;
        // cmp w9, #0xa
        if (ArmCondition.EQ) goto B49;
        if (x0 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        if (x0 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.ClearRenderTarget(/* … */);
        goto B25;

    B60:
        Core.Rendering.SekaiRenderLoop.SetRenderTarget(/* … */);

    B82:

    B25:
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x8 == 0) goto B48;
        // cmp w10, #2
        if (ArmCondition.LS) goto B49;
        if (x20 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);

    B33:
        if (w8 != 0) goto B83;
        UnresolvedCall();

    B83:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        UnityEngine.Rendering.ScriptableRenderContext.DrawRenderers(/* … */);
        if (w22 == 0) goto B46;
        if (x0 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        if (x8 == 0) goto B48;
        if (w9 == 0) goto B49;
        // cmp w9, #2
        if (ArmCondition.LS) goto B49;
        if (x20 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        Core.Rendering.SekaiRenderLoop.SetRenderTarget(/* … */);
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);

    B46:
        // cmp x9, x8
        if (ArmCondition.NE) goto B50;
        return;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
    }

    private void DrawLowOpaque(ScriptableRenderContext context, Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B15;
        // cmp w10, #5
        if (ArmCondition.LS) goto B16;
        if (x21 == 0) goto B15;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        CallConstructor<UnityEngine.Rendering.SortingSettings>(/* … */);
        UnityEngine.Rendering.SortingSettings.set_criteria(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CallConstructor<UnityEngine.Rendering.DrawingSettings>(/* … */);
        UnityEngine.Rendering.DrawingSettings.set_enableInstancing(/* … */);
        UnityEngine.Rendering.DrawingSettings.set_enableDynamicBatching(/* … */);
        CallConstructor<UnityEngine.Rendering.RenderQueueRange>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x20 == 0) goto B15;
        _ = UnityEngine.Camera.cullingMask;
        CallConstructor<UnityEngine.Rendering.FilteringSettings>(/* … */);
        UnityEngine.Rendering.ScriptableRenderContext.DrawRenderers(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B17;
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    private void DrawOpaque(ScriptableRenderContext context, Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B21;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        Core.Rendering.SekaiRenderLoop.SetRenderTarget(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        CallConstructor<UnityEngine.Rendering.SortingSettings>(/* … */);
        UnityEngine.Rendering.SortingSettings.set_criteria(/* … */);
        if (w8 == 0) goto B37;
        if (w8 == 0) goto B38;

    B7:
        CallConstructor<UnityEngine.Rendering.DrawingSettings>(/* … */);
        UnityEngine.Rendering.DrawingSettings.set_enableInstancing(/* … */);
        UnityEngine.Rendering.DrawingSettings.set_enableDynamicBatching(/* … */);
        UnityEngine.Rendering.DrawingSettings.SetShaderPassName(/* … */);
        UnityEngine.Rendering.DrawingSettings.SetShaderPassName(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        if (w8 == 0) goto B17;
        if (w8 == 0) goto B18;

    B11:
        UnityEngine.Rendering.DrawingSettings.SetShaderPassName(/* … */);

    B30:
        if (x20 == 0) goto B21;
        _ = UnityEngine.Camera.cullingMask;
        if (w8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B33:
        if (w8 == 0) goto B41;

    B34:
        if (w8 == 0) goto B42;

    B35:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B43;
        goto B45;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B38:
        UnresolvedCall();
        goto B7;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B42:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B45;

    B43:
        if (x21 == 0) goto B21;
        _ = Core.Streaming.MirrorPortalManager.HasClones;
        // cmp w0, #0

    B45:
        CallConstructor<UnityEngine.Rendering.RenderQueueRange>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<UnityEngine.Rendering.FilteringSettings>(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Rendering.ScriptableRenderContext.DrawRenderers(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;
        return;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        goto B11;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private void DrawTransparent(ScriptableRenderContext context, Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B12;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        Core.Rendering.SekaiRenderLoop.SetRenderTarget(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        CallConstructor<UnityEngine.Rendering.SortingSettings>(/* … */);
        UnityEngine.Rendering.SortingSettings.set_criteria(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CallConstructor<UnityEngine.Rendering.DrawingSettings>(/* … */);
        UnityEngine.Rendering.DrawingSettings.set_enableInstancing(/* … */);
        UnityEngine.Rendering.DrawingSettings.set_enableDynamicBatching(/* … */);
        CallConstructor<UnityEngine.Rendering.RenderQueueRange>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x20 == 0) goto B12;
        _ = UnityEngine.Camera.cullingMask;
        CallConstructor<UnityEngine.Rendering.FilteringSettings>(/* … */);
        UnityEngine.Rendering.ScriptableRenderContext.DrawRenderers(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    private void DrawUI(ScriptableRenderContext context, Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B13;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        CallConstructor<UnityEngine.Rendering.RenderTargetIdentifier>(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.Rendering.CommandBuffer.ClearRenderTarget(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        CallConstructor<UnityEngine.Rendering.SortingSettings>(/* … */);
        UnityEngine.Rendering.SortingSettings.set_criteria(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CallConstructor<UnityEngine.Rendering.DrawingSettings>(/* … */);
        UnityEngine.Rendering.DrawingSettings.set_enableInstancing(/* … */);
        UnityEngine.Rendering.DrawingSettings.set_enableDynamicBatching(/* … */);
        CallConstructor<UnityEngine.Rendering.RenderQueueRange>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x20 == 0) goto B13;
        _ = UnityEngine.Camera.cullingMask;
        CallConstructor<UnityEngine.Rendering.FilteringSettings>(/* … */);
        UnityEngine.Rendering.ScriptableRenderContext.DrawRenderers(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B14;
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    private void GetRenderTextures(ScriptableRenderContext context, Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B54;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (x8 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        // fcmp s0, s2
        // fcmp s0, s2
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B54;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B55;
        if (x24 == 0) goto B54;
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);
        if (x8 == 0) goto B54;
        // cmp w9, #4
        if (ArmCondition.LS) goto B55;
        if (x0 == 0) goto B54;
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);
        if (x8 == 0) goto B54;
        // cmp w9, #5
        if (ArmCondition.LS) goto B55;
        if (x0 == 0) goto B54;
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B54;
        if (w9 == 0) goto B55;
        if (x22 == 0) goto B54;
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);
        if (x8 == 0) goto B54;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B55;
        if (x0 == 0) goto B54;
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);
        if (x8 == 0) goto B54;
        // cmp w9, #2
        if (ArmCondition.LS) goto B55;
        if (x0 == 0) goto B54;
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);
        if (x8 == 0) goto B54;
        // cmp w9, #0xb
        if (ArmCondition.LS) goto B55;
        if (x0 == 0) goto B54;
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);
        if (x8 == 0) goto B54;
        // cmp w9, #6
        if (ArmCondition.LS) goto B55;
        if (x0 == 0) goto B54;
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);
        if (x8 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.NE) goto B39;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x8 == 0) goto B54;
        // cmp w9, #8
        if (ArmCondition.LS) goto B55;
        if (x20 == 0) goto B54;
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);

    B39:
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.NE) goto B51;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        if (x8 == 0) goto B54;
        // cmp w9, #9
        if (ArmCondition.LS) goto B55;
        if (x20 == 0) goto B54;
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);
        if (x8 == 0) goto B54;
        // cmp w9, #0xa
        if (ArmCondition.LS) goto B55;
        if (x0 == 0) goto B54;
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);

    B51:
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        return;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
    }

    private void ReleaseRenderTexture(ScriptableRenderContext context)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    public void Render(ScriptableRenderContext context, Camera camera, RenderTexture screenShotRenderTexture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B47;
        UnresolvedCall();
        if (w8 == 0) goto B48;

    B42:
        if ((w8 & (1UL << 0)) == 0) goto B2;

    B43:
        if (w8 == 0) goto B49;

    B44:
        if (w8 == 0) goto B50;

    B45:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B51;
        goto B58;

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B42;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B44;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B45;

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B58;

    B51:
        if (x23 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.NE) goto B58;
        if (w8 == 0) goto B57;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B58;

    B55:
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        TailCall(Sekai.Core.Rendering.SekaiRenderLoop.RenderMirrorCamera);

    B57:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B55;

    B58:
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        UnresolvedCall();
        Core.Rendering.SekaiRenderLoop.SetupRenderPassData(/* … */);
        if (w8 == 0) goto B62;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B63;
        goto B72;

    B62:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B72;

    B63:
        if (x19 == 0) goto B32;
        _ = UnityEngine.Camera.targetTexture;
        if (w9 == 0) goto B67;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B68;
        goto B72;

    B67:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B72;

    B68:
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B72;
        if (x23 == 0) goto B32;
        Core.Streaming.MirrorPortalManager.SetViewCamera(/* … */);

    B72:
        Core.Rendering.SekaiRenderLoop.GetRenderTextures(/* … */);
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        UnityEngine.Rendering.ScriptableRenderContext.SetupCameraProperties(/* … */);
        if (x19 == 0) goto B32;
        UnityEngine.Camera.TryGetCullingParameters(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Rendering.ScriptableRenderContext.Cull(/* … */);
        Core.Rendering.SekaiRenderLoop.ClearBaseRT(/* … */);
        if (x8 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        Core.Rendering.SekaiRenderLoop.DrawLowOpaque(/* … */);
        Core.Rendering.SekaiRenderLoop.BlitLowToBase(/* … */);

    B13:
        Core.Rendering.SekaiRenderLoop.DrawOpaque(/* … */);
        _ = UnityEngine.Camera.clearFlags;
        // cmp w0, #1
        if (ArmCondition.NE) goto B74;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Rendering.ScriptableRenderContext.DrawSkybox(/* … */);

    B74:
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B75;
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        if (x8 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.NE) goto B75;
        if (x0 == 0) goto B32;
        CallIndirect(x9);

    B75:
        Core.Rendering.SekaiRenderLoop.RestoreCompositeColor(/* … */);
        Core.Rendering.SekaiRenderLoop.DrawBlend(/* … */);
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B79;
        if (x0 == 0) goto B32;
        Core.Rendering.ChromaticAberrationPass.ExecuteOnComposite(/* … */);

    B79:
        Core.Rendering.SekaiRenderLoop.BlitCompositeToCameraTarget(/* … */);
        Core.Rendering.SekaiRenderLoop.CaptureScreenshot(/* … */);
        Core.Rendering.SekaiRenderLoop.DrawUI(/* … */);
        Core.Rendering.SekaiRenderLoop.ReleaseRenderTexture(/* … */);
        if (w8 != 0) goto B81;
        UnresolvedCall();

    B81:
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);
        goto B30;

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Debug.LogError(/* … */);

    B30:
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        return;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

    private static void RenderMirrorCamera(ScriptableRenderContext context, Camera camera, MirrorPortalManager manager)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B20;
        Core.Streaming.MirrorPortalManager.SyncTransformToTargetCamera(/* … */);
        if (w0 == 0) goto B18;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Rendering.ScriptableRenderContext.SetupCameraProperties(/* … */);
        if (x19 == 0) goto B20;
        UnityEngine.Camera.TryGetCullingParameters(/* … */);
        if (w0 == 0) goto B18;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Rendering.ScriptableRenderContext.Cull(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.Rendering.CommandBuffer.ClearRenderTarget(/* … */);
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);
        CallConstructor<UnityEngine.Rendering.SortingSettings>(/* … */);
        UnityEngine.Rendering.SortingSettings.set_criteria(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CallConstructor<UnityEngine.Rendering.DrawingSettings>(/* … */);
        UnityEngine.Rendering.DrawingSettings.set_enableInstancing(/* … */);
        UnityEngine.Rendering.DrawingSettings.set_enableDynamicBatching(/* … */);
        UnityEngine.Rendering.DrawingSettings.SetShaderPassName(/* … */);
        UnityEngine.Rendering.DrawingSettings.SetShaderPassName(/* … */);
        CallConstructor<UnityEngine.Rendering.RenderQueueRange>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        _ = UnityEngine.Camera.cullingMask;
        CallConstructor<UnityEngine.Rendering.FilteringSettings>(/* … */);
        UnityEngine.Rendering.ScriptableRenderContext.DrawRenderers(/* … */);

    B18:
        // cmp x9, x8
        if (ArmCondition.NE) goto B21;
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    private void RestoreCompositeColor(ScriptableRenderContext context, FlareLightPass flareLightPass, Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B48;
        // cmp w9, #0xb
        if (ArmCondition.LS) goto B49;
        if (x0 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        if (x0 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.ClearRenderTarget(/* … */);
        if (x8 == 0) goto B48;
        if (w9 == 0) goto B19;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B48;
        if (w9 == 0) goto B49;
        if (x22 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        goto B47;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x8 == 0) goto B48;
        // cmp w10, #6
        if (ArmCondition.LS) goto B49;
        if (x22 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (x8 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.NE) goto B36;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x8 == 0) goto B48;
        // cmp w10, #8
        if (ArmCondition.LS) goto B49;
        if (x0 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.SetGlobalFloat(/* … */);
        if (x0 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.EnableShaderKeyword(/* … */);
        if (w8 != 0) goto B39;
        goto B38;

    B36:
        if (x0 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.DisableShaderKeyword(/* … */);
        if (w8 != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        if (x8 == 0) goto B48;
        if (w9 == 0) goto B49;
        if (x22 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.Blit(/* … */);
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (x0 == 0) goto B48;
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        if (x21 == 0) goto B48;
        Core.Rendering.FlareLightPass.Execute(/* … */);

    B47:
        return;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
    }

    private void SetRenderTarget(bool isMRT)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B6:
        // cmp w10, #2
        if (ArmCondition.LS) goto B18;
        if ((w20 & (1UL << 0)) == 0) goto B12;
        if (w10 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B17;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        return;

    B12:
        if (w10 != 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B14:
        if (w9 == 0) goto B18;
        if (x19 == 0) goto B17;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    private void SetupRenderPassData(ScriptableRenderContext context, Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B32;
        _ = UnityEngine.Camera.targetTexture;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B10;
        Core.Rendering.RenderCameraSettings.GetSettingData(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B11;

    B7:
        if (x22 == 0) goto B32;
        CallIndirect(x9);
        CallIndirect(x9);

    B9:
        goto B35;

    B10:
        UnresolvedCall();
        Core.Rendering.RenderCameraSettings.GetSettingData(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B7;

    B11:
        if (x20 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B34;
        goto B15;

    B34:
        _ = UnityEngine.Screen.width;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B15:

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B37;
        if (w8 == 0) goto B22;

    B18:
        UnresolvedCall();
        // fcmp s11, #0.0
        if (ArmCondition.GE) goto B23;

    B19:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B26;
        goto B25;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B22:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s11, #0.0
        if (ArmCondition.LT) goto B19;

    B23:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B27;

    B25:
        // tst x8, #1
        goto B28;

    B26:
        goto B28;

    B27:

    B28:
        // fcmp d0, d1
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        // fcmp s1, s2
        // fcmp s0, s2
        UnresolvedCall();
        return;

    B31:
        _ = UnityEngine.Screen.height;
        goto B9;

    B32:
        UnresolvedCall();
    }

    private void ViewDebug(ScriptableRenderContext context)
    {
        return;
    }

    public RenderPassData get_CurrentPassData()
    {
        return Result();
    }

    private void set_CurrentPassData(RenderPassData value)
    {
        TailCall(Unresolved);
    }

}
