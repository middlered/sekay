// Sekai.Rendering.Mysekai.MysekaiBlitter
namespace Sekai.Rendering.Mysekai;

class MysekaiBlitter
{
    public static void Blit(CommandBuffer cmd, RTHandle source, RTHandle destination, Material material, int passIndex = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        if (x23 == 0) goto B8;
        UnityEngine.Rendering.CommandBuffer.SetGlobalTexture(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Rendering.Blitter.BlitCameraTexture(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, Material material, int passIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Rendering.Blitter.BlitCameraTexture);
    }

}
