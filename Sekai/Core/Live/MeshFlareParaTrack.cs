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
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x20 == 0) goto B15;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B15;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B22;
        // cmp w11, w10
        if (ArmCondition.HS) goto B31;

    B22:
        if (x22 == 0) goto B14;

    B23:
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;

    B28:
        Core.Live.MeshFlareParaTrack.SetParamTypeForClip(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B28;

    B29:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B15;
        Core.Live.MeshFlareParaMixerBehaviour.Setup(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B31:
        // cmp x9, x8
        if (x22 != 0) goto B23;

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
        TailCall(Sekai.Core.Live.MeshFlareParaTrack.SetParamTypeForClip);
    }

    private void OnValidate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B6:
        Core.Live.MeshFlareParaTrack.SetParamTypeForClip(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B6;

    B7:
        return;

    B8:
        UnresolvedCall();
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
        if (ArmCondition.LT) goto B19;

    B18:
        Core.Live.MeshFlareParaTrack.SetParamTypeForClip(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B18;

    B19:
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
        if (x0 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B11;

    B6:
        return;

    B11:
        Core.Live.MeshFlareParaClip.SetParamType(/* … */);
        return;
    }

    public MeshFlareParaOrder get_MeshFlareParaTrackOrder()
    {
        return Result();
    }

}
