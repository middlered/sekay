// Sekai.LivePerformance.BPMTrack
namespace Sekai.LivePerformance;

class BPMTrack
{
    public BPMTrack()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);
    }

    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Debug.Log(/* … */);
        UnityEngine.Timeline.TrackAsset.CreateTrackMixer(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x20 == 0) goto B17;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Debug.LogError(/* … */);
        if (w8 != 0) goto B16;
        goto B15;

    B14:
        LivePerformance.BPMTrack.Reload(/* … */);
        if (w8 != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    public void GetBeatTimings(List<float> beatTimings, double beatPerMeasure = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B38;
        if (x8 == 0) goto B38;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);
        goto B8;

    B7:

    B8:
        if (x9 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        goto B12;

    B11:
        // cmp w24, w8
        if (ArmCondition.GE) goto B38;

    B12:
        if (x21 == 0) goto B39;
        if (x8 == 0) goto B15;
        // cmp w12, w11
        if (ArmCondition.HS) goto B36;

    B15:
        if (w8 != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        _ = UnityEngine.Timeline.TimelineClip.end;
        if (x22 == 0) goto B39;
        // fcmp d15, d0
        if (ArmCondition.PL) goto B11;
        goto B22;

    B21:
        // fcmp d15, d9
        if (ArmCondition.PL) goto B11;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        // fcmp d10, #0.0
        if (ArmCondition.GE) goto B29;
        // fcmp d0, d11
        if (ArmCondition.NE) goto B32;
        goto B31;

    B29:
        // fcmp d0, d13
        if (ArmCondition.NE) goto B33;

    B31:
        // tst x8, #1
        goto B34;

    B32:
        goto B34;

    B33:

    B34:
        // fcmp d0, d2
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        goto B21;

    B36:
        // cmp x10, x9
        if (w8 != 0) goto B17;
        goto B16;

    B38:
        return;

    B39:
        UnresolvedCall();
    }

    private double GetRoundedTime(double time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // fcmp d8, #0.0
        if (ArmCondition.GE) goto B7;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B10;
        goto B9;

    B7:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B11;

    B9:
        // tst x8, #1
        goto B12;

    B10:
        goto B12;

    B11:

    B12:
        // fcmp d0, d2
        return Result();
    }

    private void Reload()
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
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B12;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(UnityEngine.Debug.LogError);

    B11:

    B12:
        CallIndirect(x8);

    B13:
        if (x21 == 0) goto B42;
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
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x21 == 0) goto B43;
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
        LivePerformance.BPMTrack.RenameClipDisplayName(/* … */);
        goto B13;

    B29:
        if (x22 == 0) goto B37;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);

    B37:
        if (x21 != 0) goto B45;
        // cmp w23, #5
        if (ArmCondition.EQ) goto B40;
        if (w23 != 0) goto B41;

    B40:
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B41:
        return;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B30;
        goto B37;

    B53:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RenameClipDisplayName(TimelineClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w12, w11
        if (ArmCondition.LO) goto B7;
        // cmp x10, x9
        if (ArmCondition.NE) goto B7;
        System.Single.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

}
