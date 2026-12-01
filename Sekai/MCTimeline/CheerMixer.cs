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
        if (ArmCondition.NE) goto B88;
        if (x0 == 0) goto B71;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x8 == 0) goto B71;
        goto B9;

    B75:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B8:
        if (x8 == 0) goto B71;

    B9:
        // cmp w23, w9
        if (ArmCondition.GE) goto B88;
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
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w23 == 0) goto B81;
        if (x8 == 0) goto B71;
        // cmp w28, w9
        if (ArmCondition.HS) goto B72;
        if (x0 == 0) goto B71;
        if (x8 == 0) goto B25;
        // cmp w12, w11
        if (ArmCondition.HS) goto B28;

    B25:
        goto B77;

    B26:
        // cmp x10, x9
        if (w8 != 0) goto B15;
        goto B14;

    B28:
        // cmp x10, x9

    B77:
        if ((w8 & (1UL << 0)) != 0) goto B81;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // cmp w8, #1
        if (ArmCondition.NE) goto B81;
        if ((w9 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B79:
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
        if (ArmCondition.NE) goto B81;
        if ((w8 & (1UL << 0)) == 0) goto B81;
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

    B81:
        // fcmp s0, #0.0
        if (ArmCondition.LT) goto B54;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d1
        if (ArmCondition.LE) goto B54;
        if ((w8 & (1UL << 0)) == 0) goto B84;

    B54:
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d1
        if (ArmCondition.HI) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B60;
        goto B61;

    B84:
        if (x0 == 0) goto B75;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac(/* … */);
        goto B75;

    B85:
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
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B87;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac(/* … */);

    B87:
        goto B8;

    B88:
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
