// Sekai.UI.CostumeSelectColorCell.ViewData
namespace Sekai.UI;

class CostumeSelectColorCell.ViewData
{
    public ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public bool get_IsLocked()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    public MasterCostume3DDataModel get_MasterData()
    {
        return Result();
    }

    public Action<CostumeSelectColorCell.ViewData> get_OnClick()
    {
        return Result();
    }

    public UserCostume3DStatus get_UserData()
    {
        return Result();
    }

    public void set_IsLocked(bool value)
    {
        return;
    }

    public void set_IsSelected(bool value)
    {
        return;
    }

    public void set_MasterData(MasterCostume3DDataModel value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClick(Action<CostumeSelectColorCell.ViewData> value)
    {
        TailCall(Unresolved);
    }

    public void set_UserData(UserCostume3DStatus value)
    {
        TailCall(Unresolved);
    }

}
