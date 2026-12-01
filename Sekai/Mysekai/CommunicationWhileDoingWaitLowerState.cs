// Sekai.Mysekai.CommunicationWhileDoingWaitLowerState
namespace Sekai.Mysekai;

class CommunicationWhileDoingWaitLowerState
{
    public CommunicationWhileDoingWaitLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, MasterMysekaiCharacterTalk masterTalk, NPCAvatarAITalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        TailCall(Unresolved);
    }

    private bool AreAllSubCharactersOnPlan()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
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
        if (x21 == 0) goto B17;
        if (x8 == 0) goto B19;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B5;
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        Mysekai.CommunicationWhileDoingWaitLowerState.IsSubCharacterOnPlan(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return Result();

    B19:
        UnresolvedCall();
        goto B21;

    B20:
        UnresolvedCall();

    B21:

    B22:
        UnresolvedCall();
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B30;
        goto B18;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool CanStartFinalApproach(NPCAvatarPresenter target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B23;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B22;
        _ = Mysekai.NPCAvatarPresenter.Position;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s1
        if (ArmCondition.GE) goto B18;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B21;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B14:
        if (x19 == 0) goto B23;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B21;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B21;
        _ = UnityEngine.AI.NavMeshAgent.pathPending;
        if ((w0 & (1UL << 0)) == 0) goto B19;

    B18:
        goto B22;

    B19:
        _ = UnityEngine.AI.NavMeshAgent.hasPath;
        if (w0 == 0) goto B21;
        _ = UnityEngine.AI.NavMeshAgent.remainingDistance;
        _ = UnityEngine.AI.NavMeshAgent.stoppingDistance;
        // fcmp s8, s0
        if (ArmCondition.GT) goto B18;

    B21:

    B22:
        return Result();

    B23:
        UnresolvedCall();
    }

    private bool CanWaitForRecruitRetry(NPCAvatarPresenter sub)
    {
        if (x1 == 0) goto B9;
        if (x0 == 0) goto B8;
        _ = Mysekai.NPCHFSMController.CanBeRecruited;
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B8;
        if (x0 == 0) goto B9;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B9;
        _ = Mysekai.FixtureController.LocatedSiteType;
        TailCall(Sekai.Mysekai.NPCTalkReservationUtility.CanReserve);

    B8:
        return Result();

    B9:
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

    private void DissolveSubCharacters(List<NPCAvatarPresenter> unconsumedReservationHolders)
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
        // cmp w8, #6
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
        Mysekai.CommunicationWhileDoingWaitLowerState.RotateArrivedCharactersToCenter(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ChangeState);

    B5:
        UnresolvedCall();
    }

    private bool HasMovingUnarrivedCharacter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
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
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B34;
        // cmp w9, w8
        if (ArmCondition.NE) goto B27;

    B18:
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x21 == 0) goto B36;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if ((w0 & (1UL << 0)) == 0) goto B5;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if ((w0 & (1UL << 0)) == 0) goto B5;
        _ = UnityEngine.AI.NavMeshAgent.hasPath;
        if ((w0 & (1UL << 0)) == 0) goto B5;
        _ = UnityEngine.AI.NavMeshAgent.velocity;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B5;
        goto B30;

    B27:
        Mysekai.NPCTalkReservationUtility.IsHoldingReservation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        Mysekai.CommunicationWhileDoingWaitLowerState.IsSubCharacterOnPlan(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        goto B18;

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        return Result();

    B32:
        UnresolvedCall();
        goto B37;

    B33:
        UnresolvedCall();
        goto B37;

    B34:
        UnresolvedCall();
        goto B37;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();

    B37:
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B55;
        goto B31;

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool HasPendingReservationHolder()
    {
        Mysekai.CommunicationWhileDoingWaitLowerState.CountPendingReservationHolders(/* … */);
        // cmp w0, #0
        return Result();
    }

    private void HideTweet()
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
        Mysekai.CommunicationWhileDoingWaitLowerState.CountPendingReservationHolders(/* … */);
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
        if (x20 == 0) goto B21;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B20;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B23;
        // cmp w8, #6
        if (ArmCondition.NE) goto B21;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B18;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B18;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B22;
        // cmp w8, #6
        if (ArmCondition.EQ) goto B8;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:

    B20:
        return Result();

    B21:
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B29;
        goto B19;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool IsCommunicationWhileDoingWaitTalk(NPCAvatarPresenter character)
    {
        if (x0 == 0) goto B4;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B4;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B5;
        // cmp w8, #6

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool IsDeadlinePassed()
    {
        Mysekai.CommunicationWhileDoingWaitLowerState.CountPendingReservationHolders(/* … */);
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

    private bool IsMainOrOnPlan(NPCAvatarPresenter target)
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
        TailCall(Sekai.Mysekai.CommunicationWhileDoingWaitLowerState.IsSubCharacterOnPlan);

    B7:
        UnresolvedCall();
    }

    private bool IsSubCharacterOnPlan(NPCAvatarPresenter target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B20;
        if (x8 == 0) goto B10;
        if (w8 == 0) goto B11;

    B5:
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.LO) goto B9;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B19;

    B9:
        TailCall(Sekai.Mysekai.NPCTalkReservationUtility.IsHoldingReservation);

    B10:
        return Result();

    B11:
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B5;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B20;
        // cmp w8, #6
        if (ArmCondition.NE) goto B5;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B16;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        goto B17;

    B16:

    B17:
        if (x0 == 0) goto B20;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        // cmp x21, x0
        if (ArmCondition.NE) goto B5;

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    private void MoveSelfToActionPointIfNeeded()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B21;
        if (x0 == 0) goto B22;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B21;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B14:
        if (x20 == 0) goto B22;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B21;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B21;
        if (x0 == 0) goto B22;
        Mysekai.NPCAvatarPresenter.SetupMoveNavMesh(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);
        if (x8 == 0) goto B22;
        TailCall(UnityEngine.AI.NavMeshAgent.SetDestination);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    protected override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B37;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x21 == 0) goto B37;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B12;
        System.Array.Clear(/* … */);
        goto B12;

    B11:

    B12:
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B36;
        Mysekai.CommunicationWhileDoingWaitLowerState.TryResolveTalkData(/* … */);
        if (w0 == 0) goto B36;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        Mysekai.NPCAvatarAIModel.UpdateCommunicationWhileDoingWaitType(/* … */);
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        Mysekai.NPCAvatarAIModel.SetTweetId(/* … */);
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        Mysekai.NPCAvatarAIModel.SetAITalkDataDirectly(/* … */);
        if (x0 == 0) goto B37;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B37;
        if (x9 == 0) goto B37;
        Mysekai.FixtureController.SetNPCOnlyTalkUsingFlag(/* … */);

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = UnityEngine.Time.time;
        if (x21 == 0) goto B37;
        UnresolvedCall();
        if (w0 == 0) goto B33;
        // cmp w2, #1
        if (ArmCondition.LT) goto B34;
        System.Array.Clear(/* … */);
        goto B34;

    B33:

    B34:
        Mysekai.CommunicationWhileDoingWaitLowerState.RecruitSubCharacters(/* … */);
        if (w0 == 0) goto B36;
        Mysekai.CommunicationWhileDoingWaitLowerState.MoveSelfToActionPointIfNeeded(/* … */);

    B36:
        return;

    B37:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.CommunicationWhileDoingWaitLowerState.RestoreApproachingCharacters(/* … */);
        Mysekai.CommunicationWhileDoingWaitLowerState.HideTweet(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        Mysekai.NPCAvatarAIModel.UpdateCommunicationWhileDoingWaitType(/* … */);
        if (x0 == 0) goto B9;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        Mysekai.FixtureManager.ReleaseUsingFixture(/* … */);

    B9:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        Mysekai.NPCAvatarAIModel.ClearAITalkData(/* … */);
        if (x0 == 0) goto B17;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B14;
        Mysekai.NPCActionModel.SetSkipNextRest(/* … */);

    B14:
        _ = UnityEngine.Time.time;
        if (x20 == 0) goto B17;
        Mysekai.NPCAvatarPresenter.SetLastSomeCharacterCommunicationTime(/* … */);
        Mysekai.NPCTalkReservationUtility.ClearReservations(/* … */);
        if (x0 == 0) goto B17;
        TailCall(Sekai.Mysekai.CommunicationWhileDoingWaitLowerState.DissolveSubCharacters);

    B17:
        UnresolvedCall();
    }

    public override void OnPresenterStateChanged(NPCActionStateType stateType)
    {
        // cmp w1, #4
        if (ArmCondition.NE) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        Mysekai.CommunicationWhileDoingWaitLowerState.HideTweet(/* … */);

    B3:
        return;
    }

    protected override void OnUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.GT) goto B7;
        if (w8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B15;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #4
        if (ArmCondition.EQ) goto B6;
        _ = UnityEngine.Time.deltaTime;
        _ = ClientConfig.Mysekai.CommunicationWhileDoingWaitTime;
        // fcmp s8, s0
        if (ArmCondition.MI) goto B10;

    B6:
        Mysekai.CommunicationWhileDoingWaitLowerState.HideTweet(/* … */);
        return;

    B7:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #3
        if (ArmCondition.NE) goto B10;

    B10:
        return;

    B11:
        TailCall(Sekai.Mysekai.CommunicationWhileDoingWaitLowerState.UpdateGathering);

    B12:
        if (x0 == 0) goto B15;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #4
        if (ArmCondition.EQ) goto B10;
        return;

    B15:
        UnresolvedCall();
    }

    private bool RecruitSubCharacters()
    {
        // Generated implementations: 1, 52 bytes total.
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
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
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
        Mysekai.CommunicationWhileDoingWaitLowerState.TryRecruitSubCharacter(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        Mysekai.CommunicationWhileDoingWaitLowerState.CanWaitForRecruitRetry(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        Mysekai.CommunicationWhileDoingWaitLowerState.TryReserveSubCharacter(/* … */);
        goto B5;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();
        goto B20;
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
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

    private bool TryRecruitSubCharacter(NPCAvatarPresenter sub)
    {
        // Generated implementations: 1, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B32;
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B8:
        goto B32;

    B9:
        _ = Mysekai.NPCHFSMController.CanBeRecruited;
        if (w0 == 0) goto B32;
        if (x0 == 0) goto B33;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        Mysekai.NPCAvatarAITalkDataFactory.TryCreateWaitingWithCommunicationTalkData(/* … */);
        if (w0 == 0) goto B32;
        if (x8 == 0) goto B33;
        Mysekai.NPCCommonSomeCharacterTalkUtility.IsReachable(/* … */);
        if (w0 == 0) goto B32;
        if (x0 == 0) goto B33;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        // cmp x8, x22
        if (ArmCondition.NE) goto B8;

    B18:
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        Mysekai.NPCHFSMController.TryCancel(/* … */);
        if (w0 == 0) goto B32;
        Mysekai.NPCTalkReservationUtility.DiscardReservationForPlan(/* … */);
        if (x0 == 0) goto B33;
        Mysekai.NPCTweetUtility.HideTweet(/* … */);
        if (x0 == 0) goto B33;
        Mysekai.NPCAvatarPresenter.ResetFacial(/* … */);
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        Mysekai.NPCAvatarAIModel.SetAITalkDataDirectly(/* … */);
        if (x22 == 0) goto B33;
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<Mysekai.MoveToPositionUpperState>(/* … */);
        if (x21 == 0) goto B33;
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B33;
        Mysekai.NPCHFSMController.ForceInterruptWithUpperState(/* … */);

    B32:
        return Result();

    B33:
        UnresolvedCall();
    }

    private void TryReissueMoveWhenStalledOutside(NPCAvatarPresenter target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp x8, x19
        if (ArmCondition.EQ) goto B4;
        Mysekai.CommunicationWhileDoingWaitLowerState.IsSubCharacterOnPlan(/* … */);
        if (w0 == 0) goto B20;

    B4:
        if (x19 == 0) goto B25;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B20;
        _ = Mysekai.NPCAvatarPresenter.Position;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B20;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B20;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B16:
        if (x20 == 0) goto B25;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B20;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B20;
        _ = UnityEngine.AI.NavMeshAgent.pathPending;
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B20:
        return;

    B21:
        _ = UnityEngine.AI.NavMeshAgent.hasPath;
        if (w0 == 0) goto B23;
        _ = UnityEngine.AI.NavMeshAgent.remainingDistance;
        _ = UnityEngine.AI.NavMeshAgent.stoppingDistance;
        // fcmp s8, s0
        if (ArmCondition.GT) goto B20;

    B23:
        Mysekai.NPCAvatarPresenter.SetupMoveNavMesh(/* … */);
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.AI.NavMeshAgent.SetDestination);

    B25:
        UnresolvedCall();
    }

    private bool TryReserveSubCharacter(NPCAvatarPresenter sub)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B20;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B20;
        _ = Mysekai.FixtureController.LocatedSiteType;
        Mysekai.NPCTalkReservationUtility.CanReserve(/* … */);
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B20;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        Mysekai.NPCAvatarAITalkDataFactory.TryCreateWaitingWithCommunicationTalkData(/* … */);
        if (w0 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Time.time;
        if (x19 == 0) goto B18;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B19;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B20;
        Mysekai.NPCActionModel.TrySetTalkReservation(/* … */);
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B20;
        UnresolvedCall();

    B17:
        return Result();

    B18:

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    private bool TryResolveTalkData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B8;

    B4:
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B14;
        // cmp w8, #1
        goto B13;

    B8:
        if (x8 == 0) goto B14;
        if (x1 == 0) goto B14;
        Mysekai.NPCAvatarAITalkDataFactory.TryCreateWaitingWithCommunicationTalkData(/* … */);
        if (w0 == 0) goto B13;
        UnresolvedCall();
        if (x8 != 0) goto B4;

    B12:
        UnresolvedCall();

    B13:
        return Result();

    B14:
        return Result();
    }

    private void TryRetryRecruitDroppedSubCharacters()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // fcmp s1, s2
        if (ArmCondition.MI) goto B23;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B6;
        if (x8 == 0) goto B24;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B6;
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        Mysekai.CommunicationWhileDoingWaitLowerState.IsSubCharacterOnPlan(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        Mysekai.CommunicationWhileDoingWaitLowerState.TryRecruitSubCharacter(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        Mysekai.CommunicationWhileDoingWaitLowerState.CanWaitForRecruitRetry(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        Mysekai.CommunicationWhileDoingWaitLowerState.TryReserveSubCharacter(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();
        goto B26;

    B25:
        UnresolvedCall();

    B26:

    B27:
        UnresolvedCall();
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B23;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool TryStartSubFromReservation(NPCAvatarPresenter sub, NPCTalkReservation reservation, out string failReason)
    {
        // Generated implementations: 1, 148 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x19 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        // cmp w12, w10
        if (ArmCondition.HS) goto B37;
        goto B38;

    B13:

    B14:
        UnresolvedCall();

    B15:
        return Result();

    B16:

    B17:
        UnresolvedCall();
        if (x23 == 0) goto B19;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B20;

    B19:
        goto B14;

    B20:
        if (w8 == 0) goto B22;

    B21:
        goto B14;

    B22:
        Mysekai.CommunicationWhileDoingWaitLowerState.CountPendingReservationHolders(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B24;
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B21;

    B24:
        if (x8 == 0) goto B42;
        Mysekai.NPCCommonSomeCharacterTalkUtility.IsReachable(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if (x0 == 0) goto B42;
        Mysekai.NPCTweetUtility.HideTweet(/* … */);
        if (x0 == 0) goto B42;
        Mysekai.NPCAvatarPresenter.ResetFacial(/* … */);
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        Mysekai.NPCAvatarAIModel.SetAITalkDataDirectly(/* … */);
        if (x21 == 0) goto B42;
        if (x8 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<Mysekai.MoveToPositionUpperState>(/* … */);
        if (x19 == 0) goto B42;
        if (x8 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B42;
        Mysekai.NPCHFSMController.ForceInterruptWithUpperState(/* … */);
        goto B15;

    B37:
        // cmp x11, x9

    B38:
        // cmp w12, w10
        if (ArmCondition.HS) goto B40;
        goto B17;

    B40:
        // cmp x10, x9
        goto B17;

    B41:
        goto B14;

    B42:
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
        Mysekai.CommunicationWhileDoingWaitLowerState.FinishFinalApproach(/* … */);

    B6:
        // cmp w20, #0
        if (ArmCondition.LE) goto B22;

    B7:
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Mysekai.CommunicationWhileDoingWaitLowerState.TryMoveApproachStep(/* … */);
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.CommunicationWhileDoingWaitLowerState.IsArrivedCharactersTalkTypeValid(/* … */);
        if (w0 == 0) goto B41;
        _ = UnityEngine.Time.deltaTime;
        Mysekai.CommunicationWhileDoingWaitLowerState.CountPendingReservationHolders(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B5;
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B41;

    B5:
        Mysekai.CommunicationWhileDoingWaitLowerState.HasMovingUnarrivedCharacter(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        Mysekai.CommunicationWhileDoingWaitLowerState.CountPendingReservationHolders(/* … */);
        // cmp w0, #0
        if (ArmCondition.LE) goto B40;

    B7:
        // fcmp s0, s1
        if (ArmCondition.GE) goto B41;

    B8:
        Mysekai.CommunicationWhileDoingWaitLowerState.AreAllSubCharactersOnPlan(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        Mysekai.CommunicationWhileDoingWaitLowerState.CountPendingReservationHolders(/* … */);
        // cmp w0, #0
        if (ArmCondition.GT) goto B11;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B41;

    B11:
        Mysekai.CommunicationWhileDoingWaitLowerState.TryRetryRecruitDroppedSubCharacters(/* … */);

    B12:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B16;

    B15:
        Mysekai.CommunicationWhileDoingWaitLowerState.TryReissueMoveWhenStalledOutside(/* … */);

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x8 == 0) goto B47;
        // cmp w9, w8
        if (ArmCondition.NE) goto B31;

    B29:
        Mysekai.CommunicationWhileDoingWaitLowerState.CanStartFinalApproach(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        Mysekai.CommunicationWhileDoingWaitLowerState.StartFinalApproach(/* … */);
        goto B16;

    B31:
        Mysekai.NPCTalkReservationUtility.IsHoldingReservation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        Mysekai.CommunicationWhileDoingWaitLowerState.IsSubCharacterOnPlan(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B29;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        Mysekai.CommunicationWhileDoingWaitLowerState.UpdateFinalApproach(/* … */);
        if (x8 == 0) goto B46;
        if (x9 == 0) goto B46;
        if (x9 == 0) goto B46;
        // cmp w8, w9
        if (ArmCondition.NE) goto B43;
        Mysekai.CommunicationWhileDoingWaitLowerState.ShowTweet(/* … */);
        goto B42;

    B40:
        // fcmp s0, s1
        if (ArmCondition.LT) goto B8;

    B41:

    B42:

    B43:
        return;

    B44:
        UnresolvedCall();
        goto B48;

    B45:
        UnresolvedCall();
        goto B48;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();

    B48:
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B35;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateTweeting()
    {
        if (x0 == 0) goto B5;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #4
        if (ArmCondition.EQ) goto B3;
        _ = UnityEngine.Time.deltaTime;
        _ = ClientConfig.Mysekai.CommunicationWhileDoingWaitTime;
        // fcmp s8, s0
        if (ArmCondition.MI) goto B4;

    B3:
        Mysekai.CommunicationWhileDoingWaitLowerState.HideTweet(/* … */);

    B4:
        return;

    B5:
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
