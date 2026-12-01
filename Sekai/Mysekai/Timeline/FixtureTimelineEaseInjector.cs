// Sekai.Mysekai.Timeline.FixtureTimelineEaseInjector
namespace Sekai.Mysekai.Timeline;

class FixtureTimelineEaseInjector
{
    private static string BuildSkipReason(TimelineClip clip)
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

    B2:
        if (x19 == 0) goto B19;
        if (x8 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B11;

    B5:
        if (w8 == 0) goto B12;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B7:
        if (x0 == 0) goto B10;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B19;
        CallIndirect(x9);

    B10:
        // cmp x0, #0
        TailCall(System.String.Concat);

    B11:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B13:
        if (x20 == 0) goto B19;
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;

    B16:
        return Result();

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;

    B18:
        _ = UnityEngine.Timeline.TimelineClip.easeInDuration;
        UnresolvedCall();
        _ = UnityEngine.Timeline.TimelineClip.easeOutDuration;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B19:
        UnresolvedCall();
    }

    private static double CalcEaseDuration(TimelineClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(System.Math.Min);

    B6:
        UnresolvedCall();
    }

    private static bool CanInjectEase(TimelineClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B21;
        if (x8 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B9;

    B5:
        if (w8 == 0) goto B10;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B7:

    B8:
        return Result();

    B9:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B11:
        if (x20 == 0) goto B21;
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B14:
        return Result();

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B16:
        _ = UnityEngine.Timeline.TimelineClip.easeInDuration;
        // fcmp d0, #0.0
        if (ArmCondition.LS) goto B18;
        Mysekai.Timeline.FixtureTimelineEaseInjector.IsInjectedEaseValue(/* … */);
        if (w0 == 0) goto B8;

    B18:
        _ = UnityEngine.Timeline.TimelineClip.easeOutDuration;
        // fcmp d0, #0.0
        if (ArmCondition.LS) goto B20;
        TailCall(Sekai.Mysekai.Timeline.FixtureTimelineEaseInjector.IsInjectedEaseValue);

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    public static void Inject(PlayableDirector playableDirector, bool injectEaseOut = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B6;
        goto B58;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B58;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B58;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B58;

    B10:
        if (x20 == 0) goto B63;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B13;
        // cmp w11, w10
        if (ArmCondition.HS) goto B16;

    B13:
        if (w8 == 0) goto B17;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        goto B58;

    B16:
        // cmp x9, x8
        if (w8 != 0) goto B14;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B58;

    B18:
        if (x20 == 0) goto B63;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B63;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B27;
        goto B60;

    B26:
        CallIndirect(x9);
        if (x0 == 0) goto B60;

    B27:
        goto B29;

    B28:
        if (x22 == 0) goto B60;

    B29:
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        if (x22 == 0) goto B61;
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        if (x22 == 0) goto B59;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B59;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        _ = UnityEngine.Object.name;
        Mysekai.Timeline.FixtureTimelineEaseInjector.InjectToTrack(/* … */);
        goto B28;

    B49:
        if (x20 == 0) goto B57;

    B50:
        if (x9 == 0) goto B54;

    B52:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B55;
        if (ArmCondition.NE) goto B52;

    B54:
        UnresolvedCall();
        goto B56;

    B55:

    B56:
        CallIndirect(x8);

    B57:
        if (x19 != 0) goto B64;

    B58:
        return;

    B59:
        UnresolvedCall();
        goto B62;

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;

    B71:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B50;
        goto B57;

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void InjectToTrack(AnimationTrack track, string timelineName, bool injectEaseOut)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B70;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B70;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x9);

    B11:

    B12:
        if (x22 == 0) goto B65;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x22 == 0) goto B66;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x21 == 0) goto B30;
        if (x0 == 0) goto B68;
        // fcmp d0, d1
        if (ArmCondition.PL) goto B31;

    B30:

    B31:
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B67;
        // fcmp d0, d1
        if (ArmCondition.LE) goto B12;
        goto B11;

    B35:
        if (x23 == 0) goto B43;

    B36:
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);

    B43:
        if (x22 != 0) goto B71;
        // cmp w25, #7
        if (ArmCondition.EQ) goto B46;
        if (w25 != 0) goto B64;

    B46:
        if (x21 == 0) goto B64;
        Mysekai.Timeline.FixtureTimelineEaseInjector.CanInjectEase(/* … */);
        Mysekai.Timeline.FixtureTimelineEaseInjector.CanInjectEase(/* … */);
        if (w23 == 0) goto B53;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        System.Math.Min(/* … */);
        UnityEngine.Timeline.TimelineClip.set_easeInDuration(/* … */);

    B53:
        if ((w19 & (1UL << 0)) == 0) goto B61;
        if (w22 == 0) goto B64;
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        if (x20 == 0) goto B70;
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        System.Math.Min(/* … */);
        goto B63;

    B61:
        if (x20 == 0) goto B70;
        _ = UnityEngine.Timeline.TimelineClip.easeOutDuration;
        Mysekai.Timeline.FixtureTimelineEaseInjector.IsInjectedEaseValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B64;

    B63:
        UnityEngine.Timeline.TimelineClip.set_easeOutDuration(/* … */);

    B64:
        return;

    B65:
        UnresolvedCall();
        goto B69;

    B66:
        UnresolvedCall();
        goto B69;

    B67:
        UnresolvedCall();
        goto B69;

    B68:
        UnresolvedCall();

    B69:

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;

    B76:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B36;
        goto B43;

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool IsEaseAbsentOrInjected(double easeDuration, TimelineClip clip)
    {
        // fcmp d0, #0.0
        if (ArmCondition.LS) goto B2;
        TailCall(Sekai.Mysekai.Timeline.FixtureTimelineEaseInjector.IsInjectedEaseValue);

    B2:
        return Result();
    }

    private static bool IsFixtureTrack(AnimationTrack track)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B5;
        TailCall(System.String.Contains);

    B5:
        UnresolvedCall();
    }

    private static bool IsInjectedEaseValue(double easeDuration, TimelineClip clip)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B2:
        if (x19 == 0) goto B10;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Math.Min(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        // fcmp d0, d1
        return Result();

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B9:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B10:
        UnresolvedCall();
    }

}
