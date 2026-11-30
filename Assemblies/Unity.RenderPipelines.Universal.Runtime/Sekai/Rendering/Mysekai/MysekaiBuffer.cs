// Sekai.Rendering.Mysekai.MysekaiBuffer
namespace Sekai.Rendering.Mysekai;

class MysekaiBuffer
{
    static MysekaiBuffer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public MysekaiBuffer()
    {
        TailCall(System.Object..ctor);
    }

    public static void Cleanup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x8 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Rendering.RTHandle.Release);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public static void ReAllocateTextureIfNeeded(in RenderTextureDescriptor baseDescriptor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.RenderTextureDescriptor.set_colorFormat(/* … */);
        UnityEngine.RenderTextureDescriptor.set_depthBufferBits(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x19 == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

}
