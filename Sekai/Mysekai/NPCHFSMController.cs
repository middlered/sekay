// Sekai.Mysekai.NPCHFSMController
namespace Sekai.Mysekai;

class NPCHFSMController
{
    public NPCHFSMController(NPCAvatarPresenter presenter, NPCAvatarModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B4;
        _ = Mysekai.NPCAvatarPresenter.Position;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private void DecideAndTransitionToNext()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;

    B3:
        if (x20 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B11;
        // cmp w8, #0xa
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        CallConstructor<Mysekai.TutorialWaitLowerState>(/* … */);
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceTransitionToLower);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B9:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;

    B10:
        if (x20 == 0) goto B31;

    B11:
        if (x0 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        Mysekai.NPCAvatarAIModel.SetIsOverPrioritySomeCharacter(/* … */);

    B14:
        if (x0 == 0) goto B18;
        if (x20 == 0) goto B18;
        UnresolvedCall();
        Mysekai.NPCTalkReservationUtility.IsReservationValid(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        Mysekai.NPCTalkReservationUtility.TryStartFromReservation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B18:
        if (x0 == 0) goto B30;
        Mysekai.NPCObjectiveDecider.Decide(/* … */);
        if (x1 == 0) goto B30;
        Mysekai.NPCHFSMController.TransitionToPlan(/* … */);

    B21:
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B31;
        System.Exception.GetType(/* … */);
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogError(/* … */);

    B30:
        Mysekai.NPCHFSMController.DecideUpperState(/* … */);
        Mysekai.NPCHFSMController.TransitionToUpper(/* … */);
        return;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

    private NPCLowerStateBase DecideLowerState(NPCUpperStateResult result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        CallIndirect(x9);
        if (x21 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<Mysekai.IdleLowerState>(/* … */);
        return Result();
    }

    private NPCUpperStateType DecideUpperState()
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

    B2:
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B15;

    B5:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B5;

    B7:
        UnresolvedCall();

    B8:
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B15;
        UnityEngine.Random.Range(/* … */);
        if (x0 == 0) goto B7;

    B11:
        // cmp w20, w8
        if (ArmCondition.GE) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // fcmp s9, s10
        if (ArmCondition.LS) goto B18;
        if (x0 != 0) goto B11;
        goto B7;

    B15:

    B16:
        return Result();

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B16;

    B18:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B16;
    }

    private void EnterRestOrDecideNext()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (x8 == 0) goto B12;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B7;
        if (x8 == 0) goto B8;

    B7:
        TailCall(Sekai.Mysekai.NPCHFSMController.DecideAndTransitionToNext);

    B8:
        if (x20 == 0) goto B12;
        if (x8 == 0) goto B12;
        // fcmp s0, #0.0
        UnresolvedCall();
        CallConstructor<Mysekai.RestLowerState>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        Mysekai.NPCLowerStateBase.Enter(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void ExitCurrentStates()
    {
        if (x0 == 0) goto B3;
        Mysekai.NPCUpperStateBase.Exit(/* … */);

    B2:
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B6;
        Mysekai.NPCLowerStateBase.Exit(/* … */);

    B5:
        TailCall(Unresolved);

    B6:
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        goto B5;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        goto B25;
        UnresolvedCall();
        goto B26;
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        goto B2;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void FlushLog()
    {
        return;
    }

    public void ForceInterrupt(NPCUpperStateType nextUpperStateType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.NPCHFSMController.ExitCurrentStates(/* … */);
        UnresolvedCall();
        Mysekai.NPCHFSMController.TransitionToUpper(/* … */);
        return;
    }

    public void ForceInterruptWithLowerStateOverride(NPCUpperStateType nextUpperStateType, Func<NPCUpperStateResult, NPCLowerStateBase> lowerStateOverride)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.NPCHFSMController.ExitCurrentStates(/* … */);
        UnresolvedCall();
        Mysekai.NPCHFSMController.TransitionToUpper(/* … */);
        return;
    }

    public void ForceInterruptWithUpperState(NPCUpperStateBase upperState, Func<NPCUpperStateResult, NPCLowerStateBase> lowerStateOverride)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.NPCHFSMController.ExitCurrentStates(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B12;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        _ = Mysekai.NPCAvatarPresenter.Position;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B12;
        Mysekai.NPCUpperStateBase.Enter(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void ForceStopToInactive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        Mysekai.NPCHFSMController.ExitCurrentStates(/* … */);
        return;
    }

    public void ForceTransitionToLower(NPCLowerStateBase lowerState)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.NPCHFSMController.ExitCurrentStates(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        Mysekai.NPCLowerStateBase.Enter(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void InitLog()
    {
        return;
    }

    private bool IsLowerStateRunningPhase()
    {
        // cmp w8, #2
        return Result();
    }

    private bool IsMoveFailedResult(NPCUpperStateResult result)
    {
        if (x1 == 0) goto B2;
        // cmp w8, #1
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool IsTalkingState()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #4
        return Result();

    B2:
        return Result();
    }

    private void Log(string message)
    {
        return;
    }

    private void MarkActive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

    public void OnUpdate()
    {
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B3;

    B2:
        return;

    B3:
        if (x8 == 0) goto B7;
        // cmp w8, #4
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B2;
        TailCall(Sekai.Mysekai.NPCHFSMController.TryCancel);

    B7:
        // cmp w8, #1
        if (ArmCondition.GT) goto B11;
        if (w8 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.Mysekai.NPCHFSMController.UpdateLowerPhase);

    B11:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B15;
        // cmp w8, #3
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.Mysekai.NPCHFSMController.UpdateInactivePhase);

    B14:
        TailCall(Sekai.Mysekai.NPCHFSMController.UpdateUpperPhase);

    B15:
        TailCall(Sekai.Mysekai.NPCHFSMController.UpdateRestPhase);

    B16:
        UnresolvedCall();
    }

    public void RestartWithRest()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        // cmp w8, #3
        if (ArmCondition.NE) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.Mysekai.NPCHFSMController.EnterRestOrDecideNext);

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);

    B8:
        return;
    }

    public void SetDisplayOnly(bool isDisplayOnly)
    {
        return;
    }

    public void SetLowerStateFactory(Func<NPCUpperStateResult, NPCLowerStateBase> factory)
    {
        TailCall(Unresolved);
    }

    public void SetObjectiveDecider(NPCObjectiveDecider decider)
    {
        TailCall(Unresolved);
    }

    public void SetUpperStateFactory(Func<NPCUpperStateType, NPCUpperStateBase> factory)
    {
        TailCall(Unresolved);
    }

    public void SetUpperStateWeight(NPCUpperStateType stateType, float weight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, w19
        if (ArmCondition.EQ) goto B9;
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        goto B11;

    B9:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);

    B11:
        return;
    }

    private bool ShouldReturnToTutorialWaiting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        // cmp w8, #0xa
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Mysekai.NPCHFSMController.DecideAndTransitionToNext);
    }

