// Sekai.Mysekai.HighPriorityFixtureReactionLowerState
namespace Sekai.Mysekai;

class HighPriorityFixtureReactionLowerState
{
    public HighPriorityFixtureReactionLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, MasterMysekaiCharacterTalk talk, FixtureController targetFixture, Nullable<Vector3> actionPointPos)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarPresenter.ChangeState(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarPresenter.ShowEmoticonAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = Mysekai.FixtureController.GlobalPosition;
        if (x21 == 0) goto B9;
        Mysekai.NPCAvatarPresenter.DoLookAtAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarPresenter.HideEmoticonAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.FixtureController.Unreserve(/* … */);

    B6:
        if (x0 == 0) goto B13;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B9;
        Mysekai.NPCActionModel.ConsumePendingTalkData(/* … */);

    B9:
        if (x0 == 0) goto B13;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.NPCActionModel.DissolvePendingRecruitedSubCharacters);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    protected override void OnUpdate()
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        if (w8 != 0) goto B7;
        if (x0 == 0) goto B10;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B10;
        _ = Mysekai.NPCActionModel.IsRotating;
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B7:
        return;

    B8:
        TailCall(Sekai.Mysekai.HighPriorityFixtureReactionLowerState.UpdateWaiting);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void UpdateLookingAt()
    {
        if (x0 == 0) goto B5;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B5;
        _ = Mysekai.NPCActionModel.IsRotating;
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void UpdateWaiting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B4;
        return;

    B4:
        if (x0 == 0) goto B17;
        Mysekai.NPCAvatarPresenter.HideEmoticonAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x20 == 0) goto B17;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B8;
        goto B9;

    B8:

    B9:
        Mysekai.NPCMultiFixtureRecruitUtility.TryRecruitForPendingTalk(/* … */);
        if (x23 != 0) goto B13;
        if (x8 == 0) goto B12;
        goto B13;

    B12:

    B13:
        UnresolvedCall();
        CallConstructor<Mysekai.MoveToFixtureUpperState>(/* … */);
        if (x22 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceInterruptWithUpperState);

    B17:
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
