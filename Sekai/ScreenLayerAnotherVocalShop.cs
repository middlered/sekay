// Sekai.ScreenLayerAnotherVocalShop
namespace Sekai;

class ScreenLayerAnotherVocalShop
{
    public ScreenLayerAnotherVocalShop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>..ctor);
    }

    protected override List<AnotherVocalShopCellViewData> CreateMusicDataList()
    {
        // Generated implementations: 1, 200 bytes total.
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

    protected override bool IsFilteredByMusicTag(AnotherVocalShopCellViewData data, MusicTag musicTag)
    {
        TailCall(Sekai.MusicShopUtility.IsFilteredByMusicTag);
    }

    protected override bool IsFilteredByMusicVideo(AnotherVocalShopCellViewData data, MusicVideoFilterKey musicVideoFilterKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w2, #2
        if (ArmCondition.NE) goto B9;
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = MasterMusicAllModel.Id;
        if (x0 == 0) goto B10;
        _ = MasterMusicVocalModel.Id;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(Sekai.MusicUtility.HasWatchable2DMv);

    B9:
        TailCall(Sekai.ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>.IsFilteredByMusicVideo);

    B10:
        UnresolvedCall();
    }

    protected override bool IsFilteredByVocalType(AnotherVocalShopCellViewData data, VocalTypeFilteredData vocalTypeFilteredData)
    {
        TailCall(Sekai.MusicShopUtility.IsFilteredByVocalType);
    }

    protected override bool IsTargetViewData(AnotherVocalShopCellViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>.IsTargetViewData(/* … */);
        if (w0 == 0) goto B7;
        if (w8 == 0) goto B8;
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = MasterMusicVocalModel.Id;
        // cmp w0, w8

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    private void OnFinishedResultDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>.RefreshViewData);
    }

    private void OnPurchaseItem(AnotherVocalShopCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B11;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B7:
        if (x20 == 0) goto B11;
        TailCall(Sekai.AnotherVocalShopResultDialog.SetupMusic);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B10:
        return;

    B11:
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
        UI.AnotherVocalShopCell.Setup(/* … */);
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
