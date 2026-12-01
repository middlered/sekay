// Sekai.Mysekai.SecretShopPurchaseConfirmViewModel
namespace Sekai.Mysekai;

class SecretShopPurchaseConfirmViewModel
{
    public SecretShopPurchaseConfirmViewModel(MysekaiBlueprintShopItemModel blueprintShopItemModel, Action<MysekaiBlueprintShopItemModel> onPurchase, Action toCrystalShop)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B13;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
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

    public SecretShopPurchaseConfirmViewModel(MysekaiSecretShopResourceItemModel resourceItemModel, Action<MysekaiSecretShopResourceItemModel, int> onPurchase, Action toCrystalShop)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B16;
        _ = Mysekai.MysekaiSecretShopResourceItemModel.RepresentativeDetail;
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        Mysekai.MysekaiSecretShopUtility.GetOwnedResourceItemCount(/* … */);
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        _ = UserDataManager.CurrentTotalJewel;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        MysekaiUserDataUtility.GetRemainingMaterialCapacity(/* … */);
        Mysekai.SecretShopPurchaseConfirmViewModel.CalculateCostLimitedCount(/* … */);
        if (w9 != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        System.Math.Min(/* … */);
        // cmp w8, #0
        // ccmp w23, #1, #0, gt
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B13:
        Mysekai.SecretShopPurchaseConfirmViewModel.CalculateCostLimitedCount(/* … */);
        if (w9 != 0) goto B12;
        goto B11;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private static int CalculateCostLimitedCount(MysekaiSecretShopResourceItemModel resourceItemModel, int currentTotalJewelQuantity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        CallIndirect(x9);
        // cmp w0, #0
        if (ArmCondition.LE) goto B8;
        CallIndirect(x9);
        _ = Mysekai.MysekaiSecretShopResourceItemModel.IsUnlimited;
        if ((w0 & (1UL << 0)) != 0) goto B10;
        _ = Mysekai.MysekaiSecretShopResourceItemModel.RemainingExchangeCount;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(System.Math.Min);

    B8:
        _ = Mysekai.MysekaiSecretShopResourceItemModel.IsUnlimited;
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B10:
        return Result();

    B11:
        _ = Mysekai.MysekaiSecretShopResourceItemModel.RemainingExchangeCount;
        if (w9 == 0) goto B13;
        TailCall(System.Math.Min);

    B13:
        UnresolvedCall();
        TailCall(System.Math.Min);

    B14:
        UnresolvedCall();
    }

    private static int CalculateMaterialCapacityLimitedCount(MysekaiSecretShopResourceItemModel resourceItemModel)
    {
        if (x0 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.LT) goto B3;
        MysekaiUserDataUtility.GetRemainingMaterialCapacity(/* … */);
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Dispose()
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void InvokeOnPurchase()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B0;
        if (x8 == 0) goto B2;
        CallIndirect(x9);
        return;

    B0:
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

    public void OnCountChanged(int count)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        return;
    }

    public bool get_CanPurchase()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B11;
        Mysekai.MysekaiSecretShopResourceItemModel.CanAfford(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        return Result();

    B4:
        // cmp w8, w9
        if (ArmCondition.LE) goto B6;
        return Result();

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        // cmp w8, #0
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public bool get_IsEnoughCost()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x8 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiSecretShopResourceItemModel.CanAfford);

    B3:
        // cmp w8, w9
        return Result();

    B4:
        UnresolvedCall();
    }

    public string get_PurchaseDescription()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        // cmp w9, #1
        if (ArmCondition.NE) goto B6;

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public int get_RequiredJewelQuantity()
    {
        // cmp w9, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return Result();
    }

    public int get_SelectedCount()
    {
        return Result();
    }

    private void set_SelectedCount(int value)
    {
        return;
    }

}
