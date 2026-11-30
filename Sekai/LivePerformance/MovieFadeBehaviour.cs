// Sekai.LivePerformance.MovieFadeBehaviour
namespace Sekai.LivePerformance;

class MovieFadeBehaviour
{
    public MovieFadeBehaviour()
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
