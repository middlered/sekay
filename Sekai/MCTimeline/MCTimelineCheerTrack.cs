// Sekai.MCTimeline.MCTimelineCheerTrack
namespace Sekai.MCTimeline;

class MCTimelineCheerTrack
{
    public MCTimelineCheerTrack()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B59;
        if (x9 == 0) goto B74;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B76;
        if (ArmCondition.NE) goto B5;

    B74:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B10;
        goto B55;

    B76:
        CallIndirect(x9);
        if (x0 == 0) goto B55;

    B10:
        goto B13;

    B11:
        UnresolvedCall();

    B12:
        if (x24 == 0) goto B55;

    B13:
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
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (x24 == 0) goto B57;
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
        if (x0 == 0) goto B56;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B12;
        // cmp w9, w11
        if (ArmCondition.LO) goto B34;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B11;

    B34:
        // cmp w9, w11
        if (ArmCondition.LO) goto B12;
        // cmp x8, x10
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        goto B12;

    B37:
        if (x25 == 0) goto B45;

    B38:
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);

    B45:
        if (x24 != 0) goto B60;
        // cmp w21, #5
        if (ArmCondition.EQ) goto B48;
        if (w21 != 0) goto B54;

    B48:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B59;
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x19 == 0) goto B59;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B59;
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);

    B54:
        return Result();

    B55:
        UnresolvedCall();
        goto B58;

    B56:
        UnresolvedCall();
        goto B58;

    B57:
        UnresolvedCall();

    B58:

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B38;
        goto B45;

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
