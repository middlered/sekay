// Sekai.UserDataManager
namespace Sekai;

class UserDataManager
{
    public UserDataManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<UserInformationModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMissionRequireData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    public void AddCustomMusicScorePublished(UserCustomMusicScorePublishedResponse data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;

    B4:
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void AddMysekaiMissionHandler(Action handler)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void AddNotifiedMissionCache(NotifiedAchievedMissionCache notifiedAchievedMissionCache)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void AddTemporaryCache(string key, object cache)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item);

    B4:
        UnresolvedCall();
    }

    public void ChangeDummyPanelMissionData(int campainId, int index, UserPanelMissionSheet sheet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UserDataManager.GetPanelMissionCampaign(/* … */);
        if (x0 == 0) goto B5;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B8;
        goto B11;

    B5:
        UnresolvedCall();
        CallConstructor<UserPanelMissionCampaign>(/* … */);
        if (x22 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B11;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterPanelMission(/* … */);
        if (x0 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if (x21 == 0) goto B16;
        if (x19 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B14:
        // cmp w8, w20
        if (ArmCondition.LS) goto B17;
        TailCall(Unresolved);

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool CheckChallengeLivExStage(int characterId, int stage)
    {
        // Generated implementations: 3, 100 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B25;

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
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B25;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B25;
        if (w8 == 0) goto B12;
        if (x22 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x22 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B25;
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x21 != 0) goto B40;
        if (w10 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B40:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B26;

    B24:
        UnresolvedCall();

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;

    B26:
        MasterDataManager.GetMasterChallengeLiveStages(/* … */);
        if (w8 == 0) goto B29;
        if (x22 != 0) goto B33;
        goto B30;

    B29:
        UnresolvedCall();
        if (x22 != 0) goto B33;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w19, #0x65
        // ccmp w21, w0, #8, eq
        return Result();
    }

    public bool CheckUnreadArchiveEventStory()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass454_0>(/* … */);
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B7;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        goto B8;

    B7:

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x8, #0
        return Result();

    B9:
        UnresolvedCall();
    }

    public bool CheckUnreadUnitStory()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass453_0>(/* … */);
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x8, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    public void ClearAllTemporaryCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    public bool ContainsTemporaryCache(string key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey);

    B4:
        UnresolvedCall();
    }

    private static UserCustomMusicScorePublishedBookmarkResponse ConvertOfficialToBookmark(CustomMusicScoreOfficialCreatorPublishedBookmarkResponse official)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        Service.CustomMusicScorePublishedListResult.ConvertOfficialToUserResponse(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<ApiData.UserCustomMusicScorePublishedBookmarkResponse>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private void CreateCharacterResourceTable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    private IReadOnlyDictionary<MusicDifficulty, List<UserMusicResult>> CreateMusicDifficultyMusicResult(IGrouping<int, UserMusicResult> groupingResult)
    {
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B64:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B47;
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

    B10:
        if (x20 == 0) goto B41;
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
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x20 == 0) goto B42;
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
        if (x0 == 0) goto B44;
        _ = UserMusicResult.MusicDifficulty;
        if (x19 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B29:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B45;
        UnresolvedCall();
        goto B10;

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
        if (x20 != 0) goto B48;
        return Result();

    B41:
        UnresolvedCall();
        goto B46;

    B42:
        UnresolvedCall();
        goto B46;

    B43:
        UnresolvedCall();
        goto B46;

    B44:
        UnresolvedCall();
        goto B46;

    B45:
        UnresolvedCall();

    B46:

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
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
        if (ArmCondition.NE) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B32;
        goto B39;

    B67:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IReadOnlyDictionary<int, List<UserMusicVocal>> CreateMusicVocals(List<UserMusicVocal> userMusicVocals)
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B16;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B14:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B19;
        UnresolvedCall();
        goto B5;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B21;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return Result();

    B19:
        UnresolvedCall();
        goto B29;

    B20:
        UnresolvedCall();

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B28;

    B27:
        UnresolvedCall();
        goto B29;

    B28:
        UnresolvedCall();

    B29:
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
        if (x20 == 0) goto B18;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UserPanelMissionCampaign[] CreateUserPanelMissionCampaigns(UserPanelMissionSheet[] userPanelMissionSheets)
    {
        // Generated implementations: 3, 284 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B5:
        if (w8 == 0) goto B14;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        goto B57;

    B9:
        if (w8 == 0) goto B16;
        if (x21 != 0) goto B20;
        goto B17;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B16:
        UnresolvedCall();
        if (x21 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B26;
        if (x21 == 0) goto B27;

    B22:
        if (w8 == 0) goto B30;

    B23:
        if (x22 == 0) goto B31;

    B24:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B34;
        goto B61;

    B26:
        UnresolvedCall();
        if (x21 != 0) goto B22;

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B30:
        UnresolvedCall();
        if (x22 != 0) goto B24;

    B31:
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B61;

    B34:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B35:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B54;
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B73:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B74:
        if ((w9 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserPanelMissionCampaign>(/* … */);
        if (x20 == 0) goto B58;
        UnresolvedCall();
        if (x19 == 0) goto B59;
        UnresolvedCall();
        goto B35;

    B54:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B55:
        if (x19 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);

    B57:
        return Result();

    B58:
        UnresolvedCall();
        goto B60;

    B59:
        UnresolvedCall();

    B60:

    B61:
        UnresolvedCall();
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
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B55;
        UnresolvedCall();

    B78:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void DeleteUserInvitation(string invitationId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B9;
        if (x0 != 0) goto B4;

    B13:
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x8 == 0) goto B12;
        CallIndirect(x9);

    B12:
        return;
    }

    public void EnabledMysekai(bool mysekaiOwnerIdWhenEnabled)
    {
        return;
    }

    public void ExecuteTopicAPIOfAllUnreadVirtualLiveTutorial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UserDataManager.GetUnreadTopics(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B7;

    B5:
        UIUtility.ExecuteTopicAPI(/* … */);

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B12;

    B7:
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.String.Equals(/* … */);
        if (w0 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public IReadOnlyList<UserCustomMusicScorePublishedBookmarkResponse> GetAllCustomMusicScoreBookmarks()
    {
        // Generated implementations: 3, 92 bytes total.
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
        if (x0 != 0) goto B50;
        if (x8 == 0) goto B5;
        if (x20 != 0) goto B15;

    B5:
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B7:
        if (w8 == 0) goto B13;

    B8:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B9:
        if (x8 != 0) goto B15;
        goto B23;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B14:
        UnresolvedCall();
        if (x8 == 0) goto B23;

    B15:
        if (x21 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x22 != 0) goto B22;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B29;

    B23:
        if (x8 == 0) goto B40;
        if ((w8 & (1UL << 0)) == 0) goto B41;

    B25:
        if (w8 == 0) goto B42;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:

    B29:
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B32;
        if (x21 != 0) goto B36;
        goto B33;

    B32:
        UnresolvedCall();
        if (x21 != 0) goto B36;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B49;
        if (w8 == 0) goto B44;
        if (x21 != 0) goto B48;
        goto B45;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B44:
        UnresolvedCall();
        if (x21 != 0) goto B48;

    B45:
        if (w9 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B48:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B49:
        UnresolvedCall();
        if (x0 == 0) goto B51;

    B50:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AsReadOnly);

    B51:
        UnresolvedCall();
    }

    public ViewableAppeal GetAppeal()
    {
        return Result();
    }

    public int[] GetAppealIds()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public List<int> GetArchiveEventEpisodeIdByStatus(string status)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B36;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B37;
        UnresolvedCall();
        goto B5;

    B25:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        if (w8 == 0) goto B30;
        if (x20 != 0) goto B34;
        goto B31;

    B29:
        goto B35;

    B30:
        UnresolvedCall();
        if (x20 != 0) goto B34;

    B31:
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B35:
        return Result();

    B36:
        UnresolvedCall();
        goto B38;

    B37:
        UnresolvedCall();

    B38:

    B39:
        UnresolvedCall();
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UserArchiveEventEpisodeStatus GetArchiveEventEpisodeStatusByEpisodeId(int episodeId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserArchiveEventEpisodeStatus[] GetArchiveEventEpisodeStatuses()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B4:
        return Result();
    }

    public UserArchiveVirtualLiveStatus GetArchiveVirtualLiveStatus(int virtualLiveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0

    B4:
        return Result();
    }

    public int GetAutoLiveDailyLimitCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (x0 == 0) goto B9;
        _ = UserColorfulPassV2.HasColorfulPass;
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterColorfulPassV2(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, w20
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public UserBeginnerMission GetBeginnerMission(string missionType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public BeginnerMissionBehaviorType GetBeginnerMissionBehaviorType()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UserBeginnerMissionBehavior.get_BeginnerMissionBehaviorType);

    B2:
        return Result();
    }

    public UserBeginnerMissionV2 GetBeginnerMissionV2(int missionV2Id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserBonds GetBond(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserBondsHonor GetBondHonor(int bondsHonorID)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public int GetBoostAutoRecoverMax()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (x0 == 0) goto B9;
        _ = UserColorfulPassV2.HasColorfulPass;
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterColorfulPassV2(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, w20
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public UserCard GetCard(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserChallengeLivePlayDay GetChallengeLivePlayDay()
    {
        return Result();
    }

    public UserChallengeLivePlayStatus GetChallengeLivePlayStatus(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        CallConstructor<UserChallengeLivePlayStatus>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public UserChallengeLiveSoloDeck GetChallengeLiveSoloDeck(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        CallConstructor<UserChallengeLiveSoloDeck>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public List<UserChallengeLiveHighScoreReward> GetChallengeLiveSoloHighScoreRewards(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserChallengeLiveSoloResult GetChallengeLiveSoloResult(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        CallConstructor<UserChallengeLiveSoloResult>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public UserChallengeLiveSoloResult[] GetChallengeLiveSoloResults()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B4:
        return Result();
    }

    public UserChallengeLiveSoloStage GetChallengeLiveSoloStage(int characterId, int stage)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B28;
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
        CallConstructor<UserDataManager.<>c__DisplayClass510_0>(/* … */);
        if (x21 == 0) goto B10;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B9;

    B7:

    B8:
        UnresolvedCall();
        CallConstructor<UserChallengeLiveSoloStage>(/* … */);

    B9:
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        goto B22;
        goto B16;
        goto B16;
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        goto B8;

    B21:
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<UserChallengeLiveSoloStage> GetChallengeLiveSoloStages(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserCharacter GetCharacter(int charaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserCharacterCostume3D GetCharacterCostume3D(int characterId, UnitType targetUnit)
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass458_0>(/* … */);
        if (x22 == 0) goto B6;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public UserCharacterMissionV2 GetCharacterMission(int characterId, string missionType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserCharacterMissionV2[] GetCharacterMissionAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public UserCharacterMissionV2[] GetCharacterMissionByCharacterId(int characterId)
    {
        // Generated implementations: 1, 296 bytes total.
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

    B82:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass482_0>(/* … */);
        if (x21 == 0) goto B57;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x1 != 0) goto B72;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B72:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B57;
        if (x9 == 0) goto B74;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B9;

    B74:
        UnresolvedCall();
        goto B75;

    B12:

    B13:
        return Result();

    B14:

    B75:
        CallIndirect(x9);

    B16:
        if (x20 == 0) goto B53;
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
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if (x20 == 0) goto B54;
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
        if ((w9 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B76:
        if ((w9 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B55;
        UnresolvedCall();
        goto B16;

    B38:
        if (x21 == 0) goto B46;

    B39:
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);

    B46:
        if (x20 != 0) goto B58;
        // cmp w22, #6
        if (ArmCondition.EQ) goto B49;
        if (w22 != 0) goto B13;

    B49:
        if (x19 == 0) goto B57;
        if (w8 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B52:
        return Result();

    B53:
        UnresolvedCall();
        goto B56;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B39;
        goto B46;

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UserCharacterMissionV2Status GetCharacterMissionStatus(int missionId, int seq)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserCharacterMissionV2Status[] GetCharacterMissionStatusAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B4:
        return Result();
    }

    public IEnumerable<UserCharacterMissionV2Status> GetCharacterMissionStatusAllEnumerable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Values);

    B4:
        return Result();
    }

    public UserEpisodeStatus GetCharacterProfileEpisodeStatus(int episodeId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public string GetCharacterResourceName(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public UserCostume3DShopItem GetCostume3DShopItem(int shopItemId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserCostume3DStatus GetCostume3DStatus(int costume3dId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UnitType GetCostumeFixUnit(int masterGameCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x10 == 0) goto B10;
        // cmp w11, w19
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B8:
        return Result();

    B9:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public UserChallengeLiveHighScoreReward GetCurrentChallengeLiveSoloHighScoreReward(int characterId)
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

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B10;
        if (x21 != 0) goto B14;
        goto B11;

    B8:

    B9:
        UnresolvedCall();
        CallConstructor<UserChallengeLiveHighScoreReward>(/* … */);
        goto B15;

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();
        goto B29;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        goto B9;

    B28:
        UnresolvedCall();
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

    public UserChallengeLiveSoloStage GetCurrentChallengeLiveSoloStages(int characterId)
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
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B15;

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B19;
        goto B16;

    B12:

    B13:
        UnresolvedCall();
        CallConstructor<UserChallengeLiveSoloStage>(/* … */);
        goto B33;

    B14:
        if (w8 == 0) goto B10;

    B15:
        if (x21 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B60:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B34;
        if (w8 != 0) goto B21;
        goto B32;

    B30:

    B31:

    B32:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B36;

    B33:
        return Result();

    B34:
        UnresolvedCall();
        goto B58;

    B35:
        UnresolvedCall();
        goto B58;

    B36:
        UnresolvedCall();
        goto B58;

    B37:
        UnresolvedCall();
        goto B58;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        goto B52;
        goto B48;
        goto B48;

    B48:
        // cmp w21, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        goto B31;

    B51:
        UnresolvedCall();

    B52:
        // cmp w21, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        goto B13;

    B57:
        UnresolvedCall();
        UnresolvedCall();

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<UserEventMission> GetEventMissionList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B4:
        return Result();
    }

    public int GetEventStorySelectReturnData(bool dispose)
    {
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x21 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B31;
        // cmp x8, x9
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        if (x8 == 0) goto B31;
        // cmp w9, #1
        if (ArmCondition.NE) goto B17;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B31;
        ScreenManager.ClearScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B31;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B31;
        goto B25;

    B15:
        if (x8 == 0) goto B30;
        // cmp w19, #0
        UnresolvedCall();
        return Result();

    B17:
        if (x8 == 0) goto B43;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B31;
        ScreenManager.ClearScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B31;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;

    B25:
        ScreenManager.PushScreenStack(/* … */);

    B43:
        if ((w19 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B28:

    B29:
        UnresolvedCall();
        return Result();

    B30:
        return Result();

    B31:
        UnresolvedCall();

    B44:
        UnresolvedCall();
    }

    public UserStampFavoriteTabs[] GetFavoriteStampTabs()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B4:
        return Result();
    }

    public List<UserStampFavorite> GetFavoriteStamps()
    {
        return Result();
    }

    public UserGacha GetGacha(int gachaId, int gachaBehaviorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserGachaBonusPoint GetGachaBonusPoint(int gachaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B16;
        // cmp w8, w19
        if (ArmCondition.NE) goto B4;
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return Result();

    B13:
        return Result();

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        UnresolvedCall();
        CallConstructor<UserGachaBonusPoint>(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UserGachaCeilExchange GetGachaCeilExchange(int gachaCeilExchangeId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserGachaCeilExchangeSubstituteCost GetGachaCeilExchangeSubstituteCost(int gachaCeilExchangeId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserGachaCeilItem GetGachaCeilItem(int gachaCeilItemId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserGachaCeilItem[] GetGachaCeilItems()
    {
        // Generated implementations: 1, 200 bytes total.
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
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B9;
        if (x21 == 0) goto B10;

    B5:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B65;
        goto B54;

    B7:

    B8:
        return Result();

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B54;

    B65:
        if (x9 == 0) goto B66;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B66:
        UnresolvedCall();
        goto B67;

    B18:

    B67:
        CallIndirect(x9);

    B20:
        if (x20 == 0) goto B50;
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
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (x20 == 0) goto B51;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if (x19 == 0) goto B52;
        UnresolvedCall();
        goto B20;

    B37:
        if (x21 == 0) goto B45;

    B38:
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);

    B45:
        if (x20 != 0) goto B55;
        // cmp w22, #6
        if (ArmCondition.EQ) goto B48;
        if (w22 != 0) goto B8;

    B48:
        if (x19 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B50:
        UnresolvedCall();
        goto B53;

    B51:
        UnresolvedCall();
        goto B53;

    B52:
        UnresolvedCall();

    B53:

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B38;
        goto B45;

    B70:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UserGachaTicket[] GetGachaTickets()
    {
        return Result();
    }

    public UserHonor GetHonor(int honorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserHonorMission GetHonorMission(string missionType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public Dictionary<string, UserHonorMission> GetHonorMissionMap()
    {
        return Result();
    }

    public Dictionary<int, UserHonor> GetHonors()
    {
        return Result();
    }

    public UserLiveMission GetLiveMission(int periodId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserLiveMission[] GetLiveMissions()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B4:
        return Result();
    }

    public UserMaterialExchange GetMaterialExchange(int materialExchageId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserMissionStatus GetMissionStatus(MissionType missionType, int missionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        UserDataManager.GetMissionStatus(/* … */);
        return Result();
    }

    public UserMissionStatus GetMissionStatus(string missionType, int missionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public Dictionary<Tuple<string, int>, UserMissionStatus> GetMissionStatusMap()
    {
        return Result();
    }

    public UserMusicAchievement[] GetMusicAchievementsOf(int musicId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass442_0>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x0 == 0) goto B6;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B6:
        UnresolvedCall();
    }

    public UserMusicMyList GetMusicMyListData(int listId)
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
        CallConstructor<UserDataManager.<>c__DisplayClass715_0>(/* … */);
        if (x21 == 0) goto B6;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public UserMysekaiMusicPlayFixtureSetting GetMusicPlayFixtureSetting(int mysekaiSiteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x9 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        if (x0 == 0) goto B11;
        // cmp w10, w19
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B9:

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public int GetMysekaiBlueprintLendCraftCount(int mysekaiBlueprintTermId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass940_0>(/* … */);
        if (x21 == 0) goto B13;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B6:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B7:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B9:
        if ((w9 & (1UL << 0)) == 0) goto B7;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    public UserMysekaiConvertSlot GetMysekaiConvertSlot(int slotId)
    {
        if (x9 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x0 == 0) goto B8;
        // cmp w10, w1
        if (ArmCondition.EQ) goto B7;
        if (ArmCondition.NE) goto B3;

    B6:

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserMysekaiHousingCompetition GetMysekaiHousingCompetition(int mysekaiHousingCompetitionId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass999_0>(/* … */);
        if (x21 == 0) goto B6;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public MysekaiRoomAcceptUserType GetMysekaiRoomAcceptUserType()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public UserNormalMission GetNormalMission(string missionType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public int GetObtainedStoryMissionCount()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public UserPanelMissionCampaign GetPanelMissionCampaign(int campainId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B17;
        // cmp w8, w19
        if (ArmCondition.NE) goto B5;
        goto B15;

    B14:

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B23;
        goto B16;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UserReleaseCondition GetReleaseCondition(int releaseConditionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public MenuScreenType GetReturnScreenTypeFromMusicVideo()
    {
        // cmp x8, #0
        return Result();
    }

    public UserShop GetShop(int shopId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserEpisodeStatus GetSpecialEpisodeStatus(int episodeId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public Dictionary<int, UserEpisodeStatus> GetSpecialEpisodeStatusMap()
    {
        return Result();
    }

    public UserStamp GetStamp(int stampId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserStamp[] GetStamps()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B4:
        return Result();
    }

    private int GetTodayCurrentPhenomenaIndex()
    {
        // Generated implementations: 1, 48 bytes total.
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
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        if (x8 == 0) goto B28;
        if (w8 == 0) goto B25;
        if (x8 == 0) goto B28;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TimeUtility.TimestampToDateTime(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterMysekaiRefreshTimePeriods(/* … */);
        if (x8 == 0) goto B28;
        goto B13;

    B11:
        System.DateTime.op_LessThan(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B12:
        if (x8 == 0) goto B28;

    B13:
        // cmp w21, w8
        if (ArmCondition.GE) goto B26;
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass961_0>(/* … */);
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B28;
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        TimeUtility.TimestampToDateTime(/* … */);
        if (x23 == 0) goto B28;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = System.DateTime.Hour;
        System.DateTime.AddHours(/* … */);
        _ = System.DateTime.Hour;
        System.DateTime.AddHours(/* … */);
        System.DateTime.op_LessThanOrEqual(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B11;
        UnresolvedCall();
        goto B11;

    B25:
        goto B27;

    B26:

    B27:
        return Result();

    B28:
        UnresolvedCall();
    }

    public UserUnit GetUnit(UnitType unit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B8:
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public UserUnit GetUnit(string unit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserEpisodeStatus GetUnitEpisodeStatus(int episodeId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public Dictionary<int, UserEpisodeStatus> GetUnitEpisodeStatusMap()
    {
        return Result();
    }

    public MasterTopic[] GetUnreadRuleSlideTopics()
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UserDataManager.GetUnreadTopics(/* … */);
        if (x0 == 0) goto B10;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x19 != 0) goto B20;
        if (w10 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B10:
        return Result();
    }

    public MasterTopic[] GetUnreadTopics()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        // cmp w8, #1
        if (x19 == 0) goto B12;
        if (ArmCondition.LT) goto B10;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x25 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterTopic(/* … */);
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B7;

    B10:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B11:
        return Result();

    B12:
        if (ArmCondition.LT) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B15;
        if (x0 != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        MasterDataManager.GetMasterTopic(/* … */);
        UnresolvedCall();
    }

    public MasterTopic[] GetUnreadTopics(string topicType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass463_0>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UserDataManager.GetUnreadTopics(/* … */);
        if (x0 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public MasterTopic[] GetUnreadVirtualLiveRewardTopics()
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UserDataManager.GetUnreadTopics(/* … */);
        if (x0 == 0) goto B10;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x19 != 0) goto B20;
        if (w10 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B10:
        return Result();
    }

    public MasterTopic GetUnreadVirtualLiveTutorialTopic()
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UserDataManager.GetUnreadTopics(/* … */);
        if (x0 == 0) goto B11;
        if (w9 == 0) goto B17;
        if (x19 != 0) goto B21;
        goto B18;

    B17:
        UnresolvedCall();
        if (x19 != 0) goto B21;

    B18:
        if (w10 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B11:
        return Result();
    }

    public UserActionSet[] GetUserActionSets()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        return Result();
    }

    public UserAdReward GetUserAdReward(int id)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass700_0>(/* … */);
        if (x21 == 0) goto B6;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public UserAutoLive GetUserAutoLive()
    {
        return Result();
    }

    public UserBirthdayParty GetUserBirthdayParty(int birthdayPartyId)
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
        CallConstructor<UserDataManager.<>c__DisplayClass734_0>(/* … */);
        if (x21 == 0) goto B6;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public UserBoostGranted GetUserBoostGranteds(int boostPresentId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass526_0>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public List<UserBoostReceivables> GetUserBoostReceivables()
    {
        return Result();
    }

    public UserBoostReceived GetUserBoostReceived()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
        CallConstructor<UserBoostReceived>(/* … */);
        if (x20 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    public UserCardMemorialization GetUserCardMemorialization(int cardMemorializationId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public IReadOnlyDictionary<int, UserCardMemorialization> GetUserCardMemorializationMap()
    {
        return Result();
    }

    public UserCardMemorializationMission GetUserCardMemorializationMission(int memorializationMissionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public IReadOnlyDictionary<int, UserCardMemorializationMission> GetUserCardMemorializationMissionMap()
    {
        return Result();
    }

    public List<UserCategorizedGachaWish> GetUserCategorizedGachaWishList()
    {
        return Result();
    }

    public UserCharacterLiveUsageCount GetUserCharacterLiveUsageCount(int characterId, CharacterLiveUsageType characterLiveUsageType)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass524_0>(/* … */);
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 != 0) goto B11;

    B8:

    B17:
        UnresolvedCall();
        CallConstructor<UserCharacterLiveUsageCount>(/* … */);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public IEnumerable<UserCustomMusicScorePublishedResponse> GetUserCustomMusicScoreBookmarksAsPublished()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        UserDataManager.GetAllCustomMusicScoreBookmarks(/* … */);
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UserDataManager.GetAllCustomMusicScoreBookmarks(/* … */);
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
        TailCall(System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);
    }

    public UserCustomProfileResource GetUserCustomProfileResource(int id, ResourceType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B17;
        // cmp w8, w20
        if (ArmCondition.NE) goto B4;
        _ = CustomProfile.UserCustomProfileResource.ResourceType;
        // cmp w0, w19
        if (ArmCondition.NE) goto B4;
        goto B15;

    B14:

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B24;
        goto B16;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UserEvent GetUserEvent(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserEventArchiveCompleteReadReward GetUserEventArchiveCompleteReadRewardByEventStoryId(int eventStoryId)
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
        CallConstructor<UserDataManager.<>c__DisplayClass735_0>(/* … */);
        if (x21 == 0) goto B6;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public UserEventBreakTime GetUserEventBreakTime()
    {
        return Result();
    }

    public UserEventEpisodeStatus GetUserEventEpisodeStatus(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserEventExchange GetUserEventExchange(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserEventItem GetUserEventItem(int eventItemId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);

    B4:
        return Result();
    }

    public UserFriendInvitationCampaign GetUserFriendInvitationCampaign(int campaignId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x9 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        if (x0 == 0) goto B11;
        // cmp w10, w19
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B9:

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public UserFriendInvitationCampaign[] GetUserFriendInvitationCampaign()
    {
        return Result();
    }

    public int GetUserFriendInvitationCampaignMissionRewardCount(int campaignGroupId, int countGroupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x9 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B7;

    B6:
        if (ArmCondition.EQ) goto B11;

    B7:
        if (x10 == 0) goto B12;
        // cmp w11, w20
        if (ArmCondition.NE) goto B6;
        // cmp w11, w19
        if (ArmCondition.NE) goto B6;
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public UserGachaSelectCharacter GetUserGachaSelectCharacterByGachaId(int gachaId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass676_0>(/* … */);
        if (x21 == 0) goto B6;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public List<UserGachaSelectCharacter> GetUserGachaSelectCharacterList()
    {
        return Result();
    }

    public List<UserGachaWish> GetUserGachaWishList()
    {
        return Result();
    }

    public UserGiftGachaWish GetUserGiftGachaWishByGachaId(int gachaId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass708_0>(/* … */);
        if (x21 == 0) goto B6;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public UserHomeCard GetUserHomeCard(int slotNo)
    {
        if (x9 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B4:
        if (x0 == 0) goto B9;
        // cmp w10, w1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B4;

    B7:

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public IReadOnlyList<UserHomeCard> GetUserHomeCards()
    {
        return Result();
    }

    public UserLoginBonus[] GetUserLoginBonus()
    {
        return Result();
    }

    public UserMultiIngameCutins GetUserMultiIngameCutins()
    {
        return Result();
    }

    public UserMusicResult GetUserMusicResult(int musicId, string difficulty, string playType)
    {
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

    B58:
        if (x23 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.NE) goto B59;
        goto B6;

    B59:
        UnresolvedCall();
        if (x23 == 0) goto B30;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        // cmp w0, #0
        // ccmp x21, #0, #4, ne
        if (ArmCondition.EQ) goto B30;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B30;
        goto B37;

    B22:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B24:
        if (w8 == 0) goto B34;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogError(/* … */);

    B30:

    B31:
        return Result();

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B36:
        CallIndirect(x8);
        if (w0 == 0) goto B30;

    B37:
        if (x0 == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B60:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B50;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        goto B49;

    B48:

    B49:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B31;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        goto B54;
        goto B54;
        goto B54;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B30;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public IReadOnlyDictionary<MusicDifficulty, List<UserMusicResult>> GetUserMusicResults(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B10;

    B8:
        return Result();

    B9:

    B10:
        CallIndirect(x8);
        // cmp w0, #0
        return Result();
    }

    public IReadOnlyList<UserMusicVocal> GetUserMusicVocals(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B4:
        return Result();
    }

    public UserMysekaiCanvas GetUserMysekaiCanvas(int mysekaiFixtureId)
    {
        if (x9 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x0 == 0) goto B8;
        // cmp w10, w1
        if (ArmCondition.EQ) goto B7;
        if (ArmCondition.NE) goto B3;

    B6:

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserMysekaiCanvas GetUserMysekaiCanvas(int mysekaiFixtureId, int cardId, bool isSpecialTraining)
    {
        if (x9 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        goto B4;

    B3:
        if (ArmCondition.EQ) goto B9;

    B4:
        if (x0 == 0) goto B10;
        // cmp w10, w1
        if (ArmCondition.NE) goto B3;
        // cmp w10, w2
        if (ArmCondition.NE) goto B3;
        // cmp w10, w3
        if (ArmCondition.NE) goto B3;
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public UserMysekaiColorfulPass GetUserMysekaiColorfulPass()
    {
        return Result();
    }

    public UserMysekaiFixture GetUserMysekaiFixture(int mysekaiFixtureId)
    {
        if (x9 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x0 == 0) goto B8;
        // cmp w10, w1
        if (ArmCondition.EQ) goto B7;
        if (ArmCondition.NE) goto B3;

    B6:

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserMysekaiFixture GetUserMysekaiFixture(int mysekaiFixtureId, int mysekaiTextureId)
    {
        if (x9 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        goto B4;

    B3:
        if (ArmCondition.EQ) goto B8;

    B4:
        if (x0 == 0) goto B9;
        // cmp w10, w1
        if (ArmCondition.NE) goto B3;
        // cmp w10, w2
        if (ArmCondition.NE) goto B3;
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public UserMysekaiGate GetUserMysekaiGateById(int mysekaiGateId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass978_0>(/* … */);
        if (x21 == 0) goto B6;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public UserMysekaiGateCharacter[] GetUserMysekaiGateCharacter(int mysekaiGateId)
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
        CallConstructor<UserDataManager.<>c__DisplayClass979_0>(/* … */);
        if (x21 == 0) goto B6;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public UserMysekaiPhoto GetUserMysekaiPhoto(int seq)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass990_0>(/* … */);
        if (x21 == 0) goto B6;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public UserMysekaiShop GetUserMysekaiShop(int mysekaiShopId)
    {
        if (x9 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x0 == 0) goto B8;
        // cmp w10, w1
        if (ArmCondition.EQ) goto B7;
        if (ArmCondition.NE) goto B3;

    B6:

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserMysekaiSiteHousingLayout GetUserMysekaiSiteHousingLayouts(int mysekaiSiteId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass973_0>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public UserOneTimeBehavior GetUserOneTimeBehavior(OneTimeBehaviorType oneTimeBehaviorType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserPaidVirtualLiveStatus GetUserPaidVirtualLiveStatus(int paidVirtualLiveId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass717_0>(/* … */);
        if (x21 == 0) goto B6;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public UserPairEpisodeStatus GetUserPairEpisodeStatus(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserPanelMission GetUserPanelMission(int panelMissionId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass757_0>(/* … */);
        if (x21 == 0) goto B7;
        if (x19 == 0) goto B6;
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public IReadOnlyList<UserPlatforms> GetUserPlatforms()
    {
        return Result();
    }

    public UserPlayerFrame GetUserPlayerFrame(PlayerFrameAttachStatus frameAttachStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass755_0>(/* … */);
        if (x21 == 0) goto B7;
        if (x19 == 0) goto B6;
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public UserPlayerFrame GetUserPlayerFrame(int frameId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass754_0>(/* … */);
        if (x21 == 0) goto B7;
        if (x19 == 0) goto B6;
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public UserPlayerFrame[] GetUserPlayerFrames()
    {
        if (x8 == 0) goto B2;
        // cmp x9, #0
        return Result();

    B2:
        return Result();
    }

    public UserRateChoiceGachaWish[] GetUserRateChoiceGachaWishes(int gachaId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass765_0>(/* … */);
        if (x21 == 0) goto B6;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public IReadOnlyList<UserSerialCodeItem> GetUserSerialCodeItems()
    {
        return Result();
    }

    public UserStreamingLiveTicket GetUserStreamingLiveTicket(int streamingLiveTicketId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B26:
        return Result();

    B5:
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B28;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B12:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B18;
        // cmp w9, w19
        if (ArmCondition.NE) goto B7;
        goto B30;

    B16:

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B31;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UserUsedStreamingLiveTickets GetUserUsedStreamingLiveTickets(int virtualLiveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B17;
        // cmp w8, w19
        if (ArmCondition.NE) goto B5;
        goto B15;

    B14:

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B23;
        goto B16;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UserVirtualLivePamphlet GetUserVirtualLivePamphlet(int virtualLivePamphletId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B26:
        return Result();

    B5:
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B28;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B12:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B18;
        // cmp w9, w19
        if (ArmCondition.NE) goto B7;
        goto B30;

    B16:

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B31;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UserVirtualLiveTotalCheerPointReward GetUserVirtualLiveTotalCheerPointReward(int virtualLiveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0

    B4:
        return Result();
    }

    public UserVirtualLiveTransitionItem GetUserVirtualLiveTransitionItem(int virtualLiveTransitionItemId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass759_0>(/* … */);
        if (x21 == 0) goto B6;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public IReadOnlyList<UserVirtualLiveTransitionItem> GetUserVirtualLiveTransitionItems()
    {
        return Result();
    }

    public UserWorldBloom GetUserWorldBloomByEventIdAndCharacterId(int eventId, int gameCharacterId)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass737_0>(/* … */);
        if (x22 == 0) goto B6;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public UserVirtualLiveBeginnerScheduleStatus[] GetVirtualLiveBeginnerScheduleStatus(int beginnerScheduleId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass518_0>(/* … */);
        if (x21 == 0) goto B6;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public UserVirtualLiveReward GetVirtualLiveReward(int virtualLiveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserVirtualLiveScheduleStatus GetVirtualLiveScheduleStatus(int virtualLiveScheduleId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserVirtualShop GetVirtualLiveShop(int virtualShopId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool HasHonorBackground(int honorBackgroundId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);

    B4:
        return Result();
    }

    public bool HasHonorWord(int honorWordId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);

    B4:
        return Result();
    }

    public bool HasMysekaiBlueprint(int mysekaiBlueprintId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass970_0>(/* … */);
        if (x21 == 0) goto B6;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool HasMysekaiBlueprintByFixtureId(int mysekaiFixtureId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = Mysekai.MysekaiUtility.RequireTutorial;
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = Mysekai.MysekaiUtility.RequireTutorial;
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterMysekaiTutorialUseResourceByResourceId(/* … */);
        if (x0 == 0) goto B19;

    B10:
        if (x20 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B20;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMysekaiBlueprint(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B19;
        // cmp w22, w8
        if (ArmCondition.LT) goto B13;

    B18:

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    public bool HasMysekaiFixture(int mysekaiFixtureId)
    {
        if (x9 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        goto B13;

    B12:
        // cmp w10, w8
        if (ArmCondition.EQ) goto B7;

    B13:
        if (x13 == 0) goto B9;
        // cmp w14, w1
        if (ArmCondition.NE) goto B12;
        // cmp w13, #0
        if (ArmCondition.LE) goto B12;

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public bool HasMysekaiMusicRecord(int mysekaiMusicRecordId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass954_0>(/* … */);
        if (x21 == 0) goto B6;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool HasPurchasedAnyColorfulPass()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UserColorfulPassV2.get_HasColorfulPass);

    B2:
        return Result();
    }

    public bool HasUserMysekaiReleaseElement(MysekaiReleaseElementType mysekaiReleaseElementType)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass994_0>(/* … */);
        if (x21 == 0) goto B6;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool HasUserPaidVirtualLive(int paidVirtualLiveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        return Result();
    }

    public bool IsActionedSystemFixture(int systemFixtureId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass996_0>(/* … */);
        if (x21 == 0) goto B7;
        if (x19 == 0) goto B6;
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public bool IsFixCostume(int masterGameCharacterId, string unit)
    {
        if (x8 == 0) goto B8;
        goto B3;

    B2:
        if (x8 == 0) goto B11;

    B3:
        // cmp w22, w9
        if (ArmCondition.GE) goto B9;
        if (x9 == 0) goto B11;
        // cmp w10, w20
        if (ArmCondition.NE) goto B2;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        goto B2;

    B8:

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public bool IsNoticedMission(NotifiedAchievedMissionCache targetMissionCache)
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
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        NotifiedAchievedMissionCache.IsSameMission(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B18;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B21;
        goto B13;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsPlatformLinked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp x20, x8
        if (ArmCondition.NE) goto B9;
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public bool IsUnprocessedOrder(string productId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass531_0>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x19 == 0) goto B6;
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public bool IsUserOneTimeBehavior(OneTimeBehaviorType oneTimeBehaviorType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);

    B4:
        return Result();
    }

    protected override void OnInitialize()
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
        UnresolvedCall();
        UserDataManager.CreateCharacterResourceTable(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private void RegisterMissionRequireFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B8:
        UserDataManager.HasMysekaiBlueprintByFixtureId(/* … */);
        if (w0 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B17:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    private void RegisterMissionRequirePutFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();

    B19:
        if (x9 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B6;

    B20:
        // cmp w11, w8
        if (ArmCondition.EQ) goto B9;

    B6:
        if (x13 == 0) goto B18;
        // cmp w14, w19
        if (ArmCondition.NE) goto B20;
        // cmp w13, #0
        if (ArmCondition.LE) goto B20;

    B9:
        if ((w12 & (1UL << 0)) == 0) goto B17;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B16:
        UserDataManager.RegisterSpecificPutGenre(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void RegisterMissionRequirePutFixtureBySite(int fixtureId, int siteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        if (x9 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        goto B6;

    B28:
        // cmp w11, w8
        if (ArmCondition.EQ) goto B9;

    B6:
        if (x13 == 0) goto B26;
        // cmp w14, w19
        if (ArmCondition.NE) goto B28;
        // cmp w13, #0
        if (ArmCondition.LE) goto B28;

    B9:
        if ((w12 & (1UL << 0)) == 0) goto B25;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B16:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B24:
        UserDataManager.RegisterSpecificPutGenre(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    private IEnumerator RegisterMissionTagFixtures(int targetTagId)
    {
        // Generated implementations: 7, 1668 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<UserDataManager.<RegisterMissionTagFixtures>d__988>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private void RegisterPutGenre(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        if (x0 == 0) goto B17;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B10:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private IEnumerator RegisterPutMissionTagFixtures(int targetTagId, int siteId)
    {
        // Generated implementations: 6, 644 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<UserDataManager.<RegisterPutMissionTagFixtures>d__989>(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private void RegisterSpecificPutGenre(int fixtureId)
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
        if (x0 == 0) goto B74;
        MasterDataManager.GetMasterFixture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        MasterDataManager.GetMysekaiFixtureTabViews(/* … */);
        if (x0 == 0) goto B74;
        if (x9 == 0) goto B106;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B108;
        if (ArmCondition.NE) goto B7;

    B106:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B12;
        goto B70;

    B108:
        CallIndirect(x9);
        if (x0 == 0) goto B70;

    B12:
        goto B14;

    B13:
        if (x21 == 0) goto B70;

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
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if (x21 == 0) goto B72;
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
        if (x0 == 0) goto B71;
        // cmp w8, #5
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B13;
        if (x20 == 0) goto B73;
        // cmp w8, w9
        if (ArmCondition.NE) goto B13;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B13;
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B76;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;
        if (x8 == 0) goto B79;
        if (x0 == 0) goto B82;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B39:
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B78;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B81;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B13;

    B45:
        if (x22 == 0) goto B53;

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);

    B53:
        if (x21 != 0) goto B84;
        // cmp w23, #6
        if (ArmCondition.EQ) goto B56;
        if (w23 != 0) goto B69;

    B56:
        if (x8 == 0) goto B74;
        if (x20 == 0) goto B74;
        if (x0 == 0) goto B74;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B63;
        if (x8 == 0) goto B74;
        if (x0 == 0) goto B74;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B63:
        if (x8 == 0) goto B74;
        if (x0 == 0) goto B74;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B69;
        if (x8 == 0) goto B74;
        if (x0 == 0) goto B74;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B69:
        return;

    B70:
        UnresolvedCall();
        goto B83;

    B71:
        UnresolvedCall();
        goto B83;

    B72:
        UnresolvedCall();
        goto B83;

    B73:
        UnresolvedCall();
        goto B83;

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();
        goto B83;

    B76:
        UnresolvedCall();
        goto B83;

    B77:
        UnresolvedCall();
        goto B83;

    B78:
        UnresolvedCall();
        goto B83;

    B79:
        UnresolvedCall();
        goto B83;

    B80:
        UnresolvedCall();
        goto B83;

    B81:
        UnresolvedCall();
        goto B83;

    B82:
        UnresolvedCall();

    B83:

    B84:
        UnresolvedCall();
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;

    B101:
        // cmp w1, #1
        if (ArmCondition.NE) goto B104;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B46;
        goto B53;

    B104:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RemoveCustomMusicScoreBookmark(string userCustomMusicScoreId)
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass729_0>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x20 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);

    B6:
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void RemoveCustomMusicScorePublished(string userCustomMusicScoreId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass728_0>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void RemoveMysekaiMissionHandler(Action handler)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void RemoveTemporaryCache(string key)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B10;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void ResetParameter()
    {
        CallIndirect(x9);
        TailCall(Unresolved);
    }

    public void ResetUpdateHandler()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void SaveRankLiveJwtSecretKey(string ck)
    {
        TailCall(Unresolved);
    }

    public void SetCustomMusicScoreBookmarkReviewed(string userCustomMusicScoreId)
    {
        // Generated implementations: 2, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass730_0>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x21 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;

    B8:
        if (x8 == 0) goto B13;
        if (x21 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;

    B13:
        UnresolvedCall();
        return;

    B14:
        UnresolvedCall();
    }

    public void SetMusicVideoWatchedDataFromMemorial(MusicVideoWatchedDataFromMemorial data)
    {
        TailCall(Unresolved);
    }

    public bool TryGetTemporaryCache<T>(string key, out T cacheObject)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        // cmp x9, x8
        if (ArmCondition.NE) goto B23;

    B14:
        return Result();

    B15:
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B17:
        if (w8 == 0) goto B26;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        // cmp x9, x8
        if (ArmCondition.EQ) goto B14;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B28:
        UnresolvedCall();
    }

    public bool TryUseLocalJewel(int cost)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        // cmp w21, w19
        if (ArmCondition.GE) goto B4;

    B2:
        // cmp w21, w19
        return Result();

    B3:
        UnresolvedCall();
        // cmp w21, w19
        if (ArmCondition.LT) goto B2;

    B4:
        if (ArmCondition.GE) goto B6;

    B6:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w21, w19
        return Result();
    }

    public void UpdateAll(SuiteUser updateData, bool isMysekaiForceReloadEnabled = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B301;
        if (x1 == 0) goto B5;
        UnresolvedCall();

    B5:
        UserDataManager.UpdateUserInformation(/* … */);
        UserDataManager.UpdateRefreshableTypes(/* … */);
        if (x1 == 0) goto B7;
        UnresolvedCall();

    B7:
        if (x1 == 0) goto B9;
        UnresolvedCall();

    B9:
        UserDataManager.UpdateAreaList(/* … */);
        UserDataManager.UpdateCardList(/* … */);
        UserDataManager.UpdateBondList(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x22 == 0) goto B15;
        if (x0 != 0) goto B14;
        UnresolvedCall();
        CallConstructor<UserDeckList>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B302;

    B14:
        UnresolvedCall();

    B15:
        UserDataManager.UpdateMusicList(/* … */);
        UserDataManager.UpdateMusicResults(/* … */);
        if (x1 == 0) goto B17;
        UserDataManager.CreateMusicVocals(/* … */);
        UnresolvedCall();

    B17:
        UserDataManager.UpdateShopList(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x22 == 0) goto B23;
        if (x0 != 0) goto B22;
        UnresolvedCall();
        CallConstructor<UserPracticeTicketList>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B302;

    B22:
        UnresolvedCall();

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x22 == 0) goto B29;
        if (x0 != 0) goto B28;
        UnresolvedCall();
        CallConstructor<UserSkillPracticeTicketList>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B302;

    B28:
        UnresolvedCall();

    B29:
        if (x1 == 0) goto B354;
        UnresolvedCall();

    B354:
        if (x1 == 0) goto B31;
        UnresolvedCall();

    B31:
        UserDataManager.UpdateGachas(/* … */);
        UserDataManager.UpdateGachaBonusPoints(/* … */);
        UserDataManager.UpdateUnitEpisodeStatus(/* … */);
        UserDataManager.UpdateSpecialEpisodeStatus(/* … */);
        UserDataManager.UpdateCharacterProfileEpisodeStatus(/* … */);
        UserDataManager.UpdateUnitList(/* … */);
        if (x1 == 0) goto B33;
        UnresolvedCall();

    B33:
        if (x1 == 0) goto B35;
        UnresolvedCall();

    B35:
        if (x1 == 0) goto B37;
        UnresolvedCall();

    B37:
        UserDataManager.UpdateMaterialExchanges(/* … */);
        UserDataManager.UpdateGachaCeilExchanges(/* … */);
        UserDataManager.UpdateGachaCeilItems(/* … */);
        UserDataManager.UpdateGachaCeilExchangeSubstituteCosts(/* … */);
        if (x1 == 0) goto B343;
        UnresolvedCall();

    B343:
        if ((w8 & (1UL << 0)) != 0) goto B345;
        UnresolvedCall();
        UnresolvedCall();

    B345:
        if (x22 == 0) goto B39;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();

    B41:
        if (x22 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        if (x1 == 0) goto B45;
        UnresolvedCall();

    B45:
        if (x1 == 0) goto B257;
        if (x19 == 0) goto B302;
        UnresolvedCall();
        if (x1 == 0) goto B258;

    B48:
        UnresolvedCall();
        if (x1 == 0) goto B50;

    B49:
        UnresolvedCall();

    B50:
        UserDataManager.UpdateStamps(/* … */);
        UserDataManager.UpdateFavoriteStampTabs(/* … */);
        UserDataManager.UpdateFavoriteStamps(/* … */);
        if (x1 == 0) goto B52;
        UnresolvedCall();

    B52:
        UserDataManager.UpdateCostume3DStatuses(/* … */);
        UserDataManager.UpdateCostume3DShopItems(/* … */);
        UserDataManager.UpdateCharacters(/* … */);
        UserDataManager.UpdateCharacterMission(/* … */);
        UserDataManager.UpdateMissionStatus(/* … */);
        UserDataManager.UpdateCharacterMissionStatus(/* … */);
        UserDataManager.UpdateNormalMission(/* … */);
        UserDataManager.UpdateBeginnerMission(/* … */);
        UserDataManager.UpdateBeginnerMissionV2(/* … */);
        UserDataManager.UpdateLiveMission(/* … */);
        UserDataManager.UpdateHonorMission(/* … */);
        UserDataManager.UpdateEventMission(/* … */);
        if (x1 == 0) goto B356;
        UnresolvedCall();

    B356:
        UserDataManager.UpdateHonor(/* … */);
        UserDataManager.UpdateBondsHonor(/* … */);
        UserDataManager.UpdateBondsHonorWord(/* … */);
        UserDataManager.UpdateHonorBackground(/* … */);
        UserDataManager.UpdateHonorWord(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        UnresolvedCall();

    B56:
        if (x22 == 0) goto B58;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B58:
        if (x1 == 0) goto B60;
        UnresolvedCall();

    B60:
        UserDataManager.UpdateChallengeLiveStatus(/* … */);
        UserDataManager.UpdateChallengeLiveSoloDeck(/* … */);
        UserDataManager.UpdateChallengeLiveSoloStage(/* … */);
        UserDataManager.UpdateChallengeLiveSoloResult(/* … */);
        UserDataManager.UpdateChallengeLiveSoloHighScoreReward(/* … */);
        if (x1 == 0) goto B62;
        UnresolvedCall();

    B62:
        UserDataManager.UpdateVirtualShops(/* … */);
        UserDataManager.UpdateVirtualLiveScheduleStatus(/* … */);
        UserDataManager.UpdateVirtualLiveBeginnerScheduleStatus(/* … */);
        UserDataManager.UpdateArchiveVirtualLiveStatus(/* … */);
        UserDataManager.UpdateVirtualLiveReward(/* … */);
        if (x1 == 0) goto B64;
        UnresolvedCall();

    B64:
        if (x1 == 0) goto B66;
        UnresolvedCall();

    B66:
        if (x1 == 0) goto B68;
        UnresolvedCall();

    B68:
        if (x1 == 0) goto B70;
        UnresolvedCall();

    B70:
        if (x1 == 0) goto B72;
        UnresolvedCall();

    B72:
        if (x1 == 0) goto B74;
        UnresolvedCall();

    B74:
        if (x1 == 0) goto B76;
        UnresolvedCall();

    B76:
        if (x1 == 0) goto B78;
        UnresolvedCall();

    B78:
        if (x1 == 0) goto B80;
        UnresolvedCall();

    B80:
        if (x1 == 0) goto B82;
        UnresolvedCall();

    B82:
        UserDataManager.UpdateReleaseConditions(/* … */);
        UnresolvedCall();
        UserDataManager.UpdateOneTimeBehaviors(/* … */);
        UserDataManager.UpdateCharacterLiveUsageCounts(/* … */);
        if (x1 == 0) goto B84;
        UnresolvedCall();

    B84:
        if (x23 == 0) goto B86;
        UnresolvedCall();

    B86:
        if (x22 == 0) goto B88;
        UnresolvedCall();

    B88:
        if (x1 == 0) goto B90;
        UnresolvedCall();

    B90:
        UserDataManager.UpdatePanelMissionSheet(/* … */);
        if (x1 == 0) goto B92;
        UnresolvedCall();

    B92:
        if (x1 == 0) goto B94;
        UnresolvedCall();
        UserDataManager.UpdateUserPanelMissions(/* … */);

    B94:
        if (x1 == 0) goto B96;
        UnresolvedCall();

    B96:
        if ((w8 & (1UL << 0)) != 0) goto B98;
        UnresolvedCall();
        UnresolvedCall();

    B98:
        if (x22 == 0) goto B100;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B100:
        UserDataManager.UpdateMusicAchievements(/* … */);
        if (x1 == 0) goto B102;
        UnresolvedCall();

    B102:
        if (x1 == 0) goto B104;
        UnresolvedCall();

    B104:
        UserDataManager.UpdateUserColorfulPassV2(/* … */);
        UserDataManager.UpdateUserFriends(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B106;
        UnresolvedCall();
        UnresolvedCall();

    B106:
        if (x22 == 0) goto B362;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B362:
        UserDataManager.UpdateEvent(/* … */);
        UserDataManager.UpdateEventItem(/* … */);
        UserDataManager.UpdateEvenExchange(/* … */);
        UserDataManager.UpdateEvenEpisodeStatus(/* … */);
        UserDataManager.UpdatePairEpisodeStatus(/* … */);
        UserDataManager.UpdateArchiveEventEpisodeStatus(/* … */);
        if (x1 == 0) goto B342;
        UnresolvedCall();

    B342:
        UserDataManager.UpdateUserCheerfulCarnivals(/* … */);
        UserDataManager.UpdateUserCheerfulCarnivalBehaviours(/* … */);
        UserDataManager.UpdateUserCheerfulCarnivalResultReward(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B110;
        UnresolvedCall();
        UnresolvedCall();

    B110:
        if (x22 == 0) goto B112;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B112:
        if ((w8 & (1UL << 0)) != 0) goto B114;
        UnresolvedCall();
        UnresolvedCall();

    B114:
        if (x22 == 0) goto B116;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B116:
        UserDataManager.UpdateCustomProfile(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B118;
        UnresolvedCall();

    B118:
        if (x22 != 0) goto B120;
        UnresolvedCall();
        CallConstructor<BillingRefundPenalty>(/* … */);

    B120:
        UnresolvedCall();
        UserDataManager.UpdateBillingRefund(/* … */);
        UserDataManager.UpdateStreamingLiveTickets(/* … */);
        UserDataManager.UpdateVirtualLivePamphlets(/* … */);
        UserDataManager.UpdateUserUsedStreamingLiveTickets(/* … */);
        if (x1 == 0) goto B122;
        UnresolvedCall();

    B122:
        if (x1 == 0) goto B124;
        UnresolvedCall();

    B124:
        if (x1 == 0) goto B126;
        UnresolvedCall();

    B126:
        if (x1 == 0) goto B128;
        UnresolvedCall();

    B128:
        if (x1 == 0) goto B130;
        UnresolvedCall();

    B130:
        if (x1 == 0) goto B132;
        UnresolvedCall();

    B132:
        if (x1 == 0) goto B347;
        UnresolvedCall();
        if (x8 == 0) goto B302;

    B347:
        if (x1 == 0) goto B134;
        UnresolvedCall();

    B134:
        if (x1 == 0) goto B136;
        UnresolvedCall();

    B136:
        if (x1 == 0) goto B138;
        UnresolvedCall();

    B138:
        if (x1 == 0) goto B140;
        UnresolvedCall();

    B140:
        if (x1 == 0) goto B142;
        UnresolvedCall();

    B142:
        if (x1 == 0) goto B144;
        UnresolvedCall();

    B144:
        if (x1 == 0) goto B146;
        UnresolvedCall();

    B146:
        if (x1 == 0) goto B148;
        UnresolvedCall();

    B148:
        if (x1 == 0) goto B150;
        UnresolvedCall();

    B150:
        if (x1 == 0) goto B152;
        UnresolvedCall();

    B152:
        if (x1 == 0) goto B154;
        UnresolvedCall();

    B154:
        if (x1 == 0) goto B156;
        UnresolvedCall();

    B156:
        if (x1 == 0) goto B158;
        UnresolvedCall();

    B158:
        if (x1 == 0) goto B160;
        UnresolvedCall();

    B160:
        if (x1 == 0) goto B162;
        UnresolvedCall();

    B162:
        if (x1 == 0) goto B164;
        UnresolvedCall();

    B164:
        if (x1 == 0) goto B166;
        UnresolvedCall();
        UserDataManager.UpdateMissionRequireData(/* … */);

    B166:
        if (x1 == 0) goto B168;
        UnresolvedCall();

    B168:
        if (x1 == 0) goto B170;
        UnresolvedCall();

    B170:
        if (x1 == 0) goto B172;
        UnresolvedCall();

    B172:
        if (x1 == 0) goto B174;
        UnresolvedCall();

    B174:
        if (x1 == 0) goto B357;
        UnresolvedCall();

    B357:
        if (x1 == 0) goto B176;
        UnresolvedCall();

    B176:
        if ((w8 & (1UL << 0)) != 0) goto B178;
        UnresolvedCall();

    B178:
        if (x22 == 0) goto B181;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B302;
        Mysekai.MysekaiTopicsManager.AddTopicIfNeeded(/* … */);

    B181:
        if (x1 == 0) goto B183;
        UnresolvedCall();

    B183:
        if (x1 == 0) goto B185;
        UnresolvedCall();

    B185:
        if (x1 == 0) goto B187;
        UnresolvedCall();

    B187:
        if (x1 == 0) goto B189;
        UnresolvedCall();

    B189:
        if (x1 == 0) goto B191;
        UnresolvedCall();

    B191:
        if (x1 == 0) goto B193;
        UnresolvedCall();

    B193:
        if (x1 == 0) goto B195;
        UnresolvedCall();

    B195:
        if (x1 == 0) goto B197;
        UnresolvedCall();

    B197:
        if (x1 == 0) goto B199;
        UnresolvedCall();

    B199:
        if (x1 == 0) goto B201;
        UnresolvedCall();

    B201:
        if (x1 == 0) goto B203;
        UnresolvedCall();

    B203:
        if (x1 == 0) goto B205;
        UnresolvedCall();

    B205:
        if (x1 == 0) goto B207;
        UnresolvedCall();

    B207:
        if (x1 == 0) goto B209;
        UnresolvedCall();

    B209:
        if (x1 == 0) goto B211;
        UnresolvedCall();

    B211:
        if (x24 == 0) goto B217;
        if (x8 != 0) goto B214;
        UnresolvedCall();

    B214:
        UnresolvedCall();
        UserDataManager.UpdateMissionRequireData(/* … */);
        if (x8 == 0) goto B216;
        CallIndirect(x9);

    B216:
        UnresolvedCall();

    B217:
        if (x1 == 0) goto B219;
        UnresolvedCall();

    B219:
        if (x1 == 0) goto B221;
        UnresolvedCall();

    B221:
        if (x1 == 0) goto B223;
        UnresolvedCall();

    B223:
        if (x1 == 0) goto B225;
        UnresolvedCall();

    B225:
        if (x1 == 0) goto B227;
        UnresolvedCall();

    B227:
        if (x1 == 0) goto B359;
        UnresolvedCall();

    B359:
        if (x1 == 0) goto B229;
        UnresolvedCall();

    B229:
        UserDataManager.UpdateUserAdRewards(/* … */);
        if (x1 == 0) goto B231;
        UnresolvedCall();

    B231:
        if (x1 == 0) goto B233;
        UnresolvedCall();

    B233:
        if (x1 == 0) goto B235;
        UnresolvedCall();

    B235:
        if (x1 == 0) goto B237;
        UnresolvedCall();

    B237:
        if (x1 == 0) goto B239;
        UnresolvedCall();

    B239:
        if (x1 == 0) goto B241;
        UnresolvedCall();

    B241:
        if (x1 == 0) goto B349;
        UnresolvedCall();

    B349:
        if (x1 == 0) goto B361;
        UnresolvedCall();

    B361:
        UserDataManager.UpdateUserVirtualLiveTotalCheerPointRewards(/* … */);
        if (x1 == 0) goto B363;
        UnresolvedCall();

    B363:
        if (x1 == 0) goto B364;
        UnresolvedCall();
        UnresolvedCall();

    B364:
        UserDataManager.UpdateUserCardMemorialization(/* … */);
        UserDataManager.UpdateUserCardMemorializationMission(/* … */);
        if (x1 == 0) goto B245;
        UnresolvedCall();

    B245:
        if (w8 != 0) goto B247;
        UnresolvedCall();

    B247:
        _ = ScreenManager.ExistsInstance;
        if ((w0 & (1UL << 0)) == 0) goto B299;
        if (w8 != 0) goto B250;
        UnresolvedCall();

    B250:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B303;
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B299;
        if (x8 == 0) goto B266;
        if (x23 == 0) goto B304;
        UnresolvedCall();
        if (w0 == 0) goto B260;
        // cmp w2, #1
        if (ArmCondition.LT) goto B261;
        System.Array.Clear(/* … */);
        goto B261;

    B257:
        UnresolvedCall();
        if (x1 != 0) goto B48;

    B258:
        UnresolvedCall();
        if (x1 != 0) goto B49;
        goto B50;

    B260:

    B261:
        if (w8 != 0) goto B263;
        UnresolvedCall();

    B263:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B305;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B266;
        ScreenLayerInsertNoti.UpdateCharacterMissionData(/* … */);

    B266:
        if (x8 == 0) goto B272;
        if (w8 != 0) goto B269;
        UnresolvedCall();

    B269:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B306;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B272;
        ScreenLayerInsertNoti.UpdateNormalMissionData(/* … */);

    B272:
        if (x8 == 0) goto B278;
        if (w8 != 0) goto B275;
        UnresolvedCall();

    B275:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B307;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B278;
        ScreenLayerInsertNoti.UpdateBeginnerMissionData(/* … */);

    B278:
        if (x8 == 0) goto B284;
        if (w8 != 0) goto B281;
        UnresolvedCall();

    B281:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B308;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B284;
        ScreenLayerInsertNoti.UpdateBeginnerMissionV2Data(/* … */);

    B284:
        if (x8 == 0) goto B290;
        if (w8 != 0) goto B287;
        UnresolvedCall();

    B287:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B309;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B290;
        ScreenLayerInsertNoti.UpdateHonorMissionData(/* … */);

    B290:
        if (x8 == 0) goto B299;
        if (w8 != 0) goto B293;
        UnresolvedCall();

    B293:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B310;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 != 0) goto B296;
        UnresolvedCall();

    B296:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B299;
        if (x21 == 0) goto B311;
        ScreenLayerInsertNoti.UpdateEventMissionData(/* … */);

    B299:
        if (w20 == 0) goto B301;

    B300:

    B301:
        return;

    B302:
        UnresolvedCall();

    B303:
        UnresolvedCall();
        goto B338;

    B304:
        UnresolvedCall();
        goto B338;

    B305:
        UnresolvedCall();
        goto B338;

    B306:
        UnresolvedCall();
        goto B338;

    B307:
        UnresolvedCall();
        goto B338;

    B308:
        UnresolvedCall();
        goto B338;

    B309:
        UnresolvedCall();
        goto B338;

    B310:
        UnresolvedCall();
        goto B338;

    B311:
        UnresolvedCall();
        goto B338;
        goto B331;
        goto B331;
        goto B331;
        goto B331;
        goto B331;
        goto B331;
        goto B331;
        goto B331;
        goto B331;
        goto B331;
        goto B331;
        goto B331;
        goto B331;
        goto B331;
        goto B331;
        goto B331;
        goto B331;
        goto B331;
        goto B331;

    B331:
        // cmp w1, #1
        if (ArmCondition.NE) goto B339;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B337;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B335;
        UnresolvedCall();

    B335:
        CP.LogUtility.LogException(/* … */);
        if (w20 != 0) goto B300;
        goto B301;

    B337:
        UnresolvedCall();
        UnresolvedCall();

    B338:
        UnresolvedCall();

    B339:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateArchiveEventEpisodeStatus(UserArchiveEventEpisodeStatus[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateArchiveVirtualLiveStatus(UserArchiveVirtualLiveStatus[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void UpdateAreaList(UserArea[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x0 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<UserAreaList>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        DeckUtility.GetAreaItemBuffList(/* … */);
        TailCall(Unresolved);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateAutoLive(UserAutoLive updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateAvatar(UserAvatar updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateAvatarAccessories(UserAvatarAccessory[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateAvatarCoordinates(UserAvatarCoordinate[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateAvatarCostumes(UserAvatarCostume[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateAvatarMotionFavorites(UserAvatarMotionFavorite[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateAvatarMotions(UserAvatarMotion[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateAvatarSkinColors(UserAvatarSkinColor[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateBeginnerMission(UserBeginnerMission[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x0 != 0) goto B12;
        UnresolvedCall();
        CallConstructor<UserBeginnerMissionList>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B7:
        if (x2 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B7;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void UpdateBeginnerMissionV2(UserBeginnerMissionV2[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x0 != 0) goto B12;
        UnresolvedCall();
        CallConstructor<UserBeginnerMissionV2List>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B7:
        if (x2 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B7;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void UpdateBillingPenalty(BillingRefundPenalty updateData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x20 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        if (x20 != 0) goto B2;

    B5:
        UnresolvedCall();
        CallConstructor<BillingRefundPenalty>(/* … */);
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void UpdateBillingRefund(List<UserBillingRefund> updateDatas)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UserBillingRefund>(/* … */);
        if (x21 == 0) goto B8;
        if (x20 == 0) goto B8;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void UpdateBondList(UserBonds[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if (x20 == 0) goto B15;
        if (x0 != 0) goto B18;
        UnresolvedCall();
        CallConstructor<UserBondList>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B18:
        UnresolvedCall();
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x8 != 0) goto B9;
        goto B16;

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B16;

    B9:
        if (x20 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B12:
        if (x2 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B12;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void UpdateBondsHonor(UserBondsHonor[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateBondsHonorWord(UserBondsHonorWord[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateBoostItems(UserBoostItem[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateCardList(UserCard[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        if (x21 == 0) goto B17;
        if (x0 != 0) goto B20;
        UnresolvedCall();
        CallConstructor<UserCardList>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B20:
        UserCardList.set_userCards(/* … */);
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x8 != 0) goto B21;
        goto B18;

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B18;

    B21:
        if (x20 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B12:
        if (x2 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B12;

    B15:
        if (x8 == 0) goto B17;
        CallIndirect(x9);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void UpdateChallengeLivePlayDay(UserChallengeLivePlayDay updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateChallengeLiveSoloDeck(UserChallengeLiveSoloDeck[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateChallengeLiveSoloHighScoreReward(UserChallengeLiveHighScoreReward[] updateData)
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
        if (x19 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B5:
        if (x0 == 0) goto B14;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x21 == 0) goto B14;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B10:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.LT) goto B5;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void UpdateChallengeLiveSoloResult(UserChallengeLiveSoloResult[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateChallengeLiveSoloStage(UserChallengeLiveSoloStage[] updateData)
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
        if (x19 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B5:
        if (x0 == 0) goto B15;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x22 == 0) goto B15;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B10:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        // cmp w25, w8
        if (ArmCondition.LT) goto B5;

    B13:
        UnresolvedCall();

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void UpdateChallengeLiveStatus(UserChallengeLivePlayStatus[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateCharacterCostume3Ds(UserCharacterCostume3D[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateCharacterLiveUsageCounts(UserCharacterLiveUsageCount[] updateData)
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
        if (x19 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B5:
        if (x0 == 0) goto B14;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x21 == 0) goto B14;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B10:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.LT) goto B5;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void UpdateCharacterMission(UserCharacterMissionV2[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x21 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateCharacterMissionStatus(UserCharacterMissionV2Status[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x21 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateCharacterProfileEpisodeStatus(UserEpisodeStatus[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateCharacters(UserCharacter[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        UnresolvedCall();

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void UpdateColorfulPass(UserColorfulPassReceiveResponse response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        if (x20 != 0) goto B5;

    B4:
        UnresolvedCall();
        CallConstructor<UserColorfulPass>(/* … */);

    B5:
        if (x19 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void UpdateComboCutin(UserMultiIngameCutins updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateConfig(UserConfig updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateCostume3DShopItems(UserCostume3DShopItem[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateCostume3DStatuses(UserCostume3DStatus[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void UpdateCurrentJoinSceneTimeStamp(long timestamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp x19, #0
        if (ArmCondition.LE) goto B4;
        return;

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogError);

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    private void UpdateCustomMusicScoreBookmark(CustomMusicScoreBookmarkListResponse data)
    {
        if (x1 == 0) goto B2;
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateCustomMusicScoreBookmarkPlayResult(string customMusicScoreId, string playResult)
    {
        // Generated implementations: 2, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass733_0>(/* … */);
        if (x22 == 0) goto B29;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicUtility.GetClearStatusFromPlayResult(/* … */);
        if (x8 == 0) goto B29;
        if (x23 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x24 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (w8 == 0) goto B14;
        MusicUtility.GetClearStatusFromPlayResult(/* … */);
        // cmp w21, w0
        if (ArmCondition.LE) goto B15;

    B11:
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x8 != 0) goto B16;
        goto B29;

    B14:
        UnresolvedCall();
        MusicUtility.GetClearStatusFromPlayResult(/* … */);
        // cmp w21, w0
        if (ArmCondition.GT) goto B11;

    B15:
        if (x8 == 0) goto B29;

    B16:
        if (x23 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x23 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (w8 == 0) goto B25;
        MusicUtility.GetClearStatusFromPlayResult(/* … */);
        // cmp w21, w0
        if (ArmCondition.LE) goto B26;

    B21:
        if (x0 == 0) goto B29;
        UnresolvedCall();
        goto B27;

    B23:
        if ((w26 & (1UL << 0)) != 0) goto B27;
        goto B28;

    B25:
        UnresolvedCall();
        MusicUtility.GetClearStatusFromPlayResult(/* … */);
        // cmp w21, w0
        if (ArmCondition.GT) goto B21;

    B26:
        if (w26 == 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public void UpdateCustomMusicScorePlayResult(string customMusicScoreId, string playResult)
    {
        UserDataManager.UpdateCustomMusicScoreUserPlayResult(/* … */);
        if (x8 == 0) goto B2;
        TailCall(Sekai.UserDataManager.UpdateCustomMusicScoreBookmarkPlayResult);

    B2:
        return;
    }

    private void UpdateCustomMusicScorePublished(List<UserCustomMusicScorePublishedResponse> data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateCustomMusicScoreUserPlayResult(string customMusicScoreId, string playResult)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass732_0>(/* … */);
        if (x22 == 0) goto B13;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicUtility.GetClearStatusFromPlayResult(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x20 == 0) goto B10;
        if (w8 == 0) goto B11;
        MusicUtility.GetClearStatusFromPlayResult(/* … */);
        // cmp w21, w0
        if (ArmCondition.LE) goto B10;

    B9:
        UnresolvedCall();

    B10:
        return;

    B11:
        UnresolvedCall();
        MusicUtility.GetClearStatusFromPlayResult(/* … */);
        // cmp w21, w0
        if (ArmCondition.GT) goto B9;
        goto B10;

    B13:
        UnresolvedCall();
    }

    private void UpdateCustomProfile(UserCustomProfile[] profiles, UserCustomProfileCard[] cards, UserCustomProfileResource[] resources, UserCustomProfileResourceUsages[] resourceUsages)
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
        if (x23 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B4:
        UnresolvedCall();
        goto B6;

    B5:
        if (x9 == 0) goto B18;

    B6:
        if (x22 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B8:
        UnresolvedCall();
        goto B10;

    B9:
        if (x9 == 0) goto B19;

    B10:
        if (x21 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B12:
        UnresolvedCall();
        goto B14;

    B13:
        if (x9 == 0) goto B20;

    B14:
        if (x20 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B16:
        if (x9 == 0) goto B21;
        return;

    B18:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B4;

    B19:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B8;

    B20:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B12;

    B21:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private void UpdateDeckList(UserDeck[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (x0 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<UserDeckList>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B5:
        TailCall(Unresolved);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void UpdateEvenEpisodeStatus(UserEventEpisodeStatus[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateEvenExchange(UserEventExchange[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateEvent(UserEvent[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateEventItem(UserEventItem[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B5;

    B8:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void UpdateEventMission(UserEventMission[] updateData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (x8 == 0) goto B5;

    B2:
        if (x19 != 0) goto B6;
        goto B12;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B12;

    B6:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B9:
        if (x2 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B9;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void UpdateFavoriteStampTabs(UserStampFavoriteTabs[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateFavoriteStamps(UserStampFavorite[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B12;
        goto B15;

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        // cmp w8, #1
        if (ArmCondition.GE) goto B12;
        goto B15;

    B11:
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B12:

    B13:
        if (x0 == 0) goto B16;
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.LT) goto B13;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void UpdateFixCostume(UserFixCostume[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateGUserGiftGachaWish(UserGiftGachaWish[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateGachaBonusPoint(UserGachaBonusPoint updateData)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass559_0>(/* … */);
        if (x22 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x21 != 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        // cmn w1, #1
        if (ArmCondition.EQ) goto B11;
        if (x0 == 0) goto B13;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item);

    B10:
        return;

    B11:
        if (x0 == 0) goto B13;
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    private void UpdateGachaBonusPoints(UserGachaBonusPoint[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B12;
        goto B15;

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        // cmp w8, #1
        if (ArmCondition.GE) goto B12;
        goto B15;

    B11:
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B12:

    B13:
        if (x0 == 0) goto B16;
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.LT) goto B13;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void UpdateGachaCeilExchangeSubstituteCosts(UserGachaCeilExchangeSubstituteCost[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateGachaCeilExchanges(UserGachaCeilExchange[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateGachaCeilItems(UserGachaCeilItem[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void UpdateGachaTicket(UserGachaTicket[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateGachaWish(UserGachaWish[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B4:
        return;
    }

    private void UpdateGachas(UserGacha[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x21 == 0) goto B12;
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateHomeBanners(UserHomeBanner[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateHonor(UserHonor[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateHonorBackground(UserHonorBackground[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateHonorMission(UserHonorMission[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateHonorWord(UserHonorWord[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void UpdateInherits(UserInherit updateDataIPass, UserPlatformInherit userDataAndroid, UserPlatformInherit userDataIOS)
    {
        if (x1 == 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B4;
        UnresolvedCall();

    B4:
        if (x19 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        return;
    }

    private void UpdateLiveMission(UserLiveMission[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateLoginBonus(UserLoginBonus[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateMaterialExchanges(UserMaterialExchange[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateMaterialList(UserMaterial[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateMissionRequireData()
    {
        // Generated implementations: 1, 48 bytes total.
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

    B2:
        if (x0 == 0) goto B122;
        Mysekai.MysekaiMissionRequireData.Reset(/* … */);
        if (x8 == 0) goto B282;
        Mysekai.MysekaiMissionUtility.GetChildMissions(/* … */);
        if (x0 == 0) goto B124;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B281;
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass982_0>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B299;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B299:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B396;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        if (w8 != 0) goto B6;
        if (x8 == 0) goto B397;
        // cmp w9, #0xa
        if (ArmCondition.GT) goto B306;
        // cmp w9, #4
        if (ArmCondition.GT) goto B311;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B59;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B46;
        // cmp w9, #4
        if (ArmCondition.EQ) goto B101;
        goto B6;

    B306:
        // cmp w9, #0xd
        if (ArmCondition.GT) goto B315;
        // cmp w9, #0xb
        if (ArmCondition.EQ) goto B45;
        // cmp w9, #0xc
        if (ArmCondition.EQ) goto B66;
        // cmp w9, #0xd
        if (ArmCondition.EQ) goto B18;
        goto B6;

    B311:
        // cmp w9, #5
        if (ArmCondition.EQ) goto B318;
        // cmp w9, #8
        if (ArmCondition.EQ) goto B326;
        // cmp w9, #0xa
        if (ArmCondition.NE) goto B6;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B411;
        UnresolvedCall();

    B411:
        UnresolvedCall();
        CallConstructor<UserDataManager.<RegisterPutMissionTagFixtures>d__989>(/* … */);
        if (x22 == 0) goto B123;
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        goto B6;

    B315:
        // cmp w9, #0xe
        if (ArmCondition.EQ) goto B29;
        // cmp w9, #0xf
        if (ArmCondition.EQ) goto B96;
        // cmp w9, #0x11
        if (ArmCondition.NE) goto B6;
        if (x9 == 0) goto B131;
        if (x0 == 0) goto B130;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x9 == 0) goto B154;
        if (x8 == 0) goto B153;
        if (x0 == 0) goto B152;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B6;

    B59:
        if (x9 == 0) goto B147;
        if (x0 == 0) goto B146;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x9 == 0) goto B173;
        if (x8 == 0) goto B172;
        if (x0 == 0) goto B171;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B6;

    B45:
        UserDataManager.RegisterMissionRequirePutFixture(/* … */);
        goto B6;

    B318:
        UserDataManager.RegisterMissionRequireFixture(/* … */);
        goto B6;

    B29:
        UserDataManager.RegisterMissionRequirePutFixtureBySite(/* … */);
        goto B6;

    B46:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B145;
        if (x0 == 0) goto B144;
        MasterDataManager.GetMasterMysekaiMissionMysekaiFixtureGroup(/* … */);
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B392:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B98;
        if ((w9 & (1UL << 0)) != 0) goto B323;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B324;
        goto B56;

    B323:
        if ((w9 & (1UL << 0)) != 0) goto B56;

    B324:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B114;
        UserDataManager.RegisterMissionRequireFixture(/* … */);
        goto B392;

    B66:
        if (x9 == 0) goto B140;
        if (x0 == 0) goto B139;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B73;
        if (x8 == 0) goto B157;
        if (x9 == 0) goto B156;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B155;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B73:
        if (x9 == 0) goto B138;
        if (x8 == 0) goto B137;
        if (x0 == 0) goto B136;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B135;
        if (x0 == 0) goto B134;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B85;
        if (x9 == 0) goto B162;
        if (x8 == 0) goto B161;
        if (x0 == 0) goto B160;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B159;
        if (x0 == 0) goto B158;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B85:
        if (x8 == 0) goto B133;
        // cmp w9, #5
        if (ArmCondition.NE) goto B6;
        if (x9 == 0) goto B165;
        if (x0 == 0) goto B164;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B163;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x9 == 0) goto B177;
        if (x8 == 0) goto B176;
        if (x0 == 0) goto B175;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B174;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B6;

    B326:
        if (x9 == 0) goto B143;
        if (x0 == 0) goto B142;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B333;
        if (x9 == 0) goto B168;
        if (x8 == 0) goto B167;
        if (x0 == 0) goto B166;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B333:
        if (x8 == 0) goto B141;
        // cmp w8, #5
        if (ArmCondition.NE) goto B6;
        if (x8 == 0) goto B170;
        if (x0 == 0) goto B169;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x8 == 0) goto B179;
        if (x0 == 0) goto B178;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B6;

    B96:
        if (x8 == 0) goto B132;
        goto B6;

    B98:

    B99:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B151;
        if (w24 == 0) goto B6;

    B101:
        if (x9 == 0) goto B129;
        if (x8 == 0) goto B128;
        if (x0 == 0) goto B127;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B109;
        if (x9 == 0) goto B150;
        if (x8 == 0) goto B149;
        if (x0 == 0) goto B148;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B109:
        if (x8 == 0) goto B126;
        if ((w8 & (1UL << 0)) != 0) goto B412;
        UnresolvedCall();

    B412:
        UnresolvedCall();
        CallConstructor<UserDataManager.<RegisterMissionTagFixtures>d__988>(/* … */);
        if (x22 == 0) goto B125;
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        goto B6;

    B114:
        UnresolvedCall();
        goto B291;
        goto B395;
        goto B395;
        goto B395;

    B395:
        // cmp w24, #1
        if (ArmCondition.NE) goto B342;
        UnresolvedCall();
        UnresolvedCall();
        goto B99;

    B396:
        UnresolvedCall();
        goto B291;

    B397:
        UnresolvedCall();
        goto B291;

    B122:
        UnresolvedCall();
        goto B291;

    B123:
        UnresolvedCall();
        goto B291;

    B124:
        UnresolvedCall();
        goto B291;

    B125:
        UnresolvedCall();
        goto B291;

    B126:
        UnresolvedCall();
        goto B291;

    B127:
        UnresolvedCall();
        goto B291;

    B128:
        UnresolvedCall();
        goto B291;

    B129:
        UnresolvedCall();
        goto B291;

    B130:
        UnresolvedCall();
        goto B291;

    B131:
        UnresolvedCall();
        goto B291;

    B132:
        UnresolvedCall();
        goto B291;

    B133:
        UnresolvedCall();
        goto B291;

    B134:
        UnresolvedCall();
        goto B291;

    B135:
        UnresolvedCall();
        goto B291;

    B136:
        UnresolvedCall();
        goto B291;

    B137:
        UnresolvedCall();
        goto B291;

    B138:
        UnresolvedCall();
        goto B291;

    B139:
        UnresolvedCall();
        goto B291;

    B140:
        UnresolvedCall();
        goto B291;

    B141:
        UnresolvedCall();
        goto B291;

    B142:
        UnresolvedCall();
        goto B291;

    B143:
        UnresolvedCall();
        goto B291;

    B144:
        UnresolvedCall();
        goto B291;

    B145:
        UnresolvedCall();
        goto B291;

    B146:
        UnresolvedCall();
        goto B291;

    B147:
        UnresolvedCall();
        goto B291;

    B148:
        UnresolvedCall();
        goto B291;

    B149:
        UnresolvedCall();
        goto B291;

    B150:
        UnresolvedCall();
        goto B291;

    B151:
        UnresolvedCall();
        goto B291;

    B152:
        UnresolvedCall();
        goto B291;

    B153:
        UnresolvedCall();
        goto B291;

    B154:
        UnresolvedCall();
        goto B291;

    B155:
        UnresolvedCall();
        goto B291;

    B156:
        UnresolvedCall();
        goto B291;

    B157:
        UnresolvedCall();
        goto B291;

    B158:
        UnresolvedCall();
        goto B291;

    B159:
        UnresolvedCall();
        goto B291;

    B160:
        UnresolvedCall();
        goto B291;

    B161:
        UnresolvedCall();
        goto B291;

    B162:
        UnresolvedCall();
        goto B291;

    B163:
        UnresolvedCall();
        goto B291;

    B164:
        UnresolvedCall();
        goto B291;

    B165:
        UnresolvedCall();
        goto B291;

    B166:
        UnresolvedCall();
        goto B291;

    B167:
        UnresolvedCall();
        goto B291;

    B168:
        UnresolvedCall();
        goto B291;

    B169:
        UnresolvedCall();
        goto B291;

    B170:
        UnresolvedCall();
        goto B291;

    B171:
        UnresolvedCall();
        goto B291;

    B172:
        UnresolvedCall();
        goto B291;

    B173:
        UnresolvedCall();
        goto B291;

    B174:
        UnresolvedCall();
        goto B291;

    B175:
        UnresolvedCall();
        goto B291;

    B176:
        UnresolvedCall();
        goto B291;

    B177:
        UnresolvedCall();
        goto B291;

    B178:
        UnresolvedCall();
        goto B291;

    B179:
        UnresolvedCall();
        goto B291;

    B342:
        UnresolvedCall();
        goto B401;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B403;
        goto B384;
        goto B384;
        goto B403;
        goto B384;
        goto B403;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;
        goto B384;

    B384:

    B401:
        // cmp w24, #1
        if (ArmCondition.NE) goto B402;
        UnresolvedCall();
        UnresolvedCall();

    B281:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B283;

    B282:
        return;

    B283:
        UnresolvedCall();
        goto B291;

    B402:
        UnresolvedCall();
        // cmp w24, #1
        if (ArmCondition.NE) goto B292;

    B286:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B290;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B289;
        UnresolvedCall();

    B289:
        CP.LogUtility.LogException(/* … */);
        goto B282;

    B290:
        UnresolvedCall();
        UnresolvedCall();

    B291:
        UnresolvedCall();

    B292:
        UnresolvedCall();
        UnresolvedCall();

    B403:
        // cmp w24, #1
        if (ArmCondition.EQ) goto B286;
        goto B292;
    }

    private void UpdateMissionStatus(UserMissionStatus[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x21 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateMultiLivePenalty(UserMultiLivePenalty updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateMusicAchievements(UserMusicAchievement[] achievements)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B4:
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;
    }

    private void UpdateMusicList(UserMusic[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        if (x0 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<UserMusicList>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void UpdateMusicMyList(UserMusicMyList[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateMusicResults(UserMusicResult[] updateData)
    {
        // Generated implementations: 2, 200 bytes total.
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
        if (x20 == 0) goto B20;
        if (x0 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<UserMusicList>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B5:
        UnresolvedCall();
        if (w8 == 0) goto B8;
        if (x21 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x21 != 0) goto B18;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;
        TailJumpIndirect(x2);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    private void UpdateMusicVocals(List<UserMusicVocal> updateData)
    {
        if (x1 == 0) goto B2;
        UserDataManager.CreateMusicVocals(/* … */);
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateMysekaiBlueprintShopItem(UserMysekaiBlueprintShopItem[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateMysekaiColorfulPass(UserMysekaiColorfulPass data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateMysekaiConvertItemHistory(UserMysekaiConvertItemHistory[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateMysekaiConvertSlot(UserMysekaiConvertSlot[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateMysekaiMission(UserMysekaiNormalMission[] data)
    {
        if (x1 == 0) goto B6;
        if (x8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UserDataManager.UpdateMissionRequireData(/* … */);
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        TailCall(Unresolved);

    B6:
        return;
    }

    public void UpdateMysekaiMissionSheet(UserMysekaiNormalMissionSheet data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateMysekaiMusicPlayFixtureSetting(UserMysekaiMusicPlayFixtureSetting[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateMysekaiMusicRecord(UserMysekaiMusicRecord[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateMysekaiPhenomena(UserMysekaiPhenomena[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateMysekaiPhoto(UserMysekaiPhoto[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateMysekaiPhotoDecoration(UserMysekaiPhotoDecoration[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateMysekaiPreset(UserMysekaiSiteHousingPresetSlot[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateMysekaiTodayPhenomena(List<MysekaiPhenomenaSchedule> mysekaiSecretPhenomenaSchedules)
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
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UserDataManager.GetTodayCurrentPhenomenaIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B9;
        if (x19 == 0) goto B22;
        // cmp w8, w1
        if (ArmCondition.LE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B22;

    B8:
        return;

    B9:
        UnresolvedCall();
        if (x19 == 0) goto B22;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B22:
        UnresolvedCall();
    }

    public void UpdateMysekaiTodayPhenomena(int phenomenaId)
    {
        if (w1 == 0) goto B2;
        UserDataManager.GetTodayCurrentPhenomenaIndex(/* … */);

    B2:
        return;
    }

    private void UpdateNewReleaseConditions(UserReleaseCondition[] updateData)
    {
        TailCall(Unresolved);
    }

    private void UpdateNormalMission(UserNormalMission[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x0 != 0) goto B12;
        UnresolvedCall();
        CallConstructor<UserNormalMissionList>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B7:
        if (x2 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B7;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void UpdateOneTimeBehaviors(UserOneTimeBehavior[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void UpdatePairEpisodeStatus(UserPairEpisodeStatus[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdatePanelMission(UserPanelMission[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdatePanelMissionAchievedElement(UserPanelMissionAchievedElement[] updateData)
    {
        if (x1 == 0) goto B2;
        UnresolvedCall();
        TailCall(Sekai.UserDataManager.UpdateUserPanelMissions);

    B2:
        return;
    }

    private void UpdatePanelMissionCampaign(UserPanelMissionCampaign[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B4:
        return;
    }

    private void UpdatePanelMissionSheet(UserPanelMissionSheet[] updateData)
    {
        if (x1 == 0) goto B5;
        UnresolvedCall();
        UserDataManager.CreateUserPanelMissionCampaigns(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B5:
        return;
    }

    private void UpdatePenlights(UserPenlight[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdatePracticeTicketList(UserPracticeTicket[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (x0 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<UserPracticeTicketList>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B5:
        TailCall(Unresolved);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void UpdatePresent(List<UserPresentData> updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateProfile(UserProfile updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateProfileHonor(UserProfileHonor[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B4:
        return;
    }

    public void UpdateRefreshableTypes(string[] updateData)
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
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
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B12;
        TailCall(Unresolved);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void UpdateReleaseConditions(UserReleaseCondition[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateShopList(UserShop[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateSkillPracticeTicketList(UserSkillPracticeTicket[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (x0 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<UserSkillPracticeTicketList>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B5:
        TailCall(Unresolved);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void UpdateSpecialEpisodeStatus(UserEpisodeStatus[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateStamps(UserStamp[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateStreamingLiveTickets(UserStreamingLiveTicket[] streamingLiveTickets)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w22 & (1UL << 0)) == 0) goto B7;
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B8;

    B5:
        if (x8 == 0) goto B10;
        return;

    B7:
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B8:
        if (x19 == 0) goto B11;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    private void UpdateUnitEpisodeStatus(UserEpisodeStatus[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateUnitList(UserUnit[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateUnprocessedOrder(UserUnprocessedOrder[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateUnreadTopics(UserTopic[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserActionSets(UserActionSet[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserAdReward(UserAdReward updateData)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass699_0>(/* … */);
        if (x22 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (x21 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        // cmn w21, #1
        if (ArmCondition.EQ) goto B21;
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B22;
        UserAdReward.UpdateDateTime(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B20:
        TailCall(Unresolved);

    B21:
        if (x0 != 0) goto B20;

    B22:
        UnresolvedCall();
    }

    public void UpdateUserAdRewards(UserAdReward[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B12;
        goto B15;

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        // cmp w8, #1
        if (ArmCondition.GE) goto B12;
        goto B15;

    B11:
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B12:

    B13:
        if (x0 == 0) goto B16;
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.LT) goto B13;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void UpdateUserBeginnerMissionBehavior(UserBeginnerMissionBehavior data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserBirthdayParties(UserBirthdayParty[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateUserBlockList(UserBlockData[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B4:
        return;
    }

    private void UpdateUserBookmarkedEventStory(UserBookmarkedStory[] userBookmarkedStories)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateUserBoostGranteds(UserBoostGranted[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B4:
        return;
    }

    private void UpdateUserBoostReceivables(UserBoostReceivables[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B4:
        return;
    }

    private void UpdateUserBoostReceived(UserBoostReceived updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateUserCardMemorialization(UserCardMemorialization[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B5;

    B8:

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void UpdateUserCardMemorializationMission(UserCardMemorializationMission[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x2 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateUserCategorizedGachaWish(UserCategorizedGachaWish[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B4:
        return;
    }

    private void UpdateUserCharacterArchiveVoice(UserLiveCharacterArchiveVoice userLiveCharacterArchiveVoice)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateUserCheerfulCarnivalBehaviours(UserCheerfulCarnivalBehaviours[] behaviours)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 != 0) goto B4;
        if (x9 == 0) goto B6;

    B4:
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B7;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B7:
        return;
        goto B9;

    B9:
        // cmp w1, #1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogException);

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateUserCheerfulCarnivalResultReward(UserCheerfulCarnivalResultReward[] reward)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 != 0) goto B4;
        if (x9 == 0) goto B6;

    B4:
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B7;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B7:
        return;
        goto B9;

    B9:
        // cmp w1, #1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogException);

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateUserCheerfulCarnivals(UserCheerfulCarnival[] cheerfulCarnivals)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B6;

    B4:
        if (x9 != 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B6:
        return;
        goto B8;

    B8:
        // cmp w1, #1
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogException);

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateUserColorfulPassV2(UserColorfulPassV2 updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if (x1 == 0) goto B11;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x19 == 0) goto B12;
        TailCall(Sekai.ScreenLayerHeader.UpdateLiveBoost);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateUserCustomProfileGacha(UserCustomProfileGacha[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserEventArchiveCompleteReadRewards(UserEventArchiveCompleteReadReward[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserEventBreakTime(UserEventBreakTime updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateUserFriendInvitationCampaign(UserFriendInvitationCampaign[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateUserFriendInvitationCampaignMissionRewardCounts(UserFriendInvitationCampaignMissionRewardCounts[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateUserFriends(UserFriend[] friends)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
        goto B7;

    B7:
        // cmp w1, #1
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogException);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateUserGachaFreeResources(UserGachaFreeResource[] updateData)
    {
        if (x1 == 0) goto B7;
        if (x0 == 0) goto B8;
        TailCall(Unresolved);

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void UpdateUserGachaSelectCharacter(UserGachaSelectCharacter[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B4:
        return;
    }

    private void UpdateUserHomeCard(UserHomeCard[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserInformation(UserRegistration userRegistration, UserGamedata userGamedata, ChargedCurrency chargedCurrency, Boost boost)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        // cmp x1, #0
        if (x1 == 0) goto B5;
        if (x0 == 0) goto B18;
        UserInformationModel.SetUserRegistration(/* … */);

    B5:
        if (x22 == 0) goto B8;
        if (x0 == 0) goto B18;
        UserInformationModel.SetUserGamedata(/* … */);

    B8:
        if (x21 == 0) goto B12;
        if (x0 == 0) goto B18;
        UserInformationModel.SetChargedCurrency(/* … */);
        if (x20 != 0) goto B13;
        goto B15;

    B12:
        if (x20 == 0) goto B23;

    B13:
        if (x0 == 0) goto B18;
        UserInformationModel.SetBoost(/* … */);

    B15:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B23:
        if (w23 != 0) goto B15;
        return;

    B18:
        UnresolvedCall();
    }

    public void UpdateUserInvitation(List<UserInvitation> updateData)
    {
        UnresolvedCall();
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void UpdateUserMysekaiBlueprint(UserMysekaiBlueprint[] data)
    {
        if (x1 == 0) goto B2;
        UnresolvedCall();
        TailCall(Sekai.UserDataManager.UpdateMissionRequireData);

    B2:
        return;
    }

    public void UpdateUserMysekaiBlueprintLendCraftCounts(UserMysekaiBlueprintLendCraftCount[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiCanvas(UserMysekaiCanvas[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiCharacterTalk(UserMysekaiCharacterTalk[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiFixture(UserMysekaiFixture[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiFixtureGameCharacterPerformanceBonus(UserMysekaiFixtureGameCharacterPerformanceBonus[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiGamedata(UserMysekaiGamedata data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiTopicsManager.AddTopicIfNeeded);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void UpdateUserMysekaiGate(UserMysekaiGate[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiGateCharacter(UserMysekaiGateCharacter[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiGateCommonInfo(UserMysekaiGateCommonInfo data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiGateSkin(UserMysekaiGateSkin data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiHarvestMap(UserMysekaiHarvestMap[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiHousingCompetition(UserMysekaiHousingCompetition[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiItem(UserMysekaiItem[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiMaterial(UserMysekaiMaterial[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiMaterialPossession(UserMysekaiMaterialPossession data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiReleaseElement(UserMysekaiReleaseElement[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiShops(UserMysekaiShop[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiSiteHousingLayouts(UserMysekaiSiteHousingLayout[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiStamina(UserMysekaiStamina data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiSystemFixtureActions(UserMysekaiSystemFixtureAction[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiTool(UserMysekaiTool[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiTreasureBox(UserMysekaiTreasureBox[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserMysekaiVisitSetting(UserMysekaiVisitSetting data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserOfflineEvents(UserOfflineEvent[] updateData)
    {
        if (x1 == 0) goto B7;
        if (x0 == 0) goto B8;
        TailCall(Unresolved);

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void UpdateUserOmikuji(UserOmikuji[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserPaidVirtualLive(UserPaidVirtualLive data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserPaidVirtualLiveShopItem(UserPaidVirtualLiveShopItem data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserPaidVirtualLiveStatus(UserPaidVirtualLiveStatus[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateUserPanelMissions(UserPanelMission[] userPanelMissions, UserPanelMissionAchievedElement[] userPanelMissionAchievedElements)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B17:
        UnresolvedCall();
        CallConstructor<UserDataManager.<>c__DisplayClass669_0>(/* … */);
        // cmp x24, x8
        if (ArmCondition.HS) goto B12;
        if (x22 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B17;

    B10:
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private void UpdateUserPlatforms(List<UserPlatforms> userPlatforms)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateUserPlayerFrame(UserPlayerFrame[] userPlayerFrames)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserRankMatchResult(UserRankMatchResult data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserRankMatchSeason(UserRankMatchSeason[] data)
    {
        if (x1 == 0) goto B2;
        UnresolvedCall();
        if (x8 == 0) goto B3;

    B2:
        return;

    B3:
        UnresolvedCall();
    }

    private void UpdateUserRateChoiceGachaWishes(UserRateChoiceGachaWish[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateUserSerialCodeItems(UserSerialCodeItem[] userSerialCodeItems)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateUserStoryFavorite(UserStoryFavorite[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserStoryMission(UserStoryMission data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void UpdateUserTutorial(UserTutorial updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateUserUsedStreamingLiveTickets(UserUsedStreamingLiveTickets[] userUsedVirtualLiveTicketsArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B4:
        if (x8 == 0) goto B6;
        return;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private void UpdateUserVirtualLiveTotalCheerPointRewards(UserVirtualLiveTotalCheerPointReward[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateUserVirtualLiveTransitionItems(List<UserVirtualLiveTransitionItem> updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateUserWorldBloomSupportDecks(UserWorldBloomSupportDeck[] userWorldBloomSupportDecks)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateUserWorldBlooms(UserWorldBloom[] userWorldBlooms)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateViewableAppeal(ViewableAppeal updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateVirtualItemList(UserVirtualItem[] updateData)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    private void UpdateVirtualLiveBeginnerScheduleStatus(UserVirtualLiveBeginnerScheduleStatus[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B12;
        goto B15;

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        // cmp w8, #1
        if (ArmCondition.GE) goto B12;
        goto B15;

    B11:
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B12:

    B13:
        if (x0 == 0) goto B16;
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.LT) goto B13;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void UpdateVirtualLivePamphlets(UserVirtualLivePamphlet[] virtualLivePamphlets)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B4:
        if (x9 == 0) goto B6;
        return;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private void UpdateVirtualLiveReward(UserVirtualLiveReward[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateVirtualLiveScheduleStatus(UserVirtualLiveScheduleStatus[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateVirtualShops(UserVirtualShop[] updateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:

    B8:
        if (x2 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void UpdateuserPreliminaryTournamentLiveResult(UserPreliminaryTournamentLiveResult[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public void add_OnUpdateEventItem(Action<UserEventItem[]> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

    public void add_OnUpdateFriend(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void add_OnUpdateGachaCeilItem(Action<UserGachaCeilItem[]> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

    public void add_OnUpdateMysekaiMission(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void add_OnUpdateUserCard(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void add_OnUpdateUserInformation(Action<UserInformationModel> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

    public void add_OnUpdateUserInvitation(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void add_OnUpdateUserMusic(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public List<MasterAreaItemLevel> get_AreaItemEffectList()
    {
        return Result();
    }

    public UserAreaList get_AreaList()
    {
        return Result();
    }

    public UserMysekaiNormalMission[] get_BeforeUserMysekaiNormalMissions()
    {
        return Result();
    }

    public UserBeginnerMissionList get_BeginnerMissionList()
    {
        return Result();
    }

    public UserBeginnerMissionV2List get_BeginnerMissionV2List()
    {
        return Result();
    }

    public UserBondList get_BondList()
    {
        return Result();
    }

    public UserBoostItem[] get_BoostItemList()
    {
        return Result();
    }

    public UserCardList get_CardList()
    {
        return Result();
    }

    public ulong get_CardMemorializationVersion()
    {
        return Result();
    }

    public ChallengeLiveBootData get_ChallengeLiveBootData()
    {
        return Result();
    }

    public ChallengeLiveResultData get_ChallengeLiveResultData()
    {
        return Result();
    }

    public Dictionary<int, UserCharacter> get_CharacterMap()
    {
        return Result();
    }

    public CheerfulCarnivalLiveBootData get_CheerfulCarnivalLiveBootData()
    {
        return Result();
    }

    public CheerfulCarnivalLiveResultData get_CheerfulCarnivalLiveResultData()
    {
        return Result();
    }

    public UserColorfulPass get_ColorfulPass()
    {
        return Result();
    }

    public UserCostume3DShopItem[] get_Costume3DShopItemList()
    {
        return Result();
    }

    public int get_CurrentBoost()
    {
        return Result();
    }

    public long get_CurrentJoinSceneTimeStamp()
    {
        return Result();
    }

    public int get_CurrentPaidJewel()
    {
        return Result();
    }

    public int get_CurrentPhenomenaIndex()
    {
        return Result();
    }

    public int get_CurrentTotalJewel()
    {
        return Result();
    }

    public int get_CurrentVirtualCoin()
    {
        return Result();
    }

    public UserDeckList get_DeckList()
    {
        return Result();
    }

    public EpisodeMusicVideoWatchedData get_EpisodeMusicVideoWatchedData()
    {
        return Result();
    }

    public FreeLiveBootData get_FreeLiveBootData()
    {
        return Result();
    }

    public FreeLiveResultData get_FreeLiveResultData()
    {
        return Result();
    }

    public UserHomeBanner[] get_HomeBanners()
    {
        return Result();
    }

    public UserInformationModel get_Information()
    {
        return Result();
    }

    public bool get_IsMultiLivePenalty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x19, x0
        return Result();

    B6:
        return Result();
    }

    public int get_LiveBeforeBoost()
    {
        return Result();
    }

    public VirtualLiveBootData get_LobbyVirtualLiveBootData()
    {
        return Result();
    }

    public UserMaterial[] get_MaterialList()
    {
        return Result();
    }

    public MultiLiveBootData get_MultiLiveBootData()
    {
        return Result();
    }

    public long get_MultiLivePenaltyEndAt()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public MultiLiveResultData get_MultiLiveResultData()
    {
        return Result();
    }

    public UserMusicList get_MusicList()
    {
        return Result();
    }

    public MusicVideoLiveBootData get_MusicVideoLiveBootData()
    {
        return Result();
    }

    public MusicVideoWatchedData get_MusicVideoWatchedData()
    {
        return Result();
    }

    public MysekaiMissionRequireData get_MysekaiMissionRequireData()
    {
        return Result();
    }

    public bool get_MysekaiOwnerIdWhenEnabled()
    {
        return Result();
    }

    public List<MysekaiPhenomenaSchedule> get_MysekaiPhenomenaSchedules()
    {
        return Result();
    }

    public UserNews[] get_News()
    {
        return Result();
    }

    public UserNormalMissionList get_NormalMissionList()
    {
        return Result();
    }

    public int[] get_ObtainedBondsRewardIds()
    {
        return Result();
    }

    public UserPracticeTicketList get_PracticeTicketList()
    {
        return Result();
    }

    public int get_PresentCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        return Result();
    }

    public List<UserPresentData> get_PresentList()
    {
        return Result();
    }

    public UserProfile get_Profile()
    {
        return Result();
    }

    public RankLiveBootData get_RankLiveBootData()
    {
        return Result();
    }

    public string get_RankLiveJwtSecretKey()
    {
        return Result();
    }

    public RankLiveResultData get_RankLiveResultData()
    {
        return Result();
    }

    public BillingRefundPenalty get_RefundPenalty()
    {
        return Result();
    }

    public Dictionary<int, UserShop> get_ShopMap()
    {
        return Result();
    }

    public UserSkillPracticeTicketList get_SkillPracticeTicketList()
    {
        return Result();
    }

    public int get_TodayMysekaiPhenomenaId()
    {
        return Result();
    }

    public UserTutorial get_Tutorial()
    {
        return Result();
    }

    public UserUnprocessedOrder[] get_UnprocessedOrders()
    {
        return Result();
    }

    public UserTopic[] get_UnreadTopics()
    {
        return Result();
    }

    public UserColorfulPassV2 get_UserColorfulPassV2()
    {
        return Result();
    }

    public UserConfig get_UserConfig()
    {
        return Result();
    }

    public UserGachaFreeResource[] get_UserGachaFreeResources()
    {
        return Result();
    }

    public UserPlatformInherit get_UserInheritAndroid()
    {
        return Result();
    }

    public UserPlatformInherit get_UserInheritIOS()
    {
        return Result();
    }

    public UserInherit get_UserInheritIdPass()
    {
        return Result();
    }

    public List<UserInvitation> get_UserInvitations()
    {
        return Result();
    }

    public UserLiveCharacterArchiveVoice get_UserLiveCharacterArchiveVoice()
    {
        return Result();
    }

    public UserMusicMyList[] get_UserMusicMyList()
    {
        return Result();
    }

    public UserMysekaiBlueprintLendCraftCount[] get_UserMysekaiBlueprintLendCraftCounts()
    {
        return Result();
    }

    public UserMysekaiBlueprintShopItem[] get_UserMysekaiBlueprintShopItems()
    {
        return Result();
    }

    public UserMysekaiBlueprint[] get_UserMysekaiBlueprints()
    {
        return Result();
    }

    public UserMysekaiCanvas[] get_UserMysekaiCanvases()
    {
        return Result();
    }

    public UserMysekaiColorfulPass get_UserMysekaiColorfulPass()
    {
        return Result();
    }

    public UserMysekaiConvertItemHistory[] get_UserMysekaiConvertItemHistories()
    {
        return Result();
    }

    public UserMysekaiConvertSlot[] get_UserMysekaiConvertSlots()
    {
        return Result();
    }

    public UserMysekaiFixture[] get_UserMysekaiFixtures()
    {
        return Result();
    }

    public UserMysekaiGamedata get_UserMysekaiGamedata()
    {
        return Result();
    }

    public UserMysekaiGateCharacter[] get_UserMysekaiGateCharacters()
    {
        return Result();
    }

    public UserMysekaiGateCommonInfo get_UserMysekaiGateCommonInfo()
    {
        return Result();
    }

    public UserMysekaiGateSkin get_UserMysekaiGateSkin()
    {
        return Result();
    }

    public UserMysekaiGate[] get_UserMysekaiGates()
    {
        return Result();
    }

    public UserMysekaiHarvestMap[] get_UserMysekaiHarvestMaps()
    {
        return Result();
    }

    public UserMysekaiHousingCompetition[] get_UserMysekaiHousingCompetitions()
    {
        return Result();
    }

    public UserMysekaiItem[] get_UserMysekaiItems()
    {
        return Result();
    }

    public UserMysekaiMaterialPossession get_UserMysekaiMaterialPossession()
    {
        return Result();
    }

    public UserMysekaiMaterial[] get_UserMysekaiMaterials()
    {
        return Result();
    }

    public UserMysekaiMusicPlayFixtureSetting[] get_UserMysekaiMusicPlayFixtureSettings()
    {
        return Result();
    }

    public UserMysekaiMusicRecord[] get_UserMysekaiMusicRecords()
    {
        return Result();
    }

    public UserMysekaiNormalMissionSheet get_UserMysekaiNormalMissionSheet()
    {
        return Result();
    }

    public UserMysekaiNormalMission[] get_UserMysekaiNormalMissions()
    {
        return Result();
    }

    public UserMysekaiPhenomena[] get_UserMysekaiPhenomenas()
    {
        return Result();
    }

    public UserMysekaiPhotoDecoration[] get_UserMysekaiPhotoDecorations()
    {
        return Result();
    }

    public UserMysekaiPhoto[] get_UserMysekaiPhotos()
    {
        return Result();
    }

    public UserMysekaiReleaseElement[] get_UserMysekaiReleaseElements()
    {
        return Result();
    }

    public UserMysekaiShop[] get_UserMysekaiShops()
    {
        return Result();
    }

    public UserMysekaiSiteHousingLayout[] get_UserMysekaiSiteHousingLayouts()
    {
        return Result();
    }

    public UserMysekaiSiteHousingPresetSlot[] get_UserMysekaiSiteHousingPresetSlots()
    {
        return Result();
    }

    public UserMysekaiStamina get_UserMysekaiStamina()
    {
        return Result();
    }

    public UserMysekaiSystemFixtureAction[] get_UserMysekaiSystemFixtureActions()
    {
        return Result();
    }

    public UserMysekaiTool[] get_UserMysekaiTools()
    {
        return Result();
    }

    public UserMysekaiTreasureBox[] get_UserMysekaiTreasureBoxes()
    {
        return Result();
    }

    public UserMysekaiVisitSetting get_UserMysekaiVisitSetting()
    {
        return Result();
    }

    public UserOfflineEvent[] get_UserOfflineEvents()
    {
        return Result();
    }

    public UserVirtualItem[] get_VirtualItemList()
    {
        return Result();
    }

    public VirtualLiveBootData get_VirtualLiveBootData()
    {
        return Result();
    }

    public VirtualLiveReturnMenuData get_VirtualLiveReturnMenuData()
    {
        return Result();
    }

    public VirtualLiveRewardData get_VirtualLiveRewardData()
    {
        return Result();
    }

    private MusicVideoWatchedDataFromMemorial get_musicVideoWatchedDataFromMemorial()
    {
        return Result();
    }

    public UserBirthdayParty[] get_userBirthdayParties()
    {
        return Result();
    }

    public UserColorfulPassV2 get_userColorfulPassV2()
    {
        return Result();
    }

    public CustomMusicScoreBookmarkListResponse get_userCustomMusicScoreBookmarks()
    {
        return Result();
    }

    public List<UserCustomMusicScorePublishedResponse> get_userCustomMusicScorePublisheds()
    {
        return Result();
    }

    public UserMysekaiCharacterTalk[] get_userMysekaiCharacterTalks()
    {
        return Result();
    }

    public UserMysekaiFixtureGameCharacterPerformanceBonus[] get_userMysekaiFixtureGameCharacterPerformanceBonuses()
    {
        return Result();
    }

    public UserPreliminaryTournamentLiveResult[] get_userPreliminaryTournamentLiveResults()
    {
        return Result();
    }

    public UserRankMatchResult get_userRankMatchResult()
    {
        return Result();
    }

    public UserRankMatchSeason[] get_userRankMatchSeason()
    {
        return Result();
    }

    public void remove_OnUpdateEventItem(Action<UserEventItem[]> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

    public void remove_OnUpdateFriend(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void remove_OnUpdateGachaCeilItem(Action<UserGachaCeilItem[]> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

    public void remove_OnUpdateMysekaiMission(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void remove_OnUpdateUserCard(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void remove_OnUpdateUserInformation(Action<UserInformationModel> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

    public void remove_OnUpdateUserInvitation(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void remove_OnUpdateUserMusic(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void set_AreaItemEffectList(List<MasterAreaItemLevel> value)
    {
        TailCall(Unresolved);
    }

    public void set_AreaList(UserAreaList value)
    {
        TailCall(Unresolved);
    }

    private void set_BeforeUserMysekaiNormalMissions(UserMysekaiNormalMission[] value)
    {
        TailCall(Unresolved);
    }

    public void set_BeginnerMissionList(UserBeginnerMissionList value)
    {
        TailCall(Unresolved);
    }

    public void set_BeginnerMissionV2List(UserBeginnerMissionV2List value)
    {
        TailCall(Unresolved);
    }

    public void set_BondList(UserBondList value)
    {
        TailCall(Unresolved);
    }

    public void set_BoostItemList(UserBoostItem[] value)
    {
        TailCall(Unresolved);
    }

    public void set_CardList(UserCardList value)
    {
        TailCall(Unresolved);
    }

    private void set_CardMemorializationVersion(ulong value)
    {
        return;
    }

    public void set_ChallengeLiveBootData(ChallengeLiveBootData value)
    {
        TailCall(Unresolved);
    }

    public void set_ChallengeLiveResultData(ChallengeLiveResultData value)
    {
        TailCall(Unresolved);
    }

    public void set_CheerfulCarnivalLiveBootData(CheerfulCarnivalLiveBootData value)
    {
        TailCall(Unresolved);
    }

    public void set_CheerfulCarnivalLiveResultData(CheerfulCarnivalLiveResultData value)
    {
        TailCall(Unresolved);
    }

    public void set_Costume3DShopItemList(UserCostume3DShopItem[] value)
    {
        TailCall(Unresolved);
    }

    public void set_CurrentBoost(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    private void set_CurrentJoinSceneTimeStamp(long value)
    {
        return;
    }

    private void set_CurrentPhenomenaIndex(int value)
    {
        return;
    }

    public void set_CurrentVirtualCoin(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void set_DeckList(UserDeckList value)
    {
        TailCall(Unresolved);
    }

    public void set_EpisodeMusicVideoWatchedData(EpisodeMusicVideoWatchedData value)
    {
        TailCall(Unresolved);
    }

    public void set_FreeLiveBootData(FreeLiveBootData value)
    {
        TailCall(Unresolved);
    }

    public void set_FreeLiveResultData(FreeLiveResultData value)
    {
        TailCall(Unresolved);
    }

    public void set_LiveBeforeBoost(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        // cmp w20, w8
        // cmp w20, #0
        return;

    B4:
        UnresolvedCall();
    }

    public void set_LobbyVirtualLiveBootData(VirtualLiveBootData value)
    {
        TailCall(Unresolved);
    }

    public void set_MaterialList(UserMaterial[] value)
    {
        TailCall(Unresolved);
    }

    public void set_MultiLiveBootData(MultiLiveBootData value)
    {
        TailCall(Unresolved);
    }

    public void set_MultiLiveResultData(MultiLiveResultData value)
    {
        TailCall(Unresolved);
    }

    public void set_MusicList(UserMusicList value)
    {
        TailCall(Unresolved);
    }

    public void set_MusicVideoLiveBootData(MusicVideoLiveBootData value)
    {
        TailCall(Unresolved);
    }

    public void set_MusicVideoWatchedData(MusicVideoWatchedData value)
    {
        TailCall(Unresolved);
    }

    private void set_MysekaiMissionRequireData(MysekaiMissionRequireData value)
    {
        TailCall(Unresolved);
    }

    private void set_MysekaiOwnerIdWhenEnabled(bool value)
    {
        return;
    }

    private void set_MysekaiPhenomenaSchedules(List<MysekaiPhenomenaSchedule> value)
    {
        TailCall(Unresolved);
    }

    public void set_News(UserNews[] value)
    {
        TailCall(Unresolved);
    }

    public void set_NormalMissionList(UserNormalMissionList value)
    {
        TailCall(Unresolved);
    }

    public void set_ObtainedBondsRewardIds(int[] value)
    {
        TailCall(Unresolved);
    }

    public void set_PracticeTicketList(UserPracticeTicketList value)
    {
        TailCall(Unresolved);
    }

    public void set_RankLiveBootData(RankLiveBootData value)
    {
        TailCall(Unresolved);
    }

    private void set_RankLiveJwtSecretKey(string value)
    {
        TailCall(Unresolved);
    }

    public void set_RankLiveResultData(RankLiveResultData value)
    {
        TailCall(Unresolved);
    }

    public void set_SkillPracticeTicketList(UserSkillPracticeTicketList value)
    {
        TailCall(Unresolved);
    }

    private void set_TodayMysekaiPhenomenaId(int value)
    {
        return;
    }

    public void set_Tutorial(UserTutorial value)
    {
        TailCall(Unresolved);
    }

    private void set_UserConfig(UserConfig value)
    {
        TailCall(Unresolved);
    }

    private void set_UserGachaFreeResources(UserGachaFreeResource[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserInvitations(List<UserInvitation> value)
    {
        TailCall(Unresolved);
    }

    private void set_UserLiveCharacterArchiveVoice(UserLiveCharacterArchiveVoice value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMusicMyList(UserMusicMyList[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiBlueprintLendCraftCounts(UserMysekaiBlueprintLendCraftCount[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiBlueprintShopItems(UserMysekaiBlueprintShopItem[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiBlueprints(UserMysekaiBlueprint[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiCanvases(UserMysekaiCanvas[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiColorfulPass(UserMysekaiColorfulPass value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiConvertItemHistories(UserMysekaiConvertItemHistory[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiConvertSlots(UserMysekaiConvertSlot[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiFixtures(UserMysekaiFixture[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiGamedata(UserMysekaiGamedata value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiGateCharacters(UserMysekaiGateCharacter[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiGateCommonInfo(UserMysekaiGateCommonInfo value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiGateSkin(UserMysekaiGateSkin value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiGates(UserMysekaiGate[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiHarvestMaps(UserMysekaiHarvestMap[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiHousingCompetitions(UserMysekaiHousingCompetition[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiItems(UserMysekaiItem[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiMaterialPossession(UserMysekaiMaterialPossession value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiMaterials(UserMysekaiMaterial[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiMusicPlayFixtureSettings(UserMysekaiMusicPlayFixtureSetting[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiMusicRecords(UserMysekaiMusicRecord[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiNormalMissionSheet(UserMysekaiNormalMissionSheet value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiNormalMissions(UserMysekaiNormalMission[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiPhenomenas(UserMysekaiPhenomena[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiPhotoDecorations(UserMysekaiPhotoDecoration[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiPhotos(UserMysekaiPhoto[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiReleaseElements(UserMysekaiReleaseElement[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiShops(UserMysekaiShop[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiSiteHousingLayouts(UserMysekaiSiteHousingLayout[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiSiteHousingPresetSlots(UserMysekaiSiteHousingPresetSlot[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiStamina(UserMysekaiStamina value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiSystemFixtureActions(UserMysekaiSystemFixtureAction[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiTools(UserMysekaiTool[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiTreasureBoxes(UserMysekaiTreasureBox[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMysekaiVisitSetting(UserMysekaiVisitSetting value)
    {
        TailCall(Unresolved);
    }

    private void set_UserOfflineEvents(UserOfflineEvent[] value)
    {
        TailCall(Unresolved);
    }

    public void set_VirtualItemList(UserVirtualItem[] value)
    {
        TailCall(Unresolved);
    }

    public void set_VirtualLiveBootData(VirtualLiveBootData value)
    {
        TailCall(Unresolved);
    }

    public void set_VirtualLiveReturnMenuData(VirtualLiveReturnMenuData value)
    {
        TailCall(Unresolved);
    }

    public void set_VirtualLiveRewardData(VirtualLiveRewardData value)
    {
        TailCall(Unresolved);
    }

    private void set_musicVideoWatchedDataFromMemorial(MusicVideoWatchedDataFromMemorial value)
    {
        TailCall(Unresolved);
    }

    private void set_userBirthdayParties(UserBirthdayParty[] value)
    {
        TailCall(Unresolved);
    }

    private void set_userColorfulPassV2(UserColorfulPassV2 value)
    {
        TailCall(Unresolved);
    }

    private void set_userCustomMusicScoreBookmarks(CustomMusicScoreBookmarkListResponse value)
    {
        TailCall(Unresolved);
    }

    private void set_userCustomMusicScorePublisheds(List<UserCustomMusicScorePublishedResponse> value)
    {
        TailCall(Unresolved);
    }

    private void set_userMysekaiCharacterTalks(UserMysekaiCharacterTalk[] value)
    {
        TailCall(Unresolved);
    }

    private void set_userMysekaiFixtureGameCharacterPerformanceBonuses(UserMysekaiFixtureGameCharacterPerformanceBonus[] value)
    {
        TailCall(Unresolved);
    }

    public void set_userPreliminaryTournamentLiveResults(UserPreliminaryTournamentLiveResult[] value)
    {
        TailCall(Unresolved);
    }

    public void set_userRankMatchResult(UserRankMatchResult value)
    {
        TailCall(Unresolved);
    }

    public void set_userRankMatchSeason(UserRankMatchSeason[] value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 3.
}
