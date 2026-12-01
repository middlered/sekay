// Sekai.Mysekai.HarvestSiteController
namespace Sekai.Mysekai;

class HarvestSiteController
{
    public HarvestSiteController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask CleanupCurrentSite(CancellationToken token)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public void DestroyDropItemViewAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();

    B23:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B8;

    B24:
        UnityEngine.Object.Destroy(/* … */);

    B25:
        // cmp x21, x8
        if (ArmCondition.GE) goto B19;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B12:
        if (x20 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B28;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        goto B29;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B29:
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B24;
        UnresolvedCall();
        goto B24;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void DestroyFixtures(Transform siteTransform)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.HarvestObjectDataManager.Instance;
        if (x0 == 0) goto B23;
        Mysekai.HarvestObjectDataManager.RemoveAllHarvestObjectPresenter(/* … */);
        _ = Mysekai.HarvestObjectDataManager.Instance;
        if (x0 == 0) goto B23;
        Mysekai.HarvestObjectDataManager.RemoveAllDropItem(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        goto B10;

    B24:
        UnityEngine.Object.Destroy(/* … */);

    B25:
        // cmp x22, x8
        if (ArmCondition.GE) goto B21;

    B10:
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        goto B14;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B14:
        if (x21 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B28;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        goto B29;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B29:
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B24;
        UnresolvedCall();
        goto B24;

    B21:
        if (x0 == 0) goto B23;
        TailCall(Sekai.Mysekai.HarvestSiteModel.ClearHarvestObjects);

    B23:
        UnresolvedCall();
    }

    public void DestroyObject()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B9;

    B7:
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B7;

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    public UniTask DestroySiteHarvestFixturesAsync()
    {
        // Async MoveNext: 2148 bytes, 148 blocks, 60 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.HarvestObjectDataManager.RemoveHarvestObjectPresenter x1
        // Async call: Sekai.Mysekai.HarvestObjectDataManager.RemoveMysekaiDropItemModels x1
        // Async call: Sekai.Mysekai.HarvestObjectDataManager.get_Instance x2
        // Async call: Sekai.Mysekai.HarvestObjectPresenter.Dispose x1
        // Async call: Sekai.Mysekai.HarvestSiteController.DestroyDropItemViewAll x1
        // Async call: Sekai.Mysekai.HarvestSiteModel.ClearHarvestObjects x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 2, 2160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask GenerateUnclaimedDropItemsAsync(UserMysekaiHarvestMap userMysekaiHarvest, Transform siteTransform, CancellationToken ct)
    {
        // Async MoveNext: 2024 bytes, 114 blocks, 45 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.Mysekai.HarvestUtility.CreateUnclaimedDropItems x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 3, 2112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void GenerateUnclaimedTreasureBox(int siteId, Transform siteTransform)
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
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B50;
        Mysekai.HarvestUserDataManager.ExistsUnspawnTresureBox(/* … */);
        if (w0 == 0) goto B43;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B50;
        Mysekai.HarvestUserDataManager.GetUnspawnTresureBoxes(/* … */);
        if (x0 == 0) goto B50;
        if (x9 == 0) goto B72;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B72:
        UnresolvedCall();
        goto B73;

    B11:

    B73:
        CallIndirect(x9);

    B13:
        if (x21 == 0) goto B44;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x21 == 0) goto B45;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B47;
        Mysekai.HarvestUserDataManager.StartTresureBox(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B46;
        if (x0 == 0) goto B48;
        Mysekai.ObjectCollisionManager.RegisterTarget(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUniqueID>(/* … */);
        Mysekai.PaperAirplanePresenter.Setup(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B13;

    B34:
        if (x20 == 0) goto B42;

    B35:
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);

    B42:
        if (x19 != 0) goto B51;

    B43:
        return;

    B44:
        UnresolvedCall();
        goto B49;

    B45:
        UnresolvedCall();
        goto B49;

    B46:
        UnresolvedCall();
        goto B49;

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B35;
        goto B42;

    B76:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public int GetCurrentTotalPutCost()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.GetTotalLayoutedCost);

    B5:
        UnresolvedCall();
    }

    public GridData[] GetGridDataAll()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.GetGridDataAll);

    B5:
        UnresolvedCall();
    }

    public void HideSite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        Mysekai.MysekaiSiteView.HideSite(/* … */);

    B4:
        if (x8 == 0) goto B44;
        if (x19 == 0) goto B44;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        if (x0 == 0) goto B41;
        goto B15;

    B14:
        if (x19 == 0) goto B41;

    B15:
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x19 == 0) goto B42;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if (x0 == 0) goto B14;
        Mysekai.HarvestObjectPresenter.Hide(/* … */);
        goto B14;

