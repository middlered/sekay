// Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScoreDataFactory
{
    public static MusicScoreData ConvertToMusicScoreData(UserCustomMusicScorePublishedResponse response, HashSet<string> bookmarkedIdSet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterCustomMusicScoreOfficialCreatorByScoreId(/* … */);
        if (x0 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterCustomMusicScoreOfficialCreatorProfile(/* … */);
        if (x0 == 0) goto B9;
        if (x24 != 0) goto B10;

    B9:

    B10:
        if (x8 == 0) goto B35;
        if (x20 == 0) goto B35;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B33;
        if (w9 == 0) goto B34;

    B31:
        MusicUtility.GetClearStatusFromPlayResult(/* … */);
        if (x8 == 0) goto B35;

    B32:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.MusicScoreData>(/* … */);
        return Result();

    B14:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B16:
        if (w8 == 0) goto B25;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);

    B22:
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateMusicScoreDataFromResponse);

    B33:
        UnresolvedCall();
        if (w9 != 0) goto B31;

    B34:
        UnresolvedCall();
        MusicUtility.GetClearStatusFromPlayResult(/* … */);
        if (x8 != 0) goto B32;

    B35:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;
    }

    public static HashSet<string> CreateBookmarkedIdSet()
    {
        // Generated implementations: 2, 56 bytes total.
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
        if (x0 == 0) goto B17;
        UserDataManager.GetUserCustomMusicScoreBookmarksAsPublished(/* … */);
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
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    public static IEnumerable<BookmarkedMusicScoreData> CreateBookmarkedMusicScoreDataList(IEnumerable<UserCustomMusicScorePublishedBookmarkResponse> bookmarkResponses)
    {
        // Generated implementations: 3, 220 bytes total.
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
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B5;
        if (x21 != 0) goto B9;
        goto B6;

    B5:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x22 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B17:
        UnresolvedCall();
    }

    public static MusicScoreFilterData CreateDefaultFilterData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.MusicScorePlayLevelRangeProvider>(/* … */);
        if (x19 == 0) goto B4;
        MusicScoreMaker.OutGame.MusicScorePlayLevelRangeProvider.GetPlayLevelRange(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.MusicScoreFilterData>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private static MusicScoreData CreateMusicScoreDataFromResponse(UserCustomMusicScorePublishedResponse response, HashSet<string> bookmarkedIdSet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        _ = ApiData.UserCustomMusicScorePublishedResponse.ResolvedUserName;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x26 == 0) goto B10;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w9 == 0) goto B19;

    B16:
        MusicUtility.GetClearStatusFromPlayResult(/* … */);
        if (x8 == 0) goto B10;

    B17:
        // cmp w28, #0
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.MusicScoreData>(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        if (w9 != 0) goto B16;

    B19:
        UnresolvedCall();
        MusicUtility.GetClearStatusFromPlayResult(/* … */);
        if (x8 != 0) goto B17;

    B10:
        UnresolvedCall();
    }

    public static IEnumerable<MusicScoreData> CreateMusicScoreDataList(IEnumerable<UserCustomMusicScorePublishedResponse> responses)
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
        MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateBookmarkedIdSet(/* … */);
        if (x21 == 0) goto B41;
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
        if (x21 == 0) goto B37;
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
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if (x21 == 0) goto B38;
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
        MusicScoreMaker.OutGame.MusicScoreDataFactory.ConvertToMusicScoreData(/* … */);
        if (x19 == 0) goto B39;
        UnresolvedCall();
        goto B10;

    B27:
        if (x21 == 0) goto B35;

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

    B35:
        if (x20 != 0) goto B42;
        return Result();

    B37:
        UnresolvedCall();
        goto B40;

    B38:
        UnresolvedCall();
        goto B40;

    B39:
        UnresolvedCall();

    B40:

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B28;
        goto B35;

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static IEnumerable<MusicScoreData> CreateMusicScoreDataListByPublished()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateMusicScoreDataList);

    B4:
        UnresolvedCall();
    }

    public static MusicScoreMakerData CreateMusicScoreMakerData(int musicId, string musicDifficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Live.MusicScoreFactory.Create(/* … */);
        if (x0 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.MusicScoreMakerData>(/* … */);
        return Result();

    B4:
        return Result();
        goto B6;

    B6:
        // cmp w1, #1
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UniTask<MusicScoreMakerData> CreateMusicScoreMakerDataAsync(string path, bool isOfficialScore, CancellationToken ct)
    {
        // Async MoveNext: 760 bytes, 26 blocks, 8 conditional branches.
        // Async call: Sekai.MusicScoreMaker.Common.MusicScoreDataDownloader..ctor x1
        // Async call: Sekai.MusicScoreMaker.Common.MusicScoreDataDownloader.ExecuteAsync x1
        // Generated implementations: 2, 852 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<MusicScoreMakerData> CreateMusicScoreMakerDataForPreviewAsync(string path, bool isOfficialScore, CancellationToken ct)
    {
        // Async MoveNext: 760 bytes, 26 blocks, 8 conditional branches.
        // Async call: Sekai.MusicScoreMaker.Common.MusicScoreDataDownloader..ctor x1
        // Async call: Sekai.MusicScoreMaker.Common.MusicScoreDataDownloader.ExecuteAsync x1
        // Generated implementations: 2, 852 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
