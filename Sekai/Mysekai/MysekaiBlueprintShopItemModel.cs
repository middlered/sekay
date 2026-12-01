// Sekai.Mysekai.MysekaiBlueprintShopItemModel
namespace Sekai.Mysekai;

class MysekaiBlueprintShopItemModel
{
    public MysekaiBlueprintShopItemModel(UserMysekaiBlueprintShopItem userMysekaiBlueprintShopItem)
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiBlueprintShopItemModel.<>c__DisplayClass13_0>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiSecretShopItemModelBase>(/* … */);
        if (x8 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = MasterDataManager.MysekaiBlueprintShop;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B12;
        Mysekai.MysekaiResourceUtility.GetMysekaiBlueprintName(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B10;

    B10:
        Mysekai.MysekaiSecretShopUtility.HasBlueprint(/* … */);
        if (x8 == 0) goto B12;
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        goto B15;

    B14:
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public override int get_ConsumeJewelQuantity()
    {
        return Result();
    }

    public override bool get_IsAvailable()
    {
        // cmp w8, #0
        return Result();
    }

    public override string get_ShopItemName()
    {
        return Result();
    }

}
