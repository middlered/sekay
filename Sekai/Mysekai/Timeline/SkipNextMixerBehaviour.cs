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
        if (ArmCondition.MI) goto B44;
        if (x0 == 0) goto B30;
        Mysekai.Timeline.SkipNextTrack.GetCurrentClip(/* … */);
        if (x0 == 0) goto B44;
        if (x20 == 0) goto B40;
        if (x9 == 0) goto B32;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B8;

    B32:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B19;

    B36:
        _ = UnityEngine.Timeline.TimelineClip.end;
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        Mysekai.Timeline.SkipNextMixerBehaviour.SeekWithoutRootMotion(/* … */);
        _ = UnityEngine.Time.time;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        Mysekai.MysekaiMagicaClothManager.RequestSuspend(/* … */);
        if (x19 == 0) goto B44;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B46;

    B40:
        _ = UnityEngine.Timeline.TimelineClip.end;
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        Mysekai.Timeline.SkipNextMixerBehaviour.SeekWithoutRootMotion(/* … */);
        _ = UnityEngine.Time.time;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        TailCall(Sekai.Mysekai.MysekaiMagicaClothManager.RequestSuspend);

    B34:
        CallIndirect(x8);
        if (w0 != 0) goto B36;

    B19:
        if (x19 == 0) goto B44;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B45;

    B44:
        return;

    B26:

    B45:
        TailJumpIndirect(x3);

    B28:

    B46:
        TailJumpIndirect(x3);

    B30:
        UnresolvedCall();
    }

    private void SeekWithoutRootMotion(double end)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B72;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B55;
        // cmp w11, w10
        if (ArmCondition.LO) goto B55;
        // cmp x9, x8
        if (ArmCondition.NE) goto B55;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (x0 == 0) goto B72;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B14;
        goto B71;

    B13:
        CallIndirect(x9);
        if (x0 == 0) goto B71;

    B14:
        goto B16;

    B15:
        if (x21 == 0) goto B71;

    B16:
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x21 == 0) goto B73;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if (x1 == 0) goto B15;
        // cmp w11, w10
        if (ArmCondition.LO) goto B15;
        // cmp x9, x8
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B74;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B36;
        // cmp w11, w10
        if (ArmCondition.HS) goto B38;

    B36:
        if (w8 != 0) goto B40;
        goto B39;

    B38:
        // cmp x9, x8
        if (w8 != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x21 == 0) goto B75;
        _ = UnityEngine.Animator.applyRootMotion;
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (x20 == 0) goto B77;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        UnityEngine.Animator.set_applyRootMotion(/* … */);
        goto B15;

    B46:
        if (x22 == 0) goto B54;

    B47:
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);

    B54:
        if (x21 != 0) goto B76;

    B55:
        if (x0 == 0) goto B72;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        if (x20 == 0) goto B72;
        if (w8 == 0) goto B69;
        if (x0 == 0) goto B72;
        UnityEngine.Playables.PlayableDirector.Evaluate(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B60:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B68;
        if ((w9 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B65;
        goto B66;

    B64:
        if ((w9 & (1UL << 0)) != 0) goto B66;

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B70;
        UnityEngine.Animator.set_applyRootMotion(/* … */);
        goto B60;

    B68:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B69:
        return;

    B70:
        UnresolvedCall();
        goto B78;

    B71:
        UnresolvedCall();
        goto B78;

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();
        goto B78;

    B74:
        UnresolvedCall();
        goto B78;

    B75:
        UnresolvedCall();
        goto B78;

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();

    B78:
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;

    B90:
        // cmp w1, #1
        if (ArmCondition.NE) goto B94;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B47;
        goto B54;

    B94:
        UnresolvedCall();
        goto B101;
        goto B97;
        goto B97;

    B97:
        // cmp w1, #1
        if (ArmCondition.NE) goto B100;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B69;
        UnresolvedCall();

    B100:
        UnresolvedCall();

    B101:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ToNextSituation(double end)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        Mysekai.Timeline.SkipNextMixerBehaviour.SeekWithoutRootMotion(/* … */);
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