    B31:
        if (x20 == 0) goto B39;

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);

    B39:
        if (x19 != 0) goto B45;
        return;

    B41:
        UnresolvedCall();
        goto B43;

    B42:
        UnresolvedCall();

    B43:

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        goto B54;
        goto B54;
        goto B54;
        goto B54;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B32;
        goto B39;

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask Initialize(MysekaiSiteType mysekaiSiteType)
    {
        // Async MoveNext: 1136 bytes, 66 blocks, 27 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSite x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Initialize(int targetSiteId)
    {
        // Async MoveNext: 2144 bytes, 120 blocks, 40 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSite x1
        // Async call: Sekai.Mysekai.FootSEController..ctor x1
        // Async call: Sekai.Mysekai.HarvestPresenter..ctor x1
        // Async call: Sekai.Mysekai.HarvestSiteController.GenerateUnclaimedDropItemsAsync x1
        // Async call: Sekai.Mysekai.HarvestSiteController.GenerateUnclaimedTreasureBox x1
        // Async call: Sekai.Mysekai.HarvestSiteController.HideSite x1
        // Async call: Sekai.Mysekai.HarvestSiteController.LoadFixtureParallelAsync x1
        // Async call: Sekai.Mysekai.HarvestSiteModel..ctor x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.Initialize x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetGridDataAll x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.Component.get_transform x3
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool IsInWater()
    {
        return Result();
    }

    private UniTask LoadFixtureParallelAsync(UserMysekaiHarvestMap userMysekaiHarvestMap, Transform siteTransform, CancellationToken ct)
    {
        // Async MoveNext: 2504 bytes, 157 blocks, 62 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSiteHarvestFixtures x1
        // Async call: Sekai.Mysekai.HarvestObjectDataManager.AddHarvestObjectPresenter x1
        // Async call: Sekai.Mysekai.HarvestObjectDataManager.get_Instance x1
        // Async call: Sekai.Mysekai.HarvestObjectPresenter..ctor x1
        // Async call: Sekai.Mysekai.HarvestObjectPresenter.Hide x1
        // Async call: Sekai.Mysekai.HarvestObjectPresenter.Setup x1
        // Async call: Sekai.Mysekai.HarvestSiteModel.AddHarvestObject x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.GameObject.get_activeSelf x1
        // Generated implementations: 3, 2564 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask OnEnterSite()
    {
        // Async MoveNext: 1588 bytes, 101 blocks, 40 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.HarvestPresenter..ctor x1
        // Async call: Sekai.Mysekai.HarvestPresenter.Initialize x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x2
        // Async call: Sekai.Mysekai.Site.SiteManager.HideOtherSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.ScreenManager.ChangeUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1600 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask OnExitSite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.HarvestPresenter.Dispose(/* … */);

    B6:
        if (w8 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public UniTask OnFinishEnterAsync()
    {
        // Async MoveNext: 2012 bytes, 142 blocks, 60 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x1
        // Async call: Sekai.Mysekai.HarvestObjectPresenter.Show x1
        // Async call: Sekai.Mysekai.HarvestSiteController.GenerateUnclaimedTreasureBox x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiTutorialManager.TryExecuteProcess x1
        // Async call: Sekai.Mysekai.SiteEnvironmentUtility.HasTodayEnvironment x1
        // Async call: UnityEngine.Component.get_transform x1
        // Generated implementations: 2, 2024 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask OnPreRemoveSite(CancellationToken token)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public UniTask PrepareForNextSite(CancellationToken token)
    {
        // Async MoveNext: 1172 bytes, 69 blocks, 29 conditional branches.
        // Async call: Sekai.Mysekai.HarvestSiteModel.SetHarvestRespawn x1
        // Async call: Sekai.ScreenManager.RemoveScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 1184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void RebuildNavMeshSurface()
    {
        return;
    }

    public void RefreshUI()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.HarvestPresenter.Refresh);

    B5:
        UnresolvedCall();
    }

    public UniTask RespawnFixtures(int targetSiteId)
    {
        // Async MoveNext: 1528 bytes, 89 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x2
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.HarvestSiteController.DestroyFixtures x1
        // Async call: Sekai.Mysekai.HarvestSiteController.GenerateUnclaimedDropItemsAsync x1
        // Async call: Sekai.Mysekai.HarvestSiteController.LoadFixtureParallelAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.Component.get_transform x3
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 3, 1576 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask RespawnFixturesAsync()
    {
        // Async MoveNext: 1376 bytes, 78 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x2
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.HarvestSiteController.GenerateUnclaimedDropItemsAsync x1
        // Async call: Sekai.Mysekai.HarvestSiteController.LoadFixtureParallelAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.Component.get_transform x2
        // Generated implementations: 3, 1448 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetupBGM()
    {
        // Async MoveNext: 976 bytes, 53 blocks, 17 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.MysekaiBGMManager.PlayBGMAsync x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x2
        // Async call: Sekai.Mysekai.SiteEnvironmentUtility.GetSiteEnvironmentId x1
        // Generated implementations: 2, 988 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetupField(int siteId)
    {
        // Async MoveNext: 1944 bytes, 126 blocks, 40 conditional branches.
        // Async call: CP.GameObjectUtility.DestroyInTransform x1
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: CP.GameObjectUtility.IsNull<object> x2
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.HarvestSiteController.SetupNavMeshField x1
        // Async call: Sekai.Mysekai.HarvestSiteResourceManager.GetSiteResource x1
        // Async call: Sekai.Mysekai.HarvestSiteResourceManager.TryLoad x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SitePosition x1
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject..ctor x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.get_transform x4
        // Async call: UnityEngine.Object.set_name x1
        // Async call: UnityEngine.Transform.SetParent x1
        // Async call: UnityEngine.Transform.set_localPosition x2
        // Generated implementations: 2, 1956 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetupLockAtCameraBounds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        _ = ClientConfig.Mysekai.InvisibleGridCount;
        if (x8 == 0) goto B16;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x9 == 0) goto B16;
        if (x8 == 0) goto B16;
        return;

    B16:
        UnresolvedCall();
    }

    private void SetupNavMeshField(int siteId)
    {
        // Generated implementations: 1, 36 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B40;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B35;
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B40;
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x23 == 0) goto B40;
        UnityEngine.Transform.SetParent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (x23 == 0) goto B40;
        Mysekai.HarvestSiteResourceManager.GetSiteResource(/* … */);
        if (x0 == 0) goto B12;
        if (w8 == 0) goto B13;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B17;

    B12:
        if (w8 != 0) goto B10;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B14:
        if (x0 == 0) goto B40;
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        if (x23 == 0) goto B40;
        UnityEngine.AI.NavMeshData.set_position(/* … */);

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMysekaiSiteLevels(/* … */);
        if (x0 == 0) goto B40;
        // cmp w8, #0
        if (ArmCondition.LE) goto B27;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B40;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMasterMysekaiSiteLayout(/* … */);
        if (x0 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B40;
        Mysekai.NavMeshField.Initialize(/* … */);
        goto B35;

    B27:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B29:
        if (w8 == 0) goto B38;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        CP.LogUtility.LogError(/* … */);

    B35:
        return;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B40:
        UnresolvedCall();
    }

    public void ShowSite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        Mysekai.MysekaiSiteView.ShowSite(/* … */);

    B4:
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B44;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        if (x0 == 0) goto B41;
        goto B15;

    B14:
        if (x19 == 0) goto B41;

    B15:
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x19 == 0) goto B42;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if (x0 == 0) goto B14;
        Mysekai.HarvestObjectPresenter.Show(/* … */);
        goto B14;

    B31:
        if (x20 == 0) goto B39;

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);

    B39:
        if (x19 != 0) goto B45;
        return;

    B41:
        UnresolvedCall();
        goto B65;

    B42:
        UnresolvedCall();
        goto B65;

    B43:
        UnresolvedCall();
        goto B65;

    B44:
        UnresolvedCall();
        goto B65;

    B45:
        UnresolvedCall();
        goto B65;
        goto B50;
        goto B50;
        goto B50;
        goto B50;

    B50:
        goto B59;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B32;
        goto B39;

    B58:
        UnresolvedCall();

    B59:
        // cmp w19, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        CP.LogUtility.LogException(/* … */);
        return;

    B64:
        UnresolvedCall();
        UnresolvedCall();

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void TriggerHarvestRespawn()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.HarvestSiteModel.SetHarvestRespawn);

    B5:
        UnresolvedCall();
    }

    public UniTask UpdateSite()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public FootSEController get_FootSeController()
    {
        return Result();
    }

    public MysekaiSiteModel get_SiteModel()
    {
        return Result();
    }

    public MysekaiSiteView get_SiteView()
    {
        return Result();
    }

    private void set_FootSeController(FootSEController value)
    {
        TailCall(Unresolved);
    }

    private void set_SiteView(MysekaiSiteView value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 5.
}
