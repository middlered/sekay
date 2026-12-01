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
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B43:
        Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachaDetailByGachaId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        _ = MasterDataManager.CustomProfileResourcesTable;
        Utility.CollectionGachaUtility.CalcTotalWeight(/* … */);
        if (x20 == 0) goto B23;
        // cmp w8, #1
        if (x21 == 0) goto B55;
        if (ArmCondition.LT) goto B56;

    B48:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x28, x8
        if (ArmCondition.HS) goto B20;
        if (x24 == 0) goto B23;
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B23;
        _ = CustomProfile.MasterCustomProfileCollectionGachaDetail.CustomProfileResourceType;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B23;
        Utility.CollectionGachaUtility.CalcGachaPickRate(/* … */);
        if (x24 == 0) goto B52;
        if (x23 != 0) goto B53;
        goto B23;

    B52:
        if (x23 == 0) goto B23;

    B53:
        // cmp x28, x8
        VirtualBoothShop.Dialog.Parts.ProvisionRateCell.Setup(/* … */);
        // cmp x28, x8
        if (ArmCondition.LT) goto B48;
        goto B56;

    B55:
        if (ArmCondition.GE) goto B19;

    B56:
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
