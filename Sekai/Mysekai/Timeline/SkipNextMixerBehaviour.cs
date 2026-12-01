// Sekai.Mysekai.Timeline.SkipNextMixerBehaviour
namespace Sekai.Mysekai.Timeline;

class SkipNextMixerBehaviour
{
    public SkipNextMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public void Initialize(PlayableDirector playableDirector, SkipNextTrack track)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        Mysekai.EventDispatcher.Remove(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B5;
        Mysekai.EventDispatcher.Register(/* … */);
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.Timeline.SkipNextTrack.SetupReferences(/* … */);
        Mysekai.Timeline.SkipNextMixerBehaviour.TryCacheScreenLayer(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void OnReceiveNextSituationEvent(MysekaiEventDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        TailCall(Sekai.Mysekai.Timeline.SkipNextMixerBehaviour.OnReceiveTapEventData);
    }

    private void OnReceiveTapEventData(CutSceneNextSituationEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B25;
        if (x0 == 0) goto B30;
        Mysekai.Timeline.SkipNextTrack.GetCurrentClip(/* … */);
        if (x0 == 0) goto B25;
        if (x20 == 0) goto B33;
        if (x9 == 0) goto B32;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B8;

    B32:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B19;

    B11:
        _ = UnityEngine.Timeline.TimelineClip.end;
        Mysekai.Timeline.SkipNextMixerBehaviour.ToNextSituation(/* … */);
        if (x19 == 0) goto B25;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B27;

    B33:
        _ = UnityEngine.Timeline.TimelineClip.end;
        TailCall(Sekai.Mysekai.Timeline.SkipNextMixerBehaviour.ToNextSituation);

    B34:
        CallIndirect(x8);
        if (w0 != 0) goto B11;

    B19:
        if (x19 == 0) goto B25;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B29;

    B25:
        return;

    B26:

    B27:
        TailJumpIndirect(x3);

    B28:

    B29:
        TailJumpIndirect(x3);

    B30:
        UnresolvedCall();
    }

    private void ToNextSituation(double end)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        _ = UnityEngine.Time.time;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiMagicaClothManager.RequestSuspend);

    B5:
        UnresolvedCall();
    }

    private bool TryCacheScreenLayer()
    {
        if (x8 == 0) goto B2;
        UnresolvedCall();
        return Result();

    B2:
        UnresolvedCall();
        goto B10;
        goto B4;

    B4:
        // cmp w1, #1
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        return Result();

    B9:
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

}
