// Sekai.Mysekai.CommonFixtureTweetLowerState
namespace Sekai.Mysekai;

class CommonFixtureTweetLowerState
{
    public CommonFixtureTweetLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, MasterMysekaiCharacterTalk preLotteriedTalk)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private NPCAvatarAITalkData CreateLotteriedCommonFixtureTalkData()
    {
        if (x8 == 0) goto B2;
        Mysekai.NPCAvatarAITalkDataFactory.CreateCommonFixtureActionAITalkData(/* … */);
        // tst w0, #1
        return Result();

    B2:
        UnresolvedCall();
    }

    protected override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if (x20 == 0) goto B20;
        if (x9 == 0) goto B7;
        if (x8 == 0) goto B21;
        Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(/* … */);
        goto B9;

    B7:
        if (x8 == 0) goto B21;
        Mysekai.NPCAvatarAITalkDataFactory.CreateCommonFixtureActionAITalkData(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;

    B9:
        if (x1 == 0) goto B20;
        if (x8 == 0) goto B14;
        if (x9 == 0) goto B21;
        if (x0 == 0) goto B21;
        Mysekai.NPCAvatarAIModel.SetTweetId(/* … */);

    B14:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        Mysekai.NPCAvatarAIModel.SetAITalkDataDirectly(/* … */);
        _ = Mysekai.FixtureController.GlobalPosition;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        Mysekai.MysekaiUtility.GetRotateTime(/* … */);
        _ = Mysekai.FixtureController.GlobalPosition;
        if (x21 == 0) goto B21;
        Mysekai.NPCAvatarPresenter.DoLookAtAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        Mysekai.NPCTweetUtility.HideTweet(/* … */);
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ClearAITalkData);

    B3:
        UnresolvedCall();
    }

    protected override void OnUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.LE) goto B6;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #4
        if (ArmCondition.NE) goto B5;

    B5:
        return;

    B6:
        if (w8 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B5;
        Mysekai.NPCTweetUtility.HideTweet(/* … */);
        return;

    B10:
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        return;

    B14:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B5;
        return;

    B16:
        TailCall(Sekai.Mysekai.CommonFixtureTweetLowerState.UpdateLookingAt);

    B17:
        UnresolvedCall();
    }

    private void UpdateLookingAt()
    {
        if (x0 == 0) goto B13;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B13;
        _ = Mysekai.NPCActionModel.IsRotating;
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B10;
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);
        Mysekai.NPCTweetUtility.ShowTweet(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.NPCTweetUtility.PlayTweetAnimation(/* … */);

    B9:
        goto B11;

    B10:

    B11:

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void UpdatePostTweetWaiting()
    {
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B2;

    B2:
        return;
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
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B4:
        return;

    B5:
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
        return Result();
    }

}
