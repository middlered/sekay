// Sekai.Mysekai.Inventory.DisassembleUtility
namespace Sekai.Mysekai.Inventory;

class DisassembleUtility
{
    public static KeyValuePair<MasterMysekaiMaterial, int>[] CalcDisassembleReward(UIPartsFixtureThumbnail.FixtureThumbnailData data, int selectedNum)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<Mysekai.Inventory.DisassembleUtility.<>c__DisplayClass0_0>(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        TailCall(Sekai.Mysekai.Inventory.DisassembleUtility.CalcDisassembleRewardFromBlueprint);

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterMysekaiFixtureOnlyDisassembleMaterials(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        if (w8 == 0) goto B11;
        TailCall(Sekai.Mysekai.Inventory.DisassembleUtility.CalcDisassembleRewardFromFixtureOnlyDisassembleMaterials);

    B11:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B13:
        if (w8 == 0) goto B18;

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B15:
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B19:
        UnresolvedCall();
        return Result();

    B20:
        UnresolvedCall();
    }

    private static KeyValuePair<MasterMysekaiMaterial, int>[] CalcDisassembleRewardFromBlueprint(UIPartsFixtureThumbnail.FixtureThumbnailData data, int selectedNum)
    {
        // Generated implementations: 2, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B53;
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

    B53:
        UnresolvedCall();
        CallConstructor<Mysekai.Inventory.DisassembleUtility.<>c__DisplayClass1_0>(/* … */);
        if (x20 == 0) goto B41;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMysekaiBlueprints(/* … */);
        if (x0 == 0) goto B30;
        if (w9 == 0) goto B46;
        if (x21 == 0) goto B47;

    B45:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B13;
        goto B30;

    B46:
        UnresolvedCall();
        if (x21 != 0) goto B45;

    B47:
        if (w10 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B30;

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B30;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMysekaiBlueprintMysekaiMaterialCost(/* … */);
        if (x0 == 0) goto B30;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B41;
        if (x25 == 0) goto B41;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        // fcmp s1, s0
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B41;
        // cmp x22, x8
        if (ArmCondition.HS) goto B42;
        UnresolvedCall();
        // cmp x22, x8
        if (ArmCondition.LT) goto B19;
        goto B36;

    B30:
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B32:
        if (w8 == 0) goto B39;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:

    B36:
        return Result();

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
    }

    public static UserResource CalcDisassembleRewardFromDisassembleMaster(MasterMysekaiFixtureDisassembleResource data, int selectedNum)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B7;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    private static KeyValuePair<MasterMysekaiMaterial, int>[] CalcDisassembleRewardFromFixtureOnlyDisassembleMaterials(int selectedNum, List<MasterMysekaiFixtureOnlyDisassembleMaterial> list)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        if (x21 == 0) goto B13;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        if (x24 == 0) goto B16;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp x22, x8
        if (ArmCondition.HS) goto B12;
        UnresolvedCall();
        // cmp x22, x8
        if (ArmCondition.LT) goto B6;

    B11:
        return Result();

    B12:
        UnresolvedCall();

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        if (x21 == 0) goto B16;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
    }

}
