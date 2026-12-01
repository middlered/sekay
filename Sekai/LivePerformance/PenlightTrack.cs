// Sekai.LivePerformance.PenlightTrack
namespace Sekai.LivePerformance;

class PenlightTrack
{
    public PenlightTrack()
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
        if ((w8 & (1UL << 0)) != 0) goto B62;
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

    B62:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B41;
        if (x9 == 0) goto B55;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B55:
        UnresolvedCall();
        goto B63;

    B8:

    B63:
        CallIndirect(x9);

    B64:
        if (x24 == 0) goto B38;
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
        if ((w0 & (1UL << 0)) == 0) goto B66;
        if (x24 == 0) goto B39;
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
        LivePerformance.PenlightTrack.RenameClipDisplayName(/* … */);
        goto B64;

    B66:
        if (x25 == 0) goto B67;

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);

    B67:
        if (x24 != 0) goto B42;
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x20 == 0) goto B41;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B72;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B72;
        // cmp w11, w10
        if (ArmCondition.HS) goto B76;

    B72:
        if (w8 != 0) goto B74;

    B73:
        UnresolvedCall();

    B74:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B41;
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B76:
        // cmp x9, x8
        if (w8 != 0) goto B74;
        goto B73;

    B38:
        UnresolvedCall();
        goto B40;

    B39:
        UnresolvedCall();

    B40:

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B27;
        goto B67;

    B59:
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
        if (x19 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w12, w11
        if (ArmCondition.LO) goto B10;
        // cmp x10, x9
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B10;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        TailCall(Unresolved);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
