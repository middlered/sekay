// Sekai.StampShopCellViewData
namespace Sekai;

class StampShopCellViewData
{
    public StampShopCellViewData()
    {
        TailCall(System.Object..ctor);
    }

    public bool get_IsNew()
    {
        return Result();
    }

    public MasterShopItem get_MasterShopItem()
    {
        return Result();
    }

    public MasterStamp get_MasterStamp()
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

    public void set_IsNew(bool value)
    {
        return;
    }

    public void set_MasterShopItem(MasterShopItem value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterStamp(MasterStamp value)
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
