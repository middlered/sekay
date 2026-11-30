// Sekai.Mysekai.Inventory.MaterialCostList
namespace Sekai.Mysekai.Inventory;

class MaterialCostList
{
    public MaterialCostList()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MasterMysekaiBlueprint blueprint, int craftCount, bool useDummyMaterial, MasterMysekaiBlueprintMysekaiMaterialCost additionalMaterialCost)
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
        if (x22 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B7;
        if (x23 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        goto B9;

    B7:
        if (x0 == 0) goto B26;

    B9:
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMysekaiBlueprintMysekaiMaterialCost(/* … */);
        if (x0 == 0) goto B14;
        if (x23 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        Mysekai.Inventory.MaterialCostList.SetupMaterialCostList(/* … */);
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
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        // cmp w8, #1
        if (x22 == 0) goto B8;
        if (ArmCondition.LT) goto B9;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B6;
        goto B9;

    B8:
        if (ArmCondition.GE) goto B12;

    B9:
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.Inventory.MaterialCostList.SetupMaterialCostList(/* … */);
        MysekaiUserDataUtility.IsEnoughMaterialToCraft(/* … */);
        return;

    B11:
        UnresolvedCall();

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    private void SetupMaterialCostList(List<MasterMysekaiBlueprintMysekaiMaterialCost> materialCostList, int craftCount)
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
        if (w8 == 0) goto B26;
        // cmp w24, w8
        if (ArmCondition.NE) goto B27;

    B18:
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

    B26:
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.EQ) goto B18;

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        if (x25 != 0) goto B30;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 != 0) goto B35;
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiMaterial>(/* … */);
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B56;
        if (x24 == 0) goto B56;

    B35:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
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
        if (x25 == 0) goto B56;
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
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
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

    public bool get_IsEnoughMaterialToCraft()
    {
        return Result();
    }

    private void set_IsEnoughMaterialToCraft(bool value)
    {
        return;
    }

}
