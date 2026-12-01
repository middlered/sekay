// Sekai.Mysekai.SecretShopItemDetailViewModel
namespace Sekai.Mysekai;

class SecretShopItemDetailViewModel
{
    public SecretShopItemDetailViewModel(MysekaiBlueprintShopItemModel shopItemModel, Action<MysekaiBlueprintShopItemModel> onPurchase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        _ = MasterDataManager.MysekaiBlueprintShop;
        if (x0 == 0) goto B23;
        if (x1 == 0) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B22;
        Mysekai.MysekaiSecretShopUtility.IsValidBlueprint(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B10;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMysekaiBlueprint(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B22;
        Mysekai.MysekaiResourceUtility.GetMysekaiBlueprintName(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiFixtureTagUtility.CreateHashTagViewModels(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        Mysekai.MysekaiFixtureUtility.GetGridSizeText(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        UserDataManager.HasMysekaiBlueprint(/* … */);
        if (x8 == 0) goto B22;
        Mysekai.SecretShopItemDetailViewModel.GetPickupTitle(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B22;
        Mysekai.SecretShopItemDetailViewModel.GetPickupBreadcrumb(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public SecretShopItemDetailViewModel(MysekaiSecretShopResourceItemModel shopItemModel, Action<MysekaiSecretShopResourceItemModel> onPurchase)
    {
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        _ = Mysekai.MysekaiSecretShopResourceItemModel.RepresentativeDetail;
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        if (x8 == 0) goto B4;
        Utility.ResourceBoxUtility.GetResourceDescription(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B4;
        UnresolvedCall();
        Mysekai.MysekaiSecretShopUtility.GetOwnedResourceItemCount(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        _ = Mysekai.MysekaiSecretShopResourceItemModel.IsUnlimited;
        _ = Mysekai.MysekaiSecretShopResourceItemModel.RemainingExchangeCount;
        Mysekai.SecretShopItemDetailViewModel.GetResourceBreadcrumb(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B4:
        UnresolvedCall();

    B5:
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

    private string GetPickupBreadcrumb(MysekaiBlueprintShopItemLotteryType shopItemLotteryType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #1
        if (ArmCondition.EQ) goto B7;
        if (w19 != 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.WordingManager.Get);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Sekai.WordingManager.Get);

    B10:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;
    }

    private string GetPickupTitle(MysekaiBlueprintShopItemLotteryType shopItemLotteryType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #1
        if (ArmCondition.EQ) goto B7;
        if (w19 != 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.WordingManager.Get);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Sekai.WordingManager.Get);

    B10:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;
    }

    private string GetResourceBreadcrumb(MysekaiShopType mysekaiShopType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #1
        if (ArmCondition.EQ) goto B7;
        if (w19 != 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.WordingManager.Get);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Sekai.WordingManager.Get);

    B10:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;
    }

    public void InvokeOnPurchase()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B5:
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    // Generated implementations without a unique parent method: 1.
}
