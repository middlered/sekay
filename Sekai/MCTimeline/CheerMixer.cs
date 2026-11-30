// Sekai.MCTimeline.CheerMixer
namespace Sekai.MCTimeline;

class CheerMixer
{
    public CheerMixer()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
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

    B2:
        if (x0 == 0) goto B71;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #1
        if (ArmCondition.NE) goto B70;
        if (x0 == 0) goto B71;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x8 == 0) goto B71;
        goto B9;

    B7:

    B8:
        if (x8 == 0) goto B71;

    B9:
        // cmp w23, w9
        if (ArmCondition.GE) goto B70;
        if (x21 == 0) goto B71;
        if (x8 == 0) goto B13;
        // cmp w12, w11
        if (ArmCondition.HS) goto B26;

    B13:
        if (w8 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x20 == 0) goto B71;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w23 == 0) goto B51;
        if (x8 == 0) goto B71;
        // cmp w28, w9
        if (ArmCondition.HS) goto B72;
        if (x0 == 0) goto B71;
        if (x8 == 0) goto B25;
        // cmp w12, w11
        if (ArmCondition.HS) goto B28;

    B25:
        goto B29;

    B26:
        // cmp x10, x9
        if (w8 != 0) goto B15;
        goto B14;

    B28:
        // cmp x10, x9

    B29:
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B51;
        // fcmp s11, #0.0
        if (ArmCondition.HI) goto B51;
        _ = UnityEngine.Timeline.TimelineClip.end;
        if (w8 == 0) goto B51;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        // cmp w28, w22
        if (ArmCondition.NE) goto B51;
        if (w8 == 0) goto B51;
        if (x8 == 0) goto B50;
        if (x26 == 0) goto B71;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B48;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x0 == 0) goto B71;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac(/* … */);

    B48:
        if (x0 == 0) goto B71;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac(/* … */);

    B50:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B51:
        // fcmp s11, #0.0
        if (ArmCondition.LT) goto B54;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d1
        if (ArmCondition.LE) goto B54;
        if (w8 == 0) goto B67;

    B54:
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d1
        if (ArmCondition.HI) goto B8;
        if (w8 == 0) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B60;
        goto B61;

    B59:
        if ((w9 & (1UL << 0)) != 0) goto B61;

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        // cmp w23, w21
        if (ArmCondition.NE) goto B8;
        if (w8 == 0) goto B8;
        if (x0 == 0) goto B7;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac(/* … */);
        goto B7;

    B67:
        if (x0 == 0) goto B69;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac(/* … */);

    B69:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B8;

    B70:
        return;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
    }

    public TimelineClip[] get_Clips()
    {
        return Result();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public void set_Clips(TimelineClip[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

}
