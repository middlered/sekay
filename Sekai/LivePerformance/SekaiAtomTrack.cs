// Sekai.LivePerformance.SekaiAtomTrack
namespace Sekai.LivePerformance;

class SekaiAtomTrack
{
    public SekaiAtomTrack()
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

    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject owner, int inputCount)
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B34;
        if (x21 == 0) goto B32;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B12;
        // cmp w11, w9
        if (ArmCondition.HS) goto B15;
        // cmp w11, w9
        if (ArmCondition.LO) goto B16;

    B10:
        // cmp x9, x8
        UnresolvedCall();
        if (w8 != 0) goto B13;
        goto B17;

    B12:
        UnresolvedCall();
        if (w8 == 0) goto B17;

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B33;

    B15:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B10;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;

    B18:
        if (x25 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;
        goto B23;

    B21:
        UnresolvedCall();

    B22:
        // cmp w26, w8
        if (ArmCondition.GE) goto B33;

    B23:
        if (x8 == 0) goto B32;
        if (x22 == 0) goto B32;
        // cmp w11, w10
        if (ArmCondition.LO) goto B32;
        // cmp x9, x8
        if (ArmCondition.NE) goto B32;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B30;
        if (x8 == 0) goto B32;
        UnresolvedCall();

    B30:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B22;
        if (x8 != 0) goto B21;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();
    }

    public void SetResolver(IAtomResolver resolver)
    {
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B65:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B41;
        if (x9 == 0) goto B67;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B5;

    B67:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B10;
        goto B36;

    B69:
        CallIndirect(x9);
        if (x0 == 0) goto B36;

    B10:
        goto B12;

    B11:
        if (x20 == 0) goto B36;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if (x20 == 0) goto B37;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B38;
        if (x8 == 0) goto B29;
        // cmp w12, w11
        if (ArmCondition.HS) goto B31;

    B29:
        if (w8 != 0) goto B33;
        goto B32;

    B31:
        // cmp x10, x9
        if (w8 != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;
        if (x20 == 0) goto B39;
        UnresolvedCall();
        goto B11;

    B36:
        UnresolvedCall();
        goto B40;

    B37:
        UnresolvedCall();
        goto B40;

    B38:
        UnresolvedCall();
        goto B40;

    B39:
        UnresolvedCall();

    B40:

    B41:
        UnresolvedCall();
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;

    B70:
        // cmp w1, #1
        if (ArmCondition.NE) goto B73;
        UnresolvedCall();
        UnresolvedCall();

    B51:
        if (x19 == 0) goto B59;
        if (x9 == 0) goto B56;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        CallIndirect(x8);

    B59:
        if (x0 != 0) goto B72;
        return;

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
