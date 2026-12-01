// Sekai.Timeline.Streaming.MobAvatarColorMixerBehaviour
namespace Sekai.Timeline.Streaming;

class MobAvatarColorMixerBehaviour
{
    public MobAvatarColorMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        if (x8 == 0) goto B29;
        goto B7;

    B4:
        if (w8 == 0) goto B13;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;

    B6:
        if (x8 == 0) goto B29;

    B7:
        // cmp x23, x9
        if (ArmCondition.GE) goto B33;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B6;
        if (x27 == 0) goto B29;
        if (x8 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.LO) goto B4;
        // cmp x10, x9
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B33:
        if (w9 == 0) goto B35;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        goto B28;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B25;
        if (x0 == 0) goto B27;
        if (x20 == 0) goto B29;
        if (x8 == 0) goto B29;
        Core.Streaming.MobAvatarTimelineController.OnStartColor(/* … */);
        goto B27;

    B25:
        if (x0 == 0) goto B27;
        Core.Streaming.MobAvatarTimelineController.OnPauseColor(/* … */);

    B27:
        UnresolvedCall();

    B28:
        return;

    B29:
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