    public void StartWithPlan(NPCObjectivePlan plan)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp x20, #0
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.NPCHFSMController.ExitCurrentStates(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B6;
        Mysekai.NPCHFSMController.TransitionToPlan(/* … */);
        return;

    B6:
        Mysekai.NPCHFSMController.DecideAndTransitionToNext(/* … */);
        return;
    }

    public void Stop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.NPCHFSMController.ExitCurrentStates(/* … */);
        if (x0 == 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    private void TransitionToPlan(NPCObjectivePlan plan)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #3
        if (ArmCondition.GE) goto B7;
        if (x21 == 0) goto B15;
        if (x8 == 0) goto B9;
        CallIndirect(x9);
        UnresolvedCall();
        if (x8 != 0) goto B10;
        goto B8;

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
        if (x8 == 0) goto B8;

    B10:
        UnresolvedCall();
        if (x0 == 0) goto B15;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        _ = Mysekai.NPCAvatarPresenter.Position;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.NPCUpperStateBase.Enter(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void TransitionToUpper(NPCUpperStateType stateType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #3
        if (ArmCondition.GE) goto B23;
        if (x8 == 0) goto B24;
        CallIndirect(x9);
        UnresolvedCall();
        if (x8 == 0) goto B25;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B27;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        if (x21 == 0) goto B27;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B10:
        if (w8 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B13:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B16:
        // cmp w8, #2
        if (ArmCondition.LS) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        _ = Mysekai.NPCAvatarPresenter.Position;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B20:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B28;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B27;
        Mysekai.NPCUpperStateBase.Enter(/* … */);
        return;

    B23:
        UnresolvedCall();
        goto B26;

    B24:
        UnresolvedCall();
        if (x8 != 0) goto B5;

    B25:
        UnresolvedCall();

    B26:
        System.String.Format(/* … */);
        return;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool TryCancel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.HI) goto B5;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B30;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B34;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B8:
        if (w8 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 != 0) goto B15;
        goto B35;

    B14:

    B15:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 != 0) goto B22;
        goto B35;

    B21:

    B22:
        // cmp w8, #2
        if (ArmCondition.LS) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B25:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B33;
        UnresolvedCall();
        System.String.Format(/* … */);
        Mysekai.NPCHFSMController.ExitCurrentStates(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B34;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B29;
        UnresolvedCall();

    B29:
        return Result();

    B30:
        if (x0 == 0) goto B34;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        System.String.Concat(/* … */);
        return Result();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool TryConsumeTalkReservation()
    {
        if (x0 == 0) goto B4;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        Mysekai.NPCTalkReservationUtility.IsReservationValid(/* … */);
        if (w0 == 0) goto B4;
        Mysekai.NPCTalkReservationUtility.TryStartFromReservation(/* … */);

    B4:
        return Result();

    B5:
        return Result();
    }

    public NPCObjectivePlan TryDecideObjectivePlan()
    {
        if (x0 == 0) goto B2;
        Mysekai.NPCObjectiveDecider.Decide(/* … */);

    B2:
        return Result();
        // cmp w1, #1
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B11;
        System.Exception.GetType(/* … */);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool TryStartCommonSomeCharacterTalk(MasterMysekaiCharacterTalk masterTalk)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        Mysekai.NPCObjectiveDecider.CreateCommonSomeCharacterTalkPlan(/* … */);
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B11;
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        if (w0 == 0) goto B10;
        if (x21 == 0) goto B11;
        UnresolvedCall();
        System.String.Format(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.NPCHFSMController.ExitCurrentStates(/* … */);
        Mysekai.NPCHFSMController.TransitionToPlan(/* … */);

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private void UpdateInactivePhase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B7;
        UnresolvedCall();
        System.String.Format(/* … */);
        Mysekai.NPCHFSMController.DecideAndTransitionToNext(/* … */);

    B7:
        return;
    }

    private void UpdateLowerPhase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        Mysekai.NPCLowerStateBase.Update(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.NPCLowerStateBase.Exit(/* … */);
        UnresolvedCall();
        Mysekai.NPCHFSMController.EnterRestOrDecideNext(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void UpdateRestPhase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        Mysekai.NPCLowerStateBase.Update(/* … */);
        if (x8 == 0) goto B7;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.NPCLowerStateBase.Exit(/* … */);
        UnresolvedCall();
        Mysekai.NPCHFSMController.DecideAndTransitionToNext(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void UpdateUpperPhase()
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

    B2:
        if (x0 == 0) goto B44;
        Mysekai.NPCUpperStateBase.Update(/* … */);
        if (x0 == 0) goto B44;
        // cmp w8, #1
        if (ArmCondition.NE) goto B44;
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B45;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        if (x22 == 0) goto B45;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B47;

    B10:
        if (w8 == 0) goto B46;
        UnresolvedCall();
        if (x20 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B47;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B47;

    B17:
        // cmp w8, #2
        if (ArmCondition.LS) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B47;

    B20:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B46;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B45;
        Mysekai.NPCUpperStateBase.Exit(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if (x8 == 0) goto B32;
        CallIndirect(x9);
        if (x21 == 0) goto B39;
        UnresolvedCall();
        goto B40;

    B26:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        Mysekai.NPCAvatarAIModel.ClearAITalkData(/* … */);
        if (x0 == 0) goto B45;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B31;
        UnresolvedCall();

    B31:
        Mysekai.NPCHFSMController.EnterRestOrDecideNext(/* … */);
        goto B44;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();

    B34:
        if (x8 == 0) goto B36;
        CallIndirect(x9);
        if (x21 != 0) goto B37;

    B36:
        UnresolvedCall();
        CallConstructor<Mysekai.IdleLowerState>(/* … */);
        if (x21 == 0) goto B45;

    B37:
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B45;
        goto B42;

    B39:
        Mysekai.NPCHFSMController.DecideLowerState(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B45;

    B40:
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B45;

    B42:
        CallIndirect(x9);
        System.String.Concat(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B45;
        Mysekai.NPCLowerStateBase.Enter(/* … */);

    B44:
        return;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
    }

    public NPCActionModel get_ActionModel()
    {
        return Result();
    }

    public bool get_CanBeRecruited()
    {
        if (x8 == 0) goto B3;
        // cmp w8, #4
        if (ArmCondition.NE) goto B3;
        return Result();

    B3:
        if (x8 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        if (x8 == 0) goto B7;
        return Result();

    B7:
        return Result();
    }

    public NPCLowerStateBase get_CurrentLowerState()
    {
        return Result();
    }

    public HFSMPhase get_CurrentPhase()
    {
        return Result();
    }

    public NPCUpperStateBase get_CurrentUpperState()
    {
        return Result();
    }

    public static bool get_DebugEnableRest()
    {
        return Result();
    }

    public static bool get_EnableFileLog()
    {
        return Result();
    }

    public bool get_IsStoppedIntentionally()
    {
        return Result();
    }

    public static void set_DebugEnableRest(bool value)
    {
        return;
    }

    public static void set_EnableFileLog(bool value)
    {
        return;
    }

}
