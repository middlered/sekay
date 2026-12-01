// Sekai.Mysekai.SubCommonSomeCharacterWaitLowerState
namespace Sekai.Mysekai;

class SubCommonSomeCharacterWaitLowerState
{
    public SubCommonSomeCharacterWaitLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, NPCAvatarAITalkData sharedTalkData)
    {
        CallConstructor<Mysekai.NPCLowerStateBase>(/* … */);
        TailCall(Unresolved);
    }

    private bool IsMainOnSharedPlan()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B8;
        // cmp x10, x8
        if (ArmCondition.EQ) goto B9;

    B6:
        if (x9 != 0) goto B11;
        goto B15;

    B8:
        // cmp x10, x8
        if (ArmCondition.NE) goto B6;

    B9:
        if (x9 == 0) goto B15;
        if (w10 == 0) goto B16;

    B11:
        if (x9 == 0) goto B15;
        // cmp w13, w12
        if (ArmCondition.LO) goto B15;
        // cmp x11, x10
        if (ArmCondition.NE) goto B15;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B16;

    B15:
        return Result();

    B16:
        return Result();
    }

    protected override void OnEnter()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ChangeState);

    B2:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        Mysekai.NPCAvatarAIModel.ClearAITalkData(/* … */);
        if (x0 == 0) goto B6;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCActionModel.SetSkipNextRest);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B8;
        // cmp x10, x8
        if (ArmCondition.EQ) goto B9;

    B6:
        if (x9 != 0) goto B11;
        goto B15;

    B8:
        // cmp x10, x8
        if (ArmCondition.NE) goto B6;

    B9:
        if (x9 == 0) goto B15;
        if (w10 == 0) goto B18;

    B11:
        if (x9 == 0) goto B15;
        // cmp w13, w12
        if (ArmCondition.LO) goto B15;
        // cmp x11, x10
        if (ArmCondition.NE) goto B15;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B18;

    B15:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B17;

    B17:
        return;

    B18:
        return;
    }

    public override bool get_CanBeRecruited()
    {
        return Result();
    }

    public override bool get_CanInterrupt()
    {
        return Result();
    }

    public override bool get_IsMultiCharacterAction()
    {
        return Result();
    }

    public NPCAvatarAITalkData get_SharedTalkData()
    {
        return Result();
    }

}
