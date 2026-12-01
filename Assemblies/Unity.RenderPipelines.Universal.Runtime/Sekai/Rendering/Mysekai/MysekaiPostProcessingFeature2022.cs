// Sekai.Rendering.Mysekai.MysekaiPostProcessingFeature2022
namespace Sekai.Rendering.Mysekai;

class MysekaiPostProcessingFeature2022
{
    public MysekaiPostProcessingFeature2022()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.Universal.ScriptableRendererFeature..ctor);
    }

    private void AddFastDofPass(ScriptableRenderer renderer, RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Rendering.VolumeManager.instance;
        if (x0 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Rendering.VolumeManager.instance;
        if (x0 == 0) goto B17;

    B6:
        if (x0 == 0) goto B17;
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        if (x0 == 0) goto B17;
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B16;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #2
        if (ArmCondition.NE) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;

    B13:
        if (x1 == 0) goto B17;
        if (x19 == 0) goto B17;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void AddPostProcessingPass(ScriptableRenderer renderer, VolumeStack volumeStack, Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B9;
        if (x19 == 0) goto B23;
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);
        if (w8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if (x0 != 0) goto B15;
        goto B23;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(UnityEngine.Debug.LogError);

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B15:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (x21 == 0) goto B23;
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        if (x0 == 0) goto B23;
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        if (x1 == 0) goto B23;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B13;
        _ = UnityEngine.Rendering.Universal.CameraData.isPreviewCamera;
        if ((w0 & (1UL << 0)) != 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = UnityEngine.Rendering.VolumeManager.instance;
        if (x0 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        if (x1 == 0) goto B14;
        if (x19 == 0) goto B18;
        UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass(/* … */);
        goto B17;

    B13:
        return;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Debug.LogError(/* … */);

    B17:
        UnresolvedCall();
        Rendering.Mysekai.MysekaiPostProcessingFeature2022.AddFastDofPass(/* … */);
        TailCall(Sekai.Rendering.Mysekai.MysekaiPostProcessingFeature2022.AddPostProcessingPass);

    B18:
        UnresolvedCall();
    }

    private void AddTextureSetupPass(ScriptableRenderer renderer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B5;
        if (x19 == 0) goto B8;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(UnityEngine.Debug.LogError);

    B8:
        UnresolvedCall();
    }

    public override void Create()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        Rendering.Mysekai.UberMaterialLibrary.Load(/* … */);
        UnresolvedCall();
        CallConstructor<Rendering.Mysekai.FastDofPass>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CallConstructor<UnityEngine.Rendering.Universal.ScriptableRenderPass>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Rendering.Mysekai.MysekaiUberPostProcessingPass2022>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Rendering.Mysekai.MysekaiFinalPostProcessingPass>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    protected override void Dispose(bool disposing)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Rendering.Universal.ScriptableRendererFeature.Dispose(/* … */);
        if (x0 == 0) goto B17;
        Rendering.Mysekai.UberMaterialLibrary.Unload(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        Rendering.Mysekai.FastDof.Cleanup(/* … */);
        if (x19 == 0) goto B17;
        if (x0 == 0) goto B17;
        Rendering.Mysekai.ParticleBloom.Cleanup(/* … */);
        if (x0 == 0) goto B17;
        Rendering.Mysekai.SkyDiffusion.Cleanup(/* … */);
        if (w8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B10:
        if (w8 == 0) goto B16;

    B11:
        if (x8 == 0) goto B17;

    B12:
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.Rendering.RTHandle.Release);

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B16:
        UnresolvedCall();
        if (x8 != 0) goto B12;

    B17:
        UnresolvedCall();

    B18:
        return;
    }

    private void DisposeMaterials()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Rendering.Mysekai.UberMaterialLibrary.Unload);

    B5:
        UnresolvedCall();
    }

    private void SetupMaterials()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Rendering.Mysekai.UberMaterialLibrary.Load);

    B5:
        UnresolvedCall();
    }

    private void SetupPostProcessingPass(in RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        UnityEngine.RenderTextureDescriptor.set_useMipMap(/* … */);
        TailCall(UnityEngine.RenderTextureDescriptor.set_autoGenerateMips);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(UnityEngine.Debug.LogError);
    }

    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Rendering.Universal.ScriptableRendererFeature.SetupRenderPasses(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Rendering.Universal.CameraData.isPreviewCamera;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Rendering.Mysekai.MysekaiBuffer.ReAllocateTextureIfNeeded(/* … */);
        Rendering.Mysekai.MysekaiPostProcessingFeature2022.SetupPostProcessingPass(/* … */);

    B7:
        return;
    }

}
