// Sekai.Rendering.Mysekai.MysekaiLightPass
namespace Sekai.Rendering.Mysekai;

class MysekaiLightPass
{
    public MysekaiLightPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        TailCall(Unresolved);
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        if (x0 == 0) goto B12;

    B3:
        UnityEngine.Rendering.CommandBuffer.Clear(/* … */);
        CallConstructor<UnityEngine.Rendering.ProfilingScope>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalVectorSafe(/* … */);
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalFloatSafe(/* … */);
        if (w8 == 0) goto B13;
        if (w8 != 0) goto B15;
        goto B14;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        if (x0 != 0) goto B3;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalColorSafe(/* … */);
        if (w8 == 0) goto B18;
        if (w8 != 0) goto B20;
        goto B19;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalColorSafe(/* … */);
        if (w8 == 0) goto B23;
        if (w8 != 0) goto B25;
        goto B24;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalVectorSafe(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalVectorSafe(/* … */);
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalColorSafe(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalInt(/* … */);
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiCommandBufferExtension.SetGlobalFloatSafe(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalInt(/* … */);
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);
        return;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Rendering.ProfilingScope.Dispose(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(RenderPassEvent renderPassEvent)
    {
        return;
    }

}
