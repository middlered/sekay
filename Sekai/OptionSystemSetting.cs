// Sekai.OptionSystemSetting
namespace Sekai;

class OptionSystemSetting
{
    public OptionSystemSetting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private CacheMusicVocalAssetDeleter CreateCacheMusicVocalAssetDeleter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicCacheSettingDataModel>(/* … */);
        if (x8 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<CacheMusicVocalAssetDeleter>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private UniTask DeleteExtraMusicVocalAssetBundle(MusicCacheNumType musicCacheNumType)
    {
        // Async MoveNext: 1460 bytes, 88 blocks, 36 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.CacheMusicVocalAssetDeleter.CreateCacheTargetMusicVocalIds x1
        // Async call: Sekai.CacheMusicVocalAssetDeleter.CreateDeleteTargetMusicVocals x1
        // Async call: Sekai.CacheMusicVocalAssetDeleter.DeleteExtraMusicVocalAssetBundle x1
        // Async call: Sekai.CacheMusicVocalAssetDeleter.GetTotalDeleteAssetBundleSize x1
        // Async call: Sekai.CacheMusicVocalAssetDeleter.UpdateCachedMusicVocalAssets x1
        // Async call: Sekai.MusicCacheSettingData.SaveToStorage x1
        // Async call: Sekai.MusicCacheSettingDataModel..ctor x1
        // Async call: Sekai.MusicCacheSettingDataModel.get_CacheNumType x1
        // Async call: Sekai.MusicCacheSettingDataModel.get_CachedMusicIds x1
        // Async call: Sekai.OptionSystemSetting.HideNetworkIndicator x1
        // Async call: Sekai.OptionSystemSetting.ShowNetworkIndicator x1
        // Async call: Sekai.OptionSystemSetting.UpdateMusicBulkDownloadButton x1
        // Generated implementations: 2, 1472 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool GetObjectValueBool(CustomIndexToggleGroup toggleGroup)
    {
        if (x1 == 0) goto B2;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        // cmp w0, #0
        return Result();

    B2:
        UnresolvedCall();
    }

    private int GetObjectValueInt(CustomIndexToggleGroup toggleGroup)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.UI.CustomIndexToggleGroup.get_SelectedIndex);

    B2:
        UnresolvedCall();
    }

    private List<string> GetUserMusicLongMusicAssetBundleNameList()
    {
        // Generated implementations: 5, 732 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B93;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        MasterDataManager.GetMasterMusicShopId(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.GetCurrentTimestamp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        if (x0 == 0) goto B93;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B93;
        if (x19 == 0) goto B93;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        goto B14;

    B12:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);

    B13:
        // cmp w28, w8
        if (ArmCondition.GE) goto B30;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B93;
        if (x0 == 0) goto B93;
        MasterDataManager.GetMasterShopItem(/* … */);
        if (x0 == 0) goto B93;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TimeUtility.IsWithinTime(/* … */);
        if (w0 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B93;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B93;
        if (w9 == 0) goto B100;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B93;
        if (x0 == 0) goto B93;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B93;
        if (x25 != 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B12;

    B30:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        if (w8 == 0) goto B35;
        if (x22 == 0) goto B36;

    B33:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B39;
        goto B93;

    B35:
        UnresolvedCall();
        if (x22 != 0) goto B33;

    B36:
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B93;

    B39:
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);
        goto B47;

    B46:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);

    B47:
        if (x22 == 0) goto B94;
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B67;
        if (x22 == 0) goto B96;
        if (x9 == 0) goto B60;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B58;

    B60:
        UnresolvedCall();
        goto B62;

    B61:

    B62:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B97;
        if (x0 == 0) goto B95;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B98;
        if (x23 != 0) goto B46;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B46;

    B67:
        if (x22 == 0) goto B75;

    B68:
        if (x9 == 0) goto B72;

    B70:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B73;
        if (ArmCondition.NE) goto B70;

    B72:
        UnresolvedCall();
        goto B74;

    B73:

    B74:
        CallIndirect(x8);

    B75:
        if (x21 != 0) goto B101;
        // cmp w19, #0xa
        if (ArmCondition.EQ) goto B78;
        if (w19 != 0) goto B92;

