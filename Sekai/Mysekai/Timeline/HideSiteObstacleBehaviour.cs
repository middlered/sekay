// Sekai.Mysekai.Timeline.HideSiteObstacleBehaviour
namespace Sekai.Mysekai.Timeline;

class HideSiteObstacleBehaviour
{
    public HideSiteObstacleBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        Mysekai.Timeline.HideSiteObstacleBehaviour.SetDitherObstacle(/* … */);
        return;
    }

    public override void OnGraphStop(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnGraphStop(/* … */);
        TailCall(Sekai.Mysekai.Timeline.HideSiteObstacleBehaviour.SetDitherObstacle);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetDuration<__Il2CppFullySharedGenericStructType>(/* … */);
        Mysekai.Timeline.HideSiteObstacleBehaviour.SetDitherObstacle(/* … */);
        return;
    }

    private void SetDitherObstacle(float rate)
    {
        if ((w8 & (1UL << 0)) == 0) goto B19;
        _ = Mysekai.Site.SiteManager.Instance;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B11;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        _ = Mysekai.Site.SiteManager.Instance;
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B6:
        if (x20 == 0) goto B17;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.HS) goto B12;

    B9:
        if (w8 == 0) goto B13;

    B10:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B11:
        return;

    B12:
        // cmp x9, x8
        if (w8 != 0) goto B10;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B14:
        if (x8 == 0) goto B17;
        if (x20 == 0) goto B17;
        // fcmp s8, s0
        // fcmp s8, #0.0
        TailCall(Sekai.Mysekai.HomeSiteController.SetDitherObstacle);

    B17:
        UnresolvedCall();
    }

}
