// Sekai.ScreenLayerLiveArchiveShop.TabCellData
namespace Sekai;

class ScreenLayerLiveArchiveShop.TabCellData
{
    public TabCellData(PaidVirtualLiveType paidVirtualLiveType, string text)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        TailCall(Unresolved);
    }

    public PaidVirtualLiveType get_PaidVirtualLiveType()
    {
        return Result();
    }

    public UIPartsLeftTabListTextCell.TextViewData get_TextViewData()
    {
        return Result();
    }

}
