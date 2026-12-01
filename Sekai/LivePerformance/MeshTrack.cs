// Sekai.LivePerformance.MeshTrack
namespace Sekai.LivePerformance;

class MeshTrack
{
    public MeshTrack()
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

    B2:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B43;
        if (x9 == 0) goto B54;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B54:
        UnresolvedCall();
        goto B55;

    B8:

    B55:
        CallIndirect(x9);

    B10:
        if (x24 == 0) goto B40;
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
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if (x24 == 0) goto B41;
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
        LivePerformance.MeshTrack.RenameClipDisplayName(/* … */);
        goto B10;

    B26:
        if (x25 == 0) goto B34;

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

    B34:
        if (x24 != 0) goto B44;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B43;
        UnresolvedCall();
        if (x19 == 0) goto B43;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B40:
        UnresolvedCall();
        goto B42;

    B41:
        UnresolvedCall();

    B42:

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        goto B56;
        goto B56;
        goto B56;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B27;
        goto B34;

    B58:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RenameClipDisplayName(TimelineClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp w12, w11
        if (ArmCondition.LO) goto B17;
        // cmp x10, x9
        if (ArmCondition.NE) goto B17;
        if (x21 == 0) goto B13;
        if (w9 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B9:
        if ((w8 & (1UL << 31)) != 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        _ = UnityEngine.Object.name;
        System.String.Format(/* … */);
        goto B16;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B13:
        TailCall(Unresolved);

    B14:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Object.name;

    B16:
        UnresolvedCall();
        return;

    B17:
        UnresolvedCall();
    }

}
