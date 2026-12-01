// Sekai.Mysekai.Timeline.FieldCameraLookAtSiteBehaviour
namespace Sekai.Mysekai.Timeline;

class FieldCameraLookAtSiteBehaviour
{
    public FieldCameraLookAtSiteBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (x20 == 0) goto B25;
        _ = Mysekai.Site.SiteManager.Instance;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x8 == 0) goto B25;
        if (x20 == 0) goto B25;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x21 == 0) goto B25;
        if (x0 == 0) goto B25;
        if (x9 == 0) goto B30;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B18;

    B30:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B23;
        goto B25;

    B31:
        CallIndirect(x9);
        if (x0 == 0) goto B25;

    B23:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Transform.position;
        return;

    B25:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B15;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B8:
        if (x22 == 0) goto B16;
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetDuration<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        if (x23 == 0) goto B16;
        // fcmp s0, s3
        // fcmp s0, #0.0
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        UnityEngine.Transform.LookAt(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

}
