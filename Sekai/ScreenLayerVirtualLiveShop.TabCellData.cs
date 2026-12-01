// Sekai.ScreenLayerVirtualLiveShop.TabCellData
namespace Sekai;

class ScreenLayerVirtualLiveShop.TabCellData
{
    public TabCellData(ScreenLayerVirtualLiveShop.PageType pageType, string text)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        TailCall(Unresolved);
    }

    public void SetShowBadge(bool showBadge)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public ScreenLayerVirtualLiveShop.PageType get_PageType()
    {
        return Result();
    }

    public UIPartsLeftTabListTextCell.TextViewData get_ViewData()
    {
        return Result();
    }

}
