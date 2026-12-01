// Sekai.Mysekai.Timeline.LoopFlagBehaviour
namespace Sekai.Mysekai.Timeline;

class LoopFlagBehaviour
{
    public LoopFlagBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private bool CheckIsTalkingNPC()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B4;
        _ = Mysekai.NPCAvatarPresenter.IsTalking;
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        goto B10;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B21:
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (x19 == 0) goto B19;
        _ = UnityEngine.Playables.PlayableDirector.time;
        UnityEngine.Playables.PlayableExtensions.GetDuration<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        goto B10;

    B23:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B10;
        Mysekai.Timeline.LoopFlagBehaviour.SetNPCEnableTalk(/* … */);
        Mysekai.Timeline.LoopFlagBehaviour.SetNPCIsFixtureActionAndTimelineLoop(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.Event.UpdateTalkActionButtonStateEventData>(/* … */);
        if (x21 == 0) goto B19;
        Mysekai.EventDispatcher.Publish(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        return;

    B19:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (w8 == 0) goto B6;
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B21;
        goto B14;

    B6:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B14;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        Mysekai.Timeline.LoopFlagBehaviour.TryCacheNPCList(/* … */);
        Mysekai.Timeline.LoopFlagBehaviour.SetNPCEnableTalk(/* … */);
        Mysekai.Timeline.LoopFlagBehaviour.SetNPCIsFixtureActionAndTimelineLoop(/* … */);
        Mysekai.Timeline.LoopFlagBehaviour.CheckIsTalkingNPC(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        Mysekai.Timeline.LoopFlagBehaviour.SetNPCChangeFixtureActionIdleState(/* … */);

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.Event.UpdateTalkActionButtonStateEventData>(/* … */);
        if (x23 == 0) goto B19;
        Mysekai.EventDispatcher.Publish(/* … */);

    B14:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Playables.PlayableDirector.time;
        UnityEngine.Playables.PlayableExtensions.GetDuration<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B19;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public override void PrepareFrame(Playable playable, FrameData info)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void SetNPCChangeFixtureActionIdleState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.NPCAvatarPresenter.ChangeState(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetNPCEnableIK(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.NPCAvatarPresenter.SetIKEnabled(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetNPCEnableTalk(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.NPCAvatarPresenter.SetTalkEnabled(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetNPCIsFixtureActionAndTimelineLoop(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B19;
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool TryCacheNPCList()
    {
        // Generated implementations: 1, 176 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B118;
        if (x0 == 0) goto B96;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B96;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B96;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B96;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B96;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B96;
        if (x22 != 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B96;
        if (x9 == 0) goto B122;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B124;
        if (ArmCondition.NE) goto B14;

    B122:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B19;
        goto B90;

    B124:
        CallIndirect(x9);
        if (x0 == 0) goto B90;

    B19:

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B109;
        if (x20 == 0) goto B92;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if (x0 == 0) goto B93;
        if (x20 == 0) goto B91;
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);
        if (x0 != 0) goto B45;

    B43:
        UnresolvedCall();
        goto B95;

    B44:
        if (x20 == 0) goto B43;

    B45:
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B64;
        if (x20 == 0) goto B76;
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        goto B59;

    B58:

    B59:
        CallIndirect(x8);
        if (x0 == 0) goto B75;
        if (x0 == 0) goto B77;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 != 0) goto B44;
        if (x0 == 0) goto B78;
        UnresolvedCall();
        goto B44;

    B64:
        if (x21 == 0) goto B72;

    B65:
        if (x9 == 0) goto B69;

    B67:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B70;
        if (ArmCondition.NE) goto B67;

    B69:
        UnresolvedCall();
        goto B71;

    B70:

    B71:
        CallIndirect(x8);

    B72:
        if (x20 != 0) goto B94;
        if (x20 != 0) goto B20;
        goto B90;

    B75:
        UnresolvedCall();
        goto B95;

    B76:
        UnresolvedCall();
        goto B95;

    B77:
        UnresolvedCall();
        goto B95;

    B78:
        UnresolvedCall();
        goto B95;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;

    B87:
        // cmp w21, #1
        if (ArmCondition.NE) goto B97;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B65;
        goto B72;

    B90:
        UnresolvedCall();
        goto B95;

    B91:
        UnresolvedCall();
        goto B95;

    B92:
        UnresolvedCall();
        goto B95;

    B93:
        UnresolvedCall();
        goto B95;

    B94:
        UnresolvedCall();

    B95:

    B96:
        UnresolvedCall();

    B97:
        UnresolvedCall();
        goto B107;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;

    B106:

    B107:
        // cmp w21, #1
        if (ArmCondition.NE) goto B120;
        UnresolvedCall();
        UnresolvedCall();

    B109:
        if (x19 == 0) goto B117;
        if (x9 == 0) goto B114;

    B112:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B115;
        if (ArmCondition.NE) goto B112;

    B114:
        UnresolvedCall();
        goto B116;

    B115:

    B116:
        CallIndirect(x8);

    B117:
        if (x0 != 0) goto B119;

    B118:
        return Result();

    B119:
        UnresolvedCall();

    B120:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_EnableTalkFlag()
    {
        return Result();
    }

    public double get_EndTime()
    {
        return Result();
    }

    public bool get_IsStarted()
    {
        return Result();
    }

    public bool get_LoopFlag()
    {
        return Result();
    }

    public Action get_OnBehaviourEndAction()
    {
        return Result();
    }

    public Action get_OnBehaviourPlayAction()
    {
        return Result();
    }

    public bool get_SkipFlag()
    {
        return Result();
    }

    public PlayableDirector get_director()
    {
        return Result();
    }

    public void set_EnableTalkFlag(bool value)
    {
        return;
    }

    public void set_EndTime(double value)
    {
        return;
    }

    private void set_IsStarted(bool value)
    {
        return;
    }

    public void set_LoopFlag(bool value)
    {
        return;
    }

    public void set_OnBehaviourEndAction(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnBehaviourPlayAction(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_SkipFlag(bool value)
    {
        return;
    }

    public void set_director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

}
