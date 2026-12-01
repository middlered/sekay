// Sekai.Core.Streaming.RideableObjectMovementMixerBehaviour
namespace Sekai.Core.Streaming;

class RideableObjectMovementMixerBehaviour
{
    public RideableObjectMovementMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        TailCall(Sekai.Core.Streaming.RideableObjectMovementMixerBehaviour.RestoreVehicle);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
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
        if (x8 == 0) goto B95;
        if (x8 == 0) goto B95;
        if (x22 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.HS) goto B9;

    B6:
        if (w8 == 0) goto B10;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;
        goto B35;

    B9:
        // cmp x9, x8
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B35;

    B11:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B95;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B95;

    B15:
        if (x8 == 0) goto B96;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        Core.Streaming.RideableObjectRegistry.Get(/* … */);
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B26;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B95;
        if (x8 == 0) goto B96;
        System.String.Concat(/* … */);
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        TailCall(UnityEngine.Debug.LogWarning);

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B20;

    B26:
        if (x23 == 0) goto B96;
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if (w9 == 0) goto B32;

    B29:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        goto B35;

    B31:
        UnresolvedCall();
        if (w9 != 0) goto B29;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;

    B33:
        if (x0 == 0) goto B96;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);

    B35:
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B56;
        goto B39;

    B37:

    B38:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp x24, w0, sxtw
        if (ArmCondition.GE) goto B57;

    B39:
        if (x8 == 0) goto B96;
        // cmp x24, x8
        if (ArmCondition.GE) goto B57;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B38;
        if (x8 == 0) goto B96;
        // cmp x24, x9
        if (ArmCondition.HS) goto B97;
        if (x25 == 0) goto B96;
        if (x8 == 0) goto B47;
        // cmp w12, w11
        if (ArmCondition.HS) goto B54;

    B47:
        if (w8 != 0) goto B49;

    B48:
        UnresolvedCall();

    B49:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;
        // fcmp d8, d0
        if (ArmCondition.MI) goto B38;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d8, d0
        if (ArmCondition.LE) goto B38;
        if (x26 != 0) goto B37;
        goto B96;

    B54:
        // cmp x10, x9
        if (w8 != 0) goto B49;
        goto B48;

    B56:

    B57:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B95;
        if (x28 == 0) goto B96;
        if (x24 == 0) goto B96;
        // cmp w8, #1
        if (ArmCondition.LT) goto B65;

    B62:
        if (x27 == 0) goto B96;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B68;
        // cmp x25, x8
        if (ArmCondition.LT) goto B62;

    B65:
        if (w8 == 0) goto B69;

    B66:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B70;
        goto B95;

    B68:
        if (w8 != 0) goto B66;

    B69:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B95;

    B70:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B95;
        goto B74;

    B72:
        Core.Streaming.RideableObjectMovementClip.EvaluateDistance(/* … */);

    B73:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp x25, w0, sxtw
        if (ArmCondition.GE) goto B93;

    B74:
        if (x8 == 0) goto B96;
        // cmp x25, x8
        if (ArmCondition.GE) goto B93;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B73;
        if (x8 == 0) goto B96;
        // cmp x25, x9
        if (ArmCondition.HS) goto B97;
        if (x26 == 0) goto B96;
        if (x8 == 0) goto B82;
        // cmp w12, w11
        if (ArmCondition.HS) goto B91;

    B82:
        if (w8 != 0) goto B84;

    B83:
        UnresolvedCall();

    B84:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B73;
        if (x27 == 0) goto B96;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B73;
        // fcmp d8, d0
        if (ArmCondition.MI) goto B73;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d8, d0
        if (ArmCondition.GT) goto B73;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d1, #0.0
        if (ArmCondition.LE) goto B72;
        // fcmp s0, s12
        // fcmp s0, #0.0
        goto B72;

    B91:
        // cmp x10, x9
        if (w8 != 0) goto B84;
        goto B83;

    B93:
        // fcmp s9, #0.0
        if (ArmCondition.LS) goto B95;
        UnresolvedCall();
        Core.Streaming.RideableObject.SetCartPosition(/* … */);

    B95:
        return;

    B96:
        UnresolvedCall();

    B97:
        UnresolvedCall();
    }

    private void RestoreVehicle()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B8:
        if (x20 == 0) goto B14;

    B9:
        TailCall(Sekai.Core.Streaming.RideableObject.ResetToInitial);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B11:
        if (x8 == 0) goto B17;
        if (w8 == 0) goto B15;
        Core.Streaming.RideableObjectRegistry.Get(/* … */);
        if (x0 != 0) goto B9;

    B14:
        return;

    B15:
        UnresolvedCall();
        Core.Streaming.RideableObjectRegistry.Get(/* … */);
        if (x0 != 0) goto B9;
        goto B14;

    B17:
        UnresolvedCall();
    }

    public void SetClips(TimelineClip[] clips)
    {
        TailCall(Unresolved);
    }

    public void SetTrack(RideableObjectMovementTrack track)
    {
        TailCall(Unresolved);
    }

}
