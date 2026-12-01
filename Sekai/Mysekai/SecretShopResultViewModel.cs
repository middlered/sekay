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

    public SecretShopResultViewModel(MysekaiSecretShopResourceItemModel shopItemModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        _ = Mysekai.MysekaiSecretShopResourceItemModel.RepresentativeDetail;
        Mysekai.SecretShopResultViewModel.GetResourcePickupTitle(/* … */);
        UnresolvedCall();
        _ = Mysekai.MysekaiSecretShopResourceItemModel.RepresentativeDetail;
        Mysekai.MysekaiSecretShopUtility.TryGetResourceThumbnailAsset(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        UnresolvedCall();
        goto B6;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
    }

    private string GetPickupTitle(MysekaiBlueprintShopItemLotteryType shopItemLotteryType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        if (w19 == 0) goto B27;
        // cmp w19, #1
        if (ArmCondition.NE) goto B10;
        goto B28;

    B27:

    B28:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        WordingManager.Get(/* … */);
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        TailCall(Cysharp.Text.ZString.Concat<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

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
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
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

    private string GetResourcePickupTitle(ResourceBoxDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        // cmn w9, #3
        if (ArmCondition.HI) goto B23;
        // cmp w8, #0x2b
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B7:
        if (w8 == 0) goto B35;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        goto B21;

    B13:
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B15:
        if (w8 == 0) goto B31;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:

    B21:
        CP.LogUtility.LogError(/* … */);

    B22:
        goto B24;

    B23:

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        WordingManager.Get(/* … */);
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        Cysharp.Text.ZString.Concat<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;
    }

}
