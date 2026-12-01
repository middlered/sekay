// Sekai.Rendering.Mysekai.MysekaiEffectFeature
namespace Sekai.Rendering.Mysekai;

class MysekaiEffectFeature
{
    public MysekaiEffectFeature()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Rendering.Mysekai.MysekaiEffectFeature.RenderObjectsSettings>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.Universal.ScriptableRendererFeature..ctor);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = UnityEngine.Rendering.VolumeManager.instance;
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnityEngine.Rendering.VolumeStack.GetComponent<object>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B10;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B10:
        UnresolvedCall();
    }

    public override void Create()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B5;
        UnityEngine.LayerMask.op_Implicit(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Experimental.Rendering.Universal.MysekaiRenderObjectsPass2022>(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Rendering.Universal.ScriptableRendererFeature.SetupRenderPasses(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Rendering.Mysekai.MysekaiBuffer.ReAllocateTextureIfNeeded(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraDepthTargetHandle;
        if (x0 == 0) goto B10;
        UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureTarget(/* … */);
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

    private bool get_IsActive()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (w0 == 0) goto B3;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        // fcmp s0, s1
        return Result();

    B11:
        UnresolvedCall();
    }

}
