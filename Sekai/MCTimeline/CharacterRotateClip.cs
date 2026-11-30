// Sekai.MCTimeline.CharacterRotateClip
namespace Sekai.MCTimeline;

class CharacterRotateClip
{
    public CharacterRotateClip()
    {
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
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
        // cmp w8, #2
        // cmp w8, #0
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private float GetRotationDuration()
    {
        // cmp w8, #2
        // cmp w8, #0
        return Result();
    }

    public string get_Direction()
    {
        return Result();
    }

    public Vector3 get_DirectionPos()
    {
        return Result();
    }

    public double get_Duration()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public CharacterRotateClip.Speed get_SpeedType()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

    public void set_Direction(string value)
    {
        TailCall(Unresolved);
    }

    public void set_DirectionPos(Vector3 value)
    {
        return;
    }

    public void set_Duration(double value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Timeline.TimelineClip.set_duration);

    B2:
        UnresolvedCall();
    }

    public void set_SpeedType(CharacterRotateClip.Speed value)
    {
        return;
    }

}
