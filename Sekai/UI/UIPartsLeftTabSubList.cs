// Sekai.UI.UIPartsLeftTabSubList
namespace Sekai.UI;

class UIPartsLeftTabSubList
{
    public UIPartsLeftTabSubList()
    {
        TailCall(Sekai.UI.UIPartsLeftTabListBase..ctor);
    }

    protected override bool AllowsPublishSelectEvent(UIPartsLeftTabListCellBase.ViewData beforeSelectedData, UIPartsLeftTabListCellBase.ViewData viewData)
    {
        return Result();
    }

}
