// Sekai.ApiData.UserMysekaiBlueprintShopItem
namespace Sekai.ApiData;

class UserMysekaiBlueprintShopItem
{
    public UserMysekaiBlueprintShopItem()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public MysekaiBlueprintShopItemLotteryType get_BlueprintShopItemLotteryType()
    {
        return Result();
    }

    public void set_BlueprintShopItemLotteryType(MysekaiBlueprintShopItemLotteryType value)
    {
        return;
    }

}
