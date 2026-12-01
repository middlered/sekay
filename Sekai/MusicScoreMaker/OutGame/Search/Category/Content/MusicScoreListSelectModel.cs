// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectModel
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class MusicScoreListSelectModel
{
    public MusicScoreListSelectModel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B13;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B3:
        if (w8 == 0) goto B15;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B8:
        if (w8 == 0) goto B19;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.MusicScoreFilterEvaluator>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentModelBase<object>..ctor);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B6;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B19:
        UnresolvedCall();
        goto B9;
    }

    public void ApplyFilter(MusicScoreFilterData result)
    {
        UnresolvedCall();
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.MusicScoreFilterData.IsDefault(/* … */);
        if (x20 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.MusicScoreFilterEvaluator.Filter(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectModel.ApplySortOrderToCellDataArray(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectModel.SetupSelectedMusicScore);

    B6:
        UnresolvedCall();
    }

    private void ApplyMusicScoreCellDataArray()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.MusicScoreFilterEvaluator.Filter(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectModel.ApplySortOrderToCellDataArray);

    B4:
        UnresolvedCall();
    }

    private void ApplySelectedIndexToViewData()
    {
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B3;
        if (x8 != 0) goto B11;
        goto B14;

    B3:
        if (x8 == 0) goto B14;
        if (x21 == 0) goto B14;
        // cmp w9, #1
        if (ArmCondition.LT) goto B11;

    B7:
        if (x0 == 0) goto B14;
        _ = MusicScoreMaker.Outgame.MusicScoreListCellData.MusicScoreId;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B13;
        // cmp w20, w8
        if (ArmCondition.LT) goto B7;
        if (x8 == 0) goto B14;

    B11:

    B12:
        return;

    B13:
        if (x8 != 0) goto B12;

    B14:
        UnresolvedCall();
    }

    public void ApplySortOrder(SortOrderBy sortOrder)
    {
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectModel.ApplySortOrderToCellDataArray);
    }

    private void ApplySortOrderToCellDataArray()
    {
        // Generated implementations: 4, 264 bytes total.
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
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B35;
        if (w8 == 0) goto B10;
        if (x22 != 0) goto B14;
        goto B11;

    B7:
        if (w8 == 0) goto B21;
        if (x22 != 0) goto B25;
        goto B22;

    B10:
        UnresolvedCall();
        if (x22 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B17;
        if (x22 != 0) goto B33;
        goto B18;

    B17:
        UnresolvedCall();
        if (x22 != 0) goto B33;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B32;

    B21:
        UnresolvedCall();
        if (x22 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B28;
        if (x22 != 0) goto B33;
        goto B29;

    B28:
        UnresolvedCall();
        if (x22 != 0) goto B33;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B32:
        UnresolvedCall();

    B33:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B36;
        UnresolvedCall();

    B35:
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectModel.ApplySelectedIndexToViewData);

    B36:
        UnresolvedCall();
    }

    private UniTask CreateMusicScoreDataArrayAsync(CancellationToken ct)
    {
        // Async MoveNext: 1572 bytes, 82 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Sekai.MasterDataManager.GetMasterConfigToInt x5
        // Async call: Sekai.MusicPlayHistory.MusicPlayHistoryService..ctor x1
        // Async call: Sekai.MusicPlayHistory.MusicPlayHistoryService.GetFilteredMusicIds x1
        // Async call: Sekai.MusicPlayHistory.MusicPlayHistoryService.GetMostPlayedDifficulty x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateMusicScoreDataList x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectModel.GetRandomMusicIdsExcludingPlayHistory x1
        // Async call: Sekai.Service.CustomMusicScorePublishedRecommendService..ctor x1
        // Async call: Sekai.Service.CustomMusicScorePublishedRecommendService.ExecuteAsync x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 1584 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerable<int> GetRandomMusicIdsExcludingPlayHistory(IEnumerable<int> recentPlayedMusicIds, IEnumerable<int> totalPlayedMusicIds, int count)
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
        // cmp w19, #0
        if (ArmCondition.LE) goto B77;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        MasterDataManager.GetMasterMusicAlls(/* … */);
        if (x0 == 0) goto B77;
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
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
        if (x0 == 0) goto B88;
        goto B20;

    B19:
        if (x22 == 0) goto B88;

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
        if ((w0 & (1UL << 0)) == 0) goto B56;
        if (x22 == 0) goto B90;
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
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B89;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 != 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        MusicUtility.HasSpecifiedMusic(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B53;
        goto B54;

    B52:
        if ((w9 & (1UL << 0)) != 0) goto B54;

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B91;
        UnresolvedCall();
        goto B19;

    B56:
        if (x22 == 0) goto B64;

    B57:
        if (x9 == 0) goto B61;

    B59:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B59;

    B61:
        UnresolvedCall();
        goto B63;

    B62:

    B63:
        CallIndirect(x8);

    B64:
        if (x21 != 0) goto B94;
        // cmp w23, #6
        if (ArmCondition.EQ) goto B67;
        if (w23 != 0) goto B83;

    B67:
        if (x20 == 0) goto B93;
        if (w8 == 0) goto B77;
        UnresolvedCall();
        CallConstructor<System.Random>(/* … */);
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        System.Math.Min(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w19, #1
        if (ArmCondition.LT) goto B83;
        if (x21 == 0) goto B93;
        if (x22 == 0) goto B95;

    B75:
        CallIndirect(x9);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w19, w23
        if (ArmCondition.NE) goto B75;
        goto B83;

    B77:
        if (x8 == 0) goto B84;
        if ((w8 & (1UL << 0)) == 0) goto B85;

    B79:
        if (w8 == 0) goto B86;

    B80:
        if ((w8 & (1UL << 0)) != 0) goto B82;

    B81:
        UnresolvedCall();

    B82:

    B83:
        return Result();

    B84:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B79;

    B85:
        UnresolvedCall();
        if (w8 != 0) goto B80;

    B86:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B81;
        goto B82;

    B88:
        UnresolvedCall();
        goto B92;

    B89:
        UnresolvedCall();
        goto B92;

    B90:
        UnresolvedCall();
        goto B92;

    B91:
        UnresolvedCall();

    B92:

    B93:
        UnresolvedCall();

    B94:
        UnresolvedCall();

    B95:
        CallIndirect(x9);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;

    B105:
        // cmp w1, #1
        if (ArmCondition.NE) goto B108;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B57;
        goto B64;

    B108:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public MusicScoreData GetSelectedMusicScoreData()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        return Result();
    }

    public void RemoveMusicScore(string id)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectModel.<>c__DisplayClass24_0>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.MusicScoreFilterEvaluator.Filter(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectModel.ApplySortOrderToCellDataArray(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectModel.SetupSelectedMusicScore);

    B7:
        UnresolvedCall();
    }

    public UniTask SetupAsync(Nullable<int> specifiedMusicId, CancellationToken ct)
    {
        // Async MoveNext: 1012 bytes, 62 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateDefaultFilterData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectModel.ApplyMusicScoreCellDataArray x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectModel.CreateMusicScoreDataArrayAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectModel.SetupSelectedMusicScore x1
        // Generated implementations: 2, 1024 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupSelectedMusicScore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B9;
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectModel.ApplySelectedIndexToViewData);

    B8:
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectModel.UpdateSelectedMusicScore);

    B9:
        UnresolvedCall();
    }

    public void SyncBookmarkStatus()
    {
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.SyncBookmarkStatus(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.MusicScoreFilterEvaluator.Filter(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectModel.ApplySortOrderToCellDataArray);

    B4:
        UnresolvedCall();
    }

    public void UpdateSelectedMusicScore(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if ((w20 & (1UL << 31)) != 0) goto B8;
        if (x8 == 0) goto B10;
        // cmp w9, w20
        if (ArmCondition.LE) goto B8;
        if (x0 == 0) goto B10;
        _ = MusicScoreMaker.Outgame.MusicScoreListCellData.MusicScoreId;
        goto B9;

    B8:

    B9:
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectModel.ApplySelectedIndexToViewData);

    B10:
        UnresolvedCall();
    }

    public bool get_IsMusicIdSpecified()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        return Result();
    }

    public MusicScoreFilterData get_MusicScoreFilterData()
    {
        return Result();
    }

    public int get_SpecifiedMusicId()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        return Result();

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B9:
        return Result();
    }

}
