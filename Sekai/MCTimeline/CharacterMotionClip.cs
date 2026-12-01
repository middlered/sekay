// Sekai.MCTimeline.CharacterMotionClip
namespace Sekai.MCTimeline;

class CharacterMotionClip
{
    public CharacterMotionClip()
    {
        TailCall(Sekai.MCTimeline.MCTimelineCharacterBaseClip..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public double get_Duration()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

    public void set_Duration(double value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Timeline.TimelineClip.set_duration);

    B5:
        UnresolvedCall();
    }

}
