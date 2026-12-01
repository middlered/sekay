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

    public SecretShopItemDetailViewModel CreateSecretShopItemDetailViewModel(MysekaiSecretShopResourceItemModel shopItemModel, Action<MysekaiSecretShopResourceItemModel> onPurchase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.SecretShopItemDetailViewModel>(/* … */);
        return Result();
    }

    public SecretShopListViewModel CreateSecretShopListViewModel(Action<MysekaiBlueprintShopItemModel> onSelected, Action<MysekaiSecretShopResourceItemModel> onSelectedResourceItem)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x22 == 0) goto B8;
        Mysekai.SecretShopListViewModel.DisposeListItemViewModelsIfNeeded(/* … */);
        Mysekai.SecretShopListViewModel.DisposeResourceListItemViewModelsIfNeeded(/* … */);

    B8:
        UnresolvedCall();
        CallConstructor<Mysekai.SecretShopListViewModel>(/* … */);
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

    public SecretShopPurchaseConfirmViewModel CreateSecretShopPurchaseConfirmViewModel(MysekaiSecretShopResourceItemModel shopItemModel, Action<MysekaiSecretShopResourceItemModel, int> onPurchase, Action toCrystalShop)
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

    public SecretShopResultViewModel CreateSecretShopResultViewModel(MysekaiSecretShopResourceItemModel shopItemModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.SecretShopResultViewModel>(/* … */);
        return Result();
    }

    public void Dispose()
    {
        if (x19 == 0) goto B5;
        Mysekai.SecretShopListViewModel.DisposeListItemViewModelsIfNeeded(/* … */);
        TailCall(Sekai.Mysekai.SecretShopListViewModel.DisposeResourceListItemViewModelsIfNeeded);

    B5:
        return;
    }

}
