// Sekai.Mysekai.SecretShopListItemViewModel
namespace Sekai.Mysekai;

class SecretShopListItemViewModel
{
    public SecretShopListItemViewModel(MysekaiBlueprintShopItemModel mysekaiBlueprintShopItemModel, Action<MysekaiBlueprintShopItemModel> onSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMysekaiBlueprint(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public void Dispose()
    {
        TailCall(Unresolved);
    }

    public void InvokeOnSelected()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

}
