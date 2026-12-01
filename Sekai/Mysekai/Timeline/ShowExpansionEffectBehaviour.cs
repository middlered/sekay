// Sekai.Mysekai.Timeline.ShowExpansionEffectBehaviour
namespace Sekai.Mysekai.Timeline;

class ShowExpansionEffectBehaviour
{
    public ShowExpansionEffectBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnGraphStop(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Playables.PlayableBehaviour.OnGraphStop(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.SiteEnvironmentViewManager.ResetGlobalDissolve);

    B4:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetDuration<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        // fcmp s1, s2
        // fcmp s1, #0.0
        // fcmp s14, #0.0
        Mysekai.SiteEnvironmentViewManager.SetSiteExtension(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

}
