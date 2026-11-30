// Sekai.Rendering.Mysekai.MysekaiCopyColorPass
namespace Sekai.Rendering.Mysekai;

class MysekaiCopyColorPass
{
    public MysekaiCopyColorPass(RenderPassEvent evt, Material samplingMaterial, Material copyColorMaterial)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

    public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
    {
        UnityEngine.Rendering.Universal.ScriptableRenderPass.Configure(/* … */);
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        // cmp w9, #2
        if (ArmCondition.HS) goto B2;
        // cmp w8, #0
        goto B4;

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        // cmp w8, #0

    B4:

    B5:

    B6:
        if (x19 == 0) goto B10;
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);
        return;

    B8:
        if (w8 != 0) goto B5;
        goto B6;

    B10:
        UnresolvedCall();
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B3:
        UnresolvedCall();
        if (x0 == 0) goto B17;
        if (x21 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B6:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B10:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(UnityEngine.Debug.LogErrorFormat);

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void OnCameraCleanup(CommandBuffer cmd)
    {
        if (x1 == 0) goto B2;
        TailCall(UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT);

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(int source, int destination, Downsampling downsampling)
    {
        return;
    }

    private int get_destination()
    {
        return Result();
    }

    private int get_source()
    {
        return Result();
    }

    private void set_destination(int value)
    {
        return;
    }

    private void set_source(int value)
    {
        return;
    }

}
