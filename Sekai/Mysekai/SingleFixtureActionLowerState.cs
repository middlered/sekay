// Sekai.Mysekai.SingleFixtureActionLowerState
namespace Sekai.Mysekai;

class SingleFixtureActionLowerState
{
    public SingleFixtureActionLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, MasterMysekaiCharacterTalk masterTalk, NPCAvatarAITalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<Mysekai.NPCLowerStateBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.NPCActionPointApproach>(/* … */);
        TailCall(Unresolved);
    }

    protected override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B5;
        if (x0 != 0) goto B6;
        goto B36;

    B5:
        if (x0 == 0) goto B36;

    B6:
        Mysekai.NPCAvatarPresenter.set_TargetFixture(/* … */);
        if (x8 == 0) goto B9;
        if (x0 != 0) goto B10;
        goto B36;

    B9:
        if (x0 == 0) goto B36;

    B10:
        Mysekai.NPCAvatarPresenter.set_LastActionFixture(/* … */);
        if (x8 == 0) goto B35;
        if (x20 == 0) goto B35;
        if (x8 == 0) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        // cmp x0, x20
        if (ArmCondition.EQ) goto B18;

    B15:
        if (x8 == 0) goto B36;
        if (x9 == 0) goto B36;
        Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(/* … */);
        UnresolvedCall();

    B18:
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B36;
        if (x21 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x22 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B28;
        if (x8 != 0) goto B29;
        goto B36;

    B28:
        if (x8 == 0) goto B36;

    B29:
        if (x0 == 0) goto B36;
        Mysekai.NPCAvatarAIModel.SetAITalkDataDirectly(/* … */);
        if (x8 == 0) goto B36;
        Mysekai.NPCActionPointApproach.GetFixtureLookTarget(/* … */);
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        Mysekai.MysekaiUtility.GetRotateTime(/* … */);
        if (x0 == 0) goto B36;
        Mysekai.NPCAvatarPresenter.DoLookAtAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B35:
        return;

    B36:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        Mysekai.NPCActionPointApproach.Cancel(/* … */);
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B6:
        UnresolvedCall();
        Mysekai.NPCTweetUtility.HideTweet(/* … */);
        if (x8 == 0) goto B11;
        if (x20 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.FixtureManager.ReleaseUsingFixture(/* … */);

    B11:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.NPCAvatarAIModel.ClearAITalkData(/* … */);
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.set_TargetFixture);

    B15:
        UnresolvedCall();
    }

    protected override void OnUpdate()
    {
        // cmp w8, #2
        if (ArmCondition.GT) goto B5;
        if (w8 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #2
        if (ArmCondition.NE) goto B9;
        TailCall(Sekai.Mysekai.SingleFixtureActionLowerState.UpdateWaitingTalkEnd);

    B5:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B16;
        // cmp w8, #5
        if (ArmCondition.NE) goto B9;

    B9:
        return;

    B10:
        TailCall(Sekai.Mysekai.SingleFixtureActionLowerState.UpdateLookingAt);

    B11:
        if (x0 == 0) goto B20;
        Mysekai.NPCActionPointApproach.Update(/* … */);
        if (w0 == 0) goto B9;
        TailCall(Sekai.Mysekai.SingleFixtureActionLowerState.StartPlayingTimeline);

    B14:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B9;
        Mysekai.NPCTweetUtility.HideTweet(/* … */);
        return;

    B16:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        Mysekai.NPCAvatarAIModel.ClearAITalkData(/* … */);
        return;

    B20:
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

    private void ProceedAfterTweet()
    {
        if (x0 == 0) goto B9;
        _ = Mysekai.NPCAvatarAITalkData.HasFixutureTimeline;
        if (w0 == 0) goto B5;
        if (x8 == 0) goto B6;
        if (x8 != 0) goto B7;
        goto B9;

    B5:
        return;

    B6:
        if (x8 == 0) goto B9;

    B7:
        if (x0 == 0) goto B9;
        Mysekai.NPCActionPointApproach.Start(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void StartPlayingTimeline()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);
        if (x8 == 0) goto B9;
        if (x20 == 0) goto B9;
        Mysekai.FixtureController.SetNPCOnlyTalkUsingFlag(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateLookingAt()
    {
        if (x0 == 0) goto B21;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B21;
        _ = Mysekai.NPCActionModel.IsRotating;
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B10;
        if (x0 == 0) goto B21;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);
        Mysekai.NPCTweetUtility.ShowTweet(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.NPCTweetUtility.PlayTweetAnimation(/* … */);

    B9:
        goto B19;

    B10:
        if (x0 == 0) goto B21;
        _ = Mysekai.NPCAvatarAITalkData.HasFixutureTimeline;
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B16;
        if (x8 != 0) goto B17;
        goto B21;

    B15:
        goto B19;

    B16:
        if (x8 == 0) goto B21;

    B17:
        if (x0 == 0) goto B21;
        Mysekai.NPCActionPointApproach.Start(/* … */);

    B19:

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    private void UpdatePlayingTimeline()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarAIModel.ClearAITalkData(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void UpdateTweeting()
    {
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B2;
        Mysekai.NPCTweetUtility.HideTweet(/* … */);

    B2:
        return;
    }

    private void UpdateWaitingTalkEnd()
    {
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        if (x0 == 0) goto B14;
        _ = Mysekai.NPCAvatarAITalkData.HasFixutureTimeline;
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B9;
        if (x8 != 0) goto B10;
        goto B14;

    B8:
        goto B12;

    B9:
        if (x8 == 0) goto B14;

    B10:
        if (x0 == 0) goto B14;
        Mysekai.NPCActionPointApproach.Start(/* … */);

    B12:

    B13:
        return;

    B14:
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
