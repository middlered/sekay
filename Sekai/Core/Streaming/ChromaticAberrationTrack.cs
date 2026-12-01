// Sekai.Core.Streaming.ChromaticAberrationTrack
namespace Sekai.Core.Streaming;

class ChromaticAberrationTrack
{
    public ChromaticAberrationTrack()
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

    B2:
        if (x22 == 0) goto B57;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        // cmp w0, #0
        // ccmp x23, #0, #0, ne
        if (ArmCondition.EQ) goto B57;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B57;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);

    B16:
        if (x25 == 0) goto B53;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (x25 == 0) goto B54;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        if (x1 == 0) goto B55;
        if (x0 == 0) goto B52;
        // cmp w11, w10
        if (ArmCondition.LO) goto B52;
        // cmp x9, x8
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        goto B16;

    B36:
        if (x26 == 0) goto B44;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);

    B44:
        if (x25 != 0) goto B58;
        // cmp w27, #5
        if (ArmCondition.EQ) goto B47;
        if (w27 != 0) goto B51;

    B47:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);

    B51:
        return Result();

    B52:
        UnresolvedCall();
        goto B56;

    B53:
        UnresolvedCall();
        goto B56;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        if (x26 != 0) goto B37;
        goto B44;

    B67:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
