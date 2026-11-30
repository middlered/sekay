// Sekai.Menu.Data.InventoryItemData
namespace Sekai.Menu.Data;

class InventoryItemData
{
    public InventoryItemData()
    {
        TailCall(System.Object..ctor);
    }

    public List<InventoryItemDataBase.Setting> Create(List<UserResource> resources)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public override List<InventoryItemDataBase.Setting> Create()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Menu.Data.InventoryItemData.GetCoin(/* … */);
        Menu.Data.InventoryItemData.GetVirtualCoin(/* … */);
        Menu.Data.InventoryItemData.GetMaterial(/* … */);
        Menu.Data.InventoryItemData.GetPracticeTicket(/* … */);
        Menu.Data.InventoryItemData.GetSkillPracticeTicket(/* … */);
        Menu.Data.InventoryItemData.GetBoostItem(/* … */);
        return Result();
    }

    private void GetBoostItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x25 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        goto B7;

    B6:
        // cmp w26, w8
        if (ArmCondition.GE) goto B20;

    B7:
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w26, w8
        if (ArmCondition.HS) goto B22;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterBoostItem(/* … */);
        // cmp w26, w8
        if (ArmCondition.HS) goto B22;
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x21 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        // cmp w26, w8
        if (ArmCondition.HS) goto B22;
        if (x8 == 0) goto B21;
        UnresolvedCall();
        goto B6;

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private void GetCoin()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (w20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        WordingManager.Get(/* … */);
        UnresolvedCall();

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void GetMaterial()
    {
        // Generated implementations: 1, 136 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x20 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B16;

    B14:
        UnresolvedCall();

    B15:
        // cmp w25, w8
        if (ArmCondition.GE) goto B28;

    B16:
        if (x8 == 0) goto B27;
        if (w8 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w25, w8
        if (ArmCondition.HS) goto B29;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterMaterial(/* … */);
        if (x0 == 0) goto B27;
        _ = MasterMaterial.MaterialType;
        // cmp w0, #0xb
        // ccmp w8, #0, #4, ls
        if (ArmCondition.NE) goto B15;
        // cmp w25, w8
        if (ArmCondition.HS) goto B29;
        if (x8 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        // cmp w25, w8
        if (ArmCondition.HS) goto B29;
        if (x8 != 0) goto B14;

    B27:
        UnresolvedCall();

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    private void GetPracticeTicket()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x25 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        goto B8;

    B7:
        // cmp w26, w8
        if (ArmCondition.GE) goto B21;

    B8:
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w26, w8
        if (ArmCondition.HS) goto B23;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterPracticeTicket(/* … */);
        // cmp w26, w8
        if (ArmCondition.HS) goto B23;
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x21 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        // cmp w26, w8
        if (ArmCondition.HS) goto B23;
        if (x8 == 0) goto B22;
        UnresolvedCall();
        goto B7;

    B21:
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    private void GetSkillPracticeTicket()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x25 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        goto B8;

    B7:
        // cmp w26, w8
        if (ArmCondition.GE) goto B21;

    B8:
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w26, w8
        if (ArmCondition.HS) goto B23;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterSkillPracticeTicket(/* … */);
        // cmp w26, w8
        if (ArmCondition.HS) goto B23;
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x21 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        // cmp w26, w8
        if (ArmCondition.HS) goto B23;
        if (x8 == 0) goto B22;
        UnresolvedCall();
        goto B7;

    B21:
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    private void GetVirtualCoin()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (w20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        WordingManager.Get(/* … */);
        UnresolvedCall();

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private bool IsHideMaterial(MaterialType materialType)
    {
        // cmp w1, #7
        // ccmp w8, #0xa, #4, ne
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
