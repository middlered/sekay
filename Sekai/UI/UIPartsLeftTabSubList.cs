// Sekai.UI.UIPartsLeftTabSubList
namespace Sekai.UI;

class UIPartsLeftTabSubList
{
    public UIPartsLeftTabSubList()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override bool AllowsPublishSelectEvent(UIPartsLeftTabListCellBase.ViewData beforeSelectedData, UIPartsLeftTabListCellBase.ViewData viewData)
    {
        return Result();
    }

}
