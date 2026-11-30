// Sekai.Mysekai.SecretShopResultViewModel
namespace Sekai.Mysekai;

class SecretShopResultViewModel
{
    public SecretShopResultViewModel(MysekaiBlueprintShopItemModel shopItemModel)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B2;
        Mysekai.SecretShopResultViewModel.GetPickupTitle(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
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

}
