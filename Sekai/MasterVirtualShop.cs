// Sekai.MasterVirtualShop
namespace Sekai;

class MasterVirtualShop
{
    public MasterVirtualShop()
    {
        TailCall(System.Object..ctor);
    }

    public MasterVirtualShop.VirtualShopDisplayType get_DisplayType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public MasterVirtualShop.VirtualShopType get_ShopType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
