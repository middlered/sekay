// Sekai.WebPayments.WebPaymentMissionPassProduct
namespace Sekai.WebPayments;

class WebPaymentMissionPassProduct
{
    public WebPaymentMissionPassProduct(ProductInfoModel productInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        WebPayments.WebPaymentMissionPassProduct.GetProductName(/* … */);
        UnresolvedCall();
        WebPayments.WebPaymentMissionPassProduct.GetEndAt(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        // cmp x20, #0
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.TimestampToDateTime(/* … */);
        return Result();
    }

    private long GetEndAt()
    {
        // Generated implementations: 1, 24 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        UserDataManager.GetLiveMissions(/* … */);
        if (x0 == 0) goto B14;
        if (w9 != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x19 != 0) goto B47;
        if (w10 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B47:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B40;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMasterLiveMissionPeriods(/* … */);
        if (x0 == 0) goto B22;
        goto B31;

    B14:
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B16:
        if (w8 == 0) goto B34;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        goto B30;

    B22:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B24:
        if (w8 == 0) goto B38;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:

    B30:
        CP.LogUtility.LogError(/* … */);

    B31:
        return Result();

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B40:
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
