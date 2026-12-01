// Sekai.LivePerformance.WindVolumeOneSelfTrack
namespace Sekai.LivePerformance;

class WindVolumeOneSelfTrack
{
    public WindVolumeOneSelfTrack()
    {
        TailCall(CinemachineTrack..ctor);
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

    B2:
        CinemachineTrack.CreateTrackMixer(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x20 == 0) goto B34;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;
        goto B27;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B27;

    B9:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B27;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;
        goto B17;

    B36:
        UnresolvedCall();
        UnresolvedCall();

    B16:
        // cmp w25, w8
        if (ArmCondition.GE) goto B39;

    B17:
        if (x20 == 0) goto B34;
        if (x8 == 0) goto B20;
        // cmp w12, w11
        if (ArmCondition.HS) goto B25;

    B20:
        if (w8 != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x21 != 0) goto B36;
        goto B34;

    B25:
        // cmp x10, x9
        if (w8 != 0) goto B22;
        goto B21;

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        goto B33;

    B39:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:

    B33:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B34:
        UnresolvedCall();
    }

    public PlayableDirector get_PlayableDirector()
    {
        return Result();
    }

    private void set_PlayableDirector(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

}
