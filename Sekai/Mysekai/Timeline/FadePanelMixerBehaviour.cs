// Sekai.Mysekai.Timeline.FadePanelMixerBehaviour
namespace Sekai.Mysekai.Timeline;

class FadePanelMixerBehaviour
{
    public FadePanelMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private void ClipSetup(double currentTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w21, w0
        if (ArmCondition.GE) goto B23;
        if (x8 == 0) goto B29;
        // cmp w9, w10
        if (ArmCondition.HS) goto B30;
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B23;
        // cmp w10, w12
        if (ArmCondition.LO) goto B9;
        // cmp x12, x11
        if (ArmCondition.EQ) goto B17;

    B9:
        // cmp w10, w12
        if (ArmCondition.LO) goto B23;
        // cmp x9, x11
        if (ArmCondition.NE) goto B23;
        if (x19 == 0) goto B23;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B27;

    B17:
        if (x19 == 0) goto B23;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B25;

    B23:
        return;

    B24:

    B25:
        goto B28;

    B26:

    B27:

    B28:
        TailJumpIndirect(x2);

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    public void Initialize(FadePanelTrack fadePanelTrack)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        if (x8 != 0) goto B4;
        Mysekai.Timeline.FadePanelMixerBehaviour.TryCacheScreenLayer(/* … */);

    B4:
        UnityEngine.Playables.PlayableExtensions.GetGraph<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableGraph.GetRootPlayable(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B15;
        if (x8 == 0) goto B20;
        if (w9 == 0) goto B21;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.PL) goto B17;
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #2
        if (ArmCondition.LT) goto B18;

    B11:
        if (x8 == 0) goto B20;
        // cmp w22, w9
        if (ArmCondition.HS) goto B21;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, w0
        if (ArmCondition.LT) goto B11;

    B15:
        // cmp w8, w20
        if (ArmCondition.EQ) goto B17;

    B16:
        Mysekai.Timeline.FadePanelMixerBehaviour.ClipSetup(/* … */);

    B17:
        return;

    B18:
        // cmp w8, w20
        if (ArmCondition.NE) goto B16;
        goto B17;

    B20:
        UnresolvedCall();

    B21:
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

}
