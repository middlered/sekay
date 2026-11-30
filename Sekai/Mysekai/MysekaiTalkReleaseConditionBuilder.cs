// Sekai.Mysekai.MysekaiTalkReleaseConditionBuilder
namespace Sekai.Mysekai;

class MysekaiTalkReleaseConditionBuilder
{
    public MysekaiTalkReleaseConditionBuilder()
    {
        TailCall(System.Object..ctor);
    }

    public string CreateReleaseConditionText(MasterMysekaiCharacterTalk masterMysekaiCharacterTalk, int fixtureCount)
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
        if (x19 == 0) goto B28;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (x0 == 0) goto B14;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B15;

    B5:
        UnresolvedCall();

    B6:
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B8:
        if (w8 == 0) goto B21;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B5;

    B15:
        Mysekai.MysekaiTalkReleaseConditionBuilder.IsAllPhenomenaCondition(/* … */);
        if (w0 == 0) goto B17;
        TailCall(Sekai.Mysekai.MysekaiTalkReleaseConditionBuilder.CreateReleaseConditionTextForPhenomena);

    B17:
        Mysekai.MysekaiTalkReleaseConditionBuilder.IsAllCharacterVisitCountCondition(/* … */);
        if (w0 == 0) goto B23;
        TailCall(Sekai.Mysekai.MysekaiTalkReleaseConditionBuilder.CreateReleaseConditionTextForCharacterVisitCount);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B23:
        Mysekai.MysekaiTalkReleaseConditionBuilder.IsAllReadEventStoryEpisodeCondition(/* … */);
        if (w0 == 0) goto B25;
        TailCall(Sekai.Mysekai.MysekaiTalkReleaseConditionBuilder.CreateReleaseConditionTextForReadEventStoryEpisode);

    B25:
        Mysekai.MysekaiTalkReleaseConditionBuilder.IsAllUseFixtureCondition(/* … */);
        if (w0 == 0) goto B27;
        TailCall(Sekai.Mysekai.MysekaiTalkReleaseConditionBuilder.CreateReleaseConditionTextForUseFixture);

    B27:
        UnresolvedCall();
        goto B6;

