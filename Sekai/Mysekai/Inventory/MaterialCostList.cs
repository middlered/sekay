// Sekai.Mysekai.Inventory.MaterialCostList
namespace Sekai.Mysekai.Inventory;

class MaterialCostList
{
    public MaterialCostList()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private List<MaterialCostList.MaterialCostModel> ResolveMaterialCostList(MasterMysekaiBlueprint blueprint, MasterMysekaiBlueprintTerm selectedTerm)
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

    B2:
        if (x20 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMysekaiBlueprintMysekaiMaterialTermCost(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B8:
        if (w8 == 0) goto B23;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMysekaiBlueprintMysekaiMaterialCost(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Converter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ConvertAll<__Il2CppFullySharedGenericType>);

    B18:
        return Result();

    B19:
        UnresolvedCall();
        CallConstructor<System.Converter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ConvertAll<__Il2CppFullySharedGenericType>);

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B25:
        UnresolvedCall();
    }

    public void Setup(MasterMysekaiBlueprint blueprint, int craftCount, bool useDummyMaterial, MasterMysekaiBlueprintMysekaiMaterialCost additionalMaterialCost, MasterMysekaiBlueprintTerm blueprintTerm)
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
        if (x22 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B7;
        Mysekai.Inventory.MaterialCostList.MaterialCostModel.FromMaterialCost(/* … */);
        if (x24 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        goto B33;

    B7:
        if (x0 == 0) goto B26;

    B33:
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.Inventory.MaterialCostList.ResolveMaterialCostList(/* … */);
        if (x0 == 0) goto B14;
        if (x24 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        Mysekai.Inventory.MaterialCostList.SetupMaterialCostList(/* … */);
        Mysekai.Inventory.MaterialCostList.ToMaterialCostList(/* … */);
        MysekaiUserDataUtility.IsEnoughMaterialToCraft(/* … */);

    B13:
        return;

    B14:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        TailCall(CP.LogUtility.LogError);

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B26:
        UnresolvedCall();
    }

    public void SetupAdditionalMaterial(List<MasterMysekaiBlueprintMysekaiMaterialCost> additionalMaterialCostList, int craftCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Converter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ConvertAll<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.Inventory.MaterialCostList.SetupMaterialCostList(/* … */);
        MysekaiUserDataUtility.IsEnoughMaterialToCraft(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupMaterialCostList(List<MaterialCostList.MaterialCostModel> materialCostList, int craftCount)
    {
        // Generated implementations: 1, 144 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B56;
        UnresolvedCall();
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B56;
        goto B8;

    B6:
        UnityEngine.GameObject.SetActive(/* … */);

    B7:
        if (x8 == 0) goto B56;

    B8:
        // cmp w9, w10
        if (ArmCondition.GE) goto B51;
        if (x11 == 0) goto B56;
        // cmp w9, w11
        if (ArmCondition.GE) goto B22;
        // cmp w9, w10
        if (ArmCondition.HS) goto B57;
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B56;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B56;
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        if (x8 == 0) goto B56;
        // cmp w9, w10
        if (ArmCondition.HS) goto B57;
        if (x0 == 0) goto B56;
        Mysekai.Inventory.MaterialCostCell.SetupCommonCharacterMaterial(/* … */);
        goto B7;

    B22:
        // cmp w9, w10
        if (ArmCondition.HS) goto B57;
        if (x0 == 0) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B6;
        goto B56;

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        if (x1 == 0) goto B74;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B31;

    B72:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B36;
        goto B56;

    B74:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 != 0) goto B72;

    B31:
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiMaterial>(/* … */);
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B56;
        if (x23 == 0) goto B56;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;

    B36:
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        if (x0 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x8 == 0) goto B56;
        // cmp w1, w9
        if (ArmCondition.HS) goto B57;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B56;
        if (x24 == 0) goto B56;
        Mysekai.Inventory.MaterialCostCell.Setup(/* … */);
        goto B7;

    B43:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B52;
        if ((w8 & (1UL << 0)) == 0) goto B53;

    B45:
        if (w8 == 0) goto B54;

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        CP.LogUtility.LogError(/* … */);

    B51:
        return;

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B45;

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B46;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B47;
        goto B48;

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
    }

    private static List<MasterMysekaiBlueprintMysekaiMaterialCost> ToMaterialCostList(List<MaterialCostList.MaterialCostModel> materialCostList)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        if (x19 == 0) goto B10;

    B4:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ConvertAll<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Converter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B4;

    B10:
        UnresolvedCall();
    }

    public bool get_IsEnoughMaterialToCraft()
    {
        return Result();
    }

    private void set_IsEnoughMaterialToCraft(bool value)
    {
        return;
    }

}
