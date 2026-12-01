// Sekai.Mysekai.Timeline.FadePanelBehaviour
namespace Sekai.Mysekai.Timeline;

class FadePanelBehaviour
{
    public FadePanelBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public void Initialize(FadePanelTrack fadePanelTrack)
    {
        TailCall(Unresolved);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        // Generated implementations: 2, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B15;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B6:
        if (x0 == 0) goto B16;
        Mysekai.Timeline.FadePanelTrack.SetReferences(/* … */);
        if (x8 != 0) goto B9;
        Mysekai.Timeline.FadePanelBehaviour.TryCacheScreenLayer(/* … */);

    B9:
        UnityEngine.Playables.PlayableExtensions.GetGraph<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableGraph.GetRootPlayable(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x22 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B14;
        if (x0 == 0) goto B16;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;

    B14:
        Mysekai.Timeline.FadePanelBehaviour.UpdateAlpha(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        Mysekai.Timeline.FadePanelBehaviour.UpdateAlpha(/* … */);
        return;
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

    private void UpdateAlpha(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        UnityEngine.Playables.PlayableExtensions.GetGraph<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableGraph.GetRootPlayable(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x9 == 0) goto B35;
        if (x8 == 0) goto B34;
        // cmp w11, w13
        if (ArmCondition.LO) goto B8;
        // cmp x13, x12
        if (ArmCondition.EQ) goto B13;

    B8:
        // cmp w11, w13
        if (ArmCondition.LO) goto B34;
        // cmp x10, x12
        if (ArmCondition.NE) goto B34;
        // fcmp s0, s5
        if (ArmCondition.LE) goto B26;
        if (x2 == 0) goto B34;
        goto B28;

    B13:
        // fcmp s12, s0
        if (ArmCondition.LE) goto B20;
        if (x19 == 0) goto B34;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B30;

    B20:
        if (x19 == 0) goto B34;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B32;

    B26:
        if (x2 == 0) goto B34;

    B28:
        UnresolvedCall();
        goto B34;

    B29:

    B30:
        goto B33;

    B31:

    B32:

    B33:
        CallIndirect(x8);

    B34:
        return;

    B35:
        UnresolvedCall();
    }

}
