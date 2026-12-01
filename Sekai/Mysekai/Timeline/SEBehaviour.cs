// Sekai.Mysekai.Timeline.SEBehaviour
namespace Sekai.Mysekai.Timeline;

class SEBehaviour
{
    public SEBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public void Initialize(SETrack seTrack)
    {
        TailCall(Unresolved);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B27;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B6:
        UnityEngine.Playables.PlayableExtensions.GetGraph<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableGraph.GetResolver(/* … */);
        if (x0 == 0) goto B28;
        // cmp w11, w10
        if (ArmCondition.LO) goto B28;
        // cmp x9, x8
        if (ArmCondition.NE) goto B28;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Transform.position;
        UnityEngine.Playables.PlayableExtensions.GetGraph<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableGraph.GetRootPlayable(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x22 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B15;
        // cmp w12, w11
        if (ArmCondition.HS) goto B17;

    B15:
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B18;
        goto B28;

    B17:
        // cmp x10, x9
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;

    B18:
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B22;
        if (x19 == 0) goto B24;
        Mysekai.Timeline.SEBehaviour.PlaySE(/* … */);
        goto B27;

    B22:
        if (x19 == 0) goto B25;
        goto B26;

    B24:
        Mysekai.Timeline.SEBehaviour.PlaySE(/* … */);
        goto B27;

    B25:

    B26:
        Mysekai.Timeline.SEBehaviour.PlaySE(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    private void PlaySE(string cueName, string assetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        if (x19 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B6:
        if (w8 == 0) goto B13;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(CP.LogUtility.LogError);

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void PlaySE(string cueName, string assetBundleName, Vector3 position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        if (x19 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B6:
        if (w8 == 0) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TailCall(CP.LogUtility.LogError);

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        TailCall(Sekai.SoundManager.Play3DSE);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

}
