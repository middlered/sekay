// Sekai.Mysekai.Timeline.Site.SiteEnvironmentValueMixer
namespace Sekai.Mysekai.Timeline.Site;

class SiteEnvironmentValueMixer
{
    public SiteEnvironmentValueMixer()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private void BlendNoise(ref float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B6:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Playables.PlayableDirector.time;
        Mysekai.Timeline.Site.SiteEnvironmentValueMixer.GetClip(/* … */);
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w12, w11
        if (ArmCondition.HS) goto B13;

    B10:
        if (w8 == 0) goto B14;

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B20;

    B13:
        // cmp x10, x9
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B15:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x21 == 0) goto B21;
        if (x22 == 0) goto B21;
        if (x20 == 0) goto B21;
        UnresolvedCall();
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        // fcmp s0, s2
        // fcmp s0, #0.0
        // fcmp s2, #0.0

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public void Execute()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B38;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;

    B6:
        Mysekai.Timeline.Site.SiteEnvironmentValueMixer.ResetValues(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x21 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B12;

    B10:

    B11:
        // cmp x23, w8, sxtw
        if (ArmCondition.GE) goto B19;

    B12:
        if (x20 == 0) goto B39;
        // fcmp d0, d8
        if (ArmCondition.GT) goto B11;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.MI) goto B10;
        if (x8 == 0) goto B17;
        // cmp w12, w11
        if (ArmCondition.HS) goto B22;

    B17:
        if (w8 != 0) goto B20;
        goto B23;

    B19:
        if (w8 == 0) goto B23;

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        goto B38;

    B22:
        // cmp x10, x9
        if (w8 != 0) goto B20;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;

    B24:
        if (x0 == 0) goto B39;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (w23 != 0) goto B39;
        if (x21 == 0) goto B39;
        if (x0 == 0) goto B39;
        // fcmp s0, s1
        // fcmp s0, #0.0
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        if (x8 == 0) goto B39;
        Mysekai.Timeline.Site.SiteEnvironmentValueMixer.BlendNoise(/* … */);
        if (x8 == 0) goto B39;
        if (w8 == 0) goto B38;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B35;
        // cmp w8, #1
        if (ArmCondition.NE) goto B40;
        if (w8 != 0) goto B37;
        goto B36;

    B35:
        if (w8 != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:

    B38:
        return;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private TimelineClip GetClip(TrackAsset track, double time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 != 0) goto B5;
        if (x20 == 0) goto B14;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B14;

    B5:
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B8;

    B7:
        // cmp w20, w8
        if (ArmCondition.GE) goto B12;

    B8:
        if (x19 == 0) goto B14;
        // fcmp d0, d8
        if (ArmCondition.GT) goto B7;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.PL) goto B13;
        goto B7;

    B12:

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private TimelineClip GetClip(double time)
    {
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        goto B4;

    B3:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;

    B4:
        if (x19 == 0) goto B10;
        // fcmp d0, d8
        if (ArmCondition.GT) goto B3;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.PL) goto B9;
        goto B3;

    B8:

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private static T GetSubTrack<T>(SiteEnvironmentValueTrack parent)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B5;

    B2:
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B53;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B53;

    B7:
        if (x21 == 0) goto B56;
        UnityEngine.Timeline.TrackAsset.GetChildTracks(/* … */);
        if (x0 == 0) goto B56;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        if (x0 == 0) goto B54;
        goto B20;

    B17:

    B18:
        if (x21 != 0) goto B43;

    B19:
        if (x20 == 0) goto B54;

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if (x20 == 0) goto B55;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        goto B17;

    B41:
        if (x21 != 0) goto B45;
        goto B52;

    B43:
        UnresolvedCall();
        if (x0 == 0) goto B58;
        if (x21 == 0) goto B52;

    B45:
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);

    B52:
        if (x19 != 0) goto B57;

    B53:
        return Result();

    B54:
        UnresolvedCall();
        goto B59;

    B55:
        UnresolvedCall();
        goto B59;

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();

    B59:
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B45;
        goto B52;

    B70:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize(SiteEnvironmentValueTrack track, TimelineClip[] clips, PlayableDirector director)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.Timeline.Site.SiteEnvironmentValueMixer.GetSubTrack<object>(/* … */);
        TailCall(Unresolved);
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        TailCall(Sekai.Mysekai.Timeline.Site.SiteEnvironmentValueMixer.ResetValues);
    }

    public override void PrepareFrame(Playable playable, FrameData info)
    {
        UnityEngine.Playables.PlayableBehaviour.PrepareFrame(/* … */);
        Mysekai.Timeline.Site.SiteEnvironmentValueMixer.Execute(/* … */);
        return;
    }

    private void ResetValues()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B11;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B10;
        goto B9;

    B8:
        if (w8 != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:

    B11:
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

}
