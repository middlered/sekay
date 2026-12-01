// Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateView
namespace Sekai.MusicScoreMaker.OutGame.Create;

class ScreenLayerMusicScoreMakerMusicSelectForCreateView
{
    public ScreenLayerMusicScoreMakerMusicSelectForCreateView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Common.ScreenBackground.Dispose(/* … */);
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem cell, int index)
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
        // cmp x9, x8
        if (ArmCondition.EQ) goto B16;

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

    B16:
        if ((w21 & (1UL << 31)) != 0) goto B20;
        if (x8 == 0) goto B32;
        // cmp w9, w21
        if (ArmCondition.LE) goto B20;
        TailCall(Sekai.MusicScoreMaker.Outgame.MusicCell.Setup);

    B20:
        UnresolvedCall();
        if (x8 == 0) goto B32;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B23:
        if (w8 == 0) goto B29;

    B24:
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B25:
        if (w8 == 0) goto B31;

    B26:
        CP.LogUtility.LogError(/* … */);
        return;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B31:
        UnresolvedCall();
        goto B26;

    B32:
        UnresolvedCall();
    }

    public void RefreshList(ScreenLayerMusicScoreMakerMusicSelectForCreateModel model, bool resetScrollPosition = true)
    {
        if (x1 == 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UI.ListView.CreateViewItem(/* … */);
        if (w21 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 == 0) goto B14;
        UI.ListView.SetContentPosition(/* … */);

    B8:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        _ = MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.IsMusicEmpty;
        if (x20 == 0) goto B14;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B14:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerMusicScoreMakerMusicSelectForCreateModel model, Action<CategoryTabType> onSelectMusicCategory, Action<string> onFreeWordFiltered, Action<MusicCellData> onClickMusicCell, Action onClickFilterButton, Action<SortType> onSortTypeChanged, Action<SortOrderBy> onSortOrderChanged)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        MusicScoreMaker.OutGame.Common.ScreenBackground.Initialize(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        MusicSelectUnitTabList.Initialize(/* … */);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        UnresolvedCall();
        _ = MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.FilteredData;
        if (x0 == 0) goto B21;
        if (x25 == 0) goto B21;
        FreeWordFilterContent.SetText(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B21;
        UnresolvedCall();
        _ = MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.FilteredData;
        if (x0 == 0) goto B21;
        _ = MusicShop.FilteredData.FilteredMusic;
        if (x24 == 0) goto B21;
        UIPartsFilterButton.Setup(/* … */);
        _ = MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.SortType;
        if (x23 == 0) goto B21;
        MusicScoreMaker.OutGame.Common.MusicSelectSortDropdown.Setup(/* … */);
        _ = MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateModel.SortOrder;
        if (x22 == 0) goto B21;
        UIPartsSortOrder.Setup(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateView.RefreshList);

    B21:
        UnresolvedCall();
    }

    public void UpdateFilterButtonState(bool isFiltered)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

}
