// Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreatePresenter
namespace Sekai.MusicScoreMaker.OutGame.Create;

class ScreenLayerMusicScoreMakerMusicSelectForCreatePresenter
{
    public ScreenLayerMusicScoreMakerMusicSelectForCreatePresenter()
    {
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        return;
    }

    private void OnClickFilterButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.MusicShopFilterDialog.Setup);

    B9:
        UnresolvedCall();
    }

    private void OnClickMusicCell(MusicCellData cellData)
    {
        // Generated implementations: 2, 420 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = MasterMusicAllModel.Id;
        if (x21 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerDifficultySelectForCreate.BootArg>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B11:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreMakerMusicSelectConfirmDialog.Show);

    B12:
        UnresolvedCall();
    }

    private void OnCloseFilterDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B36;
        if (w8 == 0) goto B37;

    B34:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B44;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B44;

    B6:
        if (x0 == 0) goto B27;
        MusicShopFilterDialog.GetFilteredData(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        MusicShop.MusicShopSortFilterData.Save(/* … */);
        if (x20 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.CreateMusicCellDataList(/* … */);
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.SortMusicCellDataList(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B27;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateView.RefreshList(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = MusicShop.FilteredData.FilteredMusic;
        if (x22 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B24;
        if (w8 == 0) goto B25;

    B21:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B44;

    B42:
        if (x0 == 0) goto B27;
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B42;

    B44:
        return;

    B27:
        UnresolvedCall();
    }

    private void OnFreeWordFiltered(string freeWord)
    {
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MusicShop.MusicShopSortFilterData.Save(/* … */);
        if (x20 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.CreateMusicCellDataList(/* … */);
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.SortMusicCellDataList(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateView.RefreshList);

    B10:
        UnresolvedCall();
    }

    private void OnSelectMusicCategory(CategoryTabType category)
    {
        if (x20 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.CreateMusicCellDataList(/* … */);
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.SortMusicCellDataList(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateView.RefreshList);

    B5:
        UnresolvedCall();
    }

    private void OnSortChanged(SortType sortType, SortOrderBy sortOrder)
    {
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        MusicShop.MusicShopSortFilterData.Save(/* … */);
        if (x20 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.CreateMusicCellDataList(/* … */);
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.SortMusicCellDataList(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateView.RefreshList);

    B8:
        UnresolvedCall();
    }

    private void OnSortOrderChanged(SortOrderBy sortOrder)
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreatePresenter.OnSortChanged);

    B4:
        UnresolvedCall();
    }

    private void OnSortTypeChanged(SortType sortType)
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreatePresenter.OnSortChanged);

    B4:
        UnresolvedCall();
    }

    public void RefreshMusicList()
    {
        if (x20 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.CreateMusicCellDataList(/* … */);
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.SortMusicCellDataList(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateView.RefreshList);

    B5:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerMusicScoreMakerMusicSelectForCreateView view, bool isCreateFromOfficialScore)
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

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<MusicShop.MusicShopSortFilterData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateView.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
