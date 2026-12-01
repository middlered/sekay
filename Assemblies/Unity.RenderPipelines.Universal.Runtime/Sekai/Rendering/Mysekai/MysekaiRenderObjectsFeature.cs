// Sekai.Rendering.Mysekai.MysekaiRenderObjectsFeature
namespace Sekai.Rendering.Mysekai;

class MysekaiRenderObjectsFeature
{
    public MysekaiRenderObjectsFeature()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Rendering.Mysekai.MysekaiRenderObjectsFeature.RenderObjectsSettings>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.Universal.ScriptableRendererFeature..ctor);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        // cmp w8, #4
        if (ArmCondition.NE) goto B5;
        if (x1 == 0) goto B7;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B5:
        if (x1 == 0) goto B7;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B7:
        UnresolvedCall();
    }

    public override void Create()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnityEngine.LayerMask.op_Implicit(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Experimental.Rendering.Universal.MysekaiRenderObjectsPass2022>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        UnityEngine.LayerMask.op_Implicit(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Experimental.Rendering.Universal.MysekaiRenderObjectsPass2022>(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Rendering.Universal.ScriptableRendererFeature.SetupRenderPasses(/* … */);
        // cmp w8, #4
        if (ArmCondition.NE) goto B31;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraColorTargetHandle;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraDepthTargetHandle;
        if (x0 == 0) goto B25;
        UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureTarget(/* … */);
        goto B22;

    B31:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Rendering.Mysekai.MysekaiBuffer.ReAllocateTextureIfNeeded(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraColorTargetHandle;
        if (x21 == 0) goto B25;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B13:
        if (w8 == 0) goto B26;
        UnresolvedCall();
        if (x8 == 0) goto B25;
        if (x21 == 0) goto B25;
        if (x22 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B18:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraDepthTargetHandle;
        if (x0 == 0) goto B25;
        UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureTarget(/* … */);

    B22:
        if (x8 == 0) goto B25;
        if (x9 == 0) goto B25;
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

}
