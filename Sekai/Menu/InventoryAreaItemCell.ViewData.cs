// Sekai.Menu.InventoryAreaItemCell.ViewData
namespace Sekai.Menu;

class InventoryAreaItemCell.ViewData
{
    public ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public MasterAreaItemLevel get_BaseLevel()
    {
        return Result();
    }

    public bool get_HasMultiUnitEffect()
    {
        // cmp x8, #0
        return Result();
    }

    public MasterAreaItemLevel get_MultiUnitLevel()
    {
        return Result();
    }

    public void set_BaseLevel(MasterAreaItemLevel value)
    {
        TailCall(Unresolved);
    }

    public void set_MultiUnitLevel(MasterAreaItemLevel value)
    {
        TailCall(Unresolved);
    }

}
