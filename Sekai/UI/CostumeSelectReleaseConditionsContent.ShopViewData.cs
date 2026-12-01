// Sekai.UI.CostumeSelectReleaseConditionsContent.ShopViewData
namespace Sekai.UI;

class CostumeSelectReleaseConditionsContent.ShopViewData
{
    public ShopViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public MasterCostume3DShopItem get_CostumeShopItem()
    {
        return Result();
    }

    public string get_Name()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_Sentence()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    public UserResource[] get_UserResources()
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
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x20 == 0) goto B24;
        UnresolvedCall();
        if (w0 == 0) goto B9;
        // cmp w2, #1
        if (ArmCondition.LT) goto B10;
        System.Array.Clear(/* … */);
        goto B10;

    B7:
        if (x20 != 0) goto B23;
        goto B24;

    B9:

    B10:
        if (x8 == 0) goto B24;
        // cmp w20, #1
        if (ArmCondition.LT) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterCostume3D(/* … */);
        if (x0 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();

    B16:
        if (x8 == 0) goto B24;
        // cmp w20, #1
        if (ArmCondition.LT) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterCostume3D(/* … */);
        if (x0 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();

    B22:
        if (x20 == 0) goto B24;

    B23:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B24:
        UnresolvedCall();
    }

    public void set_CostumeShopItem(MasterCostume3DShopItem value)
    {
        TailCall(Unresolved);
    }

}
