// Sekai.Rendering.Mysekai.MysekaiCommonSetupPass
namespace Sekai.Rendering.Mysekai;

class MysekaiCommonSetupPass
{
    public MysekaiCommonSetupPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass..ctor);
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        if (x0 == 0) goto B13;

    B3:
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalFloatSafe(/* … */);
        UnityEngine.Shader.SetGlobalVector(/* … */);
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);
        return;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        if (x0 != 0) goto B3;

    B13:
        UnresolvedCall();
        goto B16;
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(RenderPassEvent passEvent)
    {
        return;
    }

}
