// Sekai.Mysekai.Timeline.FixtureIdleAnimationLoopFlagBehaviour
namespace Sekai.Mysekai.Timeline;

class FixtureIdleAnimationLoopFlagBehaviour
{
    public FixtureIdleAnimationLoopFlagBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private bool CanLoop()
    {
        // cmp w8, w9
        return Result();
    }

    public void Initialize(FixtureIdleAnimationLoopFlagTrack track, int loopCount, double startTime)
    {
        UnresolvedCall();
        return;
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetGraph<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableGraph.GetResolver(/* … */);
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        _ = UnityEngine.Playables.PlayableDirector.time;
        // fcmp d1, d0
        if (ArmCondition.MI) goto B5;
        // cmp w8, w9
        if (ArmCondition.GE) goto B5;
        UnityEngine.Playables.PlayableExtensions.SetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        return;
    }

    public override void OnGraphStart(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnGraphStart(/* … */);
        return;
    }

}