    B78:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        if (x8 == 0) goto B93;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        MasterDataManager.GetMasterMusicAllMap(/* … */);
        if (x0 == 0) goto B93;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B93;
        // cmp w8, #1
        if (ArmCondition.LT) goto B91;
        goto B86;

    B85:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x20, x8
        if (ArmCondition.GE) goto B91;

    B86:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x20, x8
        if (ArmCondition.HS) goto B100;
        if (x23 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B93;
        if (x24 != 0) goto B85;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B85;

    B91:
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B92:
        return Result();

    B93:
        UnresolvedCall();

    B94:
        UnresolvedCall();
        goto B99;

    B95:
        UnresolvedCall();
        goto B99;

    B96:
        UnresolvedCall();
        goto B99;

    B97:
        UnresolvedCall();
        goto B99;

    B98:
        UnresolvedCall();

    B99:

    B100:
        UnresolvedCall();

    B101:
        UnresolvedCall();
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;

    B112:
        // cmp w1, #1
        if (ArmCondition.NE) goto B116;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B68;
        goto B75;

    B116:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<string> GetUserMusicMVAssetBundleNameList()
    {
        // Generated implementations: 5, 1388 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterMusicShopId(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.GetCurrentTimestamp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B27;
        if (x27 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B13;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B12:
        // cmp w26, w8
        if (ArmCondition.GE) goto B28;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B27;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterShopItem(/* … */);
        if (x0 == 0) goto B27;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TimeUtility.IsWithinTime(/* … */);
        if (w0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B27;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B27;
        if (w9 == 0) goto B93;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B27;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterMusicAll(/* … */);
        OptionSystemSetting.<GetUserMusicMVAssetBundleNameList>g__GetMVBundleNameList|27_0(/* … */);
        if (x19 != 0) goto B11;

    B27:
        UnresolvedCall();

    B28:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x21 != 0) goto B35;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B35:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B27;
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);

    B43:
        if (x20 == 0) goto B85;
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B62;
        if (x20 == 0) goto B87;
        if (x9 == 0) goto B56;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B88;
        if (x0 == 0) goto B86;
        MasterDataManager.GetMasterMusicAll(/* … */);
        OptionSystemSetting.<GetUserMusicMVAssetBundleNameList>g__GetMVBundleNameList|27_0(/* … */);
        if (x19 == 0) goto B89;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B43;

    B62:
        if (x21 == 0) goto B70;

    B63:
        if (x9 == 0) goto B67;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B65;

    B67:
        UnresolvedCall();
        goto B69;

    B68:

    B69:
        CallIndirect(x8);

    B70:
        if (x20 != 0) goto B91;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterMusicAllMap(/* … */);
        if (x0 == 0) goto B27;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B27;
        // cmp w8, #1
        if (x19 == 0) goto B83;
        if (ArmCondition.LT) goto B84;

    B79:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x25, x8
        if (ArmCondition.HS) goto B93;
        if (x21 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        OptionSystemSetting.<GetUserMusicMVAssetBundleNameList>g__GetMVBundleNameList|27_0(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        // cmp x25, x8
        if (ArmCondition.LT) goto B79;
        goto B84;

    B83:
        if (ArmCondition.GE) goto B92;

    B84:
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B85:
        UnresolvedCall();
        goto B90;

    B86:
        UnresolvedCall();
        goto B90;

    B87:
        UnresolvedCall();
        goto B90;

    B88:
        UnresolvedCall();
        goto B90;

    B89:
        UnresolvedCall();

    B90:

    B91:
        UnresolvedCall();

    B92:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B94;

    B93:
        UnresolvedCall();

    B94:
        if (x19 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        OptionSystemSetting.<GetUserMusicMVAssetBundleNameList>g__GetMVBundleNameList|27_0(/* … */);
        UnresolvedCall();
        goto B104;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B104;

    B101:
        goto B105;
        goto B104;
        goto B104;

    B104:

    B105:
        // cmp w1, #1
        if (ArmCondition.NE) goto B109;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B63;
        goto B70;

    B109:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void HideNetworkIndicator(ScreenLayerNetworkIndicator indicator)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        ScreenLayerNetworkIndicator.HideCover(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.ScreenManager.ReleaseNetworkIndicatorScreen);

    B7:
        UnresolvedCall();
    }

    private int InitVoiceBundleList()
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
        System.Enum.ToString(/* … */);
        if (x19 == 0) goto B5;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        AssetBundleManager.InitCategoryDownloadInfo(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private void InitializeSaveNumSettingButtons(bool canAssetsSetting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B11;
        UI.UIPartsCommonButton.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B11;
        UI.UIPartsCommonButton.RemoveAllAndAddListener(/* … */);
        if (w20 == 0) goto B8;
        if (x0 == 0) goto B11;
        UI.UIPartsCommonButton.Enable(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.UIPartsCommonButton.Enable);

    B8:
        if (x0 == 0) goto B11;
        UI.UIPartsCommonButton.Disable(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.UIPartsCommonButton.Disable);

    B11:
        UnresolvedCall();
    }

    public bool IsDisplayLoginStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        // cmp w0, #0
        if (w8 == 0) goto B5;
        return Result();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B8;
        // cmp w8, #0
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private bool IsDownloadedAllMusicVocalAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        // cmp w0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    private void OnClickMVBulkDownload()
    {
        // Generated implementations: 2, 708 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = AssetBundleManager.TotalDownloadFileSize;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.UIUtility.ShowAllMVDownloadConfirmDialog);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnClickMVSaveNumSettingButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.MVSaveSettingDialog.Setup);

    B10:
        UnresolvedCall();
    }

    private void OnClickMusicBulkDownload()
    {
        // Generated implementations: 2, 820 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = AssetBundleManager.TotalDownloadFileSize;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.UIUtility.ShowDownloadConfirmDialog);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnClickMusicSaveNumSettingButton()
    {
        TailCall(Sekai.OptionSystemSetting.ShowMusicSaveNumSettingDialog);
    }

    private void OnClickVoiceBulkDownload()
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
        OptionSystemSetting.InitVoiceBundleList(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = AssetBundleManager.TotalDownloadFileSize;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        System.Math.Round(/* … */);
        System.Double.ToString(/* … */);
        if (x19 == 0) goto B10;
        AdditionalDownloadConfirmDialog.Setup(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void OnDecidedMusicSaveNum(MusicCacheNumType musicCacheNumType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void OnDownloadError(AssetBundleManager.DownloadInfo downloadInfo)
    {
        // Generated implementations: 1, 180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.UIUtility.ShowDownloadErrorDialog);

    B6:
        UnresolvedCall();
    }

    private void OnDownloadOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        CP.SystemUtility.SafeCallback(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.SceneManager.RequestScene);

    B5:
        UnresolvedCall();
    }

    private void OnSelectedScreenFixed(int index)
    {
        // cmp w1, #0
        TailCall(Sekai.Utility.DisplayUtility.ActivateFixedScreenOrientation);
    }

    public void Setup(ApplicationLocalSettings settings, bool canAssetsSetting)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<OptionSystemSettingModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B45;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x22 == 0) goto B45;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x20 == 0) goto B45;
        if (x8 == 0) goto B11;
        if (w8 == 0) goto B12;

    B9:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B13;
        goto B45;

    B11:
        ApplicationLocalSettings.SetupMVCacheSettingData(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B45;

    B13:
        ScreenManager.GetCurrentUIScreenType(/* … */);
        // cmp w0, #0xfa
        if (ArmCondition.NE) goto B19;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B45;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B45;
        RankLive.Matching.ScreenLayerRankLiveMatching.GetCurrentSubStateType(/* … */);
        // cmp w0, #5
        goto B20;

    B19:

    B20:
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        // cmp w25, #0
        // cmp w24, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B45;
        // cmp w24, #0
        UI.UIPartsCommonButton.SetWordingKey(/* … */);
        OptionSystemSetting.GetUserMusicMVAssetBundleNameList(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        // cmp w22, #0
        // ccmp w25, #0, #4, gt
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B45;
        // cmp w22, #0
        UI.UIPartsCommonButton.SetWordingKey(/* … */);
        OptionSystemSetting.GetUserMusicLongMusicAssetBundleNameList(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        // cmp w22, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B45;
        // cmp w22, #0
        UI.UIPartsCommonButton.SetWordingKey(/* … */);
        OptionSystemSetting.InitializeSaveNumSettingButtons(/* … */);
        if (x0 == 0) goto B45;
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B45;
        // cmp w23, #0
        UnresolvedCall();
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);
        if (x21 == 0) goto B45;
        // cmp w8, #0
        UnresolvedCall();
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);
        if (x21 == 0) goto B45;
        // cmp w8, #0
        UnresolvedCall();
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        if (x8 == 0) goto B44;
        // cmp w8, #0
        if (x20 == 0) goto B45;

    B43:
        UnresolvedCall();
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);
        OptionSystemSetting.CreateCacheMusicVocalAssetDeleter(/* … */);
        UnresolvedCall();
        return;

    B44:
        if (x20 != 0) goto B43;

    B45:
        UnresolvedCall();
    }

    private void SetupObject(CustomIndexToggleGroup toggleGroup, bool value, Action<int> OnSelected)
    {
        if (x1 == 0) goto B2;
        UnresolvedCall();
        TailCall(Sekai.UI.CustomIndexToggleGroup.InitializeSelectIndex);

    B2:
        UnresolvedCall();
    }

    private void SetupObject(CustomIndexToggleGroup toggleGroup, int value)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.UI.CustomIndexToggleGroup.InitializeSelectIndex);

    B2:
        UnresolvedCall();
    }

    private void ShowMVSaveNumSettingConfirmDialog(int cacheSettingToggleIndexBy3DMV, int cacheSettingToggleIndexBy2DMV, int cacheSettingToggleIndexByOriginalMV, double deleteTotalMVSize)
    {
        // Generated implementations: 1, 160 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.MVSaveSettingConfirmDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void ShowMusicSaveNumSettingConfirmDialog(MusicCacheNumType cacheNumType)
    {
        // Generated implementations: 2, 344 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B18;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x22 == 0) goto B18;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B16;
        goto B18;

    B15:
        CallIndirect(x8);
        if (x8 == 0) goto B18;

    B16:
        if (x21 == 0) goto B18;
        TailCall(Sekai.MusicSaveNumSettingConfirmDialog.Setup);

    B18:
        UnresolvedCall();
    }

    private void ShowMusicSaveNumSettingDialog()
    {
        // Generated implementations: 2, 276 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B13;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = MusicCacheSettingDataModel.CacheNumType;
        if (x8 == 0) goto B13;
        if (x9 == 0) goto B13;
        if (x9 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        TailCall(Sekai.MusicSaveNumSettingDialog.Setup);

    B13:
        UnresolvedCall();
    }

    private ScreenLayerNetworkIndicator ShowNetworkIndicator()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.ShowNetworkIndicatorScreen(/* … */);
        if (x0 == 0) goto B8;
        ScreenLayerNetworkIndicator.Dispose(/* … */);
        ScreenLayerNetworkIndicator.ShowCover(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public void UpdateLoacalData()
    {
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B10;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x0 == 0) goto B10;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x20 == 0) goto B10;
        // cmp w0, #0
        if (x0 == 0) goto B10;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x20 == 0) goto B10;
        // cmp w0, #0
        if (x0 == 0) goto B10;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x19 == 0) goto B10;
        // cmp w0, #0

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private IEnumerator UpdateMVToggleIndexLocalData(int cacheSettingToggleIndexBy3DMV, int cacheSettingToggleIndexBy2DMV, int cacheSettingToggleIndexByOriginalMV)
    {
        // Generated implementations: 6, 728 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void UpdateMusicBulkDownloadButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;

    B6:
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        if (x0 == 0) goto B12;
        // cmp w20, #0
        UI.UIPartsCommonButton.SetWordingKey(/* … */);
        if (w20 == 0) goto B10;
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.UIPartsCommonButton.Enable);

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.UIPartsCommonButton.Disable);

    B12:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 4.
}
