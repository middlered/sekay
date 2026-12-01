// Sekai.AreaShopCell.ViewData
namespace Sekai;

class AreaShopCell.ViewData
{
    public ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public bool get_HasMultiUnitEffect()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_IsUnlockableAreaItem()
    {
        // cmp x8, #0
        return Result();
    }

    public MasterAreaItemLevel get_MasterAreaItemLevel()
    {
        return Result();
    }

    public MasterAreaItem get_MasterAreaitem()
    {
        return Result();
    }

    public MasterShopItem get_MasterShopItem()
    {
        return Result();
    }

    public MasterAreaItemLevel get_MultiUnitLevel()
    {
        return Result();
    }

    public int get_ShopId()
    {
        return Result();
    }

    public UserShopItem get_UserData()
    {
        return Result();
    }

    public void set_MasterAreaItemLevel(MasterAreaItemLevel value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterAreaitem(MasterAreaItem value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterShopItem(MasterShopItem value)
    {
        TailCall(Unresolved);
    }

    public void set_MultiUnitLevel(MasterAreaItemLevel value)
    {
        TailCall(Unresolved);
    }

    public void set_ShopId(int value)
    {
        return;
    }

    public void set_UserData(UserShopItem value)
    {
        TailCall(Unresolved);
    }

}
