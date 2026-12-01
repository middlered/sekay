// Sekai.WebPayments.WebPaymentReflectionResult
namespace Sekai.WebPayments;

class WebPaymentReflectionResult
{
    public WebPaymentReflectionResult(bool isSucceeded, IReadOnlyList<ProductInfoModel> productInfos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B61:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        WebPayments.WebPaymentReflectionResult.GetReflectedShopItems(/* … */);
        UnresolvedCall();
        WebPayments.WebPaymentReflectionResult.CreateWebPaymentTermProducts(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B64;
        if (x8 == 0) goto B68;
        if (x8 == 0) goto B66;
        if (x20 != 0) goto B7;
        goto B68;

    B64:
        if (x20 != 0) goto B7;
        goto B68;

    B66:
        if (x8 == 0) goto B68;
        // cmp w8, #0
        if (x20 == 0) goto B68;

    B7:
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        if (x0 == 0) goto B48;
        goto B17;

    B15:

    B16:
        if (x20 == 0) goto B48;

    B17:
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x20 == 0) goto B50;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        if (x0 == 0) goto B49;
        // cmp w8, #6
        if (ArmCondition.EQ) goto B15;
        // cmp w8, #8
        if (ArmCondition.NE) goto B16;
        goto B16;

    B35:
        if (x20 == 0) goto B46;

    B36:
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);

    B46:
        if (x19 != 0) goto B52;
        return Result();

    B48:
        UnresolvedCall();
        goto B51;

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:

    B68:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        goto B69;
        goto B69;
        goto B69;
        goto B69;

    B69:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B36;
        goto B46;

    B71:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IWebPaymentTermProduct CreateWebPaymentTermProduct(ProductInfoModel reflectedPassShopItem)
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
        if (x19 == 0) goto B20;
        // cmp w8, #6
        if (ArmCondition.LE) goto B26;
        // cmp w8, #9
        if (ArmCondition.EQ) goto B5;
        // cmp w8, #8
        if (ArmCondition.EQ) goto B15;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B5;
        goto B6;

    B26:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B5;
        // cmp w8, #6
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        CallConstructor<WebPayments.WebPaymentColorfulPassProduct>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<WebPayments.WebPaymentMissionPassProduct>(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        CallConstructor<WebPayments.WebPaymentMysekaiColorfulPassProduct>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B8:
        if (w8 == 0) goto B18;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B20:
        UnresolvedCall();
    }

    private IWebPaymentTermProduct[] CreateWebPaymentTermProducts(IReadOnlyList<ProductInfoModel> productInfos)
    {
        // Generated implementations: 2, 292 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B49;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B45;
        goto B12;

    B11:
        if (x20 == 0) goto B45;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x20 == 0) goto B46;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        WebPayments.WebPaymentReflectionResult.CreateWebPaymentTermProduct(/* … */);
        if (x1 == 0) goto B11;
        if (x19 == 0) goto B47;
        UnresolvedCall();
        goto B11;

    B29:
        if (x21 == 0) goto B37;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);

    B37:
        if (x20 != 0) goto B50;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x20 != 0) goto B44;
        if (w9 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B44:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B45:
        UnresolvedCall();
        goto B48;

    B46:
        UnresolvedCall();
        goto B48;

    B47:
        UnresolvedCall();

    B48:

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B30;
        goto B37;

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private MasterBillingShopItem[] GetReflectedShopItems(IReadOnlyList<ProductInfoModel> productInfos)
    {
        // Generated implementations: 5, 432 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #0
        if (ArmCondition.LE) goto B12;

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        if (x20 != 0) goto B17;
        goto B14;

    B11:
        CallIndirect(x8);
        // cmp w0, #0
        if (ArmCondition.GT) goto B8;

    B12:
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
        if (x20 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B20;
        if (x20 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x20 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B27;
        if (x20 != 0) goto B31;
        goto B28;

    B27:
        UnresolvedCall();
        if (x20 != 0) goto B31;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B34;
        if (x20 != 0) goto B38;
        goto B35;

    B34:
        UnresolvedCall();
        if (x20 != 0) goto B38;

    B35:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    public bool get_IsReflectedColorfulPass()
    {
        return Result();
    }

    public bool get_IsReflectedMysekaiColorfulPass()
    {
        return Result();
    }

    public MasterBillingShopItem[] get_ReflectedShopItems()
    {
        return Result();
    }

    public IWebPaymentTermProduct[] get_ReflectedTermProducts()
    {
        return Result();
    }

    public bool get_ShouldShowResult()
    {
        return Result();
    }

}
