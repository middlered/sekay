// Sekai.ScreenLayerMusicShop
namespace Sekai;

class ScreenLayerMusicShop
{
    public ScreenLayerMusicShop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>..ctor);
    }

    protected override List<MusicShopCellViewData> CreateMusicDataList()
    {
        // Generated implementations: 1, 212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        MusicShopUtility.GetViewDataList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    protected override bool IsFilteredByMusicTag(MusicShopCellViewData data, MusicTag musicTag)
    {
        TailCall(Sekai.MusicShopUtility.IsFilteredByMusicTag);
    }

    protected override bool IsFilteredByVocalType(MusicShopCellViewData data, VocalTypeFilteredData vocalTypeFilteredData)
    {
        TailCall(Sekai.MusicShopUtility.IsFilteredByVocalType);
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    private void OnFinishedResultDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>.RefreshViewData(/* … */);
        if (w8 == 0) goto B13;

    B10:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B5;
        goto B7;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>.RefreshViewData(/* … */);
        if (w8 != 0) goto B10;

    B13:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;

    B5:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.ScreenLayerInsertNoti.Execute);

    B7:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>.OnInitComponent(/* … */);
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    private void OnPurchaseItem(MusicShopCell cell)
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
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B17;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x19 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B17;
        _ = MasterMusicModel.Title;
        _ = UI.MusicShopCell.ImageTexture;
        if (x20 == 0) goto B17;
        MusicShopResultSubWindowDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = MasterMusicAllModel.Id;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        System.Int32.ToString(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        AdjustManager.TrackEvent(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    protected override void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        UI.MusicShopCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    protected override MusicShopSortFilterData.FilterType get_FilterType()
    {
        return Result();
    }

}
