// Sekai.Mysekai.NPCObjectiveDecider
namespace Sekai.Mysekai;

class NPCObjectiveDecider
{
    public NPCObjectiveDecider(NPCAvatarPresenter presenter, NPCAvatarModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B9;
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private NPCObjectivePlan CreateAlreadyReadFixtureTalkPlan()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiTalkUtility.LotteryAlreadyReadTalkId(/* … */);
        if (w0 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.LotteryAlreadyReadTalkId(/* … */);
        if (w0 == 0) goto B17;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if (x0 == 0) goto B11;
        _ = ApiData.MasterMysekaiCharacterTalk.IsCommonSomeCharacterTalk;
        if (w0 == 0) goto B11;
        Mysekai.NPCObjectiveDecider.CreateCommonSomeCharacterTalkPlan(/* … */);
        if (x0 != 0) goto B16;
        goto B17;

    B11:
        if (w8 == 0) goto B14;
        Mysekai.MysekaiTalkUtility.GetTargetCharacterTalkFixture(/* … */);
        if (x0 != 0) goto B15;
        goto B17;

    B14:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.GetTargetCharacterTalkFixture(/* … */);
        if (x0 == 0) goto B17;

    B15:
        Mysekai.NPCObjectiveDecider.CreateFixtureTalkPlan(/* … */);
        if (x0 == 0) goto B17;

    B16:
        return Result();

    B17:
        TailCall(Sekai.Mysekai.NPCObjectiveDecider.CreateGeneralTalkPlan);

    B18:
        UnresolvedCall();
    }

    private NPCObjectivePlan CreateCommonFixtureTalkPlan()
    {
        // Generated implementations: 2, 276 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        Mysekai.NPCAvatarAITalkDataFactory.CreateCommonFixtureActionAITalkData(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (x1 == 0) goto B7;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        Mysekai.FixtureController.TryReserve(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B10:
        TailCall(Sekai.Mysekai.NPCObjectiveDecider.CreateGeneralTalkPlan);

    B11:
        UnresolvedCall();
    }

    public NPCObjectivePlan CreateCommonSomeCharacterTalkPlan(MasterMysekaiCharacterTalk masterTalk)
    {
        // Generated implementations: 2, 1192 bytes total.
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
        if (x20 == 0) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B68;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B68;
        _ = ApiData.MasterMysekaiGameCharacterUnitGroup.None0GameCharacterUnitIds;
        if (x0 == 0) goto B66;
        // cmp w8, #3
        if (ArmCondition.HI) goto B67;
        if (x8 == 0) goto B66;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B67;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        goto B15;

    B11:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B12:
        if (x24 == 0) goto B66;
        UnresolvedCall();

    B75:
        // cmp x27, w8, sxtw
        if (ArmCondition.GE) goto B28;

    B15:
        if (x9 == 0) goto B66;
        // cmp w25, w9
        if (ArmCondition.EQ) goto B75;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B66;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        Mysekai.NPCTalkReservationUtility.CanReserve(/* … */);
        if (w0 == 0) goto B67;
        if (x25 == 0) goto B66;
        if (x8 == 0) goto B66;
        if (x9 == 0) goto B21;
        // cmp w9, #4
        if (ArmCondition.EQ) goto B82;

    B21:
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if (w0 == 0) goto B82;
        goto B83;

    B80:
        if (x8 == 0) goto B83;
        if ((w8 & (1UL << 0)) != 0) goto B83;

    B82:

    B83:
        Mysekai.NPCCommonSomeCharacterTalkUtility.CanVerifyReachability(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x22 != 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 != 0) goto B11;
        goto B66;

    B27:

    B28:
        if (x24 == 0) goto B66;
        // cmp w23, w8
        if (ArmCondition.NE) goto B67;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if ((w26 & (1UL << 0)) != 0) goto B90;
        Mysekai.NPCCommonSomeCharacterTalkUtility.IsAllMembersWithinImmediateDistance(/* … */);
        if (w0 == 0) goto B90;
        if (x8 == 0) goto B66;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B37:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B47;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (x24 == 0) goto B48;
        UnresolvedCall();
        goto B37;

    B46:
        UnresolvedCall();
        goto B57;

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B90:
        Mysekai.NPCCommonSomeCharacterTalkUtility.TryDecideGatherPositions(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;

    B57:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x8 == 0) goto B66;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B66;

    B62:
        // cmp w25, w8
        if (ArmCondition.GE) goto B69;
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Mysekai.NPCAvatarAITalkData.CreateCommonSomeCharacterTalkData(/* … */);
        if (x26 == 0) goto B66;
        UnresolvedCall();
        if (x8 != 0) goto B62;

    B66:
        UnresolvedCall();

    B67:

    B68:
        return Result();

    B69:
        if (x26 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.NPCObjectivePlan>(/* … */);
        goto B68;

    B72:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private NPCObjectivePlan CreateFixtureTalkPlan(int talkId, FixtureController fixture)
    {
        // Generated implementations: 1, 360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        Mysekai.FixtureController.TryReserve(/* … */);
        if (w8 == 0) goto B13;
        if (x8 == 0) goto B16;
        Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(/* … */);
        UnresolvedCall();
        if (x2 == 0) goto B14;
        if (x0 == 0) goto B16;
        Mysekai.NPCAvatarPresenter.CanReachAssignedActionPoint(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        Mysekai.NPCMultiFixtureRecruitUtility.IsMultiCharacterFixtureTalk(/* … */);
        if (w0 == 0) goto B11;
        Mysekai.NPCMultiFixtureRecruitUtility.CanRecruitOrReserveAllSubCharacters(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B11:
        if (x0 == 0) goto B16;
        Mysekai.NPCAvatarPresenter.GetActionPointPositionFromTalkData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        return Result();

    B14:
        if (x0 == 0) goto B16;
        Mysekai.FixtureController.Unreserve(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    private NPCObjectivePlan CreateFixtureTalkSubTreePlan()
    {
        UnityEngine.Random.Range(/* … */);
        _ = ClientConfig.Mysekai.NPCLotteryNoneTalkFixtureActionPercent;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B3;
        Mysekai.NPCAvatarAITalkDataFactory.CreateNoneTalkData(/* … */);
        Mysekai.NPCObjectiveDecider.CreateNoneTalkPlanFromTalkData(/* … */);
        if (x0 == 0) goto B6;
        return Result();

    B3:
        UnityEngine.Random.Range(/* … */);
        _ = ClientConfig.Mysekai.NPCLotteryAlreadyReadFixtureTalkPercentWhenHasNotRead;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B5;
        TailCall(Sekai.Mysekai.NPCObjectiveDecider.CreateAlreadyReadFixtureTalkPlan);

    B5:
        TailCall(Sekai.Mysekai.NPCObjectiveDecider.CreateCommonFixtureTalkPlan);

    B6:
        TailCall(Sekai.Mysekai.NPCObjectiveDecider.CreateGeneralTalkPlan);
    }

    private NPCObjectivePlan CreateGeneralTalkPlan()
    {
        // Generated implementations: 2, 312 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B21;
        Mysekai.NPCAvatarAITalkDataFactory.DecideGeneralTalkDestination(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B8;
        Mysekai.MysekaiTalkUtility.LotteryGeneralTalkId(/* … */);
        if (w0 != 0) goto B9;

    B6:
        if (x8 != 0) goto B11;
        goto B20;

    B8:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.LotteryGeneralTalkId(/* … */);
        if (w0 == 0) goto B6;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;

    B11:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        Mysekai.NPCAvatarAIModel.SetTweetId(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        Mysekai.NPCAvatarAIModel.SetTweetId(/* … */);
        if (x8 == 0) goto B21;
        Mysekai.NPCAvatarAITalkDataFactory.CreateGeneralTalkData(/* … */);
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        Mysekai.NPCAvatarAIModel.SetAITalkDataDirectly(/* … */);

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B21:
        UnresolvedCall();
    }

    private NPCObjectivePlan CreateNoneTalkPlan()
    {
        Mysekai.NPCAvatarAITalkDataFactory.CreateNoneTalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCObjectiveDecider.CreateNoneTalkPlanFromTalkData);
    }

    private NPCObjectivePlan CreateNoneTalkPlanFromTalkData(NPCAvatarAITalkData talkData)
    {
        // Generated implementations: 2, 520 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        UnresolvedCall();
        if (x1 == 0) goto B12;
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarPresenter.CanReachAssignedActionPoint(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B13;
        Mysekai.FixtureController.TryReserve(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarPresenter.GetActionPointPositionFromTalkData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private NPCObjectivePlan CreateYetReadFixtureTalkPlan()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiTalkUtility.LotteryNotYetReadFixtureTalkId(/* … */);
        if (w0 != 0) goto B10;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.LotteryNotYetReadFixtureTalkId(/* … */);
        if (w0 != 0) goto B10;

    B6:
        if (w8 == 0) goto B9;
        Mysekai.MysekaiTalkUtility.LotteryReadTalkId(/* … */);
        if (w0 != 0) goto B10;
        goto B14;

    B9:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.LotteryReadTalkId(/* … */);
        if (w0 == 0) goto B14;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if (x0 == 0) goto B14;
        _ = ApiData.MasterMysekaiCharacterTalk.IsCommonSomeCharacterTalk;
        if (w0 == 0) goto B15;
        Mysekai.NPCObjectiveDecider.CreateCommonSomeCharacterTalkPlan(/* … */);
        if (x0 != 0) goto B28;

    B14:
        TailCall(Sekai.Mysekai.NPCObjectiveDecider.CreateGeneralTalkPlan);

    B15:
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (x0 == 0) goto B27;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x21 != 0) goto B22;
        if (w10 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B27;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        Mysekai.MysekaiTalkUtility.GetTargetCharacterTalkFixture(/* … */);
        if (x0 == 0) goto B27;
        Mysekai.NPCObjectiveDecider.CreateFixtureTalkPlan(/* … */);
        if (x0 != 0) goto B28;

    B27:
        Mysekai.NPCObjectiveDecider.CreateGeneralTalkPlan(/* … */);

    B28:
        return Result();

    B29:
        UnresolvedCall();
    }

    public NPCObjectivePlan Decide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Random.Range(/* … */);
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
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
        if (x20 == 0) goto B29;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        // fcmp s9, s8
        if (ArmCondition.LS) goto B4;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B28;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        Mysekai.NPCObjectiveDecider.CreateGeneralTalkPlan(/* … */);

    B28:
        return Result();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool HasUnreadTalk()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public void RegisterEntry(INPCLotteryEntry entry)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B5;
        if (x0 == 0) goto B6;
        TailCall(Unresolved);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

}
