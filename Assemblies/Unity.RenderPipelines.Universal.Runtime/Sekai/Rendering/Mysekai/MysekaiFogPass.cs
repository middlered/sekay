// Sekai.Rendering.Mysekai.MysekaiFogPass
namespace Sekai.Rendering.Mysekai;

class MysekaiFogPass
{
    public MysekaiFogPass()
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

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.CommandBufferPool.Get(/* … */);
        Rendering.Mysekai.MysekaiFogPass.ExecuteFog(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Rendering.ScriptableRenderContext.ExecuteCommandBuffer(/* … */);
        UnityEngine.Rendering.CommandBufferPool.Release(/* … */);
        return;
    }

    private void ExecuteFog(CommandBuffer cmd)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        if (w0 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        // cmp w8, #1
        if (ArmCondition.NE) goto B43;

    B15:
        if (x19 == 0) goto B45;
        UnityEngine.Rendering.CommandBuffer.DisableShaderKeyword(/* … */);
        if (x8 == 0) goto B45;

    B17:
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        // cmp w22, #0
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnityEngine.Rendering.CommandBuffer.SetGlobalColor(/* … */);
        UnityEngine.Rendering.CommandBuffer.SetGlobalColor(/* … */);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        TailCall(UnityEngine.Rendering.CommandBuffer.SetGlobalColor);

    B43:
        if (x19 == 0) goto B45;
        UnityEngine.Rendering.CommandBuffer.EnableShaderKeyword(/* … */);
        if (x8 != 0) goto B17;

    B45:
        UnresolvedCall();
    }

    public void Setup(RenderPassEvent passEvent, MysekaiFogVolume fogVolume)
    {
        TailCall(Unresolved);
    }

}
