// Sekai.Timeline.SectionPauseBehaviour
namespace Sekai.Timeline;

class SectionPauseBehaviour
{
    public SectionPauseBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (w8 == 0) goto B5;
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B4;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x0 == 0) goto B12;
        UnityEngine.Playables.PlayableDirector.Pause(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

}
