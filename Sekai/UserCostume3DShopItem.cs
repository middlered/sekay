// Sekai.UserCostume3DShopItem
namespace Sekai;

class UserCostume3DShopItem
{
    public UserCostume3DShopItem()
    {
        TailCall(System.Object..ctor);
    }

    public SaleStatus get_Status()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
