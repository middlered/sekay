// Sekai.Core.Live.CutInClip
namespace Sekai.Core.Live;

class CutInClip
{
    public CutInClip()
    {
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public bool Contains(double time)
    {
        // fcmp d1, d0
        if (ArmCondition.HI) goto B2;
        // fcmp d1, d0
        if (ArmCondition.GE) goto B3;

    B2:
        return Result();

    B3:
        return Result();
    }

    public bool ContainsCutInOffScreenSimulate(double time)
    {
        // fcmp d1, d0
        // fcmp d2, d0
        return Result();
    }

    public bool ContainsMainOffScreenSimulate(double time)
    {
        // fcmp d1, d0
        // fcmp d2, d0
        return Result();
    }

    public bool ContainsWithTransition(double time)
    {
        // fcmp d2, d0
        if (ArmCondition.HI) goto B2;
        // fcmp d1, d0
        if (ArmCondition.GE) goto B3;

    B2:
        return Result();

    B3:
        return Result();
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        TailCall(UnityEngine.Playables.ScriptPlayable<object>.op_Implicit);
    }

    public void Setup(TimelineClip clip)
    {
        if (x1 == 0) goto B2;
        _ = UnityEngine.Timeline.TimelineClip.end;
        return;

    B2:
        UnresolvedCall();
    }

    public int get_CutinIndex()
    {
        return Result();
    }

    public double get_Duration()
    {
        return Result();
    }

    public double get_End()
    {
        return Result();
    }

    public Color get_EntryTransitionColor()
    {
        return Result();
    }

    public float get_EntryTransitionInDuration()
    {
        return Result();
    }

    public float get_EntryTransitionOutDuration()
    {
        return Result();
    }

    public Color get_ExitTransitionColor()
    {
        return Result();
    }

    public float get_ExitTransitionInDuration()
    {
        return Result();
    }

    public float get_ExitTransitionOutDuration()
    {
        return Result();
    }

    public double get_Start()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

    public void set_Duration(double value)
    {
        return;
    }

    public void set_End(double value)
    {
        return;
    }

    private void set_Start(double value)
    {
        return;
    }

}
