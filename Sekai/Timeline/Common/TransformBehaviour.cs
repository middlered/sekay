// Sekai.Timeline.Common.TransformBehaviour
namespace Sekai.Timeline.Common;

class TransformBehaviour
{
    public TransformBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<Timeline.Common.TransformBehaviour.Data>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

}
