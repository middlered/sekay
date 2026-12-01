// Sekai.Mysekai.MysekaiTalkUtility
namespace Sekai.Mysekai;

class MysekaiTalkUtility
{
    static MysekaiTalkUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private static bool ApproachesActionPointByTalkId(int talkId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B6;
        if (w8 == 0) goto B7;

    B6:
        return Result();

    B7:
        TailCall(Sekai.ApiData.MasterMysekaiCharacterTalkPreAction.get_IsWaitWithCommunication);

    B8:
        UnresolvedCall();
    }

    private static void CacheCharacterAndFixture(ITalkCharacter character, int talkId)
    {
        // Generated implementations: 1, 32 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if (x0 == 0) goto B46;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (w9 == 0) goto B50;
        if (x1 == 0) goto B51;

    B49:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B12;

    B44:
        return;

    B50:
        UnresolvedCall();
        if (x1 != 0) goto B49;

    B51:
        if (w10 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B44;

    B12:
        if (w21 == 0) goto B44;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x19 == 0) goto B46;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B23;
        goto B46;

    B22:
        CallIndirect(x8);
        if (x20 == 0) goto B46;

    B23:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B35;
        if (w8 == 0) goto B27;
        if (x9 != 0) goto B28;
        goto B31;

    B27:
        UnresolvedCall();
        if (x9 == 0) goto B31;

    B28:

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B34;
        goto B46;

    B33:
        CallIndirect(x8);
        if (x20 == 0) goto B46;

    B34:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B35:
        if (w8 == 0) goto B38;
        if (x9 != 0) goto B39;
        goto B42;

    B38:
        UnresolvedCall();
        if (x9 == 0) goto B42;

    B39:

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B46;

    B54:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B45:
        CallIndirect(x8);
        if (x20 != 0) goto B54;

    B46:
        UnresolvedCall();
    }

    public static bool CanActionableFixture(ITalkCharacter character, FixtureController fixture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        Mysekai.MysekaiTalkUtility.IsAvailableFixtureCaseCharacter(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiTalkUtility.IsAvailableFixtureCasePutStatus);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.IsAvailableFixtureCaseCharacter(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiTalkUtility.IsAvailableFixtureCasePutStatus);
    }

    public static bool CanPlayableFixtureCondition(ITalkCharacter character, MysekaiTalkData talkData)
    {
        // Generated implementations: 1, 32 bytes total.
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

    B2:
        if (x19 == 0) goto B78;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B78;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (w9 == 0) goto B98;
        if (x21 != 0) goto B102;
        goto B99;

    B98:
        UnresolvedCall();
        if (x21 != 0) goto B102;

    B99:
        if (w10 != 0) goto B101;
        UnresolvedCall();

    B101:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B102:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x24 == 0) goto B129;
        if (x0 == 0) goto B78;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B78;
        _ = ApiData.MasterMysekaiGameCharacterUnitGroup.None0GameCharacterUnitIds;
        if (x0 == 0) goto B78;
        // cmp w8, #1
        if (x20 == 0) goto B133;
        if (ArmCondition.LT) goto B23;
        goto B110;

    B107:
        UnresolvedCall();

    B108:
        CallIndirect(x8);
        Mysekai.NPCTalkReservationUtility.CanReserve(/* … */);
        if (w0 == 0) goto B134;

    B109:
        // cmp x25, x8
        if (ArmCondition.GE) goto B23;

    B110:
        if (x9 == 0) goto B114;

    B112:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B116;
        if (ArmCondition.NE) goto B112;

    B114:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w23, w0
        if (ArmCondition.EQ) goto B109;
        goto B117;

    B116:
        CallIndirect(x8);
        // cmp w23, w0
        if (ArmCondition.EQ) goto B109;

    B117:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B78;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B134;
        if (w8 == 0) goto B122;
        if ((w8 & (1UL << 0)) == 0) goto B123;

    B120:
        if (x9 != 0) goto B124;
        goto B107;

    B122:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B120;

    B123:
        UnresolvedCall();
        if (x9 == 0) goto B107;

    B124:

    B125:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B128;
        if (ArmCondition.NE) goto B125;
        goto B107;

    B128:
        goto B108;

    B129:
        if (x0 == 0) goto B78;
        _ = ApiData.MasterMysekaiCharacterTalk.IsCommonSomeCharacterTalk;
        if (w0 == 0) goto B31;
        if (w8 != 0) goto B132;
        UnresolvedCall();

    B132:
        Mysekai.MysekaiTalkUtility.CanReserveAllCommonSomeCharacterTalkMembers(/* … */);
        goto B74;

    B133:
        if (ArmCondition.GE) goto B78;

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B78;
        Mysekai.FixtureManager.GetFixtures(/* … */);
        if (x0 == 0) goto B78;
        if (x9 == 0) goto B92;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B94;
        if (ArmCondition.NE) goto B27;

    B92:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B34;
        goto B75;

    B31:
        goto B74;

    B94:
        CallIndirect(x9);
        if (x0 == 0) goto B75;

    B34:
        goto B36;

    B35:
        if (x21 == 0) goto B75;

