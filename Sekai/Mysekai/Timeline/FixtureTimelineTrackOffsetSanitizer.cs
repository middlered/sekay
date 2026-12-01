// Sekai.Mysekai.Timeline.FixtureTimelineTrackOffsetSanitizer
namespace Sekai.Mysekai.Timeline;

class FixtureTimelineTrackOffsetSanitizer
{
    private static bool HasRootTransformClip(AnimationTrack animationTrack)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B44;
        Mysekai.Timeline.FixtureTimelineTrackOffsetSanitizer.HasRootTransforms(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B44;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x9);

    B13:
        if (x19 == 0) goto B41;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x20 == 0) goto B42;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        FUnit.TimelineUtil.GetAnimationClip(/* … */);
        Mysekai.Timeline.FixtureTimelineTrackOffsetSanitizer.HasRootTransforms(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (x21 != 0) goto B32;
        goto B39;

    B31:
        if (x21 == 0) goto B39;

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);

    B39:
        if (x20 != 0) goto B45;
        return Result();

    B41:
        UnresolvedCall();
        goto B43;

    B42:
        UnresolvedCall();

    B43:

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;

    B50:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B32;
        goto B39;

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool HasRootTransforms(AnimationClip animationClip)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x19 == 0) goto B13;
        _ = UnityEngine.AnimationClip.empty;
        if ((w0 & (1UL << 0)) == 0) goto B9;
        return Result();

    B9:
        _ = UnityEngine.AnimationClip.hasGenericRootTransform;
        if ((w0 & (1UL << 0)) != 0) goto B11;
        _ = UnityEngine.AnimationClip.hasMotionCurves;
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B11:
        return Result();

    B12:
        TailCall(UnityEngine.AnimationClip.get_hasRootCurves);

    B13:
        UnresolvedCall();
    }

    private static bool IsFixtureTrack(AnimationTrack animationTrack)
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

    private static void NormalizeCharacterTrack(AnimationTrack animationTrack)
    {
        if (x0 == 0) goto B4;
        if (w8 == 0) goto B3;

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public static void Sanitize(PlayableDirector playableDirector)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B6;
        goto B43;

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
        if (w0 == 0) goto B43;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B43;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;

    B10:
        if (x19 == 0) goto B48;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B13;
        // cmp w11, w10
        if (ArmCondition.HS) goto B16;

    B13:
        if (w8 == 0) goto B17;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        goto B43;

    B16:
        // cmp x9, x8
        if (w8 != 0) goto B14;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;

    B18:
        FUnit.TimelineUtil.GetAllTracksOfType<object>(/* … */);
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B20;
        _ = UnityEngine.Timeline.AnimationTrack.rotation;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B45;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (x19 == 0) goto B46;
        _ = UnityEngine.Object.name;
        if (w8 != 0) goto B20;
        Mysekai.Timeline.FixtureTimelineTrackOffsetSanitizer.HasRootTransformClip(/* … */);
        goto B20;

    B40:
        if (w8 == 0) goto B20;
        goto B20;

    B42:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B43:
        return;

    B44:
        UnresolvedCall();
        goto B47;

    B45:
        UnresolvedCall();
        goto B47;

    B46:
        UnresolvedCall();

    B47:

    B48:
        UnresolvedCall();
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B43;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void SanitizeFixtureTrack(AnimationTrack animationTrack, string timelineName)
    {
        if (x0 == 0) goto B4;
        if (w8 == 0) goto B3;
        return;

    B3:
        Mysekai.Timeline.FixtureTimelineTrackOffsetSanitizer.HasRootTransformClip(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

}
