// Sekai.Mysekai.ScreenLayerMysekaiPreset
namespace Sekai.Mysekai;

class ScreenLayerMysekaiPreset
{
    public ScreenLayerMysekaiPreset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private UniTask ApplyPresetProcessAsync()
    {
        // Async MoveNext: 3460 bytes, 225 blocks, 82 conditional branches.
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.MysekaiPresetCell.GetLayoutName x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.CloneMysekaiFixtureSurfaceAppearanceDatas x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.CloneUserMysekaiSiteHousingLayout x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.CloneUserMysekaiSiteHousingLayoutDatas x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.GetHouseFixtureDataFromLayoutData x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.IsCellLock x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.IsHouseIncludedInLayout x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.IsNeedFetchFromAnotherSite x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.ShowSlotLockExpiredPassDialog x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPreset.GetNeedCountBlockList x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPreset.IsAllHaveAppearance x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPreset.IsAllHaveFixture x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPreset.Refresh x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPreset.ShowApplyConfirmDialog x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPreset.ShowErrorDialog x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPreset.ShowFixtureShortageDialog x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPreset.ShowIsNeedFetchFromAnotherSiteDialog x2
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPreset.ShowIsNotAllHaveFixtureDialog x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSite x2
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x2
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x4
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 8, 3864 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void BootProcess(ScreenLayer.BootArgBase bootArgBase)
    {
        Mysekai.ScreenLayerMysekaiPreset.LoadPresetLogoImage(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private UserMysekaiHousingEditLayoutRequest CreatePresetApplyRequestData(List<UserMysekaiSiteHousingLayoutData> mysekaiSiteHousingLayouts, List<MysekaiFixtureSurfaceAppearanceData> mysekaiFixtureSurfaceAppearances)
    {
        // Generated implementations: 1, 48 bytes total.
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
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiSiteHousingLayoutEdit>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiHousingEditLayoutRequest>(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B8;
        Mysekai.Site.SiteManager.GetCurrentSiteId(/* … */);
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (x25 == 0) goto B8;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    private UniTask ExecutePostUserMysekaiPresetApplyApiAsync(List<UserMysekaiSiteHousingLayoutData> mysekaiSiteHousingLayouts, List<MysekaiFixtureSurfaceAppearanceData> mysekaiFixtureSurfaceAppearances)
    {
        // Async MoveNext: 1656 bytes, 89 blocks, 36 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.ExecutePostUserMysekaiPresetApplyApi x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPreset.CreatePresetApplyRequestData x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPreset.RefreshLayoutAsync x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1668 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask FetchFromAnotherSiteIfNeeded(int currentSiteId, List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Async MoveNext: 1156 bytes, 57 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToMainThread x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.ArrangementBondHonorFixtureRequest x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.ArrangementCanvasFixtureRequest x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.ArrangementCollectionFixtureRequest x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.ArrangementGrowingPlantFixtureRequest x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.ArrangementHonorFixtureRequest x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.ArrangementNormalFixtureRequest x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.ArrangementPenlightFixtureRequest x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.ArrangementPhotoFixtureRequest x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.ArrangementRecordJacketFixtureRequest x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.ClearChangedHousingEditLayoutRequestList x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.SortMysekaiSiteHousingLayouts x1
        // Generated implementations: 2, 1168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static List<FixtureShortageDialogCell.FixtureShortageDialogCellData> GetNeedCountBlockList(int currentSiteId, List<UserMysekaiSiteHousingLayoutData> presetData, UserMysekaiSiteHousingLayout[] cloneUserData)
    {
        // Generated implementations: 3, 144 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x22 == 0) goto B7;

    B3:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B45;

    B5:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B13;
        if (x23 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x23 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B20;
        if (x24 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x24 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        CP.IEnumerableExtensions.Distinct<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B45;
        if (x23 == 0) goto B47;
        // cmp w8, #1
        if (ArmCondition.LT) goto B46;
        goto B30;

    B28:
        UnresolvedCall();

    B29:
        // cmp w27, w8
        if (ArmCondition.GE) goto B46;

    B30:
        if (x24 == 0) goto B47;
        if (w8 == 0) goto B34;
        Mysekai.MysekaiFixtureUtility.IsBlock(/* … */);
        if (w0 == 0) goto B29;
        goto B35;

    B34:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsBlock(/* … */);
        if (w0 == 0) goto B29;

    B35:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B43;
        if (w8 != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        Mysekai.MysekaiPresetUtility.GetNormalFixturePresetModel(/* … */);
        if (x0 == 0) goto B47;
        // cmp w25, #1
        if (ArmCondition.LT) goto B29;
        UnresolvedCall();
        CallConstructor<FixtureShortageDialogCell.FixtureShortageDialogCellData>(/* … */);
        if (x22 != 0) goto B28;
        goto B47;

    B43:
        if (w8 != 0) goto B39;
        goto B38;

    B45:

    B46:
        return Result();

    B47:
        UnresolvedCall();
    }

    private void GoToWorldPassShop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        if (x19 == 0) goto B7;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void InitPresetCells()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B45;
        if (x20 == 0) goto B45;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingPresetModel>(/* … */);
        if (x20 == 0) goto B45;
        Mysekai.MysekaiHousingPresetModel.GetPresetSlotDataList(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B45;
        goto B11;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B45;

    B11:
        // cmp x25, x9
        if (ArmCondition.GE) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        goto B10;

    B14:
        if (w8 == 0) goto B35;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B16:
        Mysekai.ScreenLayerMysekaiPreset.RefreshButtonState(/* … */);

    B17:
        return;

    B18:
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B20:
        if (w8 == 0) goto B39;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        goto B34;

    B26:
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B28:
        if (w8 == 0) goto B43;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:

    B34:
        TailCall(CP.LogUtility.LogError);

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B17;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B45:
        UnresolvedCall();
    }

    private void InitWorldPass()
    {
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPreset.SetWorldPassPresetInfo);

    B4:
        UnresolvedCall();
    }

    private bool IsAllHaveAppearance(List<MysekaiFixtureSurfaceAppearanceData> appearances)
    {
        // Generated implementations: 2, 352 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(ImprovedLinq.All<__Il2CppFullySharedGenericType>);
    }

    private UniTask<bool> IsAllHaveFixture(List<UserMysekaiSiteHousingLayoutData> layouts)
    {
        // Async MoveNext: 1072 bytes, 52 blocks, 13 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToMainThread x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.HasBondsHonorFixture x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.HasCanvasFixture x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.HasCollectionFixture x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.HasGrowingPlantFixture x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.HasHonorFixture x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.HasNormalFixture x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.HasPenlightFixture x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.HasPhotoFixture x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.HasRecordJacketFixture x1
        // Generated implementations: 2, 1164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static bool IsAllowedToApplyPreset(MysekaiSiteType siteType, List<UserMysekaiSiteHousingLayoutData> layouts)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B4;
        // cmp w20, #4
        return Result();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.Mysekai.MysekaiPresetUtility.IsHouseIncludedInLayout);
    }

    private void LoadPresetLogoImage()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B6:
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B8:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B10:
        if (w8 == 0) goto B20;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B17:
        return;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B22:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        Mysekai.ScreenLayerMysekaiPreset.LoadPresetLogoImage(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnChangeSlotNameFinish(int slotID, string changedName)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (w8 == 0) goto B8;
        Mysekai.MysekaiPresetUtility.IsCellLock(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.MysekaiPresetUtility.ShowSlotLockExpiredPassDialog(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPreset.Refresh);

    B8:
        UnresolvedCall();
        Mysekai.MysekaiPresetUtility.IsCellLock(/* … */);
        if (w0 != 0) goto B5;

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        return;

    B11:
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiSiteHousingPresetSlotNameRequest>(/* … */);
        if (x23 == 0) goto B14;
        UnresolvedCall();
        if (x22 == 0) goto B14;
        UnresolvedCall();
        return;

    B14:
        UnresolvedCall();
    }

    private void OnClickApplyOk(List<UserMysekaiSiteHousingLayoutData> mysekaiSiteHousingLayouts, List<MysekaiFixtureSurfaceAppearanceData> mysekaiFixtureSurfaceAppearances)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.MysekaiPresetUtility.IsCellLock(/* … */);
        if (w8 == 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        Mysekai.MysekaiPresetUtility.ShowSlotLockExpiredPassDialog(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPreset.Refresh);

    B9:
        if (w9 == 0) goto B14;
        Mysekai.MysekaiPresetUtility.IsOverLimitMaxLayout(/* … */);
        if (w0 == 0) goto B15;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.Get(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPreset.OpenSubWindowsDialog);

    B14:
        UnresolvedCall();
        Mysekai.MysekaiPresetUtility.IsOverLimitMaxLayout(/* … */);
        if (w0 != 0) goto B11;

    B15:
        Mysekai.ScreenLayerMysekaiPreset.ExecutePostUserMysekaiPresetApplyApiAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B16:
        UnresolvedCall();
    }

    private void OnClickApplyPreset()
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

    private void OnClickDeletePreset()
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

    B2:
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B8;
        Mysekai.MysekaiPresetUtility.IsCellLock(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.MysekaiPresetUtility.ShowSlotLockExpiredPassDialog(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPreset.Refresh);

    B8:
        UnresolvedCall();
        Mysekai.MysekaiPresetUtility.IsCellLock(/* … */);
        if (w0 != 0) goto B5;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B22;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.MysekaiPresetCell.GetTexture(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B22;
        Mysekai.MysekaiPresetCell.GetLayoutName(/* … */);
        if (x22 == 0) goto B22;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B17:
        if (w8 == 0) goto B23;
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        WordingManager.GetFormat(/* … */);
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B22;
        TailCall(Sekai.MysekaiPresetConfirmationDialog.Setup);

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickSavePreset()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B43;
        if (w8 == 0) goto B12;
        Mysekai.MysekaiPresetUtility.IsCellLock(/* … */);
        if (w0 == 0) goto B13;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.MysekaiPresetUtility.ShowSlotLockExpiredPassDialog(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPreset.Refresh);

    B12:
        UnresolvedCall();
        Mysekai.MysekaiPresetUtility.IsCellLock(/* … */);
        if (w0 != 0) goto B9;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x0 == 0) goto B43;
        if (w8 != 0) goto B38;
        Mysekai.MysekaiPresetCell.HasData(/* … */);
        if (w0 == 0) goto B38;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B43;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B43;
        Mysekai.MysekaiPresetCell.GetTexture(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B43;
        Mysekai.MysekaiPresetCell.GetLayoutName(/* … */);
        if (x22 == 0) goto B43;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B45;

    B25:
        if (w8 == 0) goto B44;
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        WordingManager.GetFormat(/* … */);
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B43;
        TailCall(Sekai.MysekaiPresetConfirmationDialog.Setup);

    B30:
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B32:
        if (w8 == 0) goto B41;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        TailCall(CP.LogUtility.LogError);

    B38:
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPreset.OnSaveClickOK);

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickSelectCell(MysekaiPresetCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B19;
        if (w8 == 0) goto B6;
        Mysekai.ScreenLayerMysekaiPreset.RefreshButtonState(/* … */);
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        if (w8 == 0) goto B11;
        Mysekai.MysekaiPresetUtility.IsCellLock(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        Mysekai.MysekaiPresetUtility.ShowSlotLockExpiredPassDialog(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPreset.Refresh);

    B11:
        UnresolvedCall();
        Mysekai.MysekaiPresetUtility.IsCellLock(/* … */);
        if (w0 != 0) goto B8;

    B12:
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B16:
        if (x0 == 0) goto B19;
        Mysekai.MysekaiPresetCell.SetSelect(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B16;

    B18:
        Mysekai.MysekaiPresetCell.SetSelect(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPreset.RefreshButtonState);

    B19:
        UnresolvedCall();
    }

    private void OnDeleteClickOk()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B8;
        Mysekai.MysekaiPresetUtility.IsCellLock(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.MysekaiPresetUtility.ShowSlotLockExpiredPassDialog(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPreset.Refresh);

    B8:
        UnresolvedCall();
        Mysekai.MysekaiPresetUtility.IsCellLock(/* … */);
        if (w0 != 0) goto B5;

    B9:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetService>(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(Sekai.Mysekai.MysekaiPresetService.SendDeletePresetCell);

    B12:
        UnresolvedCall();
    }

    private void OnDeletedPresetCell(APICore<EmptyRequest, SuiteUser> core)
    {
        // Generated implementations: 2, 104 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B32;
        UnresolvedCall();
        if (x20 == 0) goto B32;
        if (x8 == 0) goto B32;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B32;
        UserDataManager.UpdateAll(/* … */);
        if (x8 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.MysekaiPresetUtility.DeletePresetThumbnailCache(/* … */);
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B32;
        Mysekai.MysekaiPresetCell.SetTexture(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiPresetCell.Setup(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        Mysekai.ScreenLayerMysekaiPreset.OpenSubWindowsDialog(/* … */);
        Mysekai.ScreenLayerMysekaiPreset.RefreshButtonState(/* … */);
        return;

    B19:
        UnresolvedCall();
        if (x0 == 0) goto B32;
        _ = CP.UnityWebRequestClient.ResponseText;
        System.String.Format(/* … */);
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B22:
        if (w8 == 0) goto B30;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);
        return;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B32:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetService>(/* … */);
        if (x20 == 0) goto B20;
        Mysekai.MysekaiPresetService.SendChangeNamePresetCell(/* … */);

    B6:
        if (x20 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B9:
        if (x0 == 0) goto B20;
        Mysekai.MysekaiPresetCell.ClearCache(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B9;

    B11:
        if (x8 == 0) goto B20;

    B13:
        // cmp x20, x10
        if (ArmCondition.GE) goto B16;
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x8 != 0) goto B13;
        goto B20;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        TailCall(Sekai.AssetManager.DisposeImmediate);

    B20:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B20;

    B4:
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B20;

    B6:
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B20;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B20;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B20;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = UnityEngine.Application.internetReachability;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Mysekai.ScreenLayerMysekaiPreset.Refresh(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B18;
        // cmp w2, #1
        if (ArmCondition.LT) goto B19;
        TailCall(System.Array.Clear);

    B18:

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void OnSaveClickOK()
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

    B2:
        if (x8 == 0) goto B34;
        if (w8 == 0) goto B8;
        Mysekai.MysekaiPresetUtility.IsCellLock(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.MysekaiPresetUtility.ShowSlotLockExpiredPassDialog(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPreset.Refresh);

    B8:
        UnresolvedCall();
        Mysekai.MysekaiPresetUtility.IsCellLock(/* … */);
        if (w0 != 0) goto B5;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        if (x8 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiScreenShotCreator>(/* … */);
        if (x20 == 0) goto B34;
        Mysekai.MysekaiScreenShotCreator.CaptureScreenShot(/* … */);
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B23;

    B14:
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B16:
        if (w8 == 0) goto B30;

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
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;

    B23:
        Mysekai.MysekaiScreenShotCreator.EncodePresetTexture(/* … */);
        if (w8 == 0) goto B32;
        UnityEngine.Object.Destroy(/* … */);
        if (x20 == 0) goto B33;

    B25:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiPresetService>(/* … */);
        if (x8 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B34;
        TailCall(Sekai.Mysekai.MysekaiPresetService.SendSetPresetCell);

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B32:
        UnresolvedCall();
        UnityEngine.Object.Destroy(/* … */);
        if (x20 != 0) goto B25;

    B33:
        return;

    B34:
        UnresolvedCall();
    }

    private void OnSavedPreset(APICore<UserMysekaiSiteHousingPresetSaveRequest, SuiteUser> apiCore)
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
        if (x20 == 0) goto B28;
        if (x8 == 0) goto B28;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B28;
        _ = Mysekai.MysekaiPresetCell.ThumbnailPath;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Mysekai.MysekaiPresetUtility.DeletePresetThumbnailCache(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B28;
        UserDataManager.UpdateAll(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingPresetModel>(/* … */);
        if (x20 == 0) goto B28;
        Mysekai.MysekaiHousingPresetModel.GetPresetSlotDataList(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        WordingManager.Get(/* … */);
        Mysekai.ScreenLayerMysekaiPreset.OpenSubWindowsDialog(/* … */);
        Mysekai.ScreenLayerMysekaiPreset.RefreshButtonState(/* … */);
        return;

    B15:
        UnresolvedCall();
        if (x0 == 0) goto B28;
        _ = CP.UnityWebRequestClient.ResponseText;
        System.String.Format(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B18:
        if (w8 == 0) goto B26;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);
        return;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B28:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B7:
        UnresolvedCall();
    }

    private void OpenSubWindowsDialog(string description, Action callBack)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Scripts.UI.Dialog.PresetSubWindowDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void Refresh()
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        Mysekai.ScreenLayerMysekaiPreset.InitPresetCells(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPreset.InitWorldPass);

    B4:
        UnresolvedCall();
    }

    private void RefreshButtonState(MysekaiPresetCell cell)
    {
        if (x1 == 0) goto B10;
        if (w8 == 0) goto B6;
        if (x21 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B6:
        Mysekai.MysekaiPresetCell.HasData(/* … */);
        if (x21 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        Mysekai.MysekaiPresetCell.HasData(/* … */);
        if (x19 == 0) goto B10;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B10:
        UnresolvedCall();
    }

    private UniTask RefreshLayoutAsync(UserMysekaiHousingEditLayoutRequest request, UserMysekaiHousingEditLayoutResponse response)
    {
        // Async MoveNext: 2240 bytes, 139 blocks, 59 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.Mysekai.Event.ChangeSiteEnvironmentEventData..ctor x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x2
        // Async call: Sekai.Mysekai.FixtureManager.GetHouseView x1
        // Async call: Sekai.Mysekai.HouseView.ResetAnimation x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.OnHousingEditLayoutResponseEventData..ctor x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiPreset.OpenSubWindowsDialog x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.ReloadPlayerLayoutDataAsyncAll x1
        // Async call: Sekai.WordingManager.Get x1
        // Generated implementations: 2, 2252 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetOffAllSelect()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        Mysekai.MysekaiPresetCell.SetSelect(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void SetWorldPassPresetInfo()
    {
        // Generated implementations: 1, 28 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        UserDataManager.GetUserMysekaiColorfulPass(/* … */);
        if (x0 == 0) goto B33;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.GetCurrentTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 == 0) goto B9;
        System.DateTime.op_GreaterThan(/* … */);
        if (w0 != 0) goto B10;
        goto B33;

    B9:
        UnresolvedCall();
        System.DateTime.op_GreaterThan(/* … */);
        if (w0 == 0) goto B33;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterMysekaiSiteHousingPreset(/* … */);
        if (x0 == 0) goto B34;
        System.Linq.Enumerable.Skip<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B15;
        if (x22 != 0) goto B19;
        goto B16;

    B15:
        UnresolvedCall();
        if (x22 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B33;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        TimeUtility.TimestampToDateTime(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMysekaiColorfulPass(/* … */);
        if (x0 == 0) goto B34;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        System.DateTime.AddDays(/* … */);
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B33;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        System.DateTime.ToString(/* … */);
        System.String.Concat(/* … */);
        UI.CustomTextMesh.SetText(/* … */);

    B33:
        return;

    B34:
        UnresolvedCall();
    }

    private UniTask SetupCell(MysekaiPresetCell cell, int index)
    {
        // Async MoveNext: 1928 bytes, 105 blocks, 34 conditional branches.
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.MysekaiPresetCell.SetLoading x1
        // Async call: Sekai.Mysekai.MysekaiPresetCell.SetTexture x2
        // Async call: Sekai.Mysekai.MysekaiPresetCell.Setup x2
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.GetCacheOrDownloadPresetThumbnailTexture x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.IsCellLock x2
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 4, 2020 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ShowApplyConfirmDialog(string description, Action onClickOk, Action onClickCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.MysekaiPresetCell.GetTexture(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B11;
        TailCall(Sekai.MysekaiPresetConfirmationDialog.Setup);

    B11:
        UnresolvedCall();
    }

    private void ShowErrorDialog(MasterMysekaiFixture masterFixture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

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
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B13;
        if (x19 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B10:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (x20 == 0) goto B13;
        TailCall(Sekai.Common1ButtonDialog.SetWordingText);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ShowFixtureShortageDialog(List<FixtureShortageDialogCell.FixtureShortageDialogCellData> needBlockList)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x20 == 0) goto B12;
        TailCall(Sekai.FixtureShortageDialog.Setup);

    B12:
        UnresolvedCall();
    }

    private void ShowIsNeedFetchFromAnotherSiteDialog(Action next)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B6;

    B3:
        Mysekai.MysekaiPresetCell.GetLayoutName(/* … */);
        System.String.Format(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPreset.ShowApplyConfirmDialog);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void ShowIsNotAllHaveFixtureDialog(Action next)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B6;

    B3:
        Mysekai.MysekaiPresetCell.GetLayoutName(/* … */);
        System.String.Format(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiPreset.ShowApplyConfirmDialog);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void UnloadAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.AssetManager.DisposeImmediate);

    B4:
        UnresolvedCall();
    }

    private UniTask UpdateCell()
    {
        // Async MoveNext: 1716 bytes, 91 blocks, 30 conditional branches.
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.MysekaiPresetCell.SetLoading x1
        // Async call: Sekai.Mysekai.MysekaiPresetCell.SetTexture x1
        // Async call: Sekai.Mysekai.MysekaiPresetCell.Setup x1
        // Async call: Sekai.Mysekai.MysekaiPresetUtility.GetCacheOrDownloadPresetThumbnailTexture x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 4, 1832 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