    B36:
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B65;
        if (x23 == 0) goto B76;
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        Mysekai.MysekaiTalkUtility.CanUseFixtureCaseActionPoints(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        Mysekai.MysekaiTalkUtility.IsAvailableFixtureCaseCharacter(/* … */);
        if (w0 == 0) goto B35;
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        Mysekai.MysekaiTalkUtility.IsAvailableFixtureCasePutStatus(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x20 != 0) goto B66;
        goto B73;

    B65:
        if (x20 == 0) goto B73;

    B66:
        if (x9 == 0) goto B70;

    B68:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B71;
        if (ArmCondition.NE) goto B68;

    B70:
        UnresolvedCall();
        goto B72;

    B134:
        goto B74;

    B71:

    B72:
        CallIndirect(x8);

    B73:
        if (x19 != 0) goto B79;

    B74:
        return Result();

    B75:
        UnresolvedCall();
        goto B77;

    B76:
        UnresolvedCall();

    B77:

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;

    B86:
        // cmp w1, #1
        if (ArmCondition.NE) goto B90;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B66;
        goto B73;

    B90:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool CanReachActionableFixture(NPCAvatarPresenter characterPresenter, FixtureController fixture, bool approachesActionPoint)
    {
        if (x0 == 0) goto B3;
        if ((w2 & (1UL << 0)) == 0) goto B4;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.CanReachFixtureActionPoint);

    B3:
        return Result();

    B4:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.CanReachNearFixture);
    }

    private static bool CanRecruitOrReserveTalkMember(ITalkCharacter character, NPCAvatarPresenter npc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        TailCall(Sekai.Mysekai.NPCTalkReservationUtility.CanReserve);

    B10:
        UnresolvedCall();
    }

    private static bool CanReserveAllCommonSomeCharacterTalkMembers(ITalkCharacter character, MysekaiTalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B36;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B36;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B36;
        _ = ApiData.MasterMysekaiGameCharacterUnitGroup.None0GameCharacterUnitIds;
        if (x0 == 0) goto B36;
        if (x19 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;
        goto B12;

    B9:
        UnresolvedCall();

    B10:
        CallIndirect(x8);
        Mysekai.NPCTalkReservationUtility.CanReserve(/* … */);
        if (w0 == 0) goto B34;

    B11:
        // cmp x24, x8
        if (ArmCondition.GE) goto B33;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w23, w0
        if (ArmCondition.EQ) goto B11;
        goto B19;

    B18:
        CallIndirect(x8);
        // cmp w23, w0
        if (ArmCondition.EQ) goto B11;

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (w8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B23:
        if (x9 != 0) goto B27;
        goto B9;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B26:
        UnresolvedCall();
        if (x9 == 0) goto B9;

    B27:

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;
        goto B9;

    B31:
        goto B10;

    B32:
        // cmp w8, #1
        if (ArmCondition.GE) goto B36;

    B33:
        goto B35;

    B34:

    B35:
        return Result();

    B36:
        UnresolvedCall();
    }

    private static bool CanUseFixtureCaseActionPoints(FixtureController fixture, MasterMysekaiCharacterTalkFixtureTimeline[] timelines)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B37;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B27;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMysekaiCharacterTalkActionPoint(/* … */);
        if (x0 != 0) goto B10;
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B37:
        return Result();

    B10:
        ApiData.MasterMysekaiCharacterTalkActionPoint.GetGameCharacterUnitIdActionPointDictionary(/* … */);
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B28;
        Mysekai.FixtureController.IsPlayableActionPoints(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B40:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        return Result();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        goto B32;
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B35;
        return Result();

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool CanUseFixtureCaseActionPoints(int talkId, FixtureController fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B8;
        if (w20 == 0) goto B7;
        if (w8 == 0) goto B9;
        TailCall(Sekai.Mysekai.MysekaiTalkUtility.CanUseFixtureCaseActionPointsCaseTimelineGroupId);

    B7:

    B8:
        return Result();

    B9:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiTalkUtility.CanUseFixtureCaseActionPointsCaseTimelineGroupId);

    B10:
        UnresolvedCall();
    }

    public static bool CanUseFixtureCaseActionPointsCaseTimelineGroupId(int groupId, FixtureController fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterMysekaiFixtureNPCTimelines(/* … */);
        if (x0 == 0) goto B6;
        if (w8 == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiTalkUtility.CanUseFixtureCaseActionPoints);

    B6:
        return Result();

    B7:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiTalkUtility.CanUseFixtureCaseActionPoints);

    B8:
        UnresolvedCall();
    }

    public static IEnumerable<FixtureNpcActionLocateData> CreateFixtureNpcActionLocateDataFprWhileDoingTalk(MasterMysekaiCharacterTalk masterTalk, FixtureController targetFixture, ITalkCharacter character)
    {
        // Generated implementations: 8, 1068 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<CreateFixtureNpcActionLocateDataFprWhileDoingTalk>d__54>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public static List<FixtureNpcActionLocateData> CreateFixtureNpcActionLocateDataList(FixtureController targetFixture, int unitGroupId, MasterMysekaiCharacterTalkFixtureTimeline masterTimeline)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B29;
        if (x20 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMysekaiCharacterTalkActionPoint(/* … */);
        if (x0 == 0) goto B28;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B30;
        goto B13;

    B12:
        if (x8 == 0) goto B30;

    B13:
        // cmp x23, x9
        if (ArmCondition.GE) goto B29;
        if (w25 == 0) goto B12;
        if (x8 == 0) goto B30;
        // cmp x23, x9
        if (ArmCondition.HS) goto B31;
        if (w26 == 0) goto B12;
        if (w8 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        _ = Mysekai.FixtureController.ActionPoints;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        Mysekai.MysekaiTalkUtility.TryGenerateFixtureActionLocateData(/* … */);
        if (w0 == 0) goto B12;
        if (x21 == 0) goto B30;
        UnresolvedCall();
        goto B12;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B28:

    B29:
        return Result();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

    private static bool DebugCanPlayableFixtureCondition(ITalkCharacter character, MysekaiTalkData talkData)
    {
        // Generated implementations: 1, 32 bytes total.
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
        if (x19 == 0) goto B43;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B43;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (w9 == 0) goto B74;
        if (x21 == 0) goto B75;

    B73:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 != 0) goto B12;
        goto B67;

    B74:
        UnresolvedCall();
        if (x21 != 0) goto B73;

    B75:
        if (w10 != 0) goto B77;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B67;

    B12:
        if (w8 == 0) goto B80;
        Mysekai.MysekaiTalkUtility.CanPlayableFixtureCondition(/* … */);
        if (w0 != 0) goto B14;
        goto B83;

    B80:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.CanPlayableFixtureCondition(/* … */);
        if (w0 == 0) goto B83;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B43;
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B82;
        if ((w9 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B81:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B39;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B17;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B40;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B17;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B41;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B42;
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w0, w8
        if (ArmCondition.NE) goto B17;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B46;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B45;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        Mysekai.MysekaiTalkUtility.GetAvailableFixtures(/* … */);
        if (x0 == 0) goto B44;
        if (w8 != 0) goto B17;

    B82:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B83;

    B39:
        UnresolvedCall();
        goto B47;

    B40:
        UnresolvedCall();
        goto B47;

    B41:
        UnresolvedCall();
        goto B47;

    B42:
        UnresolvedCall();
        goto B47;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        goto B47;

    B45:
        UnresolvedCall();
        goto B47;

    B46:
        UnresolvedCall();

    B47:
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B69;

    B67:

    B83:
        return Result();

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int DebugLotteryTalkId(ITalkCharacter character, int fixtureId)
    {
        // Generated implementations: 5, 568 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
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

    B10:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass7_0>(/* … */);
        if (x19 == 0) goto B8;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.Random.Range(/* … */);
        // cmp w0, w8
        if (ArmCondition.HS) goto B9;
        if (x8 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private static List<FixtureController> GetAvailableFixtures(int fixtureId)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        Mysekai.FixtureManager.GetFixtures(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        if (x0 == 0) goto B49;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B44;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B6;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B45;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B6;
        if (x20 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B25;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B67:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B18;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B29;

    B26:

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B6;
        goto B47;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        goto B48;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        goto B27;

    B41:

    B42:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B50;
        return Result();

    B44:
        UnresolvedCall();
        goto B48;

    B45:
        UnresolvedCall();
        goto B48;

    B46:
        UnresolvedCall();
        goto B48;

    B47:
        UnresolvedCall();

    B48:

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        goto B55;
        goto B54;
        goto B63;

    B54:

    B55:
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        goto B42;

    B65:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static Vector3 GetCenterPosition(ICollection<NPCAvatarPresenter> characters)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x1 != 0) goto B23;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        // cmp x9, #2
        if (ArmCondition.HS) goto B14;
        goto B17;

    B14:

    B15:
        if (ArmCondition.NE) goto B15;
        if (x11 == 0) goto B19;

    B17:

    B18:
        if (ArmCondition.NE) goto B18;

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    private static IEnumerable<int> GetCharacterIdsByGroupId(int groupId)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B8;
        if (x20 != 0) goto B12;
        goto B9;

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        TailCall(System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>);

    B13:
        UnresolvedCall();
    }

    private static int[] GetEnableTalkCounts(List<MysekaiTalkData> targetList)
    {
        // Generated implementations: 1, 12 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B28;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B29;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B26;
        _ = ApiData.MasterMysekaiGameCharacterUnitGroup.None0GameCharacterUnitIds;
        if (w8 == 0) goto B16;
        if (x21 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x21 != 0) goto B20;

    B17:
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        if (x19 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B26:
        UnresolvedCall();
        goto B30;

    B27:
        UnresolvedCall();
        goto B30;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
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
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static List<int> GetFixtureActionTalkId(ITalkCharacter character, IEnumerable<MysekaiTalkData> talkData)
    {
        // Generated implementations: 8, 1140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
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

    B17:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass65_0>(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;
        if (w8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public static IEnumerable<MasterMysekaiFixture> GetFixtureTimelineIds(int[] talkIds)
    {
        // Generated implementations: 11, 2312 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<GetFixtureTimelineIds>d__46>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private static ValueTuple<bool, int> GetPrevTalkId(ITalkCharacter character)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B17;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B17;

    B8:
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B13;
        _ = Mysekai.NPCAvatarPresenter.PrevAITalkData;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B14;
        goto B15;

    B13:

    B14:

    B15:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B16:
        CallIndirect(x8);
        if (x20 != 0) goto B8;

    B17:
        UnresolvedCall();
    }

    private static FixtureController GetRandomCharacterTalkFixture(int talkId, ITalkCharacter character, MasterMysekaiCharacterTalkCondition condition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B82;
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

    B82:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B56;
        if (x0 == 0) goto B56;
        Mysekai.FixtureManager.GetFixtures(/* … */);
        if (w8 == 0) goto B87;
        if ((w8 & (1UL << 0)) == 0) goto B88;

    B85:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B89;
        goto B56;

    B87:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B85;

    B88:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;

    B89:
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B93;
        if (w8 == 0) goto B95;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 != 0) goto B96;
        goto B56;

    B93:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 != 0) goto B96;
        goto B56;

    B95:
        _ = ApiData.MasterMysekaiCharacterTalkPreAction.IsWaitWithCommunication;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B56;

    B96:
        if (x9 == 0) goto B97;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B98;
        if (ArmCondition.NE) goto B7;

    B97:
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 != 0) goto B99;
        goto B56;

    B98:
        CallIndirect(x8);
        if (x24 == 0) goto B56;

    B99:
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x25 == 0) goto B56;
        if (x9 == 0) goto B104;

    B102:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B105;
        if (ArmCondition.NE) goto B102;

    B104:
        UnresolvedCall();
        goto B106;

    B105:

    B106:
        CallIndirect(x8);
        if (x0 == 0) goto B54;
        goto B14;

    B108:
        if (x25 == 0) goto B54;

    B14:
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x25 == 0) goto B55;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        Mysekai.MysekaiTalkUtility.CanUseFixtureCaseActionPoints(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B108;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        Mysekai.MysekaiTalkUtility.IsAvailableFixtureCaseCharacter(/* … */);
        if (w0 == 0) goto B108;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        Mysekai.MysekaiTalkUtility.IsAvailableFixtureCasePutStatus(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B108;
        if (w8 != 0) goto B112;
        UnresolvedCall();

    B112:
        if (x24 == 0) goto B108;
        if ((w8 & (1UL << 0)) == 0) goto B115;
        Mysekai.NPCAvatarPresenter.CanReachFixtureActionPoint(/* … */);
        goto B116;

    B115:
        Mysekai.NPCAvatarPresenter.CanReachNearFixture(/* … */);

    B116:
        if ((w0 & (1UL << 0)) == 0) goto B108;
        if (x19 == 0) goto B121;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B108;

    B43:
        if (x21 == 0) goto B51;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);

    B51:
        if (x20 != 0) goto B122;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B119;
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        goto B120;

    B119:

    B120:
        return Result();

    B54:
        UnresolvedCall();
        goto B57;

    B55:
        UnresolvedCall();
        goto B57;

    B56:
        UnresolvedCall();

    B121:
        UnresolvedCall();

    B57:

    B122:
        UnresolvedCall();
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;

    B78:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B44;
        goto B51;

    B80:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static FixtureController GetRandomCharacterTalkFixture(int talkId, ITalkCharacter character)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if (x0 == 0) goto B7;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (w8 == 0) goto B12;
        if (x22 != 0) goto B16;
        goto B13;

    B7:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B12:
        UnresolvedCall();
        if (x22 != 0) goto B16;

    B13:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B27;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        Mysekai.MysekaiTalkUtility.GetRandomCharacterTalkFixture(/* … */);
        goto B28;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B21:
        if (w8 == 0) goto B10;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogError(/* … */);

    B27:

    B28:
        return Result();

    B29:
        UnresolvedCall();
    }

    public static FixtureController GetTargetCharacterTalkFixture(int talkId, ITalkCharacter character)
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
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if (x0 == 0) goto B7;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (w9 == 0) goto B43;
        if (x21 == 0) goto B44;

    B42:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 != 0) goto B17;
        goto B78;

    B7:
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B43:
        UnresolvedCall();
        if (x21 != 0) goto B42;

    B44:
        if (w10 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B78;

    B17:
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B39;
        _ = ApiData.MasterMysekaiGameCharacterUnitGroup.None0GameCharacterUnitIds;
        if (x0 == 0) goto B39;
        // cmp w8, #1
        if (x19 == 0) goto B79;
        if (ArmCondition.LT) goto B27;
        goto B58;

    B14:
        UnresolvedCall();

    B56:
        CallIndirect(x8);
        Mysekai.NPCTalkReservationUtility.CanReserve(/* … */);
        if (w0 == 0) goto B78;

    B57:
        // cmp x25, x8
        if (ArmCondition.GE) goto B27;

    B58:
        if (x9 == 0) goto B62;

    B60:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B64;
        if (ArmCondition.NE) goto B60;

    B62:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w24, w0
        if (ArmCondition.EQ) goto B57;
        goto B65;

    B64:
        CallIndirect(x8);
        // cmp w24, w0
        if (ArmCondition.EQ) goto B57;

    B65:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B78;
        if (w8 == 0) goto B71;
        if ((w8 & (1UL << 0)) == 0) goto B72;

    B69:
        if (x9 != 0) goto B73;
        goto B14;

    B71:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B69;

    B72:
        UnresolvedCall();
        if (x9 == 0) goto B14;

    B73:

    B74:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B77;
        if (ArmCondition.NE) goto B74;
        goto B14;

    B77:
        goto B56;

    B78:
        goto B38;

    B79:
        if (ArmCondition.GE) goto B39;

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        Mysekai.MysekaiTalkUtility.GetTargetCharacterTalkFixture(/* … */);
        goto B38;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B31:
        if (w8 == 0) goto B10;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        if (w8 != 0) goto B81;
        UnresolvedCall();

    B81:
        CP.LogUtility.LogError(/* … */);

    B38:
        return Result();

    B39:
        UnresolvedCall();
    }

    public static FixtureController GetTargetCharacterTalkFixture(int talkId, ITalkCharacter character, MasterMysekaiCharacterTalkCondition condition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B81:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B58;
        if (x0 == 0) goto B58;
        Mysekai.FixtureManager.GetFixtures(/* … */);
        if (w8 == 0) goto B86;
        if ((w8 & (1UL << 0)) == 0) goto B87;

    B84:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B88;
        goto B58;

    B86:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B84;

    B87:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B58;

    B88:
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B92;
        if (w8 == 0) goto B94;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 != 0) goto B95;
        goto B58;

    B92:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 != 0) goto B95;
        goto B58;

    B94:
        _ = ApiData.MasterMysekaiCharacterTalkPreAction.IsWaitWithCommunication;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B58;

    B95:
        if (x9 == 0) goto B96;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B97;
        if (ArmCondition.NE) goto B7;

    B96:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 != 0) goto B98;
        goto B58;

    B97:
        CallIndirect(x8);
        if (x23 == 0) goto B58;

    B98:
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x24 == 0) goto B58;
        if (x9 == 0) goto B103;

    B101:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B104;
        if (ArmCondition.NE) goto B101;

    B103:
        UnresolvedCall();
        goto B105;

    B104:

    B105:
        CallIndirect(x8);
        if (x0 == 0) goto B55;
        goto B14;

    B107:
        Mysekai.NPCAvatarPresenter.CanReachFixtureActionPoint(/* … */);

    B108:
        if ((w0 & (1UL << 0)) != 0) goto B118;

    B109:
        if (x24 == 0) goto B55;

    B14:
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B116;
        if (x24 == 0) goto B56;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        Mysekai.MysekaiTalkUtility.CanUseFixtureCaseActionPoints(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B109;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        Mysekai.MysekaiTalkUtility.IsAvailableFixtureCaseCharacter(/* … */);
        if (w0 == 0) goto B109;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        Mysekai.MysekaiTalkUtility.IsAvailableFixtureCasePutStatus(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B109;
        if (w8 != 0) goto B113;
        UnresolvedCall();

    B113:
        if (x23 == 0) goto B109;
        if ((w22 & (1UL << 0)) != 0) goto B107;
        Mysekai.NPCAvatarPresenter.CanReachNearFixture(/* … */);
        goto B108;

    B116:
        if (x20 == 0) goto B51;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);

    B51:
        if (x19 != 0) goto B60;
        return Result();

    B118:
        if (x20 != 0) goto B44;
        goto B51;

    B55:
        UnresolvedCall();
        goto B57;

    B56:
        UnresolvedCall();

    B57:

    B58:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;

    B76:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B44;
        goto B51;

    B78:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static FixtureController GetTargetNoTalkFixture(MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction noTalkActionData, ITalkCharacter character)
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
        if (x20 == 0) goto B67;
        if (x19 == 0) goto B67;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.NE) goto B17;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B67;
        Mysekai.FixtureManager.GetAllFixture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x9 == 0) goto B88;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B89;
        if (ArmCondition.NE) goto B13;

    B88:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B90;
        goto B67;

    B16:
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.EQ) goto B9;

    B17:
        goto B62;

    B89:
        CallIndirect(x8);
        if (x21 == 0) goto B67;

    B90:
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x22 == 0) goto B67;
        if (x9 == 0) goto B95;

    B93:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B96;
        if (ArmCondition.NE) goto B93;

    B95:
        UnresolvedCall();
        goto B97;

    B96:

    B97:
        CallIndirect(x8);
        if (x0 == 0) goto B63;
        goto B22;

    B98:
        Mysekai.NPCAvatarPresenter.CanReachNearFixture(/* … */);

    B99:
        if ((w0 & (1UL << 0)) != 0) goto B51;

    B100:
        if (x23 == 0) goto B63;

    B22:
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        if (x23 == 0) goto B64;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);
        if (x0 == 0) goto B65;
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w0, w8
        if (ArmCondition.NE) goto B100;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        Mysekai.MysekaiTalkUtility.CanUseFixtureCaseActionPointsCaseTimelineGroupId(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B100;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        Mysekai.MysekaiTalkUtility.IsAvailableFixtureCaseCharacter(/* … */);
        if (w0 == 0) goto B100;
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        Mysekai.MysekaiTalkUtility.IsAvailableFixtureCasePutStatus(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B100;
        if (w8 != 0) goto B104;
        UnresolvedCall();

    B104:
        if (x21 == 0) goto B100;
        if (w8 == 0) goto B98;
        Mysekai.NPCAvatarPresenter.CanReachFixtureActionPoint(/* … */);
        goto B99;

    B53:
        if (x20 == 0) goto B61;

    B54:
        if (x9 == 0) goto B58;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B56;

    B58:
        UnresolvedCall();
        goto B60;

    B59:

    B60:
        CallIndirect(x8);

    B61:
        if (x19 != 0) goto B68;

    B62:
        return Result();

    B51:
        if (x20 != 0) goto B54;
        goto B61;

    B63:
        UnresolvedCall();
        goto B66;

    B64:
        UnresolvedCall();
        goto B66;

    B65:
        UnresolvedCall();

    B66:

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();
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

    B109:
        // cmp w1, #1
        if (ArmCondition.NE) goto B112;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B54;
        goto B61;

    B112:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<int> GetUnReadFixtureActionTalkId(ITalkCharacter character)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(Sekai.Mysekai.MysekaiTalkUtility.GetFixtureActionTalkId);

    B12:
        UnresolvedCall();
    }

    private static bool IsAvailableFixtureCaseCharacter(ITalkCharacter character, FixtureController fixture)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B77:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass19_0>(/* … */);
        if (x21 == 0) goto B90;
        UnresolvedCall();
        if (x19 == 0) goto B90;
        _ = Mysekai.FixtureController.NPCOnlyTalkUsingFlag;
        if ((w0 & (1UL << 0)) != 0) goto B47;
        Mysekai.FixtureController.IsAnyActionSlotUsing(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B47:
        return Result();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B90;
        if (x1 != 0) goto B82;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B82:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B90;
        if (x9 == 0) goto B83;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B84;
        if (ArmCondition.NE) goto B12;

    B83:
        UnresolvedCall();
        goto B85;

    B84:

    B85:
        CallIndirect(x9);

    B18:
        if (x21 == 0) goto B48;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B71;
        if (x22 == 0) goto B49;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        // cmp x0, x8
        if (ArmCondition.EQ) goto B18;
        if (x22 == 0) goto B50;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B89;
        if (x0 == 0) goto B89;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;

    B89:
        // cmp x0, x19
        if (ArmCondition.EQ) goto B71;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B18;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B51;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        // cmp x0, x19
        if (ArmCondition.NE) goto B18;

    B71:
        if (x20 == 0) goto B46;

    B39:
        if (x9 == 0) goto B72;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B73;
        if (ArmCondition.NE) goto B41;

    B72:
        UnresolvedCall();
        goto B74;

    B73:

    B74:
        CallIndirect(x8);

    B46:
        if (x19 != 0) goto B54;
        return Result();

    B48:
        UnresolvedCall();
        goto B52;

    B49:
        UnresolvedCall();
        goto B52;

    B90:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();

    B52:

    B54:
        UnresolvedCall();
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B39;
        goto B46;

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool IsAvailableFixtureCasePutStatus(ITalkCharacter character, FixtureController fixture)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B67;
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

    B67:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass20_0>(/* … */);
        if (x22 == 0) goto B60;
        UnresolvedCall();
        if (x20 == 0) goto B60;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B11;
        goto B60;

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B60;

    B11:
        _ = Mysekai.FixtureController.LocatedSiteType;
        // cmp w21, w0
        if (ArmCondition.NE) goto B39;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B60;
        _ = Mysekai.FixtureController.LocatedSiteType;
        if (x21 == 0) goto B60;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B40;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 != 0) goto B22;
        goto B60;

    B21:
        CallIndirect(x8);
        if (x23 == 0) goto B60;

    B22:
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B40;
        _ = Mysekai.NPCAvatarPresenter.UnmovableFixtureList;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B61;
        goto B60;

    B30:
        CallIndirect(x8);
        if (x0 == 0) goto B60;

    B61:
        _ = Mysekai.FixtureController.GlobalPosition;
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        // fcmp s0, s1
        if (ArmCondition.GT) goto B39;
        if (x0 == 0) goto B60;
        Mysekai.FixtureController.GetMotionArea(/* … */);
        if (x0 == 0) goto B60;
        if ((w8 & (1UL << 0)) == 0) goto B41;

    B39:

    B40:
        return Result();

    B41:
        if (x0 == 0) goto B60;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        // tst w20, #0xff0000
        if (ArmCondition.EQ) goto B59;
        if (x0 == 0) goto B60;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        Mysekai.GridPosition.op_Addition(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B60;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B60;
        if (x21 == 0) goto B60;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B40;
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        _ = Mysekai.TileData.FixtureId;
        if (w9 != 0) goto B66;
        UnresolvedCall();

    B66:
        Mysekai.MysekaiFixtureUtility.IsBlock(/* … */);
        goto B40;

    B59:
        goto B40;

    B60:
        UnresolvedCall();
    }

    private static bool IsEnvironmentMatched(Dictionary<int, NPCAvatarPresenter> npcAvatarPresenters, int[] talkCharacterUnitIds, MysekaiTalkData talkData)
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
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

    B25:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass42_0>(/* … */);
        if (x22 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.MysekaiTalkUtility.IsMatchedEnvironmentSiteCondition(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B22;
        goto B15;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool IsExistsActionPoint(MasterMysekaiCharacterTalkCondition condition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        Mysekai.FixtureManager.GetFixturesBy(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B15;
        if (x9 == 0) goto B17;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B17:
        UnresolvedCall();
        goto B18;

    B12:
        return Result();

    B13:

    B18:
        CallIndirect(x9);
        // cmp w0, #0
        return Result();

    B15:
        UnresolvedCall();
    }

    private static bool IsFixtureAction(MysekaiTalkData talk)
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
        if (x19 == 0) goto B14;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B14;
        if (x20 == 0) goto B14;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if (x0 == 0) goto B14;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (w8 == 0) goto B16;
        if (x1 != 0) goto B19;
        goto B17;

    B16:
        UnresolvedCall();
        if (x1 != 0) goto B19;

    B17:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);

    B14:
        UnresolvedCall();
    }

    public static bool IsGeneralTalk(MysekaiTalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B57:
        if (x0 == 0) goto B45;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B45;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (x0 == 0) goto B61;
        if (x9 == 0) goto B60;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        goto B40;

    B10:

    B62:
        CallIndirect(x9);

    B12:
        if (x19 == 0) goto B41;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x20 == 0) goto B42;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B43;
        // cmp w8, #4
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B12;
        if (x21 != 0) goto B32;
        goto B39;

    B31:
        if (x21 == 0) goto B39;

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);

    B39:
        if (x20 != 0) goto B46;

    B40:
        return Result();

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B50;
        goto B50;
        goto B50;
        goto B50;

    B50:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B32;
        goto B39;

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool IsMatchIgnoreGateTalkIfEntryRecent(ITalkCharacter npc, MysekaiTalkData talkData)
    {
        // Generated implementations: 1, 32 bytes total.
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
        if (x20 == 0) goto B38;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B38;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (x0 == 0) goto B8;
        if (w9 == 0) goto B42;
        if (x20 == 0) goto B43;

    B41:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B18;
        goto B27;

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B42:
        UnresolvedCall();
        if (x20 != 0) goto B41;

    B43:
        if (w10 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B27;

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        Mysekai.FixtureManager.GetGateFixture(/* … */);
        if (x0 == 0) goto B37;
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w0, w8
        if (ArmCondition.NE) goto B27;
        if (x19 == 0) goto B38;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B36;

    B27:
        goto B37;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B29:
        if (w8 == 0) goto B11;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        CP.LogUtility.LogError(/* … */);
        goto B37;

    B35:

    B36:
        CallIndirect(x8);
        _ = ClientConfig.Mysekai.CharacterGateActionElapsedTime;
        // fcmp s8, s0

    B37:
        return Result();

    B38:
        UnresolvedCall();
    }

    private static bool IsMatchedAfterSetFixtureCondition()
    {
        return Result();
    }

    private static bool IsMatchedCharacterCondition(int characterUnitId, MysekaiTalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.MysekaiUtility.GetFirstMatchCharacterUnitId(/* … */);
        // cmp w0, w19
        return Result();

    B7:
        UnresolvedCall();
    }

    private static bool IsMatchedCharacterVisitCountCondition()
    {
        return Result();
    }

    private static bool IsMatchedCharactersAndSiteCondition(ITalkCharacter character, MysekaiTalkData talkData)
    {
        // Generated implementations: 2, 32 bytes total.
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
        if (x19 == 0) goto B34;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B34;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupId(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        if (w8 == 0) goto B17;
        if (x23 == 0) goto B18;

    B9:
        if (w8 == 0) goto B21;

    B35:
        if (x2 != 0) goto B37;
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (w8 == 0) goto B22;
        Mysekai.MysekaiTalkUtility.IsMultiPersonFurnitureTalkAndMainCharacter(/* … */);
        if (w0 != 0) goto B38;
        goto B33;

    B17:
        UnresolvedCall();
        if (x23 != 0) goto B9;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B21:
        UnresolvedCall();
        goto B35;

    B22:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.IsMultiPersonFurnitureTalkAndMainCharacter(/* … */);
        if (w0 == 0) goto B33;

    B38:
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (w9 == 0) goto B40;
        Mysekai.MysekaiTalkUtility.IsMultiPersonFurnitureTalkAnContainsCharacterUnitId(/* … */);
        if (w0 != 0) goto B27;
        goto B33;

    B40:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.IsMultiPersonFurnitureTalkAnContainsCharacterUnitId(/* … */);
        if (w0 == 0) goto B33;

    B27:
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (w8 == 0) goto B32;
        Mysekai.MysekaiTalkUtility.IsSingleTalkAndContainsCharacterUnitId(/* … */);
        if (w0 == 0) goto B33;

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        TailCall(Sekai.Mysekai.MysekaiTalkUtility.IsEnvironmentMatched);

    B32:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.IsSingleTalkAndContainsCharacterUnitId(/* … */);
        if (w0 != 0) goto B29;

    B33:
        return Result();

    B34:
        UnresolvedCall();
    }

    private static bool IsMatchedCondition(ITalkCharacter character, MysekaiTalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B59;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B59;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (x0 == 0) goto B110;
        if (x9 == 0) goto B93;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B111;
        if (ArmCondition.NE) goto B7;

    B93:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B112;

    B94:
        goto B17;

    B14:
        if (w8 == 0) goto B109;

    B15:

    B16:
        if (x22 == 0) goto B55;

    B17:
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B80;
        if (x22 == 0) goto B56;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        if (x0 == 0) goto B57;
        // cmp w8, #5
        if (ArmCondition.NE) goto B95;
        if (w8 != 0) goto B16;
        UnresolvedCall();
        goto B16;

    B95:
        // cmp w8, #1
        if (ArmCondition.LE) goto B99;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B39;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B102;
        // cmp w8, #4
        if (ArmCondition.NE) goto B58;
        if (w8 != 0) goto B15;
        UnresolvedCall();
        goto B15;

    B99:
        if (w8 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B58;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        // cmp w8, #1
        if (ArmCondition.NE) goto B108;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        // cmp w22, w8
        if (ArmCondition.NE) goto B108;
        goto B16;

    B102:
        if (w8 != 0) goto B104;
        UnresolvedCall();

    B104:
        Mysekai.MysekaiTalkUtility.IsMatchedFixtureTagCondition(/* … */);
        goto B107;

    B39:
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (w8 != 0) goto B106;
        UnresolvedCall();

    B106:
        Mysekai.MysekaiTalkUtility.IsMatchedFixtureCondition(/* … */);

    B107:
        goto B16;

    B108:
        goto B16;

    B109:
        UnresolvedCall();
        goto B15;

    B110:
        goto B89;

    B111:
        CallIndirect(x9);
        if (x0 != 0) goto B94;

    B112:

    B55:
        UnresolvedCall();
        goto B63;

    B56:
        UnresolvedCall();
        goto B63;

    B57:
        UnresolvedCall();
        goto B63;

    B58:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B63;

    B59:
        UnresolvedCall();

    B62:
        UnresolvedCall();

    B63:
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;

    B113:
        // cmp w1, #1
        if (ArmCondition.NE) goto B116;
        UnresolvedCall();
        UnresolvedCall();

    B80:
        if (x19 == 0) goto B88;
        if (x9 == 0) goto B85;

    B83:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B86;
        if (ArmCondition.NE) goto B83;

    B85:
        UnresolvedCall();
        goto B87;

    B86:

    B87:
        CallIndirect(x8);

    B88:
        if (x0 != 0) goto B115;

    B89:
        return Result();

    B115:
        UnresolvedCall();

    B116:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool IsMatchedEnvironmentSiteCondition(ITalkCharacter character, MysekaiTalkData talkData)
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x20 == 0) goto B30;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B30;
        if (x21 == 0) goto B30;
        MasterDataManager.GetMasterMysekaiSiteGroup(/* … */);
        if (x0 == 0) goto B26;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        if (x20 != 0) goto B38;
        if (w10 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B30;
        // cmp w8, #1
        if (x19 == 0) goto B27;
        if (ArmCondition.LT) goto B43;

    B40:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B24;
        goto B30;

    B23:
        CallIndirect(x8);
        if (x21 == 0) goto B30;

    B24:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B26;
        // cmp x24, x8
        if (ArmCondition.LT) goto B40;
        goto B43;

    B27:
        if (ArmCondition.GE) goto B29;

    B43:

    B26:
        return Result();

    B29:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        UnresolvedCall();
    }

    private static bool IsMatchedFixtureCondition(ITalkCharacter character, MasterMysekaiCharacterTalk masterTalk)
    {
        // Generated implementations: 2, 244 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B20;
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

    B20:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass14_0>(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();
        if (x20 == 0) goto B19;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        Mysekai.FixtureManager.GetFixtures(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B17;
        // cmp w8, w20

    B17:
        return Result();

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    private static bool IsMatchedFixtureConditionByFixtureId(ITalkCharacter character, int fixtureId, MysekaiTalkData talkData)
    {
        // Generated implementations: 2, 244 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B28;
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

    B28:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass15_0>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (x21 == 0) goto B20;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B20;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (w9 == 0) goto B24;
        if (x1 == 0) goto B25;

    B23:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 != 0) goto B13;
        goto B18;

    B24:
        UnresolvedCall();
        if (x1 != 0) goto B23;

    B25:
        if (w10 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B18;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        Mysekai.FixtureManager.GetFixtures(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B19;
        // cmp w8, w19
        goto B19;

    B18:

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    private static bool IsMatchedFixtureMotionArea(MysekaiTalkData talkData)
    {
        // Generated implementations: 2, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B29;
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

    B29:
        if (x0 == 0) goto B26;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B26;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B26;
        Mysekai.FixtureManager.GetFixtures(/* … */);
        if (w8 == 0) goto B33;
        if (x1 != 0) goto B36;
        goto B34;

    B20:
        return Result();

    B33:
        UnresolvedCall();
        if (x1 != 0) goto B36;

    B34:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B26:
        UnresolvedCall();
    }

    private static bool IsMatchedFixtureTagCondition(MasterMysekaiCharacterTalkCondition condition)
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B82;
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

    B82:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass36_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B59;
        if (x0 == 0) goto B59;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B59;
        if (x8 == 0) goto B59;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Mysekai.MysekaiUtility.GetFixtureTagIdsFromTagGroupId(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B59;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;
        Mysekai.FixtureManager.GetAllFixture(/* … */);
        if (x0 == 0) goto B59;
        if (x9 == 0) goto B80;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B80:
        UnresolvedCall();
        goto B81;

    B16:

    B81:
        CallIndirect(x9);

    B18:
        if (x22 == 0) goto B51;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if (x22 == 0) goto B53;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B54;
        _ = Mysekai.FixtureController.FixtureId;
        if (x22 == 0) goto B52;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B57;
        if (x8 == 0) goto B55;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        Mysekai.MysekaiUtility.GetFixtureTagIdsFromTagGroupId(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B18;

    B41:
        if (x23 == 0) goto B49;

    B42:
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        goto B48;

    B47:

    B48:
        CallIndirect(x8);

    B49:
        if (x22 != 0) goto B60;
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B51:
        UnresolvedCall();
        goto B58;

    B52:
        UnresolvedCall();
        goto B58;

    B53:
        UnresolvedCall();
        goto B58;

    B54:
        UnresolvedCall();
        goto B58;

    B55:
        UnresolvedCall();
        goto B58;

    B56:
        UnresolvedCall();
        goto B58;

    B57:
        UnresolvedCall();

    B58:

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;

    B75:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B42;
        goto B49;

    B78:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool IsMatchedGeneralCondition(MysekaiTalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B81:
        if (x0 == 0) goto B62;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B62;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (x0 == 0) goto B62;
        if (x9 == 0) goto B84;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B86;
        if (ArmCondition.NE) goto B7;

    B84:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B87;

    B12:
        goto B16;

    B13:
        if (w8 == 0) goto B45;

    B14:

    B15:
        if (x20 == 0) goto B88;

    B16:
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x20 == 0) goto B57;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if (x0 == 0) goto B56;
        if (w8 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B36;
        // cmp w8, #4
        if (ArmCondition.NE) goto B58;
        if (w8 != 0) goto B14;
        UnresolvedCall();
        goto B14;

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        // cmp w8, #1
        if (ArmCondition.NE) goto B85;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        // cmp w20, w8
        if (ArmCondition.NE) goto B85;
        goto B15;

    B85:
        goto B15;

    B45:
        UnresolvedCall();
        goto B14;

    B46:
        if (x20 == 0) goto B54;

    B47:
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B86:
        CallIndirect(x9);
        if (x0 != 0) goto B12;

    B87:

    B88:
        UnresolvedCall();
        goto B61;

    B52:

    B53:
        CallIndirect(x8);

    B54:
        if (x19 != 0) goto B64;
        return Result();

    B56:
        UnresolvedCall();
        goto B61;

    B57:
        UnresolvedCall();
        goto B61;

    B58:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B61;

    B60:
        UnresolvedCall();

    B61:

    B62:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;

    B89:
        // cmp w1, #1
        if (ArmCondition.NE) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B47;
        goto B54;

    B91:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool IsMatchedPhenomenaCondition(MasterMysekaiCharacterTalkCondition condition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        // cmp w19, w8
        if (ArmCondition.NE) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private static bool IsMatchedPrevTalk(int characterUnitId, MysekaiTalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B8;
        _ = Mysekai.NPCAvatarPresenter.PrevAITalkData;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B9;
        if (x19 == 0) goto B10;
        // cmp w8, w9

    B8:
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private static bool IsMatchedReadEventStoryEpisodeCondition()
    {
        return Result();
    }

    private static bool IsMatchedSingleCharacterCondition(int characterUnitId, MysekaiTalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B11;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupId(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B10;
        if (x20 == 0) goto B11;
        if (w8 == 0) goto B12;
        // cmp w8, w19
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private static bool IsMatchedSubCharacterSite(ITalkCharacter character, MysekaiTalkData talkData)
    {
        // Generated implementations: 2, 416 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B39;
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

    B39:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass67_0>(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B24;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B24;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B24;
        _ = ApiData.MasterMysekaiGameCharacterUnitGroup.None0GameCharacterUnitIds;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B18;

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B11;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B25;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (x20 == 0) goto B24;
        // cmp w8, #0
        if (ArmCondition.LE) goto B23;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B23:
        return Result();

    B24:
        UnresolvedCall();

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        goto B34;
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
        if (x21 == 0) goto B20;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool IsMultiPersonFurnitureTalkAnContainsCharacterUnitId(MasterMysekaiCharacterTalk masterTalk, int[] talkCharacterUnitIds)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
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

    B15:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass44_0>(/* … */);
        if (x22 == 0) goto B11;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetAllMysekaiTalkSomeCharacterTimeline(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x8 == 0) goto B11;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.MysekaiTalkUtility.GetCharacterIdsByGroupId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B10;

    B9:

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private static bool IsMultiPersonFurnitureTalkAndMainCharacter(ITalkCharacter character, MasterMysekaiCharacterTalk masterTalk)
    {
        // Generated implementations: 2, 248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B58;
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

    B58:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass43_0>(/* … */);
        if (x21 == 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B57;
        MasterDataManager.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B12;
        if (w8 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        MasterDataManager.GetAllMysekaiTalkSomeCharacterTimeline(/* … */);
        if (x0 == 0) goto B57;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B57;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B12:
        if (x21 == 0) goto B57;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B28;
        goto B57;

    B19:
        return Result();

    B20:
        if (x21 == 0) goto B57;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B37;
        goto B57;

    B27:
        CallIndirect(x8);
        if (x20 == 0) goto B57;

    B28:
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        UnresolvedCall();
        if (x8 == 0) goto B57;
        UnresolvedCall();
        goto B45;

    B36:
        CallIndirect(x8);
        if (x20 == 0) goto B57;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);
        UnresolvedCall();
        if (x8 == 0) goto B57;
        UnresolvedCall();

    B45:
        System.String.Format(/* … */);
        if (x8 == 0) goto B53;
        if ((w8 & (1UL << 0)) == 0) goto B54;

    B47:
        if (w8 == 0) goto B55;

    B48:
        if ((w8 & (1UL << 0)) != 0) goto B50;

    B49:
        UnresolvedCall();

    B50:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B47;

    B54:
        UnresolvedCall();
        if (w8 != 0) goto B48;

    B55:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B49;
        goto B50;

    B57:
        UnresolvedCall();
    }

    private static bool IsSamePuttingFixture(ITalkCharacter character, MysekaiTalkData talk)
    {
        // Generated implementations: 2, 244 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B29;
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

    B29:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass9_0>(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (x20 == 0) goto B20;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B20;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (w9 == 0) goto B23;
        if (x1 != 0) goto B27;
        goto B24;

    B23:
        UnresolvedCall();
        if (x1 != 0) goto B27;

    B24:
        if (w10 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B14;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B20;
        Mysekai.FixtureManager.GetFixtures(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    private static bool IsSingleTalkAndContainsCharacterUnitId(ITalkCharacter character, int[] talkCharacterUnitIds, MasterMysekaiCharacterTalk masterTalk)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass41_0>(/* … */);
        if (x22 == 0) goto B18;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetAllMysekaiTalkSomeCharacterTimeline(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;
        if (x20 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x19 == 0) goto B18;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B16;

    B13:
        goto B17;

    B14:
        goto B17;

    B15:

    B16:
        CallIndirect(x8);
        // cmp w20, w0

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    private static bool IsUseTimeline(MysekaiTalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B6;
        // cmp w8, #0

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static int[] LotteryAllGeneralTalk(ITalkCharacter character)
    {
        // Generated implementations: 5, 692 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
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

    B25:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass12_0>(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x21 != 0) goto B17;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x20 != 0) goto B23;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B24:
        UnresolvedCall();
    }

    public static int LotteryAlreadyReadTalkId(ITalkCharacter character)
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x0 == 0) goto B12;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x21 != 0) goto B15;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(Sekai.Mysekai.MysekaiTalkUtility.LotteryTalkId);

    B12:
        UnresolvedCall();
    }

    public static int LotteryGeneralTalkId(ITalkCharacter character)
    {
        // Generated implementations: 6, 1052 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B33;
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

    B33:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass10_0>(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        if (x22 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x22 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x22 != 0) goto B17;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B26;
        if (x1 == 0) goto B34;
        UnityEngine.Random.Range(/* … */);
        // cmp w0, w8
        if (ArmCondition.HS) goto B29;
        if (x8 == 0) goto B26;
        goto B22;

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        Mysekai.MysekaiTalkUtility.GetPrevTalkId(/* … */);
        // tst w0, #1

    B22:
        return Result();

    B26:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    public static MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction LotteryMasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction(ITalkCharacter character)
    {
        // Generated implementations: 1, 8 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMysekaiCharacterTalkNoTalkMysekaiFixtureActions(/* … */);
        if (w8 == 0) goto B81;
        if (x1 == 0) goto B82;

    B77:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;

    B78:
        if (x9 == 0) goto B79;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B84;
        if (ArmCondition.NE) goto B8;

    B79:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B18;
        goto B58;

    B81:
        UnresolvedCall();
        if (x1 != 0) goto B77;

    B82:
        if (w9 != 0) goto B83;
        UnresolvedCall();

    B83:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B78;

    B15:
        UnresolvedCall();

    B84:
        CallIndirect(x9);
        if (x0 == 0) goto B58;

    B18:
        goto B20;

    B19:
        if (x20 == 0) goto B58;

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if (x20 == 0) goto B60;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if (x0 == 0) goto B59;
        if (x19 == 0) goto B61;
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);
        // cmp w25, w0
        if (ArmCondition.NE) goto B19;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        Mysekai.MysekaiTalkUtility.GetTargetNoTalkFixture(/* … */);
        if (x0 == 0) goto B19;
        if (x21 != 0) goto B49;
        goto B56;

    B48:
        if (x21 == 0) goto B56;

    B49:
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        goto B55;

    B54:

    B55:
        CallIndirect(x8);

    B56:
        if (x19 != 0) goto B63;
        return Result();

    B58:
        UnresolvedCall();
        goto B62;

    B59:
        UnresolvedCall();
        goto B62;

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:

    B63:
        UnresolvedCall();
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;

    B85:
        // cmp w1, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B49;
        goto B56;

    B87:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static int LotteryMemberCount(int[] enableTalkCounts)
    {
        // Generated implementations: 2, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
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

    B25:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass71_0>(/* … */);
        if (x19 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        _ = ClientConfig.Mysekai.NPCLotteryTalk1Wight;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        if (w8 == 0) goto B22;
        _ = ClientConfig.Mysekai.NPCLotteryTalk2Wight;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B22;
        _ = ClientConfig.Mysekai.NPCLotteryTalk3Wight;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B22;
        _ = ClientConfig.Mysekai.NPCLotteryTalk4Wight;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        if (x20 != 0) goto B15;
        goto B12;

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B15;

    B12:
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Random.Range(/* … */);
        if (x19 == 0) goto B23;
        // cmp w9, #1
        if (ArmCondition.LT) goto B20;

    B18:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:

    B21:
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    public static int LotteryNotYetReadFixtureTalkId(ITalkCharacter character)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (x21 == 0) goto B28;
        goto B6;

    B5:

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.LT) goto B13;
        goto B25;

    B12:
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.GE) goto B25;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B20;
        goto B28;

    B19:
        CallIndirect(x8);
        if (x0 == 0) goto B28;

    B20:
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        _ = ApiData.MasterMysekaiCharacterTalk.IsFixtureActionTalk;
        if ((w0 & (1UL << 0)) != 0) goto B23;
        _ = ApiData.MasterMysekaiCharacterTalk.IsCommonSomeCharacterTalk;
        if (w0 == 0) goto B5;

    B23:
        if (x20 == 0) goto B28;
        UnresolvedCall();
        goto B5;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        TailCall(Sekai.Mysekai.MysekaiTalkUtility.LotteryTalkId);

    B28:
        UnresolvedCall();
    }

    public static int LotteryReadTalkId(ITalkCharacter character)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(Sekai.Mysekai.MysekaiTalkUtility.LotteryTalkId);

    B12:
        UnresolvedCall();
    }

    private static MysekaiTalkData LotteryTalkByMemberCount(List<MysekaiTalkData> targetList, int memberCount)
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass68_0>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static int LotteryTalkId(ITalkCharacter character, IEnumerable<MysekaiTalkData> talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B46;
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

    B46:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass63_0>(/* … */);
        if (x19 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B50;
        if (x20 == 0) goto B12;
        goto B33;

    B6:
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w23, w0
        if (ArmCondition.GE) goto B50;

    B33:
        System.Linq.Enumerable.ElementAt<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B48;
        Mysekai.MysekaiTalkUtility.MatchesLotteryConditions(/* … */);
        if (w0 == 0) goto B6;
        goto B11;

    B48:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.MatchesLotteryConditions(/* … */);
        if (w0 == 0) goto B6;

    B11:
        UnresolvedCall();
        goto B6;

    B12:

    B36:
        System.Linq.Enumerable.ElementAt<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        Mysekai.MysekaiTalkUtility.MatchesLotteryConditions(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w23, w0
        if (ArmCondition.LT) goto B36;

    B50:
        if (x20 == 0) goto B32;
        if (w8 == 0) goto B64;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B66;
        Mysekai.MysekaiTalkUtility.GetEnableTalkCounts(/* … */);
        if (w8 == 0) goto B67;

    B53:
        if (x1 != 0) goto B57;
        if (w9 != 0) goto B56;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B57:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B32;
        // cmp x24, #0
        if (w9 == 0) goto B68;
        Mysekai.MysekaiTalkUtility.LotteryMemberCount(/* … */);
        // cmp w0, #0
        // ccmp x24, #0, #4, eq
        if (ArmCondition.NE) goto B69;

    B60:
        _ = Mysekai.NPCHFSMController.EnableFileLog;
        if (w0 == 0) goto B71;

    B61:
        if (w8 == 0) goto B77;
        if (x1 != 0) goto B81;
        goto B78;

    B64:
        if ((w8 & (1UL << 0)) != 0) goto B96;
        UnresolvedCall();
        goto B30;

    B66:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.GetEnableTalkCounts(/* … */);
        if (w8 != 0) goto B53;

    B67:
        UnresolvedCall();
        goto B53;

    B68:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.LotteryMemberCount(/* … */);
        // cmp w0, #0
        // ccmp x24, #0, #4, eq
        if (ArmCondition.EQ) goto B60;

    B69:
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        Mysekai.MysekaiTalkUtility.LotteryMemberCount(/* … */);
        _ = Mysekai.NPCHFSMController.EnableFileLog;
        if (w0 != 0) goto B61;

    B71:
        if (w22 == 0) goto B96;

    B72:
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        Mysekai.MysekaiTalkUtility.LotteryTalkByMemberCount(/* … */);
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B76;
        if (x20 == 0) goto B32;
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        Mysekai.MysekaiTalkUtility.CacheCharacterAndFixture(/* … */);
        goto B27;

    B76:
        if (x20 == 0) goto B32;

    B27:
        goto B30;

    B77:
        UnresolvedCall();
        if (x1 != 0) goto B81;

    B78:
        if (w9 != 0) goto B80;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B81:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B84;
        if (x1 != 0) goto B88;
        goto B85;

    B84:
        UnresolvedCall();
        if (x1 != 0) goto B88;

    B85:
        if (w9 != 0) goto B87;
        UnresolvedCall();

    B87:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B88:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B91;
        if (x1 != 0) goto B95;
        goto B92;

    B91:
        UnresolvedCall();
        if (x1 != 0) goto B95;

    B92:
        if (w9 != 0) goto B94;
        UnresolvedCall();

    B94:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B95:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.String.Join(/* … */);
        if (w22 != 0) goto B72;

    B96:

    B30:
        return Result();

    B32:
        UnresolvedCall();
    }

    public static int LotteryTalkId(ITalkCharacter character, int fixtureId)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        goto B5;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;

    B5:
        if (x23 == 0) goto B31;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.LT) goto B13;
        goto B33;

    B12:
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.GE) goto B33;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x23 == 0) goto B31;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if (w8 == 0) goto B24;
        Mysekai.MysekaiTalkUtility.MatchesLotteryConditions(/* … */);
        if (w0 == 0) goto B4;
        goto B25;

    B24:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.MatchesLotteryConditions(/* … */);
        if (w0 == 0) goto B4;

    B25:
        if (x21 == 0) goto B31;
        UnresolvedCall();
        goto B4;

    B33:
        if (x21 == 0) goto B31;
        if (w8 == 0) goto B29;
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B29;
        goto B30;

    B29:

    B30:
        return Result();

    B31:
        UnresolvedCall();
    }

    internal static bool MatchesLotteryConditions(ITalkCharacter character, int fixtureId, MysekaiTalkData talk)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B35;
        if (x9 == 0) goto B36;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B5;

    B36:
        UnresolvedCall();
        CallIndirect(x8);
        if (w9 == 0) goto B39;

    B37:
        Mysekai.MysekaiTalkUtility.IsMatchedPrevTalk(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B34;

    B38:
        CallIndirect(x8);
        if (w9 != 0) goto B37;

    B39:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.IsMatchedPrevTalk(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;

    B13:
        if (w8 == 0) goto B16;
        Mysekai.MysekaiTalkUtility.IsMatchedFixtureConditionByFixtureId(/* … */);
        if (w0 != 0) goto B17;
        goto B34;

    B16:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.IsMatchedFixtureConditionByFixtureId(/* … */);
        if (w0 == 0) goto B34;

    B17:
        if (w8 == 0) goto B20;
        Mysekai.MysekaiTalkUtility.CanPlayableFixtureCondition(/* … */);
        if (w0 != 0) goto B21;
        goto B34;

    B20:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.CanPlayableFixtureCondition(/* … */);
        if (w0 == 0) goto B34;

    B21:
        if (w8 == 0) goto B24;
        Mysekai.MysekaiTalkUtility.IsSamePuttingFixture(/* … */);
        if (w0 != 0) goto B25;
        goto B34;

    B24:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.IsSamePuttingFixture(/* … */);
        if (w0 == 0) goto B34;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        Mysekai.MysekaiTalkUtility.IsMatchedFixtureMotionArea(/* … */);
        if (w0 == 0) goto B34;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        Mysekai.MysekaiTalkUtility.IsMatchedCharactersAndSiteCondition(/* … */);
        if (w0 == 0) goto B34;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        TailCall(Sekai.Mysekai.MysekaiTalkUtility.IsMatchedCondition);

    B34:
        return Result();

    B35:
        UnresolvedCall();
    }

    private static bool MatchesLotteryConditions(ITalkCharacter character, MysekaiTalkData talk)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B51;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (w8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B11:
        if (x19 != 0) goto B15;
        goto B51;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B14:
        UnresolvedCall();
        if (x19 == 0) goto B51;

    B15:
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B51;
        if (w8 == 0) goto B19;
        Mysekai.MysekaiUtility.GetFirstMatchCharacterUnitId(/* … */);
        // cmp w0, w21
        if (ArmCondition.EQ) goto B20;
        goto B50;

    B19:
        UnresolvedCall();
        Mysekai.MysekaiUtility.GetFirstMatchCharacterUnitId(/* … */);
        // cmp w0, w21
        if (ArmCondition.NE) goto B50;

    B20:
        if (x9 == 0) goto B52;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B22;

    B52:
        UnresolvedCall();
        CallIndirect(x8);
        if (w9 == 0) goto B55;

    B53:
        Mysekai.MysekaiTalkUtility.IsMatchedPrevTalk(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        goto B50;

    B54:
        CallIndirect(x8);
        if (w9 != 0) goto B53;

    B55:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.IsMatchedPrevTalk(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B50;

    B30:
        if (w8 == 0) goto B33;
        Mysekai.MysekaiTalkUtility.IsMatchedCondition(/* … */);
        if (w0 != 0) goto B34;
        goto B50;

    B33:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.IsMatchedCondition(/* … */);
        if (w0 == 0) goto B50;

    B34:
        if (w8 == 0) goto B37;
        Mysekai.MysekaiTalkUtility.IsSamePuttingFixture(/* … */);
        if (w0 != 0) goto B38;
        goto B50;

    B37:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.IsSamePuttingFixture(/* … */);
        if (w0 == 0) goto B50;

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        Mysekai.MysekaiTalkUtility.IsMatchedFixtureMotionArea(/* … */);
        if (w0 == 0) goto B50;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        Mysekai.MysekaiTalkUtility.CanPlayableFixtureCondition(/* … */);
        if (w0 == 0) goto B50;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        Mysekai.MysekaiTalkUtility.IsMatchedEnvironmentSiteCondition(/* … */);
        if (w0 == 0) goto B50;
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        TailCall(Sekai.Mysekai.MysekaiTalkUtility.IsMatchIgnoreGateTalkIfEntryRecent);

    B50:
        return Result();

    B51:
        UnresolvedCall();
    }

    private static bool TryFindActionPointByGameCharacterUnitId(int unitIndex, MasterMysekaiCharacterTalkActionPoint masterMysekaiCharacterTalkActionPoint, IReadOnlyList<FixtureAttachPoint> actionPointList, int gameCharacterUnitId, out FixtureAttachPoint actionPoint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B93:
        UnresolvedCall();
        if (x22 == 0) goto B64;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B52;
        goto B12;

    B11:
        if (x22 == 0) goto B52;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if (x22 == 0) goto B54;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B55;
        if (x0 == 0) goto B53;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B56;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B57;
        System.String.Split(/* … */);
        if (x0 == 0) goto B59;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B58;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        System.String.CreateString(/* … */);
        System.String.op_Equality(/* … */);
        System.Int32.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x20 == 0) goto B62;
        if (x8 == 0) goto B61;
        // cmp w9, w10
        if (ArmCondition.LS) goto B60;
        // cmp w9, w8
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        if (x22 != 0) goto B40;
        goto B94;

    B39:
        if (x22 == 0) goto B94;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);

    B94:
        if (x20 != 0) goto B95;
        // cmp w19, #5
        if (ArmCondition.EQ) goto B50;
        if (w19 != 0) goto B51;

    B50:
        // cmp x8, #0

    B51:
        return Result();

    B52:
        UnresolvedCall();
        goto B63;

    B53:
        UnresolvedCall();
        goto B63;

    B54:
        UnresolvedCall();
        goto B63;

    B55:
        UnresolvedCall();
        goto B63;

    B56:
        UnresolvedCall();
        goto B63;

    B57:
        UnresolvedCall();
        goto B63;

    B58:
        UnresolvedCall();
        goto B63;

    B59:
        UnresolvedCall();
        goto B63;

    B60:
        UnresolvedCall();
        goto B63;

    B61:
        UnresolvedCall();
        goto B63;

    B62:
        UnresolvedCall();

    B63:

    B64:
        UnresolvedCall();

    B95:
        UnresolvedCall();
        goto B88;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;

    B96:

    B88:
        // cmp w1, #1
        if (ArmCondition.NE) goto B98;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B40;
        goto B94;

    B98:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool TryGenerateFixtureActionLocateData(int unitIndex, MasterMysekaiCharacterTalkActionPoint masterMysekaiCharacterTalkActionPoint, IReadOnlyList<FixtureAttachPoint> actionPointList, int gameCharacterUnitId, int actionPointId, out FixtureNpcActionLocateData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiTalkUtility.TryFindActionPointByGameCharacterUnitId(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        goto B41;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.TryFindActionPointByGameCharacterUnitId(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;

    B6:
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B48;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B48;
        System.String.Split(/* … */);
        if (x0 == 0) goto B48;
        // cmp w8, #2
        if (ArmCondition.LT) goto B13;
        System.Int32.TryParse(/* … */);
        // cmp w0, #0

    B13:
        // cmn w23, #1
        if (ArmCondition.EQ) goto B31;
        if (x21 == 0) goto B48;
        if (x9 == 0) goto B19;

    B16:

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w23, w0
        if (ArmCondition.LT) goto B22;
        goto B41;

    B21:
        CallIndirect(x8);
        // cmp w23, w0
        if (ArmCondition.GE) goto B41;

    B22:
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        // cmp x0, x8
        if (ArmCondition.EQ) goto B43;
        if (x9 != 0) goto B16;
        goto B19;

    B31:
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B35:
        if (w8 == 0) goto B46;

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        CP.LogUtility.LogError(/* … */);

    B41:

    B42:
        return Result();

    B43:
        goto B42;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B48:
        UnresolvedCall();
    }

    private static bool TryGenerateFixtureActionLocateData(int unitIndex, MasterMysekaiCharacterTalkActionPoint masterMysekaiCharacterTalkActionPoint, int gameCharacterUnitIdActionPoint, int gameCharacterUnitId, FixtureController targetFixture, out FixtureNpcActionLocateData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B7;
        if (x24 == 0) goto B8;
        _ = Mysekai.FixtureController.ActionPoints;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.Mysekai.MysekaiTalkUtility.TryGenerateFixtureActionLocateData);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool TryGenerateFixturePlayerActionLocateData(List<MasterMysekaiFixturePlayerTimeline> masterTimeline, FixtureAttachPoint component, int index, out FixturePlayerActionLocateData data)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkUtility.<>c__DisplayClass49_0>(/* … */);
        if (x23 == 0) goto B10;
        if (w8 == 0) goto B6;
        Mysekai.MysekaiTalkUtility.TryParseActionPointNameToActionPointIdAndSlotId(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.TryParseActionPointNameToActionPointIdAndSlotId(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public static bool TryParseActionPointNameToActionPointIdAndSlotId(FixtureAttachPoint component, out int actionPointId, out int slotId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B14;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B14;
        System.String.Split(/* … */);
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B15;
        System.Int32.TryParse(/* … */);
        // cmp w0, #0
        // cmn w8, #1
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #2
        if (ArmCondition.LT) goto B12;
        System.Int32.TryParse(/* … */);
        // cmp w0, #0

    B12:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public static bool TryParseActionPointNameToSlotId(FixtureAttachPoint component, out int slotId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B12;

    B4:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B6:
        if (w8 == 0) goto B22;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B12:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B24;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B24;
        System.String.Split(/* … */);
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B23;
        // cmp w8, #2
        if (ArmCondition.LT) goto B19;
        System.Int32.TryParse(/* … */);
        // cmp w0, #0

    B19:
        return Result();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B22:
        UnresolvedCall();
        goto B7;

    B23:
        return Result();

    B24:
        UnresolvedCall();
    }

    private static bool WithoutPrevSelectedFixture(ITalkCharacter character, MysekaiTalkData talk)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B42;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B42;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B13;
        goto B42;

    B12:
        CallIndirect(x8);
        if (x21 == 0) goto B42;

    B13:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B42;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B42;
        if (x20 == 0) goto B42;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if (x0 == 0) goto B21;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (w9 == 0) goto B45;
        if (x1 != 0) goto B49;
        goto B46;

    B21:
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B42;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B45:
        UnresolvedCall();
        if (x1 != 0) goto B49;

    B46:
        if (w10 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B49:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B34;
        if (w8 == 0) goto B34;
        // cmp w9, w8
        return Result();

    B34:
        return Result();

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B36:
        if (w8 == 0) goto B25;

    B37:
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B42:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 7.
}
