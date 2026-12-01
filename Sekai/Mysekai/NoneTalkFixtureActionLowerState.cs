// Sekai.Mysekai.NoneTalkFixtureActionLowerState
namespace Sekai.Mysekai;

class NoneTalkFixtureActionLowerState
{
    public NoneTalkFixtureActionLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, NPCAvatarAITalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<Mysekai.NPCLowerStateBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.NPCActionPointApproach>(/* … */);
        TailCall(Unresolved);
    }

    protected override void OnEnter()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        // cmp x20, #0
        // ccmp x21, #0, #4, ne
        if (ArmCondition.EQ) goto B23;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B18;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((x22 & (1UL << 63)) != 0) goto B18;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B27;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w0, w22
        if (ArmCondition.GT) goto B16;
        goto B18;

    B15:
        CallIndirect(x9);
        // cmp w0, w22
        if (ArmCondition.LE) goto B18;

    B16:
        if (x8 == 0) goto B27;
        Mysekai.FixtureController.SetActionPointUsingState(/* … */);

    B18:
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        Mysekai.NPCAvatarAIModel.SetAITalkDataDirectly(/* … */);
        if (x8 == 0) goto B27;
        Mysekai.FixtureController.SetNPCOnlyTalkUsingFlag(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        Mysekai.NoneTalkFixtureActionLowerState.StartPlayingTimeline(/* … */);

    B23:
        return;

    B24:
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        Mysekai.NPCActionPointApproach.Start(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        Mysekai.NPCActionPointApproach.Cancel(/* … */);
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x20 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Mysekai.FixtureManager.ReleaseUsingFixture(/* … */);

    B11:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ClearAITalkData);

    B14:
        UnresolvedCall();
    }

    protected override void OnUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.GT) goto B7;
        if (w8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B16;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B16;
        _ = Mysekai.NPCActionModel.IsRotating;
        if ((w0 & (1UL << 0)) != 0) goto B10;
        TailCall(Sekai.Mysekai.NoneTalkFixtureActionLowerState.StartPlayingTimeline);

    B7:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #3
        if (ArmCondition.NE) goto B10;

    B10:
        return;

    B11:
        if (x0 == 0) goto B16;
        Mysekai.NPCActionPointApproach.Update(/* … */);
        if (w0 == 0) goto B10;
        TailCall(Sekai.Mysekai.NoneTalkFixtureActionLowerState.StartLookingAt);

    B14:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        return;

    B16:
        UnresolvedCall();
    }

    private UniTaskVoid PlayTimelineBridgeAsync()
    {
        // Async MoveNext: 904 bytes, 49 blocks, 18 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.Mysekai.NPCFixtureTimelineUtility.PlaySingleFixtureTimelineAsync x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 916 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void StartLookingAt()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x8 != 0) goto B6;
        goto B10;

    B5:
        if (x8 == 0) goto B10;

    B6:
        Mysekai.NPCActionPointApproach.GetFixtureLookTarget(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Mysekai.MysekaiUtility.GetRotateTime(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.NPCAvatarPresenter.DoLookAtAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void StartPlayingTimeline()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public override bool get_BlocksPhotoShotCapture()
    {
        return Result();
    }

    public override bool get_CanBeRecruited()
    {
        return Result();
    }

    public override bool get_CanInterrupt()
    {
        // cmp w8, #0
        return Result();
    }

}
