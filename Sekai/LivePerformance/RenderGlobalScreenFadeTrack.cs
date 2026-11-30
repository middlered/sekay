// Sekai.LivePerformance.RenderGlobalScreenFadeTrack
namespace Sekai.LivePerformance;

class RenderGlobalScreenFadeTrack
{
    public RenderGlobalScreenFadeTrack()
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x20 == 0) goto B33;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B33;
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x20 == 0) goto B33;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B11;
        // cmp w11, w10
        if (ArmCondition.HS) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;

    B13:
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B18:
        // cmp x9, x8
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        goto B32;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B25:
        if (w8 == 0) goto B16;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B33:
        UnresolvedCall();
    }

    public void SetStageManager(StageManager stageManager)
    {
        TailCall(Unresolved);
    }

}
