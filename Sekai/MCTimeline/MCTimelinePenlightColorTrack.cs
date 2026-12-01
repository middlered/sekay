// Sekai.MCTimeline.MCTimelinePenlightColorTrack
namespace Sekai.MCTimeline;

class MCTimelinePenlightColorTrack
{
    public MCTimelinePenlightColorTrack()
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
        if (x0 == 0) goto B68;
        if (x9 == 0) goto B56;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B56:
        UnresolvedCall();
        goto B57;

    B8:

    B57:
        CallIndirect(x9);

    B10:
        if (x24 == 0) goto B65;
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
        if ((w0 & (1UL << 0)) == 0) goto B62;
        if (x24 == 0) goto B66;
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
        if (x0 == 0) goto B67;
        if (x0 == 0) goto B64;
        // cmp w11, w10
        if (ArmCondition.LO) goto B64;
        // cmp x9, x8
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        goto B10;

    B62:
        if (x25 == 0) goto B63;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);

    B63:
        if (x24 != 0) goto B69;
        UnityEngine.Timeline.TrackAsset.CreateTrackMixer(/* … */);
        return Result();

    B64:
        UnresolvedCall();
        goto B34;

    B65:
        UnresolvedCall();
        goto B34;

    B66:
        UnresolvedCall();
        goto B34;

    B67:
        UnresolvedCall();

    B34:

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;

    B75:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B44;
        goto B63;

    B78:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
