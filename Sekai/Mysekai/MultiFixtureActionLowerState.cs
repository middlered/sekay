// Sekai.Mysekai.MultiFixtureActionLowerState
namespace Sekai.Mysekai;

class MultiFixtureActionLowerState
{
    public MultiFixtureActionLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, MasterMysekaiCharacterTalk masterTalk, NPCAvatarAITalkData talkData)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.NPCLowerStateBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.NPCActionPointApproach>(/* … */);
        TailCall(Unresolved);
    }

    private bool AreAllSubsArrived()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MultiFixtureActionLowerState.CountSubs(/* … */);
        if (w0 == 0) goto B5;
        if (x19 == 0) goto B14;
        // cmp w8, w0
        if (ArmCondition.GE) goto B6;

    B5:
        return Result();

    B6:
        if (w8 == 0) goto B9;
        if (x20 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        TailCall(ImprovedLinq.All<__Il2CppFullySharedGenericType>);

    B14:
        UnresolvedCall();
    }

    private bool AreAllSubsOnPlan()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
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
        if (x22 == 0) goto B22;
        if (x8 == 0) goto B24;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        // cmp w12, w11
        if (ArmCondition.LO) goto B21;
        // cmp x10, x9
        if (ArmCondition.NE) goto B21;
        // cmp x8, x28
        if (ArmCondition.EQ) goto B5;

    B21:
        Mysekai.NPCTalkReservationUtility.IsHoldingReservation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        return Result();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B31;
        goto B23;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool CanCallSubForThisPlan(NPCAvatarPresenter sub, MysekaiSiteType siteType)
    {
        Mysekai.NPCTalkReservationUtility.IsHoldingReservation(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        TailCall(Sekai.Mysekai.NPCTalkReservationUtility.CanReserve);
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

    private int CountArrivedSubs()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x8 == 0) goto B14;
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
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
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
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
        Mysekai.NPCTalkReservationUtility.IsHoldingReservation(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x22 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.LO) goto B4;
        // cmp x10, x9
        if (ArmCondition.NE) goto B4;
        // cmp x8, x28
        if (ArmCondition.EQ) goto B5;
        goto B4;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private int CountSubs()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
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
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B17;
        // cmp w8, w9
        goto B5;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool HasPendingReservationHolder()
    {
        Mysekai.MultiFixtureActionLowerState.CountPendingReservationHolders(/* … */);
        // cmp w0, #0
        return Result();
    }

    public bool IsAcceptingArrivals()
    {
        // cmp w8, #1
        if (ArmCondition.HI) goto B3;
        Mysekai.MultiFixtureActionLowerState.CountPendingReservationHolders(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B4;
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        return Result();

    B3:
        return Result();

    B4:
        return Result();
    }

    private bool IsDeadlinePassed()
    {
        Mysekai.MultiFixtureActionLowerState.CountPendingReservationHolders(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B2;
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        return Result();

    B2:
        return Result();
    }

    private static bool IsJoinedSub(NPCAvatarPresenter sub, NPCAvatarAITalkData planTalkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w12, w11
        if (ArmCondition.LO) goto B7;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B8;

    B7:
        return Result();

    B8:
        // cmp x8, x19
        return Result();
    }

    private bool IsSubOnPlan(NPCAvatarPresenter sub)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w12, w11
        if (ArmCondition.LO) goto B8;
        // cmp x10, x9
        if (ArmCondition.NE) goto B8;
        // cmp x8, x21
        if (ArmCondition.EQ) goto B9;

    B8:
        TailCall(Sekai.Mysekai.NPCTalkReservationUtility.IsHoldingReservation);

    B9:
        return Result();
    }

    protected override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x22 == 0) goto B64;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x23 == 0) goto B64;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B12;
        System.Array.Clear(/* … */);
        goto B12;

    B11:

    B12:
        if (x23 == 0) goto B64;
        UnresolvedCall();
        if (w0 == 0) goto B16;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        System.Array.Clear(/* … */);
        goto B17;

    B16:

    B17:
        if (x22 == 0) goto B64;
        UnresolvedCall();
        if (w0 == 0) goto B21;
        // cmp w2, #1
        if (ArmCondition.LT) goto B22;
        System.Array.Clear(/* … */);
        goto B22;

    B21:

    B22:
        if (x0 == 0) goto B64;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B27;
        Mysekai.NPCActionModel.ConsumePendingReservationPlan(/* … */);
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B28;

    B27:

    B28:
        _ = UnityEngine.Time.time;
        if (x8 == 0) goto B31;
        if (x0 != 0) goto B32;
        goto B64;

    B31:
        if (x0 == 0) goto B64;

    B32:
        Mysekai.NPCAvatarPresenter.set_TargetFixture(/* … */);
        if (x8 == 0) goto B35;
        if (x0 != 0) goto B36;
        goto B64;

    B35:
        if (x0 == 0) goto B64;

    B36:
        Mysekai.NPCAvatarPresenter.set_LastActionFixture(/* … */);
        if (x8 == 0) goto B53;
        if (x21 == 0) goto B53;
        if (x8 == 0) goto B53;
        if (x22 == 0) goto B41;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        // cmp x0, x21
        if (ArmCondition.EQ) goto B44;

    B41:
        if (x8 == 0) goto B64;
        if (x9 == 0) goto B64;
        Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(/* … */);
        if (x0 == 0) goto B53;

    B44:
        UnresolvedCall();
        if (x8 == 0) goto B64;
        if (x20 == 0) goto B64;
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x23 == 0) goto B56;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B56;
        if (x8 != 0) goto B57;
        goto B64;

    B53:
        if (x0 == 0) goto B64;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B63;
        TailCall(Sekai.Mysekai.NPCActionModel.DissolvePendingRecruitedSubCharacters);

    B56:
        if (x8 == 0) goto B64;

    B57:
        if (x0 == 0) goto B64;
        Mysekai.NPCAvatarAIModel.SetAITalkDataDirectly(/* … */);
        if (x8 == 0) goto B64;
        Mysekai.NPCActionPointApproach.GetFixtureLookTarget(/* … */);
        if (w9 != 0) goto B61;
        UnresolvedCall();

    B61:
        Mysekai.MysekaiUtility.GetRotateTime(/* … */);
        if (x0 == 0) goto B64;
        Mysekai.NPCAvatarPresenter.DoLookAtAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B63:
        return;

    B64:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B58;
        Mysekai.NPCActionPointApproach.Cancel(/* … */);
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B6:
        UnresolvedCall();
        Mysekai.NPCTweetUtility.HideTweet(/* … */);
        if (x0 == 0) goto B58;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B9;
        Mysekai.NPCActionModel.ConsumePendingRecruitedSubCharacters(/* … */);

    B9:
        Mysekai.NPCTalkReservationUtility.ClearReservations(/* … */);
        if (x0 == 0) goto B58;
        if (x26 != 0) goto B12;
        if (x26 == 0) goto B57;

    B12:
        if (x0 == 0) goto B58;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B14;
        if (x8 == 0) goto B59;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w12, w11
        if (ArmCondition.LO) goto B14;
        // cmp x10, x9
        if (ArmCondition.NE) goto B14;
        // cmp x8, x26
        if (ArmCondition.NE) goto B14;
        _ = UnityEngine.Time.time;
        Mysekai.NPCAvatarPresenter.SetLastSomeCharacterCommunicationTime(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.NPCHFSMController.ForceInterrupt(/* … */);
        goto B14;

    B32:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        _ = UnityEngine.Time.time;
        if (x20 == 0) goto B58;

    B34:
        Mysekai.NPCAvatarPresenter.SetLastSomeCharacterCommunicationTime(/* … */);
        if (x8 == 0) goto B53;
        if (x20 == 0) goto B53;
        if ((w21 & (1UL << 0)) != 0) goto B50;
        if (x0 == 0) goto B58;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B39;
        if (x9 == 0) goto B60;
        // cmp w2, w8
        if (ArmCondition.EQ) goto B39;
        Mysekai.FixtureController.SetNPCOnlyTalkUsingFlag(/* … */);
        goto B39;

    B49:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B50:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B58;
        if (x0 == 0) goto B58;
        Mysekai.FixtureManager.ReleaseUsingFixture(/* … */);

    B53:
        if (x8 == 0) goto B58;
        if (x0 == 0) goto B58;
        Mysekai.NPCAvatarAIModel.ClearAITalkData(/* … */);
        if (x0 == 0) goto B58;
        Mysekai.NPCAvatarPresenter.set_TargetFixture(/* … */);
        return;

    B57:
        _ = UnityEngine.Time.time;
        if (x20 != 0) goto B34;

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();
        goto B61;

    B60:
        UnresolvedCall();

    B61:
        goto B73;
        goto B73;
        goto B67;
        goto B67;
        goto B73;
        goto B67;

    B67:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B50;
        UnresolvedCall();

    B70:
        UnresolvedCall();
        goto B77;
        goto B73;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.LE) goto B5;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #4
        if (ArmCondition.NE) goto B11;
        goto B11;

    B5:
        if (w8 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        TailCall(Sekai.Mysekai.MultiFixtureActionLowerState.UpdateWaitingSubsArrival);

    B8:
        if (x0 == 0) goto B14;
        Mysekai.NPCActionPointApproach.Update(/* … */);
        if (w0 == 0) goto B11;
        TailCall(Sekai.Mysekai.MultiFixtureActionLowerState.StartPlayingTimeline);

    B11:
        return;

    B12:
        TailCall(Sekai.Mysekai.MultiFixtureActionLowerState.UpdatePlayingTimeline);

    B13:
        TailCall(Sekai.Mysekai.MultiFixtureActionLowerState.UpdateLookingAt);

    B14:
        UnresolvedCall();
    }

    private UniTaskVoid PlayTimelineBridgeAsync(bool isSomeNpcFixtureAction)
    {
        // Async MoveNext: 1424 bytes, 90 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly x2
        // Async call: Sekai.Mysekai.NPCFixtureTimelineUtility.PlayMultiFixtureTimelineAsync x1
        // Async call: Sekai.Mysekai.NPCFixtureTimelineUtility.PlaySingleFixtureTimelineAsync x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 2, 1436 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void ProceedToTimeline()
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

    private void RecruitSubCharacters()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B75;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B10;
        if (x8 == 0) goto B73;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B10;
        if (x0 == 0) goto B74;
        UnresolvedCall();
        goto B10;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        if (x20 == 0) goto B75;
        UnresolvedCall();
        if (w0 == 0) goto B26;
        // cmp w2, #1
        if (ArmCondition.LT) goto B27;
        System.Array.Clear(/* … */);
        goto B27;

    B26:

    B27:
        if (x0 == 0) goto B75;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B43;
        if (x0 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        _ = Mysekai.FixtureController.LocatedSiteType;
        Mysekai.NPCTalkReservationUtility.IsHoldingReservation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        Mysekai.NPCTalkReservationUtility.CanReserve(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;

    B40:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B41:
        return;

    B42:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B43:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B45:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B71;
        if (x8 == 0) goto B72;
        if (x8 == 0) goto B70;
        if ((w8 & (1UL << 0)) != 0) goto B45;
        if (x0 == 0) goto B45;
        _ = Mysekai.NPCHFSMController.CanBeRecruited;
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if (x8 == 0) goto B59;
        goto B60;

    B59:

    B60:
        Mysekai.NPCAvatarPresenter.CanReachAssignedActionPoint(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if (x0 == 0) goto B76;
        Mysekai.NPCHFSMController.TryCancel(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        Mysekai.NPCTweetUtility.HideTweet(/* … */);
        Mysekai.NPCAvatarPresenter.ResetFacial(/* … */);
        if (x8 == 0) goto B65;
        goto B66;

    B65:

    B66:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCLowerStateBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B77;
        Mysekai.NPCHFSMController.ForceTransitionToLower(/* … */);
        if (x0 == 0) goto B78;
        UnresolvedCall();
        if (x20 == 0) goto B79;
        UnresolvedCall();
        goto B45;

    B70:
        UnresolvedCall();
        goto B80;

    B71:
        UnresolvedCall();
        goto B80;

    B72:
        UnresolvedCall();
        goto B80;

    B73:
        UnresolvedCall();
        goto B80;

    B74:
        UnresolvedCall();
        goto B80;

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();
        goto B80;

    B77:
        UnresolvedCall();
        goto B80;

    B78:
        UnresolvedCall();
        goto B80;

    B79:
        UnresolvedCall();

    B80:
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B113;
        goto B113;
        goto B103;
        goto B103;
        goto B113;
        goto B103;
        goto B109;
        goto B109;
        goto B109;
        goto B109;

    B103:
        // cmp w1, #1
        if (ArmCondition.NE) goto B107;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B43;
        goto B115;

    B107:
        UnresolvedCall();
        goto B117;
        goto B113;

    B109:
        // cmp w1, #1
        if (ArmCondition.NE) goto B112;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B41;
        UnresolvedCall();

    B112:
        UnresolvedCall();
        goto B117;

    B113:
        // cmp w1, #1
        if (ArmCondition.NE) goto B116;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B22;

    B115:
        UnresolvedCall();

    B116:
        UnresolvedCall();

    B117:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RefreshSubStates()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B42;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x21 == 0) goto B42;
        UnresolvedCall();
        if (w0 == 0) goto B12;
        // cmp w2, #1
        if (ArmCondition.LT) goto B13;
        System.Array.Clear(/* … */);
        goto B13;

    B12:

    B13:
        if (x21 == 0) goto B42;
        UnresolvedCall();
        if (w0 == 0) goto B17;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);
        goto B18;

    B17:

    B18:
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B21;
        if (x8 == 0) goto B41;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B21;
        if (x8 == 0) goto B21;
        if (x20 == 0) goto B21;
        // cmp w11, w10
        if (ArmCondition.LO) goto B21;
        // cmp x9, x8
        if (ArmCondition.NE) goto B21;
        // cmp x8, x9
        if (ArmCondition.NE) goto B21;
        if (x0 == 0) goto B44;
        UnresolvedCall();
        if (x0 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        goto B21;

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B40:
        return;

    B41:
        UnresolvedCall();
        goto B46;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        goto B46;

    B44:
        UnresolvedCall();
        goto B46;

    B45:
        UnresolvedCall();

    B46:
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B40;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void StartPlayingTimeline()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (x20 == 0) goto B16;
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;
        Mysekai.FixtureController.SetNPCOnlyTalkUsingFlag(/* … */);
        goto B7;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        Mysekai.NPCAvatarAIModel.SetAITalkDataDirectly(/* … */);
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B35;
        Mysekai.NPCAvatarAIModel.SetAITalkDataDirectly(/* … */);
        goto B20;

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B39;
        _ = Mysekai.NPCAvatarAITalkData.IsSomeNpcFixtureAction;
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B35:
        UnresolvedCall();
        goto B38;

    B36:
        UnresolvedCall();
        goto B38;

    B37:
        UnresolvedCall();

    B38:

    B39:
        UnresolvedCall();
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        goto B53;

    B45:
        UnresolvedCall();
        goto B55;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B31;

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool TryAdoptPendingRecruitedSubCharacters()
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B37;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B36;
        Mysekai.NPCActionModel.ConsumePendingRecruitedSubCharacters(/* … */);
        if (x0 == 0) goto B36;
        if (w8 == 0) goto B10;
        if (x21 == 0) goto B37;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B12;
        System.Array.Clear(/* … */);
        goto B12;

    B10:
        goto B36;

    B11:

    B12:
        if (x21 == 0) goto B37;
        UnresolvedCall();
        if (w0 == 0) goto B16;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);
        goto B17;

    B16:

    B17:

    B18:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x20 == 0) goto B19;
        // cmp w11, w10
        if (ArmCondition.LO) goto B19;
        // cmp x9, x8
        if (ArmCondition.NE) goto B19;
        // cmp x8, x9
        if (ArmCondition.NE) goto B19;
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B39;
        UnresolvedCall();
        goto B19;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:

    B36:
        return Result();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        goto B40;

    B39:
        UnresolvedCall();

    B40:
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B35;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void TryReserveDroppedSubCharacter(NPCAvatarPresenter sub)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B16;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B16;
        _ = Mysekai.FixtureController.LocatedSiteType;
        Mysekai.NPCTalkReservationUtility.CanReserve(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (x2 == 0) goto B11;
        Mysekai.NPCMultiFixtureRecruitUtility.TryReserveSubCharacter(/* … */);
        if (w0 != 0) goto B12;

    B9:
        return;

    B10:
        return;

    B11:
        Mysekai.NPCTalkReservationUtility.IssuePlanId(/* … */);
        Mysekai.NPCMultiFixtureRecruitUtility.TryReserveSubCharacter(/* … */);
        if (w0 == 0) goto B9;

    B12:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B16;
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
    }

    private void TryRetryRecruitDroppedSubCharacters()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // fcmp s1, s2
        if (ArmCondition.MI) goto B27;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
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
        if (x21 == 0) goto B6;
        if (x8 == 0) goto B28;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        // cmp w12, w11
        if (ArmCondition.LO) goto B22;
        // cmp x10, x9
        if (ArmCondition.NE) goto B22;
        // cmp x8, x26
        if (ArmCondition.EQ) goto B6;

    B22:
        Mysekai.NPCTalkReservationUtility.IsHoldingReservation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        Mysekai.NPCMultiFixtureRecruitUtility.TryRecruitSubCharacter(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        Mysekai.MultiFixtureActionLowerState.CanWaitForRecruitRetry(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        Mysekai.MultiFixtureActionLowerState.TryReserveDroppedSubCharacter(/* … */);
        // cmp w8, #4
        if (ArmCondition.NE) goto B6;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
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
        if (x19 == 0) goto B27;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateLookingAt()
    {
        if (x0 == 0) goto B10;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B10;
        _ = Mysekai.NPCActionModel.IsRotating;
        if ((w0 & (1UL << 0)) != 0) goto B9;
        Mysekai.MultiFixtureActionLowerState.TryAdoptPendingRecruitedSubCharacters(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        Mysekai.MultiFixtureActionLowerState.RecruitSubCharacters(/* … */);
        // cmp w8, #4
        if (ArmCondition.EQ) goto B9;

    B5:
        Mysekai.MultiFixtureActionLowerState.CountSubs(/* … */);
        if (w0 == 0) goto B7;
        goto B8;

    B7:

    B8:

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void UpdatePlayingTimeline()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        Mysekai.NPCAvatarAIModel.ClearAITalkData(/* … */);
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B20;
        Mysekai.NPCAvatarAIModel.ClearAITalkData(/* … */);
        goto B7;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:

    B19:
        return;

    B20:
        UnresolvedCall();
        goto B23;

    B21:
        UnresolvedCall();
        goto B23;

    B22:
        UnresolvedCall();

    B23:

    B24:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateWaitingSubsArrival()
    {
        _ = UnityEngine.Time.deltaTime;
        Mysekai.MultiFixtureActionLowerState.CountPendingReservationHolders(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B2;
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B12;

    B2:
        Mysekai.MultiFixtureActionLowerState.RefreshSubStates(/* … */);
        Mysekai.MultiFixtureActionLowerState.AreAllSubsArrived(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B18;
        _ = Mysekai.NPCAvatarAITalkData.HasFixutureTimeline;
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B13;
        if (x8 != 0) goto B14;
        goto B18;

    B8:
        Mysekai.MultiFixtureActionLowerState.AreAllSubsOnPlan(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        Mysekai.MultiFixtureActionLowerState.CountPendingReservationHolders(/* … */);
        // cmp w0, #0
        if (ArmCondition.GT) goto B11;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B12;

    B11:
        TailCall(Sekai.Mysekai.MultiFixtureActionLowerState.TryRetryRecruitDroppedSubCharacters);

    B12:
        goto B16;

    B13:
        if (x8 == 0) goto B18;

    B14:
        if (x0 == 0) goto B18;
        Mysekai.NPCActionPointApproach.Start(/* … */);

    B16:

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public NPCAvatarAITalkData get_ActiveTalkData()
    {
        return Result();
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

    public override bool get_IsMultiCharacterAction()
    {
        return Result();
    }

}