    B28:
        UnresolvedCall();
    }

    private string CreateReleaseConditionTextForCharacterVisitCount(MasterMysekaiCharacterTalk masterMysekaiCharacterTalk)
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
        if (x19 == 0) goto B43;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (x0 == 0) goto B6;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B7;

    B5:
        UnresolvedCall();
        goto B20;

    B6:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B5;

    B7:
        Mysekai.MysekaiTalkReleaseConditionBuilder.IsAllCharacterVisitCountCondition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B43;
        // cmp w21, #0
        if (ArmCondition.LE) goto B19;
        _ = ApiData.MasterMysekaiCharacterTalk.AppearanceCharacterUnitIds;
        Mysekai.MysekaiTalkReleaseConditionBuilder.GetCharacterNames(/* … */);
        // cmp w21, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B43;
        if (x19 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B45;

    B14:
        if (w8 == 0) goto B44;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B42;

    B18:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();

    B20:
        System.String.Format(/* … */);
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B22:
        if (w8 == 0) goto B30;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B43;
        if (x0 == 0) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B45;

    B35:
        if (w8 == 0) goto B44;
        UnresolvedCall();
        if (x19 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B45;

    B38:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B44;
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:

    B42:
        WordingManager.GetFormat(/* … */);
        return Result();

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
    }

    private string CreateReleaseConditionTextForPhenomena(MasterMysekaiCharacterTalk masterMysekaiCharacterTalk)
    {
        // Generated implementations: 1, 120 bytes total.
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
        if (x19 == 0) goto B38;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (x0 == 0) goto B6;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B7;

    B5:
        UnresolvedCall();
        goto B12;

    B6:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B5;

    B7:
        Mysekai.MysekaiTalkReleaseConditionBuilder.IsAllPhenomenaCondition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B24;
        if (x21 != 0) goto B28;
        goto B25;

    B11:
        UnresolvedCall();

    B12:
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B14:
        if (w8 == 0) goto B22;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B24:
        UnresolvedCall();
        if (x21 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        WordingManager.Get(/* … */);
        System.String.Join(/* … */);
        _ = ApiData.MasterMysekaiCharacterTalk.AppearanceCharacterUnitIds;
        Mysekai.MysekaiTalkReleaseConditionBuilder.GetCharacterNames(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B38;
        if (x21 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B33:
        if (w8 == 0) goto B39;
        UnresolvedCall();
        if (x19 == 0) goto B36;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B36:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B39;
        UnresolvedCall();
        TailCall(Sekai.WordingManager.GetFormat);

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

    private string CreateReleaseConditionTextForReadEventStoryEpisode(MasterMysekaiCharacterTalk masterMysekaiCharacterTalk)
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
        if (x19 == 0) goto B38;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (x0 == 0) goto B6;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B7;

    B5:
        UnresolvedCall();
        goto B26;

    B6:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B5;

    B7:
        Mysekai.MysekaiTalkReleaseConditionBuilder.IsAllReadEventStoryEpisodeCondition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterEventStoryEpisode(/* … */);
        if (x0 == 0) goto B25;
        EventUtility.GetEventNameByEventStoryEpisodeId(/* … */);
        _ = ApiData.MasterMysekaiCharacterTalk.AppearanceCharacterUnitIds;
        Mysekai.MysekaiTalkReleaseConditionBuilder.GetCharacterNames(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B38;
        if (x22 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B14:
        if (w8 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B39;
        UnresolvedCall();
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B20:
        // cmp w8, #2
        if (ArmCondition.LS) goto B39;
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        WordingManager.GetFormat(/* … */);
        return Result();

    B24:
        UnresolvedCall();
        goto B26;

    B25:
        UnresolvedCall();

    B26:
        System.String.Format(/* … */);
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B28:
        if (w8 == 0) goto B36;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

    private string CreateReleaseConditionTextForUseFixture(MasterMysekaiCharacterTalk masterMysekaiCharacterTalk, int fixtureCount)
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

    B2:
        if (x20 == 0) goto B42;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (x0 == 0) goto B6;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B7;

    B5:
        UnresolvedCall();
        goto B11;

    B6:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B5;

    B7:
        Mysekai.MysekaiTalkReleaseConditionBuilder.IsAllUseFixtureCondition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        ApiData.MasterMysekaiCharacterTalk.GetReactiveFixtureList(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B23;
        UnresolvedCall();
        goto B11;

    B10:
        UnresolvedCall();

    B11:
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B13:
        if (w8 == 0) goto B21;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B23:
        _ = ApiData.MasterMysekaiCharacterTalk.AppearanceCharacterUnitIds;
        Mysekai.MysekaiTalkReleaseConditionBuilder.GetCharacterNames(/* … */);
        // cmp w19, #1
        if (ArmCondition.LE) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B42;
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B44;

    B27:
        if (w8 == 0) goto B43;
        UnresolvedCall();
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        TailCall(Sekai.WordingManager.GetFormat);

    B31:
        UnresolvedCall();
        if (x0 == 0) goto B42;
        if (x20 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B44;

    B34:
        if (w8 == 0) goto B43;
        UnresolvedCall();
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B42;
        if (x20 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B44;

    B38:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B43;
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        WordingManager.GetFormat(/* … */);
        return Result();

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
    }

    private string GetCharacterNames(int[] characterUnitIds)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B5:
        if (w8 == 0) goto B18;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.Get(/* … */);
        if (w8 == 0) goto B20;
        if (x21 != 0) goto B24;
        goto B21;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B20:
        UnresolvedCall();
        if (x21 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.String.Join);
    }

    private bool IsAllCharacterVisitCountCondition(MasterMysekaiCharacterTalkCondition[] conditions)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(ImprovedLinq.All<__Il2CppFullySharedGenericType>);
    }

    private bool IsAllPhenomenaCondition(MasterMysekaiCharacterTalkCondition[] conditions)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(ImprovedLinq.All<__Il2CppFullySharedGenericType>);
    }

    private bool IsAllReadEventStoryEpisodeCondition(MasterMysekaiCharacterTalkCondition[] conditions)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(ImprovedLinq.All<__Il2CppFullySharedGenericType>);
    }

    private bool IsAllUseFixtureCondition(MasterMysekaiCharacterTalkCondition[] conditions)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(ImprovedLinq.All<__Il2CppFullySharedGenericType>);
    }

}
