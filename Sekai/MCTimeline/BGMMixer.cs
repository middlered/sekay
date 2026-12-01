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
        if (ArmCondition.NE) goto B77;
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
        if (ArmCondition.GE) goto B77;
        if (x20 == 0) goto B55;
        if (x9 == 0) goto B13;
        // cmp w13, w12
        if (ArmCondition.HS) goto B62;

    B13:
        if (w22 != 0) goto B17;
        goto B72;

    B62:
        // cmp x11, x10
        if (w22 == 0) goto B72;

    B17:
        if (x0 == 0) goto B55;
        if ((w8 & (1UL << 0)) != 0) goto B72;
        _ = UnityEngine.Timeline.TimelineClip.end;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        _ = SoundManager.IsPlayingBGM;
        if (w0 == 0) goto B72;
        if ((w9 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B68;

    B67:
        if ((w9 & (1UL << 0)) != 0) goto B68;

    B26:
        UnresolvedCall();

    B68:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        // cmp w25, w21
        if (ArmCondition.NE) goto B72;
        if ((w8 & (1UL << 0)) == 0) goto B72;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        SoundManager.StopBGM(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x28 == 0) goto B55;
        if (x0 == 0) goto B55;
        SoundManager.PlayBGM(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B72:
        // fcmp s3, #0.0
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
        if ((w9 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B49;
        goto B75;

    B45:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x28 == 0) goto B55;
        if (x0 == 0) goto B55;
        SoundManager.PlayBGM(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B8;

    B74:
        if ((w9 & (1UL << 0)) != 0) goto B75;

    B49:
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        // cmp w22, w20
        if (ArmCondition.NE) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B7;

    B55:
        UnresolvedCall();

    B77:
        return;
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
