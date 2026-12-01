// Sekai.Timeline.Streaming.MobAvatarStampMixerBehaviour
namespace Sekai.Timeline.Streaming;

class MobAvatarStampMixerBehaviour
{
    public MobAvatarStampMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        if (x8 == 0) goto B28;
        goto B7;

    B4:
        if (w8 == 0) goto B13;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;

    B6:
        if (x8 == 0) goto B28;

    B7:
        // cmp x23, x9
        if (ArmCondition.GE) goto B32;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B6;
        if (x27 == 0) goto B28;
        if (x8 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.LO) goto B4;
        // cmp x10, x9
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B32:
        if (w9 == 0) goto B34;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        goto B27;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B18:
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;
        goto B26;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B22:
        if (x0 == 0) goto B26;
        if (x22 == 0) goto B28;
        if (x8 == 0) goto B28;
        Core.Streaming.MobAvatarTimelineController.OnStartStamp(/* … */);

    B26:
        UnresolvedCall();

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    public TimelineClip[] get_Clips()
    {
        return Result();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public MobAvatarTimelineController get_TimelineController()
    {
        return Result();
    }

    public void set_Clips(TimelineClip[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

    public void set_TimelineController(MobAvatarTimelineController value)
    {
        TailCall(Unresolved);
    }

}
