// Sekai.MaterialExchangeGroupingCostData
namespace Sekai;

class MaterialExchangeGroupingCostData
{
    public MaterialExchangeGroupingCostData(MasterMaterialExchangeRelationParent relationParent, MasterMaterialExchange materialExchange)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B8;
        MaterialExchangeGroupingCostData.GetRelationCosts(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B4:
        if (x0 == 0) goto B8;
        _ = ApiData.MasterMaterialExchangeCost.ResourceType;
        Utility.UserDataUtility.GetHaveQuantity(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B4;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool ExistsCost(MasterMaterialExchangeCost exchangeCost)
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private MasterMaterialExchangeCost[] GetRelationCosts(MasterMaterialExchange materialExchange, List<MasterMaterialExchangeRelationChild> relationChildren)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B24;
        if (x19 == 0) goto B22;

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B36;
        ApiData.MasterMaterialExchange.GetMaterialExchangeCost(/* … */);
        if (x1 == 0) goto B6;
        UnresolvedCall();
        goto B6;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B54:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B36;
        ApiData.MasterMaterialExchange.GetMaterialExchangeCost(/* … */);
        if (x0 != 0) goto B28;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B15;
        goto B25;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B30;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        if (x19 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B28:
        UnresolvedCall();
        goto B38;

    B29:
        UnresolvedCall();

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B37;

    B36:
        UnresolvedCall();
        goto B38;

    B37:
        UnresolvedCall();

    B38:
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private int GetTotalPossessionCount()
    {
        if (x21 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x0 == 0) goto B7;
        _ = ApiData.MasterMaterialExchangeCost.ResourceType;
        Utility.UserDataUtility.GetHaveQuantity(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B3;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public MasterMaterialExchangeCost[] get_Costs()
    {
        return Result();
    }

    public MasterMaterialExchangeRelationParent get_RelationParent()
    {
        return Result();
    }

    public int get_TotalPossessionCount()
    {
        return Result();
    }

}
