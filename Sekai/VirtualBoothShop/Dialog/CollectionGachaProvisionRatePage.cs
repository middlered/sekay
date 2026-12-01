// Sekai.VirtualBoothShop.Dialog.CollectionGachaProvisionRatePage
namespace Sekai.VirtualBoothShop.Dialog;

class CollectionGachaProvisionRatePage
{
    public CollectionGachaProvisionRatePage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int gachaId)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachaDetailByGachaId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (x20 == 0) goto B23;
        // cmp w9, #1
        if (ArmCondition.LT) goto B41;
        goto B31;

    B30:
        if (ArmCondition.EQ) goto B34;

    B31:
        if (x11 == 0) goto B23;
        // cmp w12, w22
        if (ArmCondition.NE) goto B30;
        goto B30;

    B34:
        if (x21 == 0) goto B19;

    B35:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x26, x8
        if (ArmCondition.HS) goto B20;
        if (x23 == 0) goto B23;
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B23;
        _ = CustomProfile.MasterCustomProfileCollectionGachaDetail.CustomProfileResourceType;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B39;
        if (x22 != 0) goto B40;
        goto B23;

    B39:
        if (x22 == 0) goto B23;

    B40:
        // cmp x26, x8
        VirtualBoothShop.Dialog.Parts.ProvisionRateCell.Setup(/* … */);
        // cmp x26, x8
        if (ArmCondition.LT) goto B35;

    B41:
        return;

    B19:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (x21 == 0) goto B23;
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        _ = CustomProfile.MasterCustomProfileCollectionGachaDetail.CustomProfileResourceType;
        UnresolvedCall();
    }

}
