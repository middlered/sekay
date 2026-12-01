// Sekai.Mysekai.Timeline.BodyLinkEffectTrack
namespace Sekai.Mysekai.Timeline;

class BodyLinkEffectTrack
{
    public BodyLinkEffectTrack()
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

    protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnityEngine.Timeline.TrackAsset.CreatePlayable(/* … */);
        UnityEngine.Playables.PlayableExtensions.IsValid<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Playables.Playable.GetPlayableType(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Playables.ScriptPlayable<object>.op_Explicit(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.Timeline.BodyLinkEffectBehaviour.BindContext(/* … */);

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject gameObject, int inputCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Timeline.TrackAsset.CreateTrackMixer(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public PlayerAvatarView GetBindingCharacter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B8:

    B9:
        return Result();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B5:
        if (x0 == 0) goto B11;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.HS) goto B10;
        return Result();

    B10:
        // cmp x9, x8
        return Result();

    B11:
        UnresolvedCall();
    }

}
