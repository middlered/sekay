// Sekai.Rendering.SekaiRenderer.Profiling
namespace Sekai.Rendering;

class SekaiRenderer.Profiling
{
    static Profiling()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Rendering.ProfilingSampler>(/* … */);
        TailCall(Unresolved);
    }

}
