// Sekai.Rendering.Mysekai.TextureSetupPass
namespace Sekai.Rendering.Mysekai;

class TextureSetupPass
{
    public TextureSetupPass(RenderPassEvent renderPassEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<UnityEngine.Rendering.Universal.ScriptableRenderPass>(/* … */);
        return Result();
    }

    public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
    {
        UnityEngine.Rendering.Universal.ScriptableRenderPass.Configure(/* … */);
        if (w1 == 0) goto B3;
        if (x20 == 0) goto B4;
        UnityEngine.Rendering.CommandBuffer.GetTemporaryRT(/* … */);
        UnityEngine.Rendering.RenderTargetIdentifier.op_Implicit(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureTarget(/* … */);
        UnityEngine.Rendering.Universal.ScriptableRenderPass.ConfigureClear(/* … */);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        return;
    }

    public override void OnCameraCleanup(CommandBuffer cmd)
    {
        UnityEngine.Rendering.Universal.ScriptableRenderPass.OnCameraCleanup(/* … */);
        if (w1 == 0) goto B3;
        if (x19 == 0) goto B4;
        TailCall(UnityEngine.Rendering.CommandBuffer.ReleaseTemporaryRT);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void Setup(int textureId, RenderTextureDescriptor descriptor)
    {
        return;
    }

}
