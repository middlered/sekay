// Sekai.Rendering.Mysekai.MysekaiEyebrowFeature
namespace Sekai.Rendering.Mysekai;

class MysekaiEyebrowFeature
{
    public MysekaiEyebrowFeature()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Rendering.Mysekai.MysekaiEyebrowFeature.RenderObjectsSettings>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.Universal.ScriptableRendererFeature..ctor);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B17;

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B18;

    B16:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        goto B11;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B18:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;

    B11:
        return;

    B12:
        if (x19 == 0) goto B14;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderer.EnqueuePass);

    B14:
        UnresolvedCall();
    }

    public override void Create()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        UnityEngine.LayerMask.op_Implicit(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Experimental.Rendering.Universal.MysekaiRenderObjectsPass2022>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B17;

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B2:
        if (w8 == 0) goto B18;

    B16:
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;

    B5:
        UnityEngine.Rendering.Universal.ScriptableRendererFeature.SetupRenderPasses(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraColorTargetHandle;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Rendering.Universal.ScriptableRenderer.cameraDepthTargetHandle;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureTarget);

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B18:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private bool get_IsActive()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B10;

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        return Result();
    }

}
