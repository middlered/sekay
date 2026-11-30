// Sekai.LiveArchiveShopListItemViewData
namespace Sekai;

class LiveArchiveShopListItemViewData
{
    public LiveArchiveShopListItemViewData()
    {
        TailCall(System.Object..ctor);
    }

    public bool get_IsNew()
    {
        return Result();
    }

    public bool get_IsSoldOut()
    {
        return Result();
    }

    public MasterPaidVirtualLiveShopItem get_PaidVirtualLiveShopItem()
    {
        return Result();
    }

    public MasterPaidVirtualLive[] get_PaidVirtualLives()
    {
        return Result();
    }

    public MasterVirtualLive get_VirtualLive()
    {
        return Result();
    }

    public void set_IsNew(bool value)
    {
        return;
    }

    public void set_IsSoldOut(bool value)
    {
        return;
    }

    public void set_PaidVirtualLiveShopItem(MasterPaidVirtualLiveShopItem value)
    {
        TailCall(Unresolved);
    }

    public void set_PaidVirtualLives(MasterPaidVirtualLive[] value)
    {
        TailCall(Unresolved);
    }

    public void set_VirtualLive(MasterVirtualLive value)
    {
        TailCall(Unresolved);
    }

}
