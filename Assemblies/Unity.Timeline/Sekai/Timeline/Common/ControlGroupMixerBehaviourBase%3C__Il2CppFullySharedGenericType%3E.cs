// Sekai.Timeline.Common.ControlGroupMixerBehaviourBase<__Il2CppFullySharedGenericType>
namespace Sekai.Timeline.Common;

class ControlGroupMixerBehaviourBase<__Il2CppFullySharedGenericType>
{
    protected ControlGroupMixerBehaviourBase()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public int GetGroupCount()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B6:
        if (x8 == 0) goto B15;
        if (x19 == 0) goto B13;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B13:
        return Result();

    B14:
        TailJumpIndirect(x2);

    B15:
        UnresolvedCall();
    }

    public override void PrepareFrame(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B26;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B6:
        if (x22 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Playables.PlayableDirector.time;
        Timeline.Common.PlayableUtil.GetCurrentClipIndex(/* … */);
        if ((w0 & (1UL << 31)) == 0) goto B26;
        if (x22 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B20;
        goto B26;

    B19:
        CallIndirect(x8);
        if (w0 == 0) goto B26;

    B20:
        if (x22 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B25;

    B25:
        CallIndirect(x8);

    B26:
        // cmp x9, x8
        if (ArmCondition.NE) goto B28;
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    public void Setup(PlayableDirector director, TimelineClip[] clips, ControlGroupBase controlGroup, IControlGroupTrack<TValue> track)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailJumpIndirect(x2);
    }

    protected ControlGroupBase get_ControlGroup()
    {
        return Result();
    }

    protected PlayableDirector get_Director()
    {
        return Result();
    }

    protected TimelineClip[] get_TimelineClips()
    {
        return Result();
    }

    protected IControlGroupTrack<TValue> get_Track()
    {
        return Result();
    }

    private void set_ControlGroup(ControlGroupBase value)
    {
        TailCall(Unresolved);
    }

    private void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

    private void set_TimelineClips(TimelineClip[] value)
    {
        TailCall(Unresolved);
    }

    private void set_Track(IControlGroupTrack<TValue> value)
    {
        TailCall(Unresolved);
    }

}
