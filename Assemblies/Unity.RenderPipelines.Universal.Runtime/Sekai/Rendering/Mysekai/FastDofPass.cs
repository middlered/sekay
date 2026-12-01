// Sekai.Rendering.Mysekai.FastDofPass
namespace Sekai.Rendering.Mysekai;

class FastDofPass
{
    public FastDofPass()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Rendering.Mysekai.FastDof>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B4;
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass..ctor);

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Rendering.Universal.ScriptableRenderPass..ctor);
    }

    public void Cleanup()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Rendering.Mysekai.FastDof.Cleanup);

    B5:
        UnresolvedCall();
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        if (x0 == 0) goto B8;

    B3:
        Rendering.Mysekai.FastDof.Execute(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        if (x0 != 0) goto B3;

    B8:
        UnresolvedCall();
    }

}
