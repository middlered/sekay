// Sekai.Mysekai.Timeline.Site.SiteEnvironmentColorMixer
namespace Sekai.Mysekai.Timeline.Site;

class SiteEnvironmentColorMixer
{
    public SiteEnvironmentColorMixer()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public void Execute()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B37;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;

    B6:
        Mysekai.Timeline.Site.SiteEnvironmentColorMixer.ResetColor(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x21 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B12;

    B10:

    B11:
        // cmp x23, w8, sxtw
        if (ArmCondition.GE) goto B19;

    B12:
        if (x20 == 0) goto B38;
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
        goto B37;

    B22:
        // cmp x10, x9
        if (w8 != 0) goto B20;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;

    B24:
        if (x21 == 0) goto B38;
        if (x21 == 0) goto B37;
        if (x0 == 0) goto B38;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (w23 != 0) goto B38;
        // fcmp s0, s1
        // fcmp s0, #0.0
        UnityEngine.Gradient.Evaluate(/* … */);
        if (x8 == 0) goto B38;
        if (w8 == 0) goto B37;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B34;
        // cmp w8, #1
        if (ArmCondition.NE) goto B39;
        if (w8 != 0) goto B36;
        goto B35;

    B34:
        if (w8 != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:

    B37:
        return;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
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

    public void Initialize(SiteEnvironmentColorTrack track, TimelineClip[] clips, PlayableDirector director)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        TailCall(Sekai.Mysekai.Timeline.Site.SiteEnvironmentColorMixer.ResetColor);
    }

    public override void PrepareFrame(Playable playable, FrameData info)
    {
        UnityEngine.Playables.PlayableBehaviour.PrepareFrame(/* … */);
        Mysekai.Timeline.Site.SiteEnvironmentColorMixer.Execute(/* … */);
        return;
    }

    private void ResetColor()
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
