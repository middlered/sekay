// Sekai.Core.Live.CutInTrack
namespace Sekai.Core.Live;

class CutInTrack
{
    public CutInTrack()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B60;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B60;
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B60;
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B60;
        Core.Live.CutInMixerBehaviour.Setup(/* … */);
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B60;
        if (x9 == 0) goto B77;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B79;
        if (ArmCondition.NE) goto B11;

    B77:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B16;
        goto B55;

    B79:
        CallIndirect(x9);
        if (x0 == 0) goto B55;

    B16:
        goto B19;

    B18:
        if (x19 == 0) goto B55;

    B19:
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
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x19 == 0) goto B57;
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
        if (x0 == 0) goto B56;
        if (x8 == 0) goto B36;
        // cmp w12, w11
        if (ArmCondition.HS) goto B38;

    B36:
        if (w8 != 0) goto B80;
        goto B39;

    B38:
        // cmp x10, x9
        if (w8 != 0) goto B80;

    B39:
        UnresolvedCall();

    B80:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B18;
        if (x20 == 0) goto B58;
        _ = UnityEngine.Timeline.TimelineClip.end;
        goto B18;

    B43:
        if (x20 == 0) goto B51;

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

    B51:
        if (x19 != 0) goto B61;
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B55:
        UnresolvedCall();
        goto B59;

    B56:
        UnresolvedCall();
        goto B59;

    B57:
        UnresolvedCall();
        goto B59;

    B58:
        UnresolvedCall();

    B59:

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;

    B82:
        // cmp w1, #1
        if (ArmCondition.NE) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B44;
        goto B51;

    B84:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
