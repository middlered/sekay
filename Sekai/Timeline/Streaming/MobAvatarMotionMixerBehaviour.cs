// Sekai.Timeline.Streaming.MobAvatarMotionMixerBehaviour
namespace Sekai.Timeline.Streaming;

class MobAvatarMotionMixerBehaviour
{
    public MobAvatarMotionMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private void OnUpdateEvent(TimelineClip currentClip, TimelineClip prevClip, double time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B6;
        _ = UnityEngine.Timeline.TimelineClip.end;
        if (x20 == 0) goto B34;
        if (x10 != 0) goto B37;
        goto B34;

    B6:
        if (x20 == 0) goto B34;
        if (x10 == 0) goto B34;

    B37:
        // cmp w12, w9
        if (ArmCondition.LO) goto B34;
        // cmp x11, x8
        if (ArmCondition.NE) goto B34;
        if (x10 == 0) goto B34;
        // cmp x10, x20
        if (ArmCondition.EQ) goto B31;
        if (x10 == 0) goto B19;
        if (x11 == 0) goto B34;
        // cmp w13, w9
        if (ArmCondition.LO) goto B34;
        // cmp x9, x8
        if (ArmCondition.NE) goto B34;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B19;
        Core.Streaming.MobAvatarTimelineController.OnPauseMotion(/* … */);

    B19:
        if (x22 == 0) goto B28;
        // cmp x10, x22
        if (ArmCondition.EQ) goto B28;
        if (x8 == 0) goto B34;
        // cmp w12, w11
        if (ArmCondition.LO) goto B34;
        // cmp x10, x9
        if (ArmCondition.NE) goto B34;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B28;
        Core.Streaming.MobAvatarTimelineController.OnStartMotion(/* … */);
        if (x0 == 0) goto B28;
        Core.Streaming.MobAvatarTimelineController.OnPauseMotion(/* … */);

    B28:
        if (x0 == 0) goto B30;
        Core.Streaming.MobAvatarTimelineController.OnStartMotion(/* … */);

    B30:
        UnresolvedCall();

    B31:
        if (x0 == 0) goto B33;
        TailCall(Sekai.Core.Streaming.MobAvatarTimelineController.OnUpdateMotion);

    B33:
        return;

    B34:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x8 == 0) goto B8;

    B5:
        // cmp x22, x9
        if (ArmCondition.GE) goto B9;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s10, #0.0
        if (ArmCondition.GE) goto B16;
        if (x8 != 0) goto B5;

    B8:
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B8;
        // cmp w12, w11
        if (ArmCondition.LO) goto B8;
        // cmp x10, x9
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        Core.Streaming.MobAvatarTimelineController.OnPauseMotion(/* … */);
        goto B17;

    B16:
        Timeline.Streaming.MobAvatarMotionMixerBehaviour.OnUpdateEvent(/* … */);

    B17:
        return;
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
