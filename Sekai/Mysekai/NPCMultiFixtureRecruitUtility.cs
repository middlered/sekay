// Sekai.Mysekai.NPCMultiFixtureRecruitUtility
namespace Sekai.Mysekai;

class NPCMultiFixtureRecruitUtility
{
    public static bool CanRecruitOrReserveAllSubCharacters(NPCAvatarPresenter main, NPCAvatarAITalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B19;
        if (x19 == 0) goto B19;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B19;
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
        if (x22 == 0) goto B17;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B7;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B20;
        _ = Mysekai.FixtureController.LocatedSiteType;
        Mysekai.NPCTalkReservationUtility.CanReserve(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:

    B19:
        return Result();

    B20:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B28;
        goto B18;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsMultiCharacterFixtureTalk(NPCAvatarAITalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x20 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B9;
        if (w8 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w8, #1

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public static void TryRecruitForPendingTalk(NPCAvatarPresenter main, NPCAvatarAITalkData talkData)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B42;
        UnresolvedCall();
        if (x20 == 0) goto B41;
        if (x8 == 0) goto B41;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B41;
        Mysekai.NPCMultiFixtureRecruitUtility.IsMultiCharacterFixtureTalk(/* … */);
        if (w0 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B42;
        if (w8 == 0) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.NPCMultiFixtureRecruitUtility.TryRecruitSubCharacter(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if (x23 == 0) goto B24;
        UnresolvedCall();
        goto B12;

    B21:
        Mysekai.NPCMultiFixtureRecruitUtility.TryReserveSubCharacter(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (x22 == 0) goto B25;
        UnresolvedCall();
        goto B12;

    B24:
        UnresolvedCall();
        goto B26;

    B25:
        UnresolvedCall();

    B26:
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();

    B35:
        UnresolvedCall();
        if (x0 == 0) goto B42;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B38;
        UnresolvedCall();

    B38:
        if (x0 == 0) goto B42;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCTalkReservationPlan>(/* … */);
        UnresolvedCall();

    B41:
        return;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool TryRecruitSubCharacter(NPCAvatarPresenter sub, NPCAvatarAITalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B20;
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B20;
        if (x9 == 0) goto B20;
        if ((w9 & (1UL << 0)) == 0) goto B25;

    B8:
        return Result();

    B25:
        if (x9 == 0) goto B3;
        // cmp w9, #4
        if (ArmCondition.EQ) goto B15;

    B3:
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (w0 == 0) goto B8;
        goto B10;

    B5:
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B10:
        if (x20 == 0) goto B20;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        Mysekai.NPCAvatarPresenter.CanReachAssignedActionPoint(/* … */);
        if (w0 == 0) goto B8;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        // cmp x8, x20
        if (ArmCondition.EQ) goto B16;

    B15:
        return Result();

    B16:
        if (x0 == 0) goto B20;
        Mysekai.NPCHFSMController.TryCancel(/* … */);
        if (w0 == 0) goto B8;
        Mysekai.NPCTalkReservationUtility.DiscardReservationForPlan(/* … */);
        Mysekai.NPCTweetUtility.HideTweet(/* … */);
        Mysekai.NPCAvatarPresenter.ResetFacial(/* … */);
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        UnresolvedCall();
        CallConstructor<Mysekai.SubFixtureActionLowerState>(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.NPCHFSMController.ForceTransitionToLower(/* … */);
        return Result();

    B20:
        UnresolvedCall();
    }

    public static bool TryReserveSubCharacter(NPCAvatarPresenter sub, NPCAvatarAITalkData talkData, long planId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B14;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B11;
        _ = Mysekai.FixtureController.LocatedSiteType;
        Mysekai.NPCTalkReservationUtility.CanReserve(/* … */);
        if (w0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Time.time;
        if (x19 == 0) goto B10;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B14;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B15;

    B14:
        return Result();

    B10:
        return Result();

    B15:
        UnresolvedCall();
        return Result();

    B11:
        UnresolvedCall();
    }

    public static bool TryStartSubFromReservation(NPCAvatarPresenter sub, NPCTalkReservation reservation, out string failReason)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B10;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        Mysekai.NPCAvatarPresenter.CanReachAssignedActionPoint(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        Mysekai.NPCTweetUtility.HideTweet(/* … */);
        Mysekai.NPCAvatarPresenter.ResetFacial(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.SubFixtureActionLowerState>(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.NPCHFSMController.ForceTransitionToLower(/* … */);
        return Result();

    B10:

    B11:
        UnresolvedCall();
        return Result();

    B12:
        goto B11;

    B13:
        UnresolvedCall();
    }

}
