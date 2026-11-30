// Sekai.CrystalShop.Data.ShopBaseItemData.Setting.BillingServerSetting
namespace Sekai.CrystalShop.Data;

class ShopBaseItemData.Setting.BillingServerSetting
{
    public BillingServerSetting()
    {
        TailCall(System.Object..ctor);
    }

    public DateTime get_ServerDateTime()
    {
        return Result();
    }

    public string get_TransactionId()
    {
        return Result();
    }

    public long get_UserBillingHistoryId()
    {
        return Result();
    }

    public void set_ServerDateTime(DateTime value)
    {
        return;
    }

    public void set_TransactionId(string value)
    {
        TailCall(Unresolved);
    }

    public void set_UserBillingHistoryId(long value)
    {
        return;
    }

}
