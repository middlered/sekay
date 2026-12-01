// Sekai.Mysekai.SecretShopPurchaseConfirmViewModel
namespace Sekai.Mysekai;

class SecretShopPurchaseConfirmViewModel
{
    public SecretShopPurchaseConfirmViewModel(MysekaiBlueprintShopItemModel blueprintShopItemModel, Action<MysekaiBlueprintShopItemModel> onPurchase, Action toCrystalShop)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B13;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = UserDataManager.CurrentTotalJewel;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        // cmp w8, w9
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void InvokeOnPurchase()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void InvokeToCrystalShop()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

}
