// Sekai.Timeline.Common.TransformBehaviour
namespace Sekai.Timeline.Common;

class TransformBehaviour
{
    public TransformBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

}
