// Sekai.LivePerformance.MusicItemOpacityBehaviour
namespace Sekai.LivePerformance;

class MusicItemOpacityBehaviour
{
    public MusicItemOpacityBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

}
