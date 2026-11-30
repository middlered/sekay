// Sekai.MCTimeline.MCTimelineCommentTrack
namespace Sekai.MCTimeline;

class MCTimelineCommentTrack
{
    public MCTimelineCommentTrack()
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
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x20 == 0) goto B42;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B42;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.HS) goto B41;

    B6:
        if (x25 == 0) goto B42;

    B7:
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        if (x0 == 0) goto B43;
        goto B16;

    B15:
        if (x25 == 0) goto B43;

    B16:
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B59;
        if (x25 == 0) goto B44;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if (x0 == 0) goto B45;
        if (x8 == 0) goto B33;
        // cmp w12, w11
        if (ArmCondition.HS) goto B35;

    B33:
        if (w8 != 0) goto B37;
        goto B36;

    B35:
        // cmp x10, x9
        if (w8 != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (x24 == 0) goto B46;
        _ = UnityEngine.Component.gameObject;
        if (x25 == 0) goto B47;
        UnresolvedCall();
        goto B15;

    B41:
        // cmp x9, x8
        if (x25 != 0) goto B7;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        goto B48;

    B44:
        UnresolvedCall();
        goto B48;

    B45:
        UnresolvedCall();
        goto B48;

    B46:
        UnresolvedCall();
        goto B48;

    B47:
        UnresolvedCall();

    B48:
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
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();

    B59:
        if (x24 == 0) goto B67;
        if (x9 == 0) goto B64;

    B62:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B62;

    B64:
        UnresolvedCall();
        goto B66;

    B65:

    B66:
        CallIndirect(x8);

    B67:
        if (x0 != 0) goto B69;
        UnityEngine.Timeline.TrackAsset.CreateTrackMixer(/* … */);
        return Result();

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
