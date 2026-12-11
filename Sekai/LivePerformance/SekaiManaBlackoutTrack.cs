// Sekai.LivePerformance.SekaiManaBlackoutTrack
namespace Sekai.LivePerformance;

class SekaiManaBlackoutTrack
{
    public SekaiManaBlackoutTrack()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x19 == 0) goto B16;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x19 == 0) goto B16;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B12;
        // cmp w11, w10
        if (ArmCondition.HS) goto B20;

    B12:
        if (w8 == 0) goto B21;

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B14:
        if (x21 == 0) goto B16;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B25;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B18:
        if (w9 == 0) goto B24;

    B19:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B20:
        // cmp x9, x8
        if (w8 != 0) goto B13;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B22:
        UnresolvedCall();
        if (x20 == 0) goto B16;

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        LivePerformance.SekaiManaBlackoutMixerBehaviour.ResolveMovieMaterialPlayers(/* … */);
        if (w9 != 0) goto B19;

    B24:
        UnresolvedCall();
        goto B19;
    }

}
