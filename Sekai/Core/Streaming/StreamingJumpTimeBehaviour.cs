// Sekai.Core.Streaming.StreamingJumpTimeBehaviour
namespace Sekai.Core.Streaming;

class StreamingJumpTimeBehaviour
{
    public StreamingJumpTimeBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetPlayState<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B4;

    B3:
        return;

    B4:
        if (x8 == 0) goto B3;
        CallIndirect(x9);
        return;
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void Setup(Action<StreamingJumpTimeBehaviour.EventData> onBegin, Action onEnd)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

}
