// Sekai.Mysekai.MysekaiSecretShopUtility
namespace Sekai.Mysekai;

class MysekaiSecretShopUtility
{
    public static int GetOwnedResourceItemCount(ResourceBoxDetail detail)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiSecretShopUtility.GetOwnedResourceItemCount);

    B2:
        return Result();
    }

    public static int GetOwnedResourceItemCount(ResourceType resourceType, int resourceId)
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
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B14;
        // cmp w20, #0x2b
        if (ArmCondition.EQ) goto B9;
        // cmp w20, #0x2a
        if (ArmCondition.EQ) goto B7;
        // cmp w20, #0x29
        if (ArmCondition.NE) goto B13;
        TailCall(MysekaiUserDataUtility.GetMaterialCount);

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B11;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B11:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public static bool HasBlueprint(int blueprintId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UserDataManager.HasMysekaiBlueprint);

    B4:
        UnresolvedCall();
    }

    public static bool IsValidBlueprint(int blueprintId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMysekaiBlueprint(/* … */);
        if (x0 == 0) goto B5;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // tst w0, #0xfffffffd

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsValidResourceItem(MasterResourceBox resourceBox)
    {
        if (x0 == 0) goto B8;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B8;
        if (x9 == 0) goto B10;
        if (ArmCondition.LT) goto B9;

    B5:
        if (x10 == 0) goto B10;
        // cmp w11, #3
        // cmp w11, #2
        if (ArmCondition.HI) goto B8;
        if ((w10 & (1UL << 0)) != 0) goto B5;

    B8:
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public static void ShowNotPurchaseExpiredPassDialog(Action onClickOK)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void ShowSecretShopScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static bool TryGetResourceThumbnailAsset(ResourceBoxDetail detail, out string bundleName, out string assetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B11;
        // cmp w8, #0x2b
        if (ArmCondition.EQ) goto B18;
        // cmp w8, #0x2a
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #0x29
        if (ArmCondition.NE) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetMysekaiMaterialPreview(/* … */);
        goto B23;

    B11:

    B12:
        return Result();

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMysekaiItem(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        AssetBundleNames.GetMysekaiItemPreview(/* … */);
        goto B23;

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        AssetBundleNames.GetMysekaiToolPreview(/* … */);

    B23:
        UnresolvedCall();
        return Result();

    B24:
        return Result();

    B25:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
