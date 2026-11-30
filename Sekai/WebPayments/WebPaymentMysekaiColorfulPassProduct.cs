// Sekai.WebPayments.WebPaymentMysekaiColorfulPassProduct
namespace Sekai.WebPayments;

class WebPaymentMysekaiColorfulPassProduct
{
    public WebPaymentMysekaiColorfulPassProduct(ProductInfoModel productInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        WebPayments.WebPaymentMysekaiColorfulPassProduct.GetProductName(/* … */);
        UnresolvedCall();
        WebPayments.WebPaymentMysekaiColorfulPassProduct.GetExpiredAt(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        // cmp x20, #0
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.TimestampToDateTime(/* … */);
        return Result();
    }

    private long GetExpiredAt()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UserDataManager.GetUserMysekaiColorfulPass(/* … */);
        if (x0 == 0) goto B5;
        return Result();

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B17:
        UnresolvedCall();
    }

    private string GetProductName(ProductInfoModel productInfo)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = ProductInfoModel.ProductId;
        if (x20 == 0) goto B12;
        MasterDataManager.GetMasterBillingProduct(/* … */);
        if (x0 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterBillingShopItemsByProductGroupId(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public DateTime get_EffectiveDate()
    {
        return Result();
    }

    public bool get_IsInvalid()
    {
        return Result();
    }

    public string get_ProductName()
    {
        return Result();
    }

}
