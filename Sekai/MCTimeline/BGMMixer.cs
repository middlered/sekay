// Sekai.MCTimeline.BGMMixer
namespace Sekai.MCTimeline;

class BGMMixer
{
    public BGMMixer()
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

    B2:
        if (x0 == 0) goto B55;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #1
        if (ArmCondition.NE) goto B56;
        if (x0 == 0) goto B55;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x8 == 0) goto B55;
        goto B9;

    B7:
        SoundManager.StopBGM(/* … */);

    B8:
        if (x8 == 0) goto B55;

    B9:
        // cmp w22, w9
        if (ArmCondition.GE) goto B56;
        if (x20 == 0) goto B55;
        if (x10 == 0) goto B13;
        // cmp w14, w13
        if (ArmCondition.HS) goto B15;

    B13:
        if (w22 != 0) goto B16;
        goto B35;

    B15:
        // cmp x12, x11
        if (w22 == 0) goto B35;

    B16:
        // cmp w27, w9
        if (ArmCondition.HS) goto B57;
        if (x0 == 0) goto B55;
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B35;
        // fcmp s11, #0.0
        if (ArmCondition.HI) goto B35;
        _ = UnityEngine.Timeline.TimelineClip.end;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        _ = SoundManager.IsPlayingBGM;
        if (w0 == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        // cmp w27, w21
        if (ArmCondition.NE) goto B35;
        if (w8 == 0) goto B35;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        SoundManager.StopBGM(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x28 == 0) goto B55;
        if (x0 == 0) goto B55;
        SoundManager.PlayBGM(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B35:
        // fcmp s11, #0.0
        if (ArmCondition.HI) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        _ = SoundManager.IsPlayingBGM;
        if ((w0 & (1UL << 0)) == 0) goto B45;

    B38:
        _ = UnityEngine.Timeline.TimelineClip.end;
        if (x28 == 0) goto B55;
        // fcmp d0, d1
        if (ArmCondition.HI) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        _ = SoundManager.IsPlayingBGM;
        if (w0 == 0) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B49;
        goto B50;

    B45:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x28 == 0) goto B55;
        if (x0 == 0) goto B55;
        SoundManager.PlayBGM(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B8;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B50;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        // cmp w22, w20
        if (ArmCondition.NE) goto B8;
        if (w8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B7;

    B55:
        UnresolvedCall();

    B56:
        return;

    B57:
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
