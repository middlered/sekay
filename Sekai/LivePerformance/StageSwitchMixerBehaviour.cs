// Sekai.LivePerformance.StageSwitchMixerBehaviour
namespace Sekai.LivePerformance;

class StageSwitchMixerBehaviour
{
    public StageSwitchMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private bool IsActiveClip(TimelineClip clip, double time)
    {
        if (x1 == 0) goto B5;
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        // fcmp s0, s1
        return Result();

    B5:
        UnresolvedCall();
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        LivePerformance.StageSwitchMixerBehaviour.RefreshDecoration(/* … */);
        return;
    }

    public override void OnGraphStop(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnGraphStop(/* … */);
        TailCall(Sekai.LivePerformance.StageSwitchMixerBehaviour.RefreshDecoration);
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        LivePerformance.StageSwitchMixerBehaviour.SetActiveDecoration(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        LivePerformance.StageSwitchMixerBehaviour.RefreshDecoration(/* … */);
        return;
    }

    private void RefreshDecoration()
    {
        // Generated implementations: 1, 324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.LivePerformance.StageSwitchMixerBehaviour.StageSwitchProcess);
    }

    private void SetActiveDecoration(bool active)
    {
        // Generated implementations: 1, 208 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.LivePerformance.StageSwitchMixerBehaviour.StageSwitchProcess);

    B4:
        UnresolvedCall();
    }

    public void Setup(TimelineClip[] clips, PlayableDirector director)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void StageSwitchProcess(Func<TimelineClip, StageSwitchClip, bool> onProcess)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (x8 == 0) goto B14;
        goto B7;

    B6:
        if (x8 == 0) goto B14;

    B7:
        // cmp w21, w9
        if (ArmCondition.GE) goto B13;
        if (x1 == 0) goto B14;
        if (x2 == 0) goto B6;
        // cmp w12, w11
        if (ArmCondition.LO) goto B6;
        // cmp x10, x9
        if (ArmCondition.NE) goto B6;
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        goto B6;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private TimelineClip[] get__clips()
    {
        return Result();
    }

    private PlayableDirector get__director()
    {
        return Result();
    }

    private void set__clips(TimelineClip[] value)
    {
        TailCall(Unresolved);
    }

    private void set__director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

}
