// Sekai.MasterPaidVirtualLiveShopItem
namespace Sekai;

class MasterPaidVirtualLiveShopItem
{
    public MasterPaidVirtualLiveShopItem()
    {
        TailCall(System.Object..ctor);
    }

    public PaidVirtualLiveShopItemPurchaseType get_PurchaseType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
