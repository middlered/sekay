// Sekai.Mysekai.NPCAvatarAITalkDataFactory
namespace Sekai.Mysekai;

class NPCAvatarAITalkDataFactory
{
    public static NPCAvatarAITalkData CreateAITalkData(INPCAvatarAIModel aiModel, ITalkCharacter character, int fixtureCommonActionWeight)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B38;

    B37:
        Mysekai.MysekaiTalkUtility.LotteryNotYetReadFixtureTalkId(/* … */);
        if (w0 != 0) goto B44;
        goto B39;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B38:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.LotteryNotYetReadFixtureTalkId(/* … */);
        if (w0 != 0) goto B44;

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        // cmp w8, #1
        if (ArmCondition.NE) goto B42;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B35;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B26;
        goto B35;

    B42:
        if (w8 == 0) goto B47;
        Mysekai.MysekaiTalkUtility.LotteryReadTalkId(/* … */);
        if (w0 == 0) goto B16;

    B44:
        if (w8 != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        Mysekai.MysekaiTalkUtility.GetRandomCharacterTalkFixture(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId);

    B47:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.LotteryReadTalkId(/* … */);
        if (w0 != 0) goto B44;

    B16:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        Mysekai.MysekaiTalkUtility.LotteryGeneralTalkId(/* … */);
        if (w8 != 0) goto B46;
        goto B45;

    B25:
        CallIndirect(x8);
        if (x21 == 0) goto B35;

    B26:
        MasterDataManager.GetMasterMysekaiTutorialCharacterTalk(/* … */);
        if (x19 == 0) goto B35;
        if (x9 == 0) goto B50;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B29;

    B50:
        UnresolvedCall();
        CallIndirect(x8);
        Mysekai.NPCAvatarAITalkDataFactory.GetNearOtherCharacterPosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;

    B51:
        goto B54;

    B52:
        CallIndirect(x8);
        Mysekai.NPCAvatarAITalkDataFactory.GetNearOtherCharacterPosition(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;

    B53:
        Mysekai.NPCAvatarAITalkDataFactory.GetRandomPosition(/* … */);

    B54:
        TailCall(Sekai.Mysekai.NPCAvatarAITalkData.CreateTutorialFreeWalkData);

    B35:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateAITalkDataByTalkId(INPCAvatarAIModel aiModel, int talkId, ITalkCharacter character, FixtureController targetFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.NPCAvatarAITalkDataFactory.TryCreateFixtureActionSomeCharacterTalkData(/* … */);
        if (w0 == 0) goto B14;
        return Result();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B8:
        if (w8 == 0) goto B24;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        goto B21;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B19;
        _ = ApiData.MasterMysekaiCharacterTalkPreAction.IsWaitWithCommunication;
        if (w0 == 0) goto B19;
        Mysekai.NPCAvatarAITalkDataFactory.TryCreateWaitingWithCommunicationTalkData(/* … */);
        if (w0 == 0) goto B19;
        return Result();

    B19:
        Mysekai.NPCAvatarAITalkDataFactory.TryCreateFixtureActionTalkData(/* … */);
        if (w0 == 0) goto B21;
        return Result();

    B21:
        Mysekai.NPCAvatarAITalkDataFactory.LotteryAndCreateGeneralTalkData(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B26:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateAfterEditTalkData(ITalkCharacter character, Vector3 characterPosition)
    {
        TailCall(Sekai.Mysekai.NPCAvatarAITalkData.CreateAfterEditTalkData);
    }

    public static ValueTuple<bool, NPCAvatarAITalkData> CreateCommonFixtureActionAITalkData(INPCAvatarAIModel aiModel, ITalkCharacter character)
    {
        // Generated implementations: 2, 480 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B38;
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();

    B61:
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (x20 == 0) goto B55;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B16;

    B19:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.MysekaiTalkUtility.LotteryGeneralTalkId(/* … */);
        goto B17;

    B15:

    B16:
        CallIndirect(x8);

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if (x0 == 0) goto B38;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        Mysekai.MysekaiTalkUtility.GetTargetCharacterTalkFixture(/* … */);
        if (x23 == 0) goto B55;
        UnresolvedCall();
        if (x8 == 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 != 0) goto B30;
        goto B55;

    B29:
        CallIndirect(x8);
        if (x24 == 0) goto B55;

    B30:
        MasterDataManager.GetMysekaiCharacterTalkFixtureCommonByCharacterUnitId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B55;
        if (x20 == 0) goto B55;
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B41;

    B38:

    B39:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B40:

    B41:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 != 0) goto B63;
        goto B55;

    B47:
        CallIndirect(x8);
        if (x23 == 0) goto B55;

    B63:
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B55;
        _ = Mysekai.NPCAvatarPresenter.Position;
        Mysekai.NPCAvatarAITalkDataFactory.GetTargetPosition(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B55;
        // cmp w10, w9
        if (ArmCondition.LO) goto B56;
        // cmp x8, x1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        // cmp w10, w9
        if (ArmCondition.LO) goto B56;
        // cmp x8, x1
        if (ArmCondition.NE) goto B56;
        Mysekai.NPCAvatarAITalkData.CreateCharacterFixtureCommonTalkData(/* … */);
        goto B39;

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateEntrySiteTalkData(ITalkCharacter talkCharacter)
    {
        TailCall(Sekai.Mysekai.NPCAvatarAITalkData.CreateEntrySiteTalkData);
    }

    public static NPCAvatarAITalkData CreateFixtureAITalkData(INPCAvatarAIModel aiModel, FixtureController targetFixture, MasterMysekaiCharacterTalk masterTalk, MasterMysekaiCharacterTalkPreAction masterPreAction, ITalkCharacter character, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList, bool isImmediatelyPlayTimeline)
    {
        // Generated implementations: 3, 300 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x27 == 0) goto B45;
        UnresolvedCall();
        if (x21 == 0) goto B45;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMysekaiFixtureTimelinesByGroupId(/* … */);
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B45;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B45;
        if (x9 == 0) goto B50;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B9;

    B50:
        UnresolvedCall();
        CallIndirect(x9);
        if (w0 == 0) goto B20;

    B51:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x26 == 0) goto B45;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        if (x28 != 0) goto B65;
        goto B45;

    B52:
        CallIndirect(x9);
        if (w0 != 0) goto B51;

    B20:
        Mysekai.NPCAvatarAITalkDataFactory.CreateGeneralTalkData(/* … */);
        goto B44;

    B21:
        CallIndirect(x8);
        if (x28 == 0) goto B45;

    B65:
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B45;
        _ = Mysekai.NPCAvatarPresenter.Position;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.GetTargetPosition(/* … */);
        if (x19 == 0) goto B45;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B45;
        if (w8 == 0) goto B29;
        if (x22 != 0) goto B33;
        goto B57;

    B29:
        UnresolvedCall();
        if (x22 != 0) goto B33;

    B57:
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        if (x1 != 0) goto B63;
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B63:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B45;
        // cmp w8, #2
        if (x5 == 0) goto B43;
        // cmp w10, w9
        if (ArmCondition.LO) goto B46;
        // cmp x8, x1
        if (ArmCondition.NE) goto B46;

    B43:
        Mysekai.NPCAvatarAITalkData.CreateCharacterTalkData(/* … */);

    B44:
        return Result();

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateGeneralTalkData(INPCAvatarAIModel aiModel, MasterMysekaiCharacterTalk masterTalk, ITalkCharacter character)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B20;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B22;

    B8:

    B22:
        CallIndirect(x8);
        Mysekai.NPCAvatarAITalkDataFactory.GetNearOtherCharacterPosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        goto B12;

    B24:
        Mysekai.NPCAvatarAITalkDataFactory.GetRandomPosition(/* … */);

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B20;
        // cmp w10, w9
        if (ArmCondition.LO) goto B21;
        // cmp x8, x1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        // cmp w10, w9
        if (ArmCondition.LO) goto B21;
        // cmp x8, x1
        if (ArmCondition.NE) goto B21;
        TailCall(Sekai.Mysekai.NPCAvatarAITalkData.CreateCharacterGeneralTalkData);

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateGreetingTalkData(ITalkCharacter talkCharacter)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        Mysekai.MysekaiTalkUtility.LotteryGeneralTalkId(/* … */);
        if (w0 == 0) goto B10;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B11;
        // cmp x8, x1
        if (ArmCondition.NE) goto B11;

    B7:
        TailCall(Sekai.Mysekai.NPCAvatarAITalkData.CreateGreetingTalkData);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.LotteryGeneralTalkId(/* … */);
        if (w0 != 0) goto B3;

    B10:
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateHighPriorityTalkData(INPCAvatarAIModel aiModel, NPCAvatarPresenter mainCharacter, MasterMysekaiCharacterTalk highPriorityTalk, FixtureController targetFixture)
    {
        // Generated implementations: 2, 72 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B31;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B31;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B10;
        if (w24 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMysekaiFixtureTimelinesByGroupId(/* … */);
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B11;
        goto B31;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;

    B11:
        MasterDataManager.GetMysekaiGameCharacterUnitGroup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B31;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        if (x26 != 0) goto B41;
        goto B31;

    B18:
        CallIndirect(x8);
        if (x26 == 0) goto B31;

    B41:
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B31;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (x25 == 0) goto B31;
        if (w8 == 0) goto B36;
        Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(/* … */);
        if (x0 == 0) goto B37;

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.GetTargetPosition(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;

    B28:
        goto B39;

    B36:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(/* … */);
        if (x0 != 0) goto B34;

    B37:
        Mysekai.NPCAvatarAITalkDataFactory.GetTargetPosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;

    B38:
        Mysekai.NPCAvatarAITalkData.CreateHighPriorityTalkData(/* … */);

    B39:
        return Result();

    B31:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateNoneTalkData(ITalkCharacter talkCharacter)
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
        if (x23 == 0) goto B108;
        UnresolvedCall();
        if (w8 == 0) goto B6;
        Mysekai.MysekaiTalkUtility.LotteryMasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction(/* … */);
        if (x0 != 0) goto B7;
        goto B107;

    B6:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.LotteryMasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction(/* … */);
        if (x0 == 0) goto B107;

    B7:
        if (w8 == 0) goto B111;
        Mysekai.MysekaiTalkUtility.GetTargetNoTalkFixture(/* … */);
        if (x0 != 0) goto B11;
        goto B107;

    B111:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.GetTargetNoTalkFixture(/* … */);
        if (x0 == 0) goto B107;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B108;
        MasterDataManager.GetMysekaiFixtureTimelinesByGroupId(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B108;
        MasterDataManager.GetMysekaiGameCharacterUnitGroups(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B106;
        if (w8 == 0) goto B115;
        Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(/* … */);
        if (x0 == 0) goto B24;

    B16:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B108;
        if (x9 == 0) goto B114;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B116;
        if (ArmCondition.NE) goto B19;

    B114:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B31;
        goto B108;

    B115:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(/* … */);
        if (x0 != 0) goto B16;

    B24:
        if (x20 == 0) goto B108;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B86;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B87;

    B116:
        CallIndirect(x9);
        if (x0 == 0) goto B108;

    B31:
        if (x0 == 0) goto B108;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B108;
        _ = UnityEngine.Transform.position;
        _ = Mysekai.Site.SiteManager.Instance;
        _ = Mysekai.FixtureController.LocatedSiteType;
        if (x24 == 0) goto B108;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B41;
        if (x9 == 0) goto B118;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B119;
        if (ArmCondition.NE) goto B37;

    B118:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B47;
        goto B108;

    B41:
        _ = Mysekai.FixtureController.FixtureId;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B99;
        if ((w8 & (1UL << 0)) != 0) goto B100;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B101;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B102;
        goto B103;

    B119:
        CallIndirect(x9);
        if (x0 == 0) goto B108;

    B47:
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B108;
        if (x9 == 0) goto B121;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B122;
        if (ArmCondition.NE) goto B50;

    B121:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B55;
        goto B108;

    B122:
        CallIndirect(x9);
        if (x0 == 0) goto B108;

    B55:
        if (x0 == 0) goto B108;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B108;
        _ = UnityEngine.Transform.rotation;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B108;
        MasterDataManager.GetMysekaiFixtureTimelinesByGroupId(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B108;
        // cmp w8, #1
        if (ArmCondition.LT) goto B80;
        goto B63;

    B61:
        CP.LogUtility.LogError(/* … */);

    B62:
        // cmp w22, w8
        if (ArmCondition.GE) goto B80;

    B63:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x26 == 0) goto B108;
        if (x0 == 0) goto B108;
        MasterDataManager.GetMysekaiCharacterTalkActionPoint(/* … */);
        if (x0 == 0) goto B69;
        Mysekai.FixtureController.IsPlayableActionPoints(/* … */);
        if (w0 == 0) goto B62;
        if (x24 == 0) goto B108;
        UnresolvedCall();
        goto B62;

    B69:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B74;
        if ((w8 & (1UL << 0)) != 0) goto B75;

    B71:
        UnresolvedCall();
        if (w8 != 0) goto B76;

    B72:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B77;
        goto B78;

    B74:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B71;

    B75:
        if (w8 == 0) goto B72;

    B76:
        if ((w8 & (1UL << 0)) != 0) goto B78;

    B77:
        UnresolvedCall();

    B78:
        if (w8 != 0) goto B61;
        UnresolvedCall();
        goto B61;

    B80:
        if (x24 == 0) goto B108;
        if (w8 == 0) goto B106;
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        if (x4 == 0) goto B85;
        // cmp w10, w9
        if (ArmCondition.LO) goto B109;
        // cmp x8, x1
        if (ArmCondition.NE) goto B109;

    B85:
        Mysekai.NPCAvatarAITalkData.CreateNoneTalkData(/* … */);
        goto B107;

    B86:

    B87:
        CallIndirect(x8);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B92;
        if ((w8 & (1UL << 0)) != 0) goto B93;

    B89:
        UnresolvedCall();
        if (w8 != 0) goto B94;

    B90:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B95;
        goto B96;

    B92:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B89;

    B93:
        if (w8 == 0) goto B90;

    B94:
        if ((w8 & (1UL << 0)) != 0) goto B96;

    B95:
        UnresolvedCall();

    B96:
        if (w8 != 0) goto B98;
        UnresolvedCall();

    B98:
        CP.LogUtility.LogError(/* … */);
        goto B106;

    B99:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B100:
        if (w8 == 0) goto B44;

    B101:
        if ((w8 & (1UL << 0)) != 0) goto B103;

    B102:
        UnresolvedCall();

    B103:
        if (w8 != 0) goto B105;
        UnresolvedCall();

    B105:
        CP.LogUtility.LogError(/* … */);

    B106:

    B107:
        return Result();

    B108:
        UnresolvedCall();

    B109:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateNoneTalkData(ITalkCharacter talkCharacter, MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction actionData)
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
        if (x23 == 0) goto B84;
        UnresolvedCall();
        if (w8 == 0) goto B20;
        Mysekai.MysekaiTalkUtility.GetTargetNoTalkFixture(/* … */);
        if (x0 == 0) goto B21;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B84;
        if (x0 == 0) goto B84;
        MasterDataManager.GetMysekaiFixtureTimelinesByGroupId(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B84;
        MasterDataManager.GetMysekaiGameCharacterUnitGroups(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B66;
        if (w8 != 0) goto B87;
        UnresolvedCall();

    B87:
        Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B84;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B84;
        if (x9 == 0) goto B89;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B92;
        if (ArmCondition.NE) goto B16;

    B89:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B40;
        goto B84;

    B20:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.GetTargetNoTalkFixture(/* … */);
        if (x0 != 0) goto B5;

    B21:
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B26:
        if (x20 == 0) goto B84;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B53;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B33:
        if (w8 == 0) goto B24;

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        goto B65;

    B92:
        CallIndirect(x9);
        if (x0 == 0) goto B84;

    B40:
        if (x0 == 0) goto B84;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Transform.position;
        _ = Mysekai.Site.SiteManager.Instance;
        _ = Mysekai.FixtureController.LocatedSiteType;
        if (x24 == 0) goto B84;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B50;
        if (x9 == 0) goto B94;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B95;
        if (ArmCondition.NE) goto B46;

    B94:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B69;
        goto B84;

    B50:
        _ = Mysekai.FixtureController.FixtureId;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B54;
        goto B58;

    B52:

    B53:
        CallIndirect(x8);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B58;

    B54:
        if ((w8 & (1UL << 0)) != 0) goto B59;

    B55:
        UnresolvedCall();
        if (w8 != 0) goto B60;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B61;
        goto B62;

    B58:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B55;

    B59:
        if (w8 == 0) goto B56;

    B60:
        if ((w8 & (1UL << 0)) != 0) goto B62;

    B61:
        UnresolvedCall();

    B62:
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:

    B65:
        CP.LogUtility.LogError(/* … */);

    B66:

    B67:
        return Result();

    B95:
        CallIndirect(x9);
        if (x0 == 0) goto B84;

    B69:
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B84;
        if (x9 == 0) goto B97;

    B72:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B98;
        if (ArmCondition.NE) goto B72;

    B97:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B77;
        goto B84;

    B98:
        CallIndirect(x9);
        if (x0 == 0) goto B84;

    B77:
        if (x0 == 0) goto B84;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B84;
        _ = UnityEngine.Transform.rotation;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B84;
        MasterDataManager.GetMysekaiFixtureTimelinesByGroupId(/* … */);
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        if (x4 == 0) goto B83;
        // cmp w10, w9
        if (ArmCondition.LO) goto B85;
        // cmp x8, x1
        if (ArmCondition.NE) goto B85;

    B83:
        Mysekai.NPCAvatarAITalkData.CreateNoneTalkData(/* … */);
        goto B67;

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateNoneTalkData(ITalkCharacter talkCharacter, int fixtureId)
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B30;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMysekaiCharacterTalkNoTalkMysekaiFixtureActions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B30;
        if (w20 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMysekaiCharacterTalkNoTalkMysekaiFixtureAction(/* … */);
        if (x1 == 0) goto B33;
        Mysekai.NPCAvatarAITalkDataFactory.CreateNoneTalkData(/* … */);
        goto B29;

    B33:
        if (x0 == 0) goto B30;
        if (x9 == 0) goto B34;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B34:
        UnresolvedCall();
        goto B35;

    B15:

    B35:
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B22:
        if (w8 == 0) goto B19;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CP.LogUtility.LogError(/* … */);

    B28:

    B29:
        return Result();

    B30:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateRandomWalkBackTalkData(NPCAvatarAIModel npcAvatarAIModel, ITalkCharacter talkCharacter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x9 == 0) goto B12;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B5;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        Mysekai.NPCAvatarAITalkDataFactory.GetNearOtherCharacterPosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B10:
        TailCall(Sekai.Mysekai.NPCAvatarAITalkData.CreateRandomWalkTalkData);

    B13:
        CallIndirect(x8);
        Mysekai.NPCAvatarAITalkDataFactory.GetNearOtherCharacterPosition(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B8:
        Mysekai.NPCAvatarAITalkDataFactory.GetRandomPosition(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAITalkData.CreateRandomWalkTalkData);

    B11:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateSomeCharacterFixtureTimelineAITalkData(int characterUnitId, FixtureController targetFixture, int actionPointIndex, MasterMysekaiCharacterTalk masterTalk, ITalkPreAction masterPreAction, NPCAvatarPresenter mainNpcAvatarPresenter, List<NPCAvatarPresenter> npcAvatarPresenters, MasterMysekaiCharacterTalkSomeCharacterTalk talk, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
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
        if (x22 == 0) goto B49;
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMysekaiFixtureTimelinesByGroupId(/* … */);
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x23 == 0) goto B49;
        _ = Mysekai.FixtureController.LocatedSiteType;
        if (x19 == 0) goto B49;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B49;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (x21 == 0) goto B49;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B44;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B49;
        if (x0 == 0) goto B83;
        _ = Mysekai.FixtureController.IsDisposed;
        if ((w0 & (1UL << 0)) == 0) goto B88;

    B83:
        goto B28;

    B22:
        _ = Mysekai.FixtureController.LocatedSiteType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B86;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B37:
        if (w8 == 0) goto B25;

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B57:
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        CP.LogUtility.LogError(/* … */);
        goto B44;

    B86:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B57;
        goto B40;

    B88:

    B28:
        Mysekai.NPCAvatarAITalkDataFactory.GetTargetPosition(/* … */);
        if ((w28 & (1UL << 0)) == 0) goto B21;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B49;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B46;
        goto B49;

    B21:
        goto B44;

    B45:
        CallIndirect(x8);
        if (x0 == 0) goto B49;

    B46:
        if (x0 == 0) goto B49;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Transform.rotation;
        Mysekai.NPCAvatarAITalkData.CreateSomeCharacterFixtureActionTalkData(/* … */);

    B44:
        return Result();

    B49:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateTutorialFreeWalkTalkData(NPCAvatarAIModel npcAvatarAIModel, ITalkCharacter talkCharacter, MasterMysekaiTutorialTalk tutorialTalk)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (x9 == 0) goto B12;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B5;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        Mysekai.NPCAvatarAITalkDataFactory.GetNearOtherCharacterPosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B10:
        TailCall(Sekai.Mysekai.NPCAvatarAITalkData.CreateTutorialFreeWalkData);

    B13:
        CallIndirect(x8);
        Mysekai.NPCAvatarAITalkDataFactory.GetNearOtherCharacterPosition(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B8:
        Mysekai.NPCAvatarAITalkDataFactory.GetRandomPosition(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAITalkData.CreateTutorialFreeWalkData);

    B11:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateTutorialWaitingTalkData(ITalkCharacter character, int tutorialTalkId, NPCActionStateType nextType = (NPCActionStateType)0, Action onOverwriteTalk, bool restoreRotate = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterMysekaiTutorialCharacterTalk(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B13;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 != 0) goto B16;
        goto B13;

    B10:
        CallIndirect(x8);
        if (x24 == 0) goto B13;

    B16:
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B13;
        _ = Mysekai.NPCAvatarPresenter.Position;
        TailCall(Sekai.Mysekai.NPCAvatarAITalkData.CreateTutorialWaitingTalkData);

    B13:
        UnresolvedCall();
    }

    public static Vector3 DecideGeneralTalkDestination(INPCAvatarAIModel aiModel, ITalkCharacter character)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        Mysekai.NPCAvatarAITalkDataFactory.GetNearOtherCharacterPosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return Result();

    B9:
        CallIndirect(x8);
        Mysekai.NPCAvatarAITalkDataFactory.GetNearOtherCharacterPosition(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        Mysekai.NPCAvatarAITalkDataFactory.GetRandomPosition(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    private static List<Vector3> FilterValidNpcPositions(List<Vector3> positions, NPCAvatarPresenter[] npcs)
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

    B46:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B28;
        // cmp w8, #1
        if (x20 == 0) goto B26;
        if (ArmCondition.LT) goto B39;
        goto B50;

    B24:
        if (x0 == 0) goto B28;
        UnresolvedCall();

    B49:
        // cmp w22, w8
        if (ArmCondition.GE) goto B39;

    B50:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        goto B10;

    B12:
        if (w8 == 0) goto B23;

    B52:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B49;

    B53:
        // cmp w26, w8
        if (ArmCondition.GE) goto B24;

    B10:
        if (x24 == 0) goto B28;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B49;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B60;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B58;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B53;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        goto B12;

    B60:
        if ((w8 & (1UL << 0)) == 0) goto B57;
        goto B58;

    B23:
        UnresolvedCall();
        goto B52;

    B26:
        if (ArmCondition.GE) goto B62;

    B39:
        return Result();

    B28:
        UnresolvedCall();

    B62:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    private static ValueTuple<bool, Vector3> GetLittleFarPosition(Vector3 position, FixtureController targetFixture, int searchRange = 2)
    {
        // Generated implementations: 1, 224 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B124;
        if (x22 == 0) goto B124;
        _ = Mysekai.FixtureController.LocatedSiteType;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B124;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B124;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B147;
        UnresolvedCall();

    B147:
        _ = Mysekai.FixtureController.BoundingBox;
        _ = Mysekai.FixtureController.BoundingBox;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B124;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B124;
        if (x9 == 0) goto B149;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B150;
        if (ArmCondition.NE) goto B12;

    B149:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B17;
        goto B124;

    B150:
        CallIndirect(x9);
        if (x0 == 0) goto B124;

    B17:
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B121;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        goto B22;

    B21:

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        // cmp w22, w8
        if (ArmCondition.GE) goto B79;
        if (w8 == 0) goto B27;
        goto B31;

    B27:
        UnresolvedCall();
        goto B31;

    B151:
        if (w8 == 0) goto B152;

    B28:

    B29:
        Mysekai.MysekaiUtility.DrawRay(/* … */);

    B30:

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        // cmp w26, w27
        if (ArmCondition.GE) goto B21;
        if (w8 == 0) goto B37;
        // cmp w22, w23
        if (ArmCondition.GE) goto B38;
        goto B44;

    B37:
        UnresolvedCall();
        // cmp w22, w23
        if (ArmCondition.LT) goto B44;

    B38:
        if (w8 == 0) goto B41;
        // cmp w22, w8
        if (ArmCondition.LE) goto B42;
        goto B44;

    B152:
        UnresolvedCall();
        goto B28;

    B41:
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.GT) goto B44;

    B42:
        if (w8 == 0) goto B47;
        // cmp w26, w8
        if (ArmCondition.GE) goto B48;

    B44:
        if (w8 == 0) goto B51;

    B45:
        // cmp w22, w28
        if (ArmCondition.LE) goto B52;
        goto B153;

    B47:
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.LT) goto B44;

    B48:
        if (w8 == 0) goto B66;
        // cmp w26, w8
        if (ArmCondition.LE) goto B155;

    B50:
        if (w8 != 0) goto B45;

    B51:
        UnresolvedCall();
        // cmp w22, w28
        if (ArmCondition.GT) goto B153;

    B52:
        if (w8 == 0) goto B55;
        // cmp w22, w8
        if (ArmCondition.GE) goto B56;
        goto B153;

    B55:
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B153;

    B56:
        if (w8 == 0) goto B59;
        // cmp w26, w8
        if (ArmCondition.LE) goto B60;
        goto B153;

    B59:
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.GT) goto B153;

    B60:
        if (w8 == 0) goto B72;
        // cmp w26, w8
        if (ArmCondition.GE) goto B156;

    B153:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B151;
        UnresolvedCall();
        goto B151;

    B66:
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.GT) goto B50;

    B155:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        goto B29;

    B72:
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.LT) goto B153;

    B156:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();

    B75:
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        Mysekai.MysekaiUtility.DrawRay(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x0 == 0) goto B124;
        UnresolvedCall();
        goto B30;

    B79:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B124;
        if (x9 == 0) goto B158;

    B82:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B85;
        if (ArmCondition.NE) goto B82;

    B158:
        UnresolvedCall();
        goto B159;

    B85:

    B159:
        CallIndirect(x9);

    B87:
        if (x22 == 0) goto B125;
        if (x9 == 0) goto B92;

    B90:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B93;
        if (ArmCondition.NE) goto B90;

    B92:
        UnresolvedCall();
        goto B94;

    B93:

    B94:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B109;
        if (x22 == 0) goto B126;
        if (x9 == 0) goto B100;

    B98:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B101;
        if (ArmCondition.NE) goto B98;

    B100:
        UnresolvedCall();
        goto B102;

    B101:

    B102:
        CallIndirect(x8);
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        _ = ClientConfig.Mysekai.CharacterFixtureMoveOffset;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B87;
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B105;
        UnresolvedCall();

    B105:
        if (w8 != 0) goto B107;
        UnresolvedCall();

    B107:
        Mysekai.MysekaiUtility.DrawRay(/* … */);
        _ = UnityEngine.AI.NavMeshHit.position;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 != 0) goto B110;
        goto B117;

    B109:
        if (x21 == 0) goto B117;

    B110:
        if (x9 == 0) goto B114;

    B112:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B115;
        if (ArmCondition.NE) goto B112;

    B114:
        UnresolvedCall();
        goto B116;

    B115:

    B116:
        CallIndirect(x8);

    B117:
        if (x20 != 0) goto B128;
        // cmp w22, #0xe
        if (ArmCondition.EQ) goto B121;
        // cmp w22, #0xd
        if (ArmCondition.EQ) goto B123;
        if (w22 != 0) goto B122;

    B121:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B122:
        return Result();

    B123:
        goto B122;

    B124:
        UnresolvedCall();

    B125:
        UnresolvedCall();
        goto B127;

    B126:
        UnresolvedCall();

    B127:

    B128:
        UnresolvedCall();
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;

    B141:
        // cmp w1, #1
        if (ArmCondition.NE) goto B145;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B110;
        goto B117;

    B145:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static ValueTuple<bool, Vector3> GetNearOtherCharacterPosition(INPCAvatarAIModel aiModel, Vector3 position)
    {
        // Generated implementations: 4, 460 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B33;
        goto B34;

    B33:
        UnresolvedCall();

    B34:
        if (x1 != 0) goto B37;
        if (w10 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if (x19 == 0) goto B30;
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
        if (w8 == 0) goto B39;
        if (x1 != 0) goto B41;
        goto B22;

    B39:
        UnresolvedCall();
        if (x1 != 0) goto B41;

    B22:
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B41:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.GetNonOverlappingNpcPositions(/* … */);
        if (x0 == 0) goto B28;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        goto B29;

    B28:

    B29:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B30:
        UnresolvedCall();
    }

    private static List<Vector3> GetNearbyNavigablePositions(NPCAvatarPresenter SourceCharacter, NPCAvatarPresenter TargetCharacter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 == 0) goto B41;
        if (x8 == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // tst x8, #0xfffffffe
        if (ArmCondition.EQ) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        // cmp w8, #2
        if (ArmCondition.LS) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        // tst x8, #0xfffffffc
        if (ArmCondition.EQ) goto B48;
        // cmp w8, #1
        if (ArmCondition.LT) goto B47;
        if (x19 == 0) goto B41;
        if (x22 == 0) goto B62;
        goto B28;

    B19:
        UnresolvedCall();

    B20:
        // cmp x25, x8
        if (ArmCondition.GE) goto B47;

    B28:
        _ = Mysekai.NPCAvatarPresenter.Position;
        Mysekai.NPCAvatarAITalkDataFactory.HasNPCWithinRange(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B72;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        _ = UnityEngine.AI.NavMeshHit.hit;
        if ((w0 & (1UL << 0)) == 0) goto B72;
        UnresolvedCall();
        CallConstructor<UnityEngine.AI.NavMeshPath>(/* … */);
        _ = UnityEngine.AI.NavMeshHit.position;
        UnityEngine.AI.NavMesh.CalculatePath(/* … */);
        if (w0 == 0) goto B72;
        if (x20 == 0) goto B41;
        UnresolvedCall();

    B72:
        _ = Mysekai.NPCAvatarPresenter.Position;
        Mysekai.NPCAvatarAITalkDataFactory.HasNPCWithinRange(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        _ = UnityEngine.AI.NavMeshHit.hit;
        if ((w0 & (1UL << 0)) == 0) goto B21;
        UnresolvedCall();
        CallConstructor<UnityEngine.AI.NavMeshPath>(/* … */);
        _ = UnityEngine.AI.NavMeshHit.position;
        UnityEngine.AI.NavMesh.CalculatePath(/* … */);
        if (w0 == 0) goto B21;
        if (x20 == 0) goto B41;
        UnresolvedCall();

    B21:
        _ = Mysekai.NPCAvatarPresenter.Position;
        Mysekai.NPCAvatarAITalkDataFactory.HasNPCWithinRange(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        _ = UnityEngine.AI.NavMeshHit.hit;
        if ((w0 & (1UL << 0)) == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.AI.NavMeshPath>(/* … */);
        _ = UnityEngine.AI.NavMeshHit.position;
        UnityEngine.AI.NavMesh.CalculatePath(/* … */);
        if (w0 == 0) goto B20;
        if (x20 != 0) goto B19;

    B41:
        UnresolvedCall();

    B62:

    B75:
        _ = Mysekai.NPCAvatarPresenter.Position;
        Mysekai.NPCAvatarAITalkDataFactory.HasNPCWithinRange(/* … */);
        if (w0 == 0) goto B41;
        _ = Mysekai.NPCAvatarPresenter.Position;
        Mysekai.NPCAvatarAITalkDataFactory.HasNPCWithinRange(/* … */);
        if (w0 == 0) goto B41;
        _ = Mysekai.NPCAvatarPresenter.Position;
        Mysekai.NPCAvatarAITalkDataFactory.HasNPCWithinRange(/* … */);
        if (w0 == 0) goto B41;
        // cmp x22, x8
        if (ArmCondition.LT) goto B75;

    B47:
        return Result();

    B48:
        UnresolvedCall();
    }

    private static List<Vector3> GetNonOverlappingNpcPositions(int mainCharacterUnitId, NPCAvatarPresenter[] npcs, Vector3[] destinations)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B25;
        if (x19 == 0) goto B52;
        if (x20 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;
        goto B10;

    B9:
        // cmp x24, w8, sxtw
        if (ArmCondition.GE) goto B34;

    B10:
        // cmp w9, #1
        if (ArmCondition.LT) goto B22;
        goto B43;

    B42:
        // cmp x27, w8, sxtw
        if (ArmCondition.GE) goto B21;

    B43:
        // cmp x24, x27
        if (ArmCondition.EQ) goto B42;
        // cmp x24, w8, uxtw
        if (ArmCondition.HS) goto B39;
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        // fcmp s0, s8
        if (ArmCondition.MI) goto B9;
        goto B42;

    B21:

    B22:
        // cmp x24, w8, uxtw
        if (ArmCondition.HS) goto B39;
        Mysekai.NPCAvatarAITalkDataFactory.GetNearbyNavigablePositions(/* … */);
        if (x21 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B9;

    B25:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B27:
        if (w8 == 0) goto B37;

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B33:
        // cmp w8, #0
        if (ArmCondition.GT) goto B52;

    B34:
        TailCall(Sekai.Mysekai.NPCAvatarAITalkDataFactory.FilterValidNpcPositions);

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B39:
        UnresolvedCall();

    B52:
        UnresolvedCall();
    }

    private static Vector3 GetRandomPosition(INPCAvatarAIModel npcAvatarAIModel, ITalkCharacter talkCharacter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B37;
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
        _ = Mysekai.Site.SiteManager.Instance;
        if (x21 == 0) goto B37;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B17;
        goto B37;

    B16:
        CallIndirect(x8);
        if (x22 == 0) goto B37;

    B17:
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B37;
        if (x9 == 0) goto B39;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B39:
        UnresolvedCall();
        goto B40;

    B23:

    B40:
        CallIndirect(x9);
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
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B37;

    B35:
        TailCall(Sekai.Mysekai.MysekaiSiteModel.GetRandomNotPlacedFloorPosition);

    B36:
        CallIndirect(x8);
        if (x21 != 0) goto B35;

    B37:
        UnresolvedCall();
    }

    private static ValueTuple<bool, Vector3> GetTargetPosition(Vector3 npcPosition, MasterMysekaiCharacterTalk masterTalk, FixtureController targetFixture, int index)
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
        if (x21 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B16;
        if (w8 != 0) goto B7;
        _ = ApiData.MasterMysekaiCharacterTalkPreAction.IsWaitWithCommunication;
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B7:
        if (x19 == 0) goto B56;
        _ = Mysekai.FixtureController.ActionPoints;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B56;
        if (x9 == 0) goto B65;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B66;
        if (ArmCondition.NE) goto B12;

    B65:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B34;
        goto B56;

    B16:
        Mysekai.NPCAvatarAITalkDataFactory.GetLittleFarPosition(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B17:
        goto B47;

    B18:
        _ = Mysekai.FixtureController.FixtureId;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B23:
        Mysekai.NPCAvatarAITalkDataFactory.GetLittleFarPosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;

    B24:
        goto B45;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B26:
        if (w8 == 0) goto B21;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogError(/* … */);

    B32:
        goto B46;

    B66:
        CallIndirect(x9);
        if (x0 == 0) goto B56;

    B34:
        if (x0 == 0) goto B56;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B56;
        _ = UnityEngine.Transform.position;
        _ = Mysekai.Site.SiteManager.Instance;
        _ = Mysekai.FixtureController.LocatedSiteType;
        if (x20 == 0) goto B56;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B50;
        if (x9 == 0) goto B68;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B40;

    B68:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B56;

    B43:
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B46;

    B45:
        goto B48;

    B46:

    B47:

    B48:

    B49:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B50:
        _ = Mysekai.FixtureController.LocatedSiteType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B57;
        if ((w8 & (1UL << 0)) != 0) goto B58;

    B52:
        UnresolvedCall();
        if (w8 != 0) goto B59;

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B60;
        goto B61;

    B69:
        CallIndirect(x9);
        if (x0 != 0) goto B43;

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B52;

    B58:
        if (w8 == 0) goto B53;

    B59:
        if ((w8 & (1UL << 0)) != 0) goto B61;

    B60:
        UnresolvedCall();

    B61:
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        CP.LogUtility.LogError(/* … */);
        goto B49;
    }

    private static bool HasNPCWithinRange(Vector3 pos, float distance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B29:

    B30:
        if (w8 == 0) goto B17;

    B5:
        // fcmp s0, s8
        if (ArmCondition.MI) goto B18;

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        goto B29;

    B17:
        UnresolvedCall();
        goto B5;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return Result();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool IsActiveNpcForDestination(NPCAvatarPresenter npc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x8 == 0) goto B7;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B7;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (w9 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.get_isActiveAndEnabled);

    B11:
        UnresolvedCall();
    }

    private static bool IsNavigable(Vector3 currentPosition, Vector3 targetPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        _ = UnityEngine.AI.NavMeshHit.hit;
        if (w8 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<UnityEngine.AI.NavMeshPath>(/* … */);
        _ = UnityEngine.AI.NavMeshHit.position;
        UnityEngine.AI.NavMesh.CalculatePath(/* … */);

    B4:
        return Result();
    }

    private static NPCAvatarAITalkData LotteryAndCreateGeneralTalkData(INPCAvatarAIModel aiModel, ITalkCharacter character)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiTalkUtility.LotteryGeneralTalkId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.NPCAvatarAITalkDataFactory.CreateGeneralTalkData);

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

    private static void SetTweetByTalkId(INPCAvatarAIModel model, int talkId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B10;
        if (x19 == 0) goto B13;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B12;

    B10:
        return;

    B11:

    B12:
        TailJumpIndirect(x3);

    B13:
        UnresolvedCall();
    }

    private static bool TryCreateFixtureActionSomeCharacterTalkData(INPCAvatarAIModel aiModel, MasterMysekaiCharacterTalk masterTalk, FixtureController targetFixture, ITalkCharacter character, out NPCAvatarAITalkData result)
    {
        // Generated implementations: 4, 312 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x27 == 0) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B66;
        if (x0 == 0) goto B66;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B10;
        if (w21 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        MasterDataManager.GetMysekaiFixtureTimelinesByGroupId(/* … */);
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B11;
        goto B66;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;

    B11:
        MasterDataManager.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B16;
        if (x24 == 0) goto B36;
        if (w8 == 0) goto B21;
        if (x21 != 0) goto B25;
        goto B22;

    B16:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B21:
        UnresolvedCall();
        if (x21 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #2
        if (ArmCondition.LT) goto B36;
        if (w8 == 0) goto B71;
        Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(/* … */);
        if (x0 != 0) goto B39;
        goto B37;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B30:
        if (w8 == 0) goto B19;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        CP.LogUtility.LogError(/* … */);

    B36:

    B37:
        return Result();

    B71:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(/* … */);
        if (x0 == 0) goto B37;

    B39:
        if (w8 == 0) goto B47;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B66;
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        CallIndirect(x8);
        if (x26 != 0) goto B76;
        goto B66;

    B47:
        UnresolvedCall();
        goto B37;

    B48:
        CallIndirect(x8);
        if (x26 == 0) goto B66;

    B76:
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B66;
        _ = Mysekai.NPCAvatarPresenter.Position;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.GetTargetPosition(/* … */);
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        if (x21 != 0) goto B56;
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B56:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        if (x21 != 0) goto B62;
        if (w9 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B62:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x5 == 0) goto B65;
        // cmp w10, w9
        if (ArmCondition.LO) goto B67;
        // cmp x8, x1
        if (ArmCondition.NE) goto B67;

    B65:
        Mysekai.NPCAvatarAITalkData.CreateCharacterTalkData(/* … */);
        UnresolvedCall();
        goto B37;

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
    }

    private static bool TryCreateFixtureActionTalkData(INPCAvatarAIModel aiModel, MasterMysekaiCharacterTalk masterTalk, FixtureController targetFixture, ITalkCharacter character, out NPCAvatarAITalkData result)
    {
        // Generated implementations: 1, 192 bytes total.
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
        if (x24 == 0) goto B55;
        UnresolvedCall();
        if (x21 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B55;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B11;
        if (w22 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMysekaiFixtureTimelinesByGroupId(/* … */);
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B12;
        goto B55;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;

    B12:
        MasterDataManager.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x25 == 0) goto B26;
        if (x0 == 0) goto B55;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(/* … */);
        if (x0 == 0) goto B55;
        if (w8 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B55;
        if (x9 == 0) goto B59;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B21;

    B59:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B44;
        goto B55;

    B25:
        UnresolvedCall();
        goto B54;

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B55;
        if (x9 == 0) goto B60;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B29;

    B60:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B78;
        goto B55;

    B61:
        CallIndirect(x8);
        if (x22 == 0) goto B55;

    B44:
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B55;
        _ = Mysekai.NPCAvatarPresenter.Position;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.GetTargetPosition(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x28 == 0) goto B55;
        if (x1 == 0) goto B63;
        // cmp w11, w10
        if (ArmCondition.LO) goto B56;
        // cmp x9, x8
        if (ArmCondition.NE) goto B56;

    B63:
        UnresolvedCall();
        if (x27 == 0) goto B64;
        // cmp w10, w9
        if (ArmCondition.LO) goto B57;
        // cmp x8, x1
        if (ArmCondition.NE) goto B57;

    B64:
        Mysekai.NPCAvatarAITalkData.CreateCharacterTalkData(/* … */);
        UnresolvedCall();
        goto B54;

    B65:
        CallIndirect(x8);
        if (x22 == 0) goto B55;

    B78:
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B55;
        _ = Mysekai.NPCAvatarPresenter.Position;
        Mysekai.NPCAvatarAITalkDataFactory.GetTargetPosition(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B55;
        if (x1 == 0) goto B70;
        // cmp w11, w10
        if (ArmCondition.LO) goto B56;
        // cmp x9, x8
        if (ArmCondition.NE) goto B56;

    B70:
        UnresolvedCall();
        if (x24 == 0) goto B73;
        // cmp w10, w9
        if (ArmCondition.LO) goto B74;
        // cmp x8, x1
        if (ArmCondition.NE) goto B74;

    B73:
        Mysekai.NPCAvatarAITalkData.CreateCharacterTalkData(/* … */);
        UnresolvedCall();

    B54:
        return Result();

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();

    B74:
        UnresolvedCall();
    }

    public static bool TryCreateWaitingWithCommunicationTalkData(MasterMysekaiCharacterTalk masterTalk, FixtureController targetFixture, ITalkCharacter character, MasterMysekaiCharacterTalkPreAction masterPreAction, out NPCAvatarAITalkData result)
    {
        UnresolvedCall();
        if (x23 == 0) goto B3;
        _ = ApiData.MasterMysekaiCharacterTalkPreAction.IsWaitWithCommunication;
        if (w0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarAITalkDataFactory.TryCreateWaitingWithCommunicationTalkData);

    B3:
        return Result();
    }

    public static bool TryCreateWaitingWithCommunicationTalkData(MasterMysekaiCharacterTalk masterTalk, FixtureController targetFixture, ITalkCharacter character, out NPCAvatarAITalkData result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B80;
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

    B80:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B23;
        if (x20 == 0) goto B60;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B60;
        if (w8 == 0) goto B65;
        if (x24 != 0) goto B13;
        goto B66;

    B65:
        UnresolvedCall();
        if (x24 != 0) goto B13;

    B66:
        if (w9 != 0) goto B67;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x24 != 0) goto B19;
        if (w9 != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataFprWhileDoingTalk(/* … */);
        if (x0 == 0) goto B60;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B25;

    B23:

    B24:
        return Result();

    B25:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B60;
        if (x9 == 0) goto B73;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B74;
        if (ArmCondition.NE) goto B29;

    B73:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B34;
        goto B60;

    B74:
        CallIndirect(x9);
        if (x0 == 0) goto B60;

    B34:
        if (x0 == 0) goto B60;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B60;
        _ = UnityEngine.Transform.position;
        _ = Mysekai.Site.SiteManager.Instance;
        _ = Mysekai.FixtureController.LocatedSiteType;
        if (x26 == 0) goto B60;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B60;
        if (x9 == 0) goto B76;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B77;
        if (ArmCondition.NE) goto B40;

    B76:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B81;
        goto B60;

    B77:
        CallIndirect(x9);
        if (x0 == 0) goto B60;

    B81:
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B83;
        _ = UnityEngine.AI.NavMeshHit.position;

    B83:
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B60;
        if (x9 == 0) goto B78;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B79;
        if (ArmCondition.NE) goto B48;

    B78:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B53;
        goto B60;

    B79:
        CallIndirect(x9);
        if (x0 == 0) goto B60;

    B53:
        if (x0 == 0) goto B60;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B60;
        _ = UnityEngine.Transform.rotation;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B59;
        // cmp w10, w9
        if (ArmCondition.LO) goto B61;
        // cmp x8, x1
        if (ArmCondition.NE) goto B61;

    B59:
        Mysekai.NPCAvatarAITalkData.CreateWaitingWithCommunicationTalkData(/* … */);
        UnresolvedCall();
        goto B24;

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 9.
}
