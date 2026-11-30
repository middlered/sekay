// Sekai.ApiData.MasterCollectionShopTab
namespace Sekai.ApiData;

class MasterCollectionShopTab
{
    public MasterCollectionShopTab()
    {
        TailCall(System.Object..ctor);
    }

    public CollectionShopTabType get_CollectionShopTabType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
