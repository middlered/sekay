// Sekai.Rendering.FlarePixelOcclusion
namespace Sekai.Rendering;

class FlarePixelOcclusion
{
    public FlarePixelOcclusion()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Camera>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

}
