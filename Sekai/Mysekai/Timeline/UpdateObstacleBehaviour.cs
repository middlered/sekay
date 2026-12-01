// Sekai.Mysekai.Timeline.UpdateObstacleBehaviour
namespace Sekai.Mysekai.Timeline;

class UpdateObstacleBehaviour
{
    public UpdateObstacleBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B11;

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
        Mysekai.HomeSiteController.UpdateObstacle(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

}
