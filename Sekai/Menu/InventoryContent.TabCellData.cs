// Sekai.Menu.InventoryContent.TabCellData
namespace Sekai.Menu;

class InventoryContent.TabCellData
{
    public TabCellData(InventoryContent.PageType pageType, string text)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        TailCall(Unresolved);
    }

    public InventoryContent.PageType get_PageType()
    {
        return Result();
    }

    public UIPartsLeftTabListTextCell.TextViewData get_TextViewData()
    {
        return Result();
    }

}
