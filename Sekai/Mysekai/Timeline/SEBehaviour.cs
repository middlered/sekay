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

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        Mysekai.Timeline.SEBehaviour.StopSEIfNeeded(/* … */);
        return;
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B29;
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

    B29:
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
        if (x23 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B32;
        // cmp w12, w11
        if (ArmCondition.HS) goto B36;

    B32:
        if (w8 == 0) goto B37;

    B33:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B38;

    B34:
        if (x21 == 0) goto B28;
        goto B39;

    B36:
        // cmp x10, x9
        if (w8 != 0) goto B33;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B34;

    B38:

    B39:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B41;
        if (x21 == 0) goto B43;
        goto B24;

    B41:
        if (x21 == 0) goto B25;
        goto B26;

    B43:

    B24:
        Mysekai.Timeline.SEBehaviour.PlaySE(/* … */);
        goto B44;

    B25:

    B26:
        Mysekai.Timeline.SEBehaviour.PlaySE(/* … */);

    B44:

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        TailCall(Sekai.Mysekai.Timeline.SEBehaviour.StopSEIfNeeded);
    }

    private uint PlaySE(string cueName, string assetBundleName, Vector3 position)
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
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CP.LogUtility.LogError(/* … */);
        return Result();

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

    private uint PlaySE(string cueName, string assetBundleName, bool stopOnClipExit)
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
        if (x0 == 0) goto B15;
        if (x19 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B6:
        if (w8 == 0) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w20 == 0) goto B13;
        if (x0 == 0) goto B15;
        TailCall(Sekai.SoundManager.PlaySE);

    B13:
        if (x0 == 0) goto B15;
        SoundManager.PlaySEOneShot(/* … */);
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void StopSEIfNeeded()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        SoundManager.StopSE(/* … */);

    B7:

    B8:
        return;

    B9:
        UnresolvedCall();
    }

}
