// Sekai.MCTimeline.MCTimelineCharacterSpawnTrack
namespace Sekai.MCTimeline;

class MCTimelineCharacterSpawnTrack
{
    public MCTimelineCharacterSpawnTrack()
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

    B2:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B45;
        if (x9 == 0) goto B62;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B64;
        if (ArmCondition.NE) goto B5;

    B62:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B10;
        goto B30;

    B64:
        CallIndirect(x9);
        if (x0 == 0) goto B30;

    B10:

    B11:
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x24 == 0) goto B43;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B42;
        if (x28 == 0) goto B41;
        // cmp w11, w10
        if (ArmCondition.LO) goto B41;
        // cmp x9, x8
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B11;

    B30:
        UnresolvedCall();
        goto B44;

    B31:
        if (x25 == 0) goto B39;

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
        if (x24 != 0) goto B46;
        UnityEngine.Timeline.TrackAsset.CreateTrackMixer(/* … */);
        return Result();

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B32;
        goto B39;

    B67:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
