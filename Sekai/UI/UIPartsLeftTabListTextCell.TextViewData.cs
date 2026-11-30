// Sekai.UI.UIPartsLeftTabListTextCell.TextViewData
namespace Sekai.UI;

class UIPartsLeftTabListTextCell.TextViewData
{
    public TextViewData(int id, string text, UIPartsLeftTabListCellBase.ViewData[] subTabData, bool isSub = false)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public TextViewData(string text, UIPartsLeftTabListCellBase.ViewData[] subTabData, bool isSub = false)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public string get_Text()
    {
        return Result();
    }

    public void set_Text(string value)
    {
        TailCall(Unresolved);
    }

}
