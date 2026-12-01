// Sekai.Core.Live.MeshFlareParaTrack
namespace Sekai.Core.Live;

class MeshFlareParaTrack
{
    public MeshFlareParaTrack()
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

    B2:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x21 == 0) goto B15;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B15;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B34;
        // cmp w11, w10
        if (ArmCondition.HS) goto B37;

    B34:
        if (x20 == 0) goto B14;

    B35:
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Core.Live.MeshFlareParaTrack.SetParamTypeForClip(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B15;
        Core.Live.MeshFlareParaMixerBehaviour.Setup(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B37:
        // cmp x9, x8
        if (x20 != 0) goto B35;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    protected override void OnBeforeTrackSerialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        UnityEngine.Timeline.TrackAsset.OnBeforeTrackSerialize(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;

    B4:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Timeline.TrackAsset.OnBeforeTrackSerialize(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;

    B8:
        Timeline.Common.TrackAssetExtensions.FindIndex(/* … */);
        UnityEngine.Object.set_name(/* … */);
        return;
    }

    protected override void OnCreateClip(TimelineClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B15;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        // cmp w12, w11
        if (ArmCondition.LO) goto B15;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B16;

    B15:
        return;

    B16:
        return;
    }

    private void OnValidate()
    {
        TailCall(Sekai.Core.Live.MeshFlareParaTrack.SetParamTypeForClip);
    }

    private void SetParamTypeForClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        goto B24;

    B22:

    B23:
        // cmp x24, x9
        if (ArmCondition.GE) goto B31;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();

    B26:
        if (x23 == 0) goto B22;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (x9 == 0) goto B23;
        // cmp w13, w12
        if (ArmCondition.LO) goto B23;
        // cmp x11, x10
        if (ArmCondition.NE) goto B23;
        goto B23;

    B31:
        return;

    B15:
        UnresolvedCall();
    }

    private void SetParamTypeForClip(TimelineClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        // cmp w12, w11
        if (ArmCondition.LO) goto B6;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B15;

    B6:
        return;

    B15:
        return;
    }

    public MeshFlareParaOrder get_MeshFlareParaTrackOrder()
    {
        return Result();
    }

}
