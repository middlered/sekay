// Sekai.Rendering.SekaiUIBuffer
namespace Sekai.Rendering;

class SekaiUIBuffer
{
    public SekaiUIBuffer()
    {
        TailCall(System.Object..ctor);
    }

    private void AllocRTHandle(ref RTHandle handle, RenderTextureDescriptor desc, string idName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded);

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Rendering.RTHandles.Alloc(/* … */);
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x8 == 0) goto B18;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B18:
        UnresolvedCall();
        if (x8 == 0) goto B7;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B7:
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B9:
        UnresolvedCall();
        if (x8 == 0) goto B11;
        UnityEngine.Rendering.RTHandle.Release(/* … */);

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = UnityEngine.Texture2D.blackTexture;
        TailCall(UnityEngine.Shader.SetGlobalTexture);

    B14:
        return;
    }

    private static RenderTextureDescriptor GetBlurTempTexDescriptor(RenderTextureDescriptor cameraColorDesc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B6;
        UnityEngine.RenderTextureDescriptor.set_autoGenerateMips(/* … */);
        UnityEngine.RenderTextureDescriptor.set_useMipMap(/* … */);
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private static RenderTextureDescriptor GetCaptureDepthTexDescriptor(RenderTextureDescriptor cameraDepthDesc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    private static RenderTextureDescriptor GetCaptureTexDescriptor(RenderTextureDescriptor cameraColorDesc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B6;
        UnityEngine.RenderTextureDescriptor.set_autoGenerateMips(/* … */);
        UnityEngine.RenderTextureDescriptor.set_useMipMap(/* … */);
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private static RenderTextureDescriptor GetUIBlurTexDescriptor(RenderTextureDescriptor cameraColorDesc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B6;
        UnityEngine.RenderTextureDescriptor.set_autoGenerateMips(/* … */);
        UnityEngine.RenderTextureDescriptor.set_useMipMap(/* … */);
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public void TryGetRTHandle(RenderTextureDescriptor cameraColorDesc, RenderTextureDescriptor cameraDepthDesc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        Rendering.SekaiUIBuffer.GetUIBlurTexDescriptor(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Rendering.SekaiUIBuffer.AllocRTHandle(/* … */);
        Rendering.SekaiUIBuffer.GetCaptureTexDescriptor(/* … */);
        Rendering.SekaiUIBuffer.AllocRTHandle(/* … */);
        Rendering.SekaiUIBuffer.GetBlurTempTexDescriptor(/* … */);
        Rendering.SekaiUIBuffer.AllocRTHandle(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        if (x8 == 0) goto B10;

    B7:
        Rendering.SekaiUIBuffer.AllocRTHandle(/* … */);
        UnityEngine.Rendering.RTHandle.op_Implicit(/* … */);
        UnityEngine.Shader.SetGlobalTexture(/* … */);
        return;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        if (x8 != 0) goto B7;

    B10:
        UnresolvedCall();
    }

}
