// Sekai.Core.Live.MusicItemUvScrollTrack
namespace Sekai.Core.Live;

class MusicItemUvScrollTrack
{
    public MusicItemUvScrollTrack()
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
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x21 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.HS) goto B10;

    B8:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B11;

    B9:
        Core.Live.MusicItemUvScrollMixerBehaviour.Initialize(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B10:
        // cmp x9, x8
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 != 0) goto B9;

    B11:
        UnresolvedCall();
    }

    protected override void OnBeforeTrackSerialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Timeline.TrackAsset.OnBeforeTrackSerialize(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        Timeline.Common.TrackAssetExtensions.FindIndex(/* … */);
        if ((x0 & (1UL << 63)) != 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        UnityEngine.Object.set_name(/* … */);

    B7:
        return;
    }

    private void OnValidate()
    {
        return;
    }

}
