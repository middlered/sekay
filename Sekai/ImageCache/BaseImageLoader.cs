// Sekai.ImageCache.BaseImageLoader
namespace Sekai.ImageCache;

class BaseImageLoader
{
    protected BaseImageLoader()
    {
        TailCall(System.Object..ctor);
    }

    protected bool get_OnMemory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Inequality);
    }

}
