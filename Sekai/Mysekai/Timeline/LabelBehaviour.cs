// Sekai.Mysekai.Timeline.LabelBehaviour
namespace Sekai.Mysekai.Timeline;

class LabelBehaviour
{
    public LabelBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public void Initialize(LabelTrack textTrack)
    {
        TailCall(Unresolved);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        if (x19 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B10:
        return;
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<Mysekai.Timeline.LabelBehaviour.<>c__DisplayClass6_0>(/* … */);
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B10;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B6:
        if (x0 == 0) goto B11;
        Mysekai.Timeline.LabelTrack.RefreshBindings(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetGraph<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableGraph.GetRootPlayable(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B15;
        // cmp w12, w11
        if (ArmCondition.LO) goto B15;
        // cmp x10, x9
        if (ArmCondition.NE) goto B15;
        Mysekai.Timeline.LabelBehaviour.TryCacheScreenLayer(/* … */);
        if (x25 == 0) goto B14;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);

    B14:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private bool TryCacheScreenLayer()
    {
        if (x8 == 0) goto B2;
        UnresolvedCall();
        return Result();

    B2:
        UnresolvedCall();
        goto B10;
        goto B4;

    B4:
        // cmp w1, #1
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        return Result();

    B9:
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

    public TimelineClip get_CurrentClip()
    {
        return Result();
    }

}
