// Sekai.Rendering.Mysekai.MysekaiTextureSetupPass
namespace Sekai.Rendering.Mysekai;

class MysekaiTextureSetupPass
{
    public MysekaiTextureSetupPass()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass..ctor);
    }

    public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
    {
        return;
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        return;
    }

    public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Rendering.Universal.ScriptableRenderPass.OnCameraSetup(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Rendering.Mysekai.MysekaiBuffer.ReAllocateTextureIfNeeded(/* … */);
        if (x8 == 0) goto B7;
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        if (x19 == 0) goto B7;
        UnityEngine.Rendering.CommandBuffer.SetRenderTarget(/* … */);
        UnityEngine.Rendering.CommandBuffer.ClearRenderTarget(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

}
