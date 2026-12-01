// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class MusicScoreCreatorTopModel
{
    public MusicScoreCreatorTopModel()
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

    private void ApplyCreatorInfoData()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B11;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x22 != 0) goto B12;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorInfoData>(/* … */);
        if (x21 == 0) goto B11;
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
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
        MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.ApplySortOrderToCellDataArray(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.SetupSelectedMusicScore);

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
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.ApplySortOrderToCellDataArray);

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
        if (x8 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.ApplySortOrderToCellDataArray);

    B2:
        UnresolvedCall();
    }

    private void ApplySortOrderToCellDataArray()
    {
        // Generated implementations: 2, 216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (w8 != 0) goto B21;
        if (w8 == 0) goto B10;
        if (x22 != 0) goto B19;
        goto B11;

    B7:
        System.Linq.Enumerable.Reverse<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        if (x22 != 0) goto B19;
        goto B15;

    B10:
        UnresolvedCall();
        if (x22 != 0) goto B19;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B18;

    B14:
        UnresolvedCall();
        if (x22 != 0) goto B19;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B18:
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();

    B21:
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.ApplySelectedIndexToViewData);

    B22:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.ApplySortOrderToCellDataArray(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.SetupSelectedMusicScore);

    B7:
        UnresolvedCall();
    }

    public UniTask SetupAsync(long creatorUserId, CancellationToken ct)
    {
        // Async MoveNext: 1108 bytes, 54 blocks, 18 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateDefaultFilterData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateMusicScoreDataList x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreFilterEvaluator.Filter x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.ApplyCreatorInfoData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.ApplySortOrderToCellDataArray x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.SetupSelectedMusicScore x1
        // Async call: Sekai.Service.CustomMusicScorePublishedSearchAuthorService..ctor x1
        // Async call: Sekai.Service.CustomMusicScorePublishedSearchAuthorService.ExecuteAsync x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x2
        // Generated implementations: 2, 1120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.ApplySelectedIndexToViewData);

    B8:
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.UpdateSelectedMusicScore);

    B9:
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
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopModel.ApplySelectedIndexToViewData);

    B10:
        UnresolvedCall();
    }

    public long get_CreatorUserId()
    {
        return Result();
    }

    public MusicScoreFilterData get_MusicScoreFilterData()
    {
        return Result();
    }

}
