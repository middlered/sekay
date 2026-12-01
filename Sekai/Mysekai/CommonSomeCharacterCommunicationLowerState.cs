// Sekai.Mysekai.CommonSomeCharacterCommunicationLowerState
namespace Sekai.Mysekai;

class CommonSomeCharacterCommunicationLowerState
{
    public CommonSomeCharacterCommunicationLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, MasterMysekaiCharacterTalk masterTalk, NPCAvatarAITalkData talkData, IReadOnlyList<NPCAvatarAITalkData> memberTalkDatas, long planId, IReadOnlyList<NPCAvatarPresenter> reservedMembers)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B5;
        if (x0 == 0) goto B6;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private bool AreAllMembersOnPlan()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        goto B5;

    B4:
        if (x8 == 0) goto B14;

    B5:
        if (x0 == 0) goto B14;
        // cmp w20, w24
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B13;
        if (x8 == 0) goto B14;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        Mysekai.CommonSomeCharacterCommunicationLowerState.IsMemberOnPlan(/* … */);
        if (w0 != 0) goto B4;

    B13:
        // cmp w20, w24
        return Result();

    B14:
        UnresolvedCall();
    }

    private static bool CanStartFinalApproach(NPCAvatarPresenter target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B26;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B25;
        _ = Mysekai.NPCAvatarPresenter.Position;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 == 0) goto B12;
        // fcmp s8, s0
        if (ArmCondition.GE) goto B21;
        goto B13;

    B12:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.GE) goto B21;

    B13:
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        goto B24;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B17:
        if (x19 == 0) goto B26;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B24;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B24;
        _ = UnityEngine.AI.NavMeshAgent.pathPending;
        if ((w0 & (1UL << 0)) == 0) goto B22;

    B21:
        goto B25;

    B22:
        _ = UnityEngine.AI.NavMeshAgent.hasPath;
        if (w0 == 0) goto B24;
        _ = UnityEngine.AI.NavMeshAgent.remainingDistance;
        _ = UnityEngine.AI.NavMeshAgent.stoppingDistance;
        // fcmp s8, s0
        if (ArmCondition.GT) goto B21;

    B24:

    B25:
        return Result();

    B26:
        UnresolvedCall();
    }

    private bool CanWaitForRecruitRetry(NPCAvatarPresenter target)
    {
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B5;
        _ = Mysekai.NPCHFSMController.CanBeRecruited;
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B6;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        TailCall(Sekai.Mysekai.NPCTalkReservationUtility.CanReserve);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private List<NPCAvatarPresenter> ClearIssuedReservations()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.NPCTalkReservationUtility.ClearReservations(/* … */);
        if (x0 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    private int CountPendingReservationHolders()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.NPCTalkReservationUtility.IsHoldingReservation(/* … */);
        goto B4;

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B12:
        return Result();

    B13:
        UnresolvedCall();
        goto B15;
        goto B15;

    B15:
        // cmp w1, #1
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void DissolvePartner(List<NPCAvatarPresenter> unconsumedReservationHolders)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B5;
        if (x8 == 0) goto B27;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B5;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #4
        if (ArmCondition.EQ) goto B5;
        if (x19 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B22;
        // cmp w8, #0x13
        if (ArmCondition.NE) goto B22;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B30;
        Mysekai.NPCAvatarAIModel.ClearAITalkData(/* … */);

    B22:
        _ = UnityEngine.Time.time;
        Mysekai.NPCAvatarPresenter.SetLastSomeCharacterCommunicationTime(/* … */);
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B24;
        Mysekai.NPCActionModel.SetSkipNextRest(/* … */);

    B24:
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        goto B5;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        return;

    B27:
        UnresolvedCall();
        goto B31;

    B28:
        UnresolvedCall();
        goto B31;

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;

    B44:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B26;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void FinishFinalApproach(NPCAvatarPresenter target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        Mysekai.NPCAvatarPresenter.SetNavMesh(/* … */);
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        if (x0 == 0) goto B5;
        UnresolvedCall();
        Mysekai.CommonSomeCharacterCommunicationLowerState.RotateArrivedCharactersToCenter(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ChangeState);

    B5:
        UnresolvedCall();
    }

    private NPCAvatarAITalkData GetMemberTalkData(int memberIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 31)) != 0) goto B16;
        if (x21 == 0) goto B16;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w19
        if (ArmCondition.LE) goto B16;

    B9:
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B18;

    B15:
        CallIndirect(x8);
        // cmp w0, w19
        if (ArmCondition.GT) goto B9;

    B16:
        return Result();

    B17:

    B18:
        TailJumpIndirect(x3);

    B19:
        UnresolvedCall();
    }

    private bool HasMovingUnarrivedCharacter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B27;
        goto B5;

    B4:
        if (x8 == 0) goto B27;

    B5:
        if (x0 == 0) goto B27;
        // cmp w20, w26
        if (ArmCondition.GE) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B4;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x8 == 0) goto B27;
        // cmp w9, w8
        if (ArmCondition.NE) goto B17;

    B14:
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B21;

    B17:
        Mysekai.NPCTalkReservationUtility.IsHoldingReservation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        Mysekai.CommonSomeCharacterCommunicationLowerState.IsMemberOnPlan(/* … */);
        if (w0 == 0) goto B4;
        goto B14;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B21:
        if (x21 == 0) goto B27;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B4;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B4;
        _ = UnityEngine.AI.NavMeshAgent.hasPath;
        if (w0 == 0) goto B4;
        _ = UnityEngine.AI.NavMeshAgent.velocity;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B4;

    B26:
        // cmp w20, w26
        return Result();

    B27:
        UnresolvedCall();
    }

    private bool HasPendingReservationHolder()
    {
        Mysekai.CommonSomeCharacterCommunicationLowerState.CountPendingReservationHolders(/* … */);
        // cmp w0, #0
        return Result();
    }

    private void HideTweetUi()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetHUDEvent>(/* … */);
        if (x20 == 0) goto B13;
        Mysekai.EventDispatcher.Publish(/* … */);

    B6:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public bool IsAcceptingArrivals()
    {
        if (w8 == 0) goto B2;
        return Result();

    B2:
        Mysekai.CommonSomeCharacterCommunicationLowerState.CountPendingReservationHolders(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B4;
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        return Result();

    B4:
        return Result();
    }

    private bool IsArrivedCharactersTalkTypeValid()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.CommonSomeCharacterCommunicationLowerState.IsCommonSomeCharacterTalk(/* … */);
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.CommonSomeCharacterCommunicationLowerState.IsCommonSomeCharacterTalk(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B19;
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool IsCommonSomeCharacterTalk(NPCAvatarPresenter target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B7;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B8;

    B5:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B7:
        if ((w9 & (1UL << 0)) == 0) goto B5;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        // cmp w19, #0x13

    B13:
        return Result();
    }

    private bool IsDeadlinePassed()
    {
        Mysekai.CommonSomeCharacterCommunicationLowerState.CountPendingReservationHolders(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B2;
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        return Result();

    B2:
        return Result();
    }

    private bool IsHoldingThisPlanReservation(NPCAvatarPresenter target)
    {
        TailCall(Sekai.Mysekai.NPCTalkReservationUtility.IsHoldingReservation);
    }

    private bool IsMainOrOnPlan(NPCAvatarPresenter target, int memberIndex)
    {
        if (x1 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w9, w8
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        Mysekai.NPCTalkReservationUtility.IsHoldingReservation(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        TailCall(Sekai.Mysekai.CommonSomeCharacterCommunicationLowerState.IsMemberOnPlan);

    B7:
        UnresolvedCall();
    }

    private bool IsMemberOnPlan(NPCAvatarPresenter target, int memberIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (x8 == 0) goto B12;
        if (w9 != 0) goto B7;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        Mysekai.CommonSomeCharacterCommunicationLowerState.GetMemberTalkData(/* … */);
        // cmp x22, x0
        if (ArmCondition.EQ) goto B13;
        if (x8 == 0) goto B14;

    B7:
        if (x8 == 0) goto B11;
        // cmp w12, w11
        if (ArmCondition.LO) goto B11;
        // cmp x10, x9
        if (ArmCondition.NE) goto B11;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B13;

    B11:
        TailCall(Sekai.Mysekai.NPCTalkReservationUtility.IsHoldingReservation);

    B12:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    protected override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B27;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x21 == 0) goto B27;
        UnresolvedCall();
        if (w0 == 0) goto B13;
        // cmp w2, #1
        if (ArmCondition.LT) goto B11;
        System.Array.Clear(/* … */);

    B11:
        if (x8 != 0) goto B14;

    B12:
        return;

    B13:
        if (x8 == 0) goto B12;

    B14:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp w8, #3
        if (ArmCondition.HI) goto B12;
        if (x2 == 0) goto B12;
        UnresolvedCall();
        // cmp w0, w20
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        Mysekai.NPCAvatarAIModel.SetTweetId(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        Mysekai.NPCAvatarAIModel.SetAITalkDataDirectly(/* … */);
        if (x0 == 0) goto B27;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B26;
        Mysekai.NPCActionModel.ConsumePendingReservationPlan(/* … */);

    B26:
        _ = UnityEngine.Time.time;
        return;

    B27:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.CommonSomeCharacterCommunicationLowerState.RestoreApproachingCharacters(/* … */);
        if (x0 == 0) goto B34;
        Mysekai.NPCAvatarPresenter.EndSomeCharacterCommunication(/* … */);
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B5;
        goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        Mysekai.CommonSomeCharacterCommunicationLowerState.HideTweetUi(/* … */);
        if (x0 == 0) goto B34;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #4
        if (ArmCondition.EQ) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w20 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        Mysekai.NPCAvatarPresenter.ResetFacial(/* … */);

    B23:

    B24:
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        Mysekai.NPCAvatarAIModel.ClearAITalkData(/* … */);
        _ = UnityEngine.Time.time;
        if (x20 == 0) goto B34;
        Mysekai.NPCAvatarPresenter.SetLastSomeCharacterCommunicationTime(/* … */);
        if (x0 == 0) goto B34;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B30;
        Mysekai.NPCActionModel.SetSkipNextRest(/* … */);

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        Mysekai.NPCTalkReservationUtility.ClearReservations(/* … */);
        if (x0 == 0) goto B34;
        Mysekai.CommonSomeCharacterCommunicationLowerState.DissolvePartner(/* … */);
        return;

    B34:
        UnresolvedCall();
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void OnPresenterStateChanged(NPCActionStateType stateType)
    {
        // cmp w1, #4
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarPresenter.EndSomeCharacterCommunication(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        Mysekai.CommonSomeCharacterCommunicationLowerState.HideTweetUi(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    protected override void OnUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.GT) goto B4;
        if (w8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        TailCall(Sekai.Mysekai.CommonSomeCharacterCommunicationLowerState.UpdateTweeting);

    B4:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #3
        if (ArmCondition.NE) goto B7;

    B7:
        return;

    B8:
        TailCall(Sekai.Mysekai.CommonSomeCharacterCommunicationLowerState.UpdateGathering);

    B9:
        if (x0 == 0) goto B12;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #4
        if (ArmCondition.EQ) goto B7;
        return;

    B12:
        UnresolvedCall();
    }

    private void ResetTweetExpression()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        Mysekai.NPCAvatarPresenter.ResetFacial(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void RestoreApproachingCharacters()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B4;
        Mysekai.NPCAvatarPresenter.SetNavMesh(/* … */);
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x19 == 0) goto B19;
        UnresolvedCall();
        if (w0 == 0) goto B18;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        System.Array.Clear(/* … */);

    B17:
        return;

    B18:
        return;

    B19:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RotateArrivedCharactersToCenter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (w9 == 0) goto B22;

    B2:
        Mysekai.MysekaiTalkUtility.GetCenterPosition(/* … */);
        if (x0 == 0) goto B23;

    B3:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B24;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B4;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        Mysekai.MysekaiUtility.GetRotateTime(/* … */);
        Mysekai.NPCAvatarPresenter.DoLookAtAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B4;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B2;

    B22:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.GetCenterPosition(/* … */);
        if (x0 != 0) goto B3;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ShowTweet()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterMysekaiCharacterTalkTweet(/* … */);
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B19;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        Mysekai.MysekaiTalkUtility.GetCenterPosition(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B19;
        UnityEngine.Transform.set_position(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B19;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetHUDEvent>(/* … */);
        if (x21 == 0) goto B19;
        Mysekai.EventDispatcher.Publish(/* … */);
        Mysekai.NPCTweetUtility.ApplyCommonSomeCharacterTweetExpression(/* … */);
        if (x0 == 0) goto B19;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void StartFinalApproach(NPCAvatarPresenter target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        Mysekai.NPCAvatarPresenter.SetNavMesh(/* … */);
        Mysekai.NPCAvatarPresenter.SetupMoveNonNavMesh(/* … */);
        Mysekai.NPCAvatarPresenter.GetCurrentMoveTypeMotionName(/* … */);
        Mysekai.NPCAvatarPresenter.ChangeAnimation(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private bool TryMoveApproachStep(NPCAvatarPresenter target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B19;
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        goto B19;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (x19 == 0) goto B20;
        _ = UnityEngine.Transform.position;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Time.deltaTime;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        // fcmp s10, #0.0
        if (ArmCondition.EQ) goto B18;
        // fcmp s14, #0.0
        if (ArmCondition.LT) goto B15;
        // fcmp s10, s0
        if (ArmCondition.LS) goto B18;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:

    B18:
        UnityEngine.Transform.set_position(/* … */);

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    private void TryReissueMoveWhenStalledOutside(NPCAvatarPresenter target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B26;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B21;
        _ = Mysekai.NPCAvatarPresenter.Position;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 == 0) goto B12;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B13;
        goto B21;

    B12:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.MI) goto B21;

    B13:
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        goto B21;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B17:
        if (x20 == 0) goto B26;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B21;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B21;
        _ = UnityEngine.AI.NavMeshAgent.pathPending;
        if ((w0 & (1UL << 0)) == 0) goto B22;

    B21:
        return;

    B22:
        _ = UnityEngine.AI.NavMeshAgent.hasPath;
        if (w0 == 0) goto B24;
        _ = UnityEngine.AI.NavMeshAgent.remainingDistance;
        _ = UnityEngine.AI.NavMeshAgent.stoppingDistance;
        // fcmp s8, s0
        if (ArmCondition.GT) goto B21;

    B24:
        Mysekai.NPCAvatarPresenter.SetupMoveNavMesh(/* … */);
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B26;
        TailCall(UnityEngine.AI.NavMeshAgent.SetDestination);

    B26:
        UnresolvedCall();
    }

    private void TryReserveDroppedMember(NPCAvatarPresenter target, NPCAvatarAITalkData memberTalkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        Mysekai.NPCTalkReservationUtility.CanReserve(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Time.time;
        if (x19 == 0) goto B13;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B13;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B14;
        Mysekai.NPCActionModel.TrySetTalkReservation(/* … */);
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x0 == 0) goto B14;
        TailCall(Unresolved);

    B12:

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void TryRetryRecruitDroppedMembers()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // fcmp s1, s2
        if (ArmCondition.PL) goto B4;

    B3:
        return;

    B4:
        if (x8 == 0) goto B23;
        goto B8;

    B6:
        Mysekai.CommonSomeCharacterCommunicationLowerState.TryReserveDroppedMember(/* … */);
        // cmp w8, #3
        if (ArmCondition.EQ) goto B3;

    B7:
        if (x8 == 0) goto B23;

    B8:
        if (x0 == 0) goto B23;
        // cmp w20, w8
        if (ArmCondition.GE) goto B3;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B7;
        if (x8 == 0) goto B23;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B7;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        Mysekai.CommonSomeCharacterCommunicationLowerState.IsMemberOnPlan(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        Mysekai.CommonSomeCharacterCommunicationLowerState.GetMemberTalkData(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.NPCCommonSomeCharacterTalkUtility.TryRecruitMember(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B6;
        _ = Mysekai.NPCHFSMController.CanBeRecruited;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B23;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        Mysekai.NPCTalkReservationUtility.CanReserve(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B23:
        UnresolvedCall();
    }

    private void UpdateFinalApproach()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        // cmp w20, #1
        if (ArmCondition.MI) goto B22;
        goto B7;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        Mysekai.CommonSomeCharacterCommunicationLowerState.FinishFinalApproach(/* … */);

    B6:
        // cmp w20, #0
        if (ArmCondition.LE) goto B22;

    B7:
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Mysekai.CommonSomeCharacterCommunicationLowerState.TryMoveApproachStep(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if (x22 == 0) goto B23;
        _ = Mysekai.NPCAvatarPresenter.Position;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s0, s1
        if (ArmCondition.GT) goto B6;
        if (x0 != 0) goto B5;
        goto B23;

    B18:
        if (x22 == 0) goto B20;
        Mysekai.NPCAvatarPresenter.SetNavMesh(/* … */);
        Mysekai.NPCAvatarPresenter.Stop(/* … */);

    B20:
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        goto B6;

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    private void UpdateGathering()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.CommonSomeCharacterCommunicationLowerState.IsArrivedCharactersTalkTypeValid(/* … */);
        if (w0 == 0) goto B35;
        _ = UnityEngine.Time.deltaTime;
        Mysekai.CommonSomeCharacterCommunicationLowerState.CountPendingReservationHolders(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B5;
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B35;

    B5:
        Mysekai.CommonSomeCharacterCommunicationLowerState.HasMovingUnarrivedCharacter(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        Mysekai.CommonSomeCharacterCommunicationLowerState.CountPendingReservationHolders(/* … */);
        // cmp w0, #0
        if (ArmCondition.LE) goto B34;

    B7:
        // fcmp s0, s1
        if (ArmCondition.GE) goto B35;

    B8:
        Mysekai.CommonSomeCharacterCommunicationLowerState.AreAllMembersOnPlan(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B35;
        Mysekai.CommonSomeCharacterCommunicationLowerState.TryRetryRecruitDroppedMembers(/* … */);

    B11:
        if (x8 == 0) goto B38;
        goto B15;

    B13:
        Mysekai.CommonSomeCharacterCommunicationLowerState.TryReissueMoveWhenStalledOutside(/* … */);

    B14:
        if (x8 == 0) goto B38;

    B15:
        if (x0 == 0) goto B38;
        // cmp w20, w8
        if (ArmCondition.GE) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B14;
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x8 == 0) goto B38;
        // cmp w9, w8
        if (ArmCondition.NE) goto B26;

    B24:
        Mysekai.CommonSomeCharacterCommunicationLowerState.CanStartFinalApproach(/* … */);
        if (w0 == 0) goto B13;
        Mysekai.CommonSomeCharacterCommunicationLowerState.StartFinalApproach(/* … */);
        goto B14;

    B26:
        Mysekai.NPCTalkReservationUtility.IsHoldingReservation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        Mysekai.CommonSomeCharacterCommunicationLowerState.IsMemberOnPlan(/* … */);
        if (w0 == 0) goto B14;
        goto B24;

    B29:
        Mysekai.CommonSomeCharacterCommunicationLowerState.UpdateFinalApproach(/* … */);
        if (x8 == 0) goto B38;
        if (x9 == 0) goto B38;
        if (x9 == 0) goto B38;
        // cmp w8, w9
        if (ArmCondition.NE) goto B37;
        Mysekai.CommonSomeCharacterCommunicationLowerState.ShowTweet(/* … */);
        goto B36;

    B34:
        // fcmp s0, s1
        if (ArmCondition.LT) goto B8;

    B35:

    B36:

    B37:
        return;

    B38:
        UnresolvedCall();
    }

    private void UpdateTweeting()
    {
        if (x0 == 0) goto B14;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #4
        if (ArmCondition.NE) goto B3;
        Mysekai.CommonSomeCharacterCommunicationLowerState.HideTweetUi(/* … */);
        goto B12;

    B3:
        _ = UnityEngine.Time.deltaTime;
        _ = ClientConfig.Mysekai.CommunicationWhileDoingWaitTime;
        // fcmp s8, s0
        if (ArmCondition.MI) goto B13;
        Mysekai.CommonSomeCharacterCommunicationLowerState.HideTweetUi(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w20 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        Mysekai.NPCAvatarPresenter.ResetFacial(/* … */);

    B11:

    B12:

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void UpdateWaitingTalkEnd()
    {
        if (x0 == 0) goto B4;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #4
        if (ArmCondition.EQ) goto B3;

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public NPCAvatarAITalkData get_ActiveTalkData()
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

    public override bool get_IsMultiCharacterAction()
    {
        return Result();
    }

}
