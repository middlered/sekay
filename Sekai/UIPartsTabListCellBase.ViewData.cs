// Sekai.UIPartsTabListCellBase.ViewData
namespace Sekai;

class UIPartsTabListCellBase.ViewData
{
    public ViewData(int id, UIPartsTabListCellBase.ViewData[] subTabListViewData)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public int get_Id()
    {
        return Result();
    }

    public UIPartsTabListCellBase.ViewData[] get_SubTabListViewData()
    {
        return Result();
    }

    public void set_Id(int value)
    {
        return;
    }

    public void set_SubTabListViewData(UIPartsTabListCellBase.ViewData[] value)
    {
        TailCall(Unresolved);
    }

}
