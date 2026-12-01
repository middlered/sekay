// Sekai.LivePerformance.ShoutTimeMixerBehaviour
namespace Sekai.LivePerformance;

class ShoutTimeMixerBehaviour
{
    public ShoutTimeMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B36:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        _ = UnityEngine.Playables.FrameData.deltaTime;
        LivePerformance.ShoutTimeMixerBehaviour.UpdateMobAvatarStampEvent(/* … */);
        if (x8 == 0) goto B33;
        goto B7;

    B4:
        if (w8 == 0) goto B13;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;

    B6:
        if (x8 == 0) goto B33;

    B7:
        // cmp x23, x9
        if (ArmCondition.GE) goto B37;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B6;
        if (x27 == 0) goto B33;
        if (x8 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.LO) goto B4;
        // cmp x10, x9
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B37:
        if (w9 == 0) goto B39;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        goto B32;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;

    B18:
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;
        goto B31;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B22:
        if (x20 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B33;
        if (x1 == 0) goto B33;
        if (x22 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B33;
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        return;

    B33:
        UnresolvedCall();
    }

    private void UpdateMobAvatarStampEvent(float deltaTime)
    {
        // Generated implementations: 1, 32 bytes total.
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

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B26;
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B5;
        if (x0 == 0) goto B5;
        Core.Streaming.MobAvatarTimelineController.OnStartStamp(/* … */);
        goto B5;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (w8 == 0) goto B21;
        if (x20 == 0) goto B22;

    B18:
        if (x19 == 0) goto B25;

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
        if (x20 != 0) goto B18;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B19;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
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

    public MobAvatarTimelineController get_TimelineController()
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

    public void set_TimelineController(MobAvatarTimelineController value)
    {
        TailCall(Unresolved);
    }

}
