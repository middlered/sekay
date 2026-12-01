// Sekai.ScreenLayerGachaSelect.GachaSelectTabViewData
namespace Sekai;

class ScreenLayerGachaSelect.GachaSelectTabViewData
{
    public GachaSelectTabViewData(string assetBundleName, string assetBundleFileName, MasterGachaModel masterGachaModel, UIPartsLeftTabListCellBase.ViewData[] subTabListViewData, bool isSub = false)
    {
        CallConstructor<UI.UIPartsLeftTabListThumbnailCell.ThumbnailViewData>(/* … */);
        TailCall(Unresolved);
    }

    public bool ContainsSubTab(ScreenLayerGachaSelect.GachaSelectTabViewData subTab)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>);

    B4:
        return Result();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        goto B6;

    B5:
        // cmp x21, w8, sxtw
        if (ArmCondition.GE) goto B10;

    B6:
        if (x0 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.LO) goto B5;
        // cmp x10, x9
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        goto B5;

    B10:
        TailCall(Unresolved);
    }

    public MasterGacha get_MasterGacha()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MasterGachaModel get_MasterGachaModel()
    {
        return Result();
    }

    public void set_MasterGachaModel(MasterGachaModel value)
    {
        TailCall(Unresolved);
    }

}
