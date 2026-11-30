// Sekai.LivePerformance.FarAvatarPenlightMixerBehaviour
namespace Sekai.LivePerformance;

class FarAvatarPenlightMixerBehaviour
{
    public FarAvatarPenlightMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private TimelineClip GetClip(double time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B17;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B4;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.LE) goto B4;
        goto B15;

    B14:

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize(List<TimelineClip> clips, FarAvatarPenlightTrack track)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B5:
        return;

    B6:
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B8:
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        LivePerformance.FarAvatarPenlightMixerBehaviour.GetClip(/* … */);
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.LO) goto B5;
        // cmp x10, x9
        if (ArmCondition.NE) goto B5;
        // cmp x9, x21
        if (ArmCondition.EQ) goto B5;
        if (x8 == 0) goto B30;
        if (x8 == 0) goto B30;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;
        if (x20 == 0) goto B30;
        // cmp w22, #0
        Core.VirtualLive.FarAvatarGroup.SetPenlightVisible(/* … */);

    B20:
        goto B29;

    B21:
        if (x8 == 0) goto B5;
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;
        goto B28;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B26:
        if (x20 == 0) goto B30;
        Core.VirtualLive.FarAvatarGroup.ResetPenlightVisibleOverride(/* … */);

    B28:

    B29:
        UnresolvedCall();
        return;

    B30:
        UnresolvedCall();
    }

    public List<TimelineClip> get_Clips()
    {
        return Result();
    }

    private void set_Clips(List<TimelineClip> value)
    {
        TailCall(Unresolved);
    }

}
