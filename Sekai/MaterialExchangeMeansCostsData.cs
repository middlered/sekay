// Sekai.MaterialExchangeMeansCostsData
namespace Sekai;

class MaterialExchangeMeansCostsData
{
    private MaterialExchangeMeansCostsData(MasterMaterialExchangeCost[] costs, string assetBundleName, string atlasName, string fileName, string resourceName, int quantity, int possessionCount)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static MaterialExchangeMeansCostsData[] CreateMeansCostsDataArray(MasterMaterialExchangeSummary exchangeSummary, MasterMaterialExchange materialExchange)
    {
        // Generated implementations: 3, 392 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B48;
        if (x24 == 0) goto B8;
        // cmp w9, #1
        if (ArmCondition.LT) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B48;

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B48;
        if (x8 == 0) goto B20;
        if (w8 == 0) goto B49;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.Get(/* … */);
        if (x23 == 0) goto B48;
        _ = ApiData.MasterMaterialExchangeCost.ResourceType;
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        System.String.Format(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B50;
        if (w8 == 0) goto B49;
        UnresolvedCall();
        if (x20 == 0) goto B48;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        Utility.UserDataUtility.GetHaveQuantity(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B48;
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B44;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        AssetBundleNames.GetMaterialExchangeThumbnailName(/* … */);
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B42;
        if (w10 == 0) goto B43;
        if (x9 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B46;
        UnresolvedCall();
        goto B23;

    B38:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B39:
        if (x19 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B41:
        UnresolvedCall();
        goto B47;

    B42:
        UnresolvedCall();
        goto B47;

    B43:
        UnresolvedCall();
        goto B47;

    B44:
        UnresolvedCall();
        goto B47;

    B45:
        UnresolvedCall();
        goto B47;

    B46:
        UnresolvedCall();

    B47:

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B39;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public string get_AssetBundleName()
    {
        return Result();
    }

    public string get_AtlasName()
    {
        return Result();
    }

    public MasterMaterialExchangeCost[] get_Costs()
    {
        return Result();
    }

    public string get_FileName()
    {
        return Result();
    }

    public int get_PossessionCount()
    {
        return Result();
    }

    public int get_Quantity()
    {
        return Result();
    }

    public string get_ResourceName()
    {
        return Result();
    }

}
