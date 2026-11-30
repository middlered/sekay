// Sekai.Mysekai.MysekaiSecretShopModel
namespace Sekai.Mysekai;

class MysekaiSecretShopModel
{
    public MysekaiSecretShopModel()
    {
        TailCall(System.Object..ctor);
    }

    public SecretShopHasBlueprintConfirmViewModel CreateSecretShopHasBlueprintConfirmViewModel(int blueprintId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        Mysekai.MysekaiResourceUtility.GetMysekaiBlueprintName(/* … */);
        UnresolvedCall();
        return Result();
    }

    public SecretShopItemDetailViewModel CreateSecretShopItemDetailViewModel(MysekaiBlueprintShopItemModel shopItemModel, Action<MysekaiBlueprintShopItemModel> onPurchase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.SecretShopItemDetailViewModel>(/* … */);
        return Result();
    }

    public SecretShopListViewModel CreateSecretShopListViewModel(Action<MysekaiBlueprintShopItemModel> onSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        Mysekai.SecretShopListViewModel.DisposeListItemViewModelsIfNeeded(/* … */);

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        Mysekai.SecretShopListViewModel.CreateSecretShopItemModels(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public SecretShopPurchaseConfirmViewModel CreateSecretShopPurchaseConfirmViewModel(MysekaiBlueprintShopItemModel shopItemModel, Action<MysekaiBlueprintShopItemModel> onPurchase, Action toCrystalShop)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.SecretShopPurchaseConfirmViewModel>(/* … */);
        return Result();
    }

    public SecretShopResultViewModel CreateSecretShopResultViewModel(MysekaiBlueprintShopItemModel shopItemModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B4;
        Mysekai.SecretShopResultViewModel.GetPickupTitle(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.SecretShopListViewModel.DisposeListItemViewModelsIfNeeded);

    B2:
        return;
    }

}
