// Sekai.Mysekai.GeneralTalkLowerState
namespace Sekai.Mysekai;

class GeneralTalkLowerState
{
    public GeneralTalkLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, MasterMysekaiCharacterTalk preLotteriedTalk)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;

    B3:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.MysekaiUtility.GetRotateTime(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (x20 == 0) goto B27;
        Mysekai.NPCAvatarPresenter.DoLookAtAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B11:
        TailCall(Sekai.Mysekai.GeneralTalkLowerState.StartTweeting);

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.MysekaiTalkUtility.LotteryGeneralTalkId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if (x0 == 0) goto B26;
        if (x8 != 0) goto B3;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        Mysekai.NPCAvatarAIModel.SetTweetId(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        Mysekai.NPCAvatarAIModel.SetTweetId(/* … */);
        if (x8 == 0) goto B27;
        Mysekai.NPCAvatarAITalkDataFactory.CreateGeneralTalkData(/* … */);
        if (x0 == 0) goto B3;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        Mysekai.NPCAvatarAIModel.SetAITalkDataDirectly(/* … */);
        goto B3;

    B26:
        return;

    B27:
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
        if (ArmCondition.GT) goto B7;
        if (w8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B15;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B15;
        _ = Mysekai.NPCActionModel.IsRotating;
        if ((w0 & (1UL << 0)) != 0) goto B10;
        TailCall(Sekai.Mysekai.GeneralTalkLowerState.StartTweeting);

    B7:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #3
        if (ArmCondition.NE) goto B10;

    B10:
        return;

    B11:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B10;
        return;

    B13:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B10;
        Mysekai.NPCTweetUtility.HideTweet(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void StartTweeting()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (w8 == 0) goto B7;
        if (x0 == 0) goto B8;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);
        Mysekai.NPCTweetUtility.ShowTweet(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.NPCTweetUtility.PlayTweetAnimation(/* … */);

    B6:
        return;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void UpdateLookingAt()
    {
        if (x0 == 0) goto B5;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B5;
        _ = Mysekai.NPCActionModel.IsRotating;
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        TailCall(Sekai.Mysekai.GeneralTalkLowerState.StartTweeting);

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

    private void UpdateWaitingNoTalk()
    {
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B2;

    B2:
        return;
    }

    public override bool get_CanInterrupt()
    {
        return Result();
    }

}
