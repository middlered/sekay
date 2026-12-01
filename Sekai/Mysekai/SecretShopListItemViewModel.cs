// Sekai.Mysekai.SecretShopListItemViewModel
namespace Sekai.Mysekai;

class SecretShopListItemViewModel
{
    public SecretShopListItemViewModel(MysekaiSecretShopItemModelBase shopItemModel, Action<MysekaiSecretShopItemModelBase> onSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        // cmp x8, x9
        if (ArmCondition.EQ) goto B11;
        // cmp x8, x9
        if (ArmCondition.NE) goto B13;
        _ = Mysekai.MysekaiSecretShopResourceItemModel.RepresentativeDetail;
        UnresolvedCall();
        _ = Mysekai.MysekaiSecretShopResourceItemModel.IsUnlimited;
        _ = Mysekai.MysekaiSecretShopResourceItemModel.RemainingExchangeCount;
        return Result();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMysekaiBlueprint(/* … */);
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        System.Object.GetType(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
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
