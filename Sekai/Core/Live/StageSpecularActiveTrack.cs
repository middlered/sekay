// Sekai.Core.Live.StageSpecularActiveTrack
namespace Sekai.Core.Live;

class StageSpecularActiveTrack
{
    public StageSpecularActiveTrack()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x20 == 0) goto B21;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B22;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B9:
        if (x20 == 0) goto B21;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B16;
        // cmp x9, x8
        if (w8 == 0) goto B17;

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B22:
        if (w9 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B16:
        if (w8 != 0) goto B12;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B18:
        if (x21 == 0) goto B21;
        Core.Live.StageSpecularActiveMixerBehaviour.Initialize(/* … */);
        if (w9 != 0) goto B24;
        goto B23;

    B21:
        UnresolvedCall();
    }

}
