// Sekai.LivePerformance.ImageSequenceTrack
namespace Sekai.LivePerformance;

class ImageSequenceTrack
{
    public ImageSequenceTrack()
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
        UnityEngine.Timeline.TrackAsset.CreateTrackMixer(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x20 == 0) goto B62;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B74;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B74;

    B9:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B74;
        if (x21 == 0) goto B62;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B13;
        // cmp w11, w10
        if (ArmCondition.HS) goto B49;

    B13:
        if (w8 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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

    B23:
        if (x19 == 0) goto B58;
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
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x19 == 0) goto B59;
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
        if (x0 == 0) goto B60;
        if (x0 == 0) goto B57;
        // cmp w11, w10
        if (ArmCondition.LO) goto B57;
        // cmp x9, x8
        if (ArmCondition.NE) goto B57;
        LivePerformance.ImageSequenceClip.Setup(/* … */);
        goto B23;

    B43:
        if (x20 == 0) goto B53;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B52;

    B49:
        // cmp x9, x8
        if (w8 != 0) goto B15;
        goto B14;

    B51:

    B52:
        CallIndirect(x8);

    B53:
        if (x19 != 0) goto B63;

    B74:
        if (w9 != 0) goto B76;
        UnresolvedCall();

    B76:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B57:
        UnresolvedCall();
        goto B61;

    B58:
        UnresolvedCall();
        goto B61;

    B59:
        UnresolvedCall();
        goto B61;

    B60:
        UnresolvedCall();

    B61:

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;

    B69:
        // cmp w1, #1
        if (ArmCondition.NE) goto B73;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B44;
        goto B53;

    B73:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
