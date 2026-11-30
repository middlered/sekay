// Sekai.Core.Streaming.LightIntensityTrack
namespace Sekai.Core.Streaming;

class LightIntensityTrack
{
    public LightIntensityTrack()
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
        if (x0 == 0) goto B63;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (x24 == 0) goto B58;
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
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x24 == 0) goto B59;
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
        if (x0 == 0) goto B60;
        if (x25 == 0) goto B57;
        // cmp w11, w10
        if (ArmCondition.LO) goto B57;
        // cmp x9, x8
        if (ArmCondition.NE) goto B57;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Object.name;
        UnresolvedCall();
        goto B10;

    B35:
        if (x25 == 0) goto B43;

    B36:
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);

    B43:
        if (x24 != 0) goto B64;
        // cmp w20, #5
        if (ArmCondition.EQ) goto B46;
        if (w20 != 0) goto B56;

    B46:
        if (x23 == 0) goto B63;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B63;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B53;
        // cmp w11, w10
        if (ArmCondition.HS) goto B54;

    B53:
        goto B55;

    B54:
        // cmp x9, x8

    B55:
        UnresolvedCall();
        Core.Streaming.LightIntensityMixer.SetUp(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);

    B56:
        return Result();

    B57:
        UnresolvedCall();
        goto B62;

    B58:
        UnresolvedCall();
        goto B62;

    B59:
        UnresolvedCall();
        goto B62;

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B36;
        goto B43;

    B78:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnCreateClip(TimelineClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Timeline.TrackAsset.OnCreateClip(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTime.Now;
        System.DateTime.ToString(/* … */);
        if (x19 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w12, w11
        if (ArmCondition.LO) goto B9;
        // cmp x12, x9
        if (ArmCondition.NE) goto B9;
        // cmp x10, x9
        UnresolvedCall();
        return;

    B9:
        UnresolvedCall();
    }

}
