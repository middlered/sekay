// Sekai.Mysekai.DeliverySiteController
namespace Sekai.Mysekai;

class DeliverySiteController
{
    public DeliverySiteController()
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

    private UniTask<UserBirthdayPartyDeliveryResponse> DeliveryExecuteApiAsync(BirthdayPartySiteData birthdayPartySiteData, CancellationToken ct)
    {
        // Async MoveNext: 3156 bytes, 194 blocks, 77 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: Sekai.Mysekai.BirthdayPartySiteData.UpdateSynchronizedData x1
        // Async call: Sekai.Mysekai.BirthdayPartySiteData.get_BirthdayDeliveryId x1
        // Async call: Sekai.Mysekai.BirthdayPartySiteData.get_CurrentDeliveryPoint x1
        // Async call: Sekai.Mysekai.DeliverySiteController.GenerateUnclaimedDropItemsIfNeededAsync x1
        // Async call: Sekai.Mysekai.DeliverySiteController.PublishBirthdayPartyProgressView x1
        // Async call: Sekai.Mysekai.DeliverySiteController.ShowErrorAPIDialog x1
        // Async call: Sekai.Service.MysekaiBirthdayPartyDeliveryService..ctor x1
        // Async call: Sekai.Service.MysekaiBirthdayPartyDeliveryService.ExecuteAPI x1
        // Async call: System.String.Format x3
        // Generated implementations: 2, 3248 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void DestroyObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B4;
        TailCall(UnityEngine.Object.Destroy);

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    private UniTask ExecuteDelivery(BirthdayPartySiteData birthdayPartySiteData, CancellationToken ct)
    {
        // Async MoveNext: 4844 bytes, 335 blocks, 135 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.NextFrame x2
        // Async call: Sekai.Mysekai.BirthdayPartySiteData.get_CanDelivery x1
        // Async call: Sekai.Mysekai.BirthdayPartySiteData.get_CurrentDeliveryPoint x1
        // Async call: Sekai.Mysekai.DeliverySiteController.ExecuteDeliveryEndAction x1
        // Async call: Sekai.Mysekai.DeliverySiteController.ExecuteDeliveryLoopAction x2
        // Async call: Sekai.Mysekai.DeliverySiteController.ExecuteDeliveryPreAction x1
        // Async call: Sekai.Mysekai.DeliverySiteController.PublishBirthdayPartyProgressView x1
        // Async call: Sekai.Mysekai.DeliverySiteModel.EndDeliveryExecute x1
        // Async call: Sekai.Mysekai.DeliverySiteModel.SetExecuteDeliveryData x1
        // Async call: Sekai.Mysekai.DeliverySiteModel.UpdateDeliveryCostCountPerSecond x1
        // Async call: Sekai.Mysekai.PlayerAvatarItemTimelineView.Stop x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.ClearStepItemObject x1
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Async call: UnityEngine.Time.get_deltaTime x2
        // Generated implementations: 2, 4856 bytes total.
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

    private UniTask ExecuteDeliveryEndAction(BirthdayPartySiteData birthdayPartySiteData, CancellationToken ct)
    {
        // Async MoveNext: 3468 bytes, 238 blocks, 92 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.Mysekai.BirthdayPartySiteData.get_CurrentDeliveryPoint x1
        // Async call: Sekai.Mysekai.DeliverySiteController.DeliveryExecuteApiAsync x1
        // Async call: Sekai.Mysekai.DeliverySiteController.ExecuteHarvestSiteRefresh x1
        // Async call: Sekai.Mysekai.DeliverySiteController.PlayTotalRewardAnimation x1
        // Async call: Sekai.Mysekai.DeliverySiteController.PublishBirthdayPartyProgressView x1
        // Async call: Sekai.Mysekai.PlayerAvatarItemTimelineView.ChangeLoopFlag x1
        // Async call: Sekai.Mysekai.PlayerAvatarItemTimelineView.Stop x1
        // Async call: Sekai.Mysekai.PlayerAvatarItemTimelineView.WaitForTimelineEnd x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.ClearStepItemObject x1
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 3480 bytes total.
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

    private void ExecuteDeliveryLoopAction(BirthdayPartySiteData birthdayPartySiteData, float deltaTime)
    {
        if (x1 == 0) goto B12;
        _ = Mysekai.BirthdayPartySiteData.CurrentDeliveryPoint;
        _ = Mysekai.BirthdayPartySiteData.TotalDropMysekaiMaterialCount;
        _ = Mysekai.BirthdayPartySiteData.BirthdayDeliveryId;
        if (x23 == 0) goto B12;
        Mysekai.DeliverySiteModel.CalculateDeliveryData(/* … */);
        if (x8 == 0) goto B12;
        Mysekai.DeliverySiteController.PublishBirthdayPartyProgressView(/* … */);
        _ = Mysekai.BirthdayPartySiteData.TotalDropMysekaiMaterialCount;
        // cmp w21, w0
        if (ArmCondition.GE) goto B11;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        Mysekai.DeliveryPlaceObjectView.PlayAnimation(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        Mysekai.BirthdayPartySiteData.UpdateDropItemRangeData(/* … */);
        _ = Mysekai.BirthdayPartySiteData.TotalDropMysekaiMaterialCount;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B9;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = Mysekai.BirthdayPartySiteData.TotalDropMysekaiMaterialCount;
        // cmp w26, w8
        if (ArmCondition.GE) goto B11;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private UniTask ExecuteDeliveryPreAction(BirthdayPartySiteData birthdayPartySiteData, CancellationToken ct)
    {
        // Async MoveNext: 1864 bytes, 118 blocks, 47 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.Mysekai.BirthdayPartySiteData.ChangeDropItemRangeData x1
        // Async call: Sekai.Mysekai.DeliveryCollisionObjectView.get_Position x1
        // Async call: Sekai.Mysekai.DeliverySiteController.PlayAvatarDeliveryAnimation x2
        // Async call: Sekai.Mysekai.DeliverySiteController.PrePlayerHarvestMotion x1
        // Async call: Sekai.Mysekai.DeliverySiteController.PublishBirthdayPartyProgressView x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x1
        // Async call: Sekai.Mysekai.MysekaiUtility.ForceResetJoyStick x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_Position x1
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x1
        // Generated implementations: 2, 1876 bytes total.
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

    private UniTask ExecuteHarvestSiteRefresh(MasterBirthdayParty birthdayParty)
    {
        // Async MoveNext: 1544 bytes, 90 blocks, 35 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Mysekai.HarvestUtility.DestroySiteAllHarvestFixtures x1
        // Async call: Sekai.Mysekai.MysekaiRefreshBirthdayPlantSubWindowDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 4, 1576 bytes total.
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

    private UniTask GenerateUnclaimedDropItemsIfNeededAsync()
    {
        // Async MoveNext: 1996 bytes, 139 blocks, 61 conditional branches.
        // Async call: Sekai.Mysekai.BirthdayPartySiteData.get_DropCount x1
        // Async call: Sekai.Mysekai.DeliverySiteController.OnDropItems x1
        // Async call: Sekai.Mysekai.DeliverySiteController.RemoveSynchronizedDropItems x1
        // Generated implementations: 2, 2008 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public Vector3 GetArrivePosition()
    {
        if (x0 == 0) goto B3;
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public int GetCurrentTotalPutCost()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.GetTotalLayoutedCost);

    B2:
        UnresolvedCall();
    }

    private Vector3 GetDropPosition(DeliverySiteDropRangeData rangeData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = Mysekai.DeliveryCollisionObjectView.Position;
        if (x20 == 0) goto B21;
        // fcmp s1, s2
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Random.Range(/* … */);
        UnresolvedCall();
        // cmp w8, w9
        // ccmp w8, w9, #4, ne
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        goto B20;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        goto B9;

    B17:
        if (x0 == 0) goto B21;
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        if (x8 == 0) goto B21;
        Mysekai.MoveUtility.TryGetCanNavmeshTargetPosition(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    public GridData[] GetGridDataAll()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.GetGridDataAll);

    B2:
        UnresolvedCall();
    }

    public void HideSite()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiSiteView.HideSite);

    B2:
        return;
    }

    private UniTask Initialize(MasterMysekaiSite master)
    {
        // Async MoveNext: 1240 bytes, 70 blocks, 30 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.DeliverySiteController.SetupField x1
        // Async call: Sekai.Mysekai.DeliverySiteModel..ctor x1
        // Async call: Sekai.Mysekai.EventDispatcher.Register x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.Initialize x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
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

    public UniTask Initialize(MysekaiSiteType mysekaiSiteType)
    {
        // Async MoveNext: 1052 bytes, 65 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSite x1
        // Async call: Sekai.Mysekai.DeliverySiteController.Initialize x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Initialize(int siteId)
    {
        // Async MoveNext: 1056 bytes, 66 blocks, 29 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSite x1
        // Async call: Sekai.Mysekai.DeliverySiteController.Initialize x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool IsDeliveryCollision(ICollisionObject collisionObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.NE) goto B11;

    B8:
        // cmp w11, w10
        if (ArmCondition.HS) goto B12;
        return Result();

    B10:
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.EQ) goto B8;

    B11:
        return Result();

    B12:
        // cmp x9, x8
        return Result();

    B13:
        UnresolvedCall();
    }

    public bool IsInWater()
    {
        return Result();
    }

    private void OnChangeUILayer(MenuScreenType screenType)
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
        // cmp w20, #0x290
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        Mysekai.ScreenLayerMysekaiDelivery.RegisterDeliveryStartAction(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Mysekai.ScreenLayerMysekaiDelivery.RegisterDeliveryEndAction(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Mysekai.ScreenLayerMysekaiDelivery.RemoveAllAndAddInformationListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.ObjectCollisionManager.TriggerOnEnterCollisions);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnClickInformationButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        Mysekai.DeliveryInformationObjectView.OnInteract(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenLayerMysekaiDeliveryInformation.BootData>(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.DeliverySiteModel.GetBirthdayPartyIdList(/* … */);
        if (x19 == 0) goto B10;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B10:
        UnresolvedCall();
    }

    private void OnCollisionEnterDropItem(MysekaiAreaDropItemView collisionItemView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        TailCall(Sekai.Mysekai.DeliverySiteController.PublishBirthdayPartyProgressView);

    B7:
        UnresolvedCall();
    }

    private void OnCollisionExitDropItem(MysekaiAreaDropItemView collisionItemView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove);

    B6:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B4:
        UnresolvedCall();
    }

    private UniTask OnDropItem(BirthdayPartySiteData birthdayPartySiteData, bool withAnimation, bool isSynchronized)
    {
        // Async MoveNext: 2980 bytes, 210 blocks, 78 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Sekai.Mysekai.BirthdayPartySiteData.get_IsWithinDropItemLimit x1
        // Async call: Sekai.Mysekai.DeliverySiteController.GetDropPosition x1
        // Async call: Sekai.Mysekai.DeliverySiteController.PlayDropItemSE x1
        // Async call: Sekai.Mysekai.DeliverySiteModel.AddDropItem x1
        // Async call: Sekai.Mysekai.DeliverySiteView.AddDropItemView x1
        // Async call: Sekai.Mysekai.HarvestUtility.GetDropItemPrefab x1
        // Async call: Sekai.Mysekai.HarvestUtility.GetDropRarityType x1
        // Async call: Sekai.Mysekai.MysekaiAreaDropItemView.MoveItemTowardsPlayerAsync x1
        // Async call: Sekai.Mysekai.MysekaiAreaDropItemView.PlayDropAnimationAsync x1
        // Async call: Sekai.Mysekai.MysekaiAreaDropItemView.ShowRareDropEffect x1
        // Async call: Sekai.Mysekai.MysekaiDropItemModel..ctor x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x2
        // Async call: Sekai.Mysekai.MysekaiUniqueID..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.set_position x1
        // Generated implementations: 3, 3188 bytes total.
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

    private UniTask OnDropItems(int birthdayPartyId, bool withAnimation, bool isSynchronized, int count)
    {
        // Async MoveNext: 1432 bytes, 87 blocks, 38 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.DeliverySiteController.OnDropItem x1
        // Async call: Sekai.Mysekai.DeliverySiteModel.GetBirthdayPartySiteData x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1444 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnEndDelivery()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.DeliverySiteModel.EndDeliveryExecute);

    B2:
        UnresolvedCall();
    }

    private void OnEnterCollisionObject(ICollisionObject collisionObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.DeliverySiteController.IsDeliveryCollision(/* … */);
        if (w0 == 0) goto B8;
        if (x19 == 0) goto B19;
        // cmp w11, w10
        if (ArmCondition.LO) goto B19;
        // cmp x9, x8
        if (ArmCondition.NE) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        Mysekai.OnCollisionDeliveryObjectEventData.CreateEnterEvent(/* … */);
        if (x20 == 0) goto B20;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B8:
        if (x19 == 0) goto B20;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.NE) goto B17;

    B14:
        // cmp w11, w10
        if (ArmCondition.HS) goto B18;
        TailCall(Sekai.Mysekai.DeliverySiteController.OnCollisionEnterDropItem);

    B16:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B14;

    B17:
        return;

    B18:
        // cmp x9, x8
        TailCall(Sekai.Mysekai.DeliverySiteController.OnCollisionEnterDropItem);

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;

    B20:
        UnresolvedCall();
    }

    public UniTask OnEnterSite()
    {
        // Async MoveNext: 1896 bytes, 132 blocks, 51 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.DeliveryInformationObjectView.OnEnter x1
        // Async call: Sekai.Mysekai.DeliverySiteController.ScheduleExecuteSendGatherData x1
        // Async call: Sekai.Mysekai.DeliverySiteController.SetupBGM x1
        // Async call: Sekai.Mysekai.DeliverySiteController.SetupCollisionAction x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x2
        // Async call: Sekai.Mysekai.ObjectCollisionManager.RegisterTarget x1
        // Async call: Sekai.Mysekai.Site.SiteManager.HideOtherSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.ScreenManager.ChangeUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Delegate.Combine x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1908 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnExitCollisionObject(ICollisionObject collisionObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.DeliverySiteController.IsDeliveryCollision(/* … */);
        if (w0 == 0) goto B8;
        if (x19 == 0) goto B25;
        // cmp w11, w10
        if (ArmCondition.LO) goto B25;
        // cmp x9, x8
        if (ArmCondition.NE) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        Mysekai.OnCollisionDeliveryObjectEventData.CreateExitEvent(/* … */);
        if (x20 == 0) goto B26;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B8:
        if (x19 == 0) goto B26;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.NE) goto B18;

    B14:
        // cmp w11, w10
        if (ArmCondition.HS) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B17:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B14;

    B18:
        return;

    B19:
        // cmp x9, x8
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (x8 == 0) goto B26;
        if (x19 == 0) goto B26;
        if (x0 == 0) goto B26;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove);

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;

    B26:
        UnresolvedCall();
    }

    public UniTask OnExitSite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        Mysekai.DeliveryInformationObjectView.OnExit(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x8 != 0) goto B13;
        goto B24;

    B12:
        UnresolvedCall();
        if (x8 == 0) goto B24;

    B13:
        if (x21 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        Mysekai.ObjectCollisionManager.AddRemoveTarget(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B16;

    B18:
        if (x0 == 0) goto B24;
        Mysekai.DeliverySiteModel.EndDeliveryExecute(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        return Result();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    public UniTask OnFinishEnterAsync()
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

    private UniTask OnGatherDropItemAsync(MysekaiDropItemModel itemModel)
    {
        // Async MoveNext: 1520 bytes, 92 blocks, 36 conditional branches.
        // Async call: Sekai.Mysekai.DeliverySiteView.GetDropItemView x1
        // Async call: Sekai.Mysekai.MysekaiAreaDropItemView.MoveItemTowardsPlayerAsync x1
        // Async call: System.Action..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 3, 1716 bytes total.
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

    private void OnStartDelivery(int birthdayDeliveryId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        if (w8 != 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        TailCall(Sekai.Mysekai.DeliverySiteModel.StartDeliveryExecute);

    B6:
        if (w8 == 0) goto B8;

    B7:
        return;

    B8:
        if (x0 == 0) goto B17;
        _ = System.Threading.CancellationTokenSource.Token;
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        System.Threading.CancellationTokenSource.CreateLinkedTokenSource(/* … */);
        if (x0 == 0) goto B17;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x0 == 0) goto B17;
        Mysekai.DeliverySiteModel.GetBirthdayPartySiteData(/* … */);
        if (x0 == 0) goto B7;
        _ = Mysekai.BirthdayPartySiteData.CanDelivery;
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B17;
        Mysekai.DeliverySiteModel.StartDeliveryExecute(/* … */);
        Mysekai.DeliverySiteController.ExecuteDelivery(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B17:
        UnresolvedCall();
    }

    private void OnUpdateGatherDropItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B32;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B28;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B8;

    B7:
        Mysekai.HarvestUtility.NoticeCollectItem(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B29;
        Mysekai.DeliverySiteModel.GetDropItem(/* … */);
        if (x0 == 0) goto B8;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B30;
        Mysekai.HarvestUserDataManager.CanCollectResource(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B8;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        if (x8 == 0) goto B32;
        if (x19 == 0) goto B32;
        UnresolvedCall();
        if (w0 == 0) goto B27;
        // cmp w2, #1
        if (ArmCondition.LT) goto B28;
        System.Array.Clear(/* … */);
        goto B28;

    B27:

    B28:
        return;

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void PassSiteDataToScreenLayer(MysekaiEventDataBase eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (x8 == 0) goto B10;
        if (x1 == 0) goto B5;
        if (x8 == 0) goto B5;
        TailJumpIndirect(x3);

    B10:
        UnresolvedCall();
    }

    private void PlayAvatarDeliveryAnimation()
    {
        // Generated implementations: 1, 32 bytes total.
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
        CallConstructor<Mysekai.DeliverySiteController.<>c__DisplayClass53_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = Mysekai.MysekaiSiteModel.AssetBundleName;
        System.String.Concat(/* … */);
        if (x22 == 0) goto B19;
        Mysekai.PlayerAvatarView.UpdateStepItemObject(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B19;
        Mysekai.PlayerAvatarItemTimelineView.Setup(/* … */);
        if (x8 == 0) goto B19;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B17;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B14:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        Mysekai.PlayerAvatarItemTimelineView.BindSignalReceiver(/* … */);

    B17:
        if (x0 == 0) goto B19;
        Mysekai.PlayerAvatarItemTimelineView.Play(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    private void PlayDropItemSE(MysekaiMaterialRarityType rarityType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.LO) goto B6;
        if (w19 == 0) goto B5;
        // cmp w19, #3
        if (ArmCondition.NE) goto B9;

    B5:
        return;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask PlayTotalRewardAnimation(List<UserResource> totalRewards)
    {
        // Async MoveNext: 5100 bytes, 332 blocks, 127 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x3
        // Async call: Sekai.ChainDialogPlayer.ChainSubWindowDialog<object> x1
        // Async call: Sekai.ChainDialogPlayer.Play x1
        // Async call: Sekai.ClientConfig.Mysekai.get_DeliveryHonorRewardDialogShowTime x1
        // Async call: Sekai.DialogUtility.ShowGetResourceDialogAsync x1
        // Async call: Sekai.HonorRewardSubWindowDialog.Setup x1
        // Async call: Sekai.MasterDataManager.GetMasterHonor x1
        // Async call: Sekai.MasterHonor.get_Rarity x1
        // Async call: Sekai.Mysekai.DeliverySiteController.PublishBirthdayPartyProgressView x3
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x2
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x2
        // Async call: Sekai.ScreenManager.CreateChainDialogPlayer x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.WordingManager.Get x2
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x2
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Generated implementations: 6, 5220 bytes total.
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

    private UniTask PrePlayerHarvestMotion(CancellationToken ct)
    {
        // Async MoveNext: 2280 bytes, 159 blocks, 58 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: DG.Tweening.ShortcutExtensions.DOLookAt x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.Mysekai.DeliveryCollisionObjectView.get_Position x3
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeStateAutoMove x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_Position x1
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x3
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Component.get_transform x1
        // Generated implementations: 3, 2336 bytes total.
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

    public UniTask PrepareForNextSite(CancellationToken token)
    {
        // Async MoveNext: 1992 bytes, 124 blocks, 54 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.Mysekai.DeliverySiteController.GenerateUnclaimedDropItemsIfNeededAsync x1
        // Async call: Sekai.Mysekai.DeliverySiteController.RefreshBirthdayParty x1
        // Async call: Sekai.ScreenManager.RemoveScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Delegate.Remove x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 3, 2020 bytes total.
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

    public void PublishBirthdayPartyProgressView(DeliveryActionStateType actionState, BirthdayPartySiteData birthdayPartySiteData, int beforeDeliveryPoint = 0, float deltaTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        _ = Mysekai.BirthdayPartySiteData.CurrentDeliveryPoint;
        // cmp w20, #1
        // ccmp w21, #0, #4, eq
        // cmp w8, #1
        // ccmp w22, #0, #4, eq
        if (ArmCondition.EQ) goto B7;
        if (x0 == 0) goto B9;
        Mysekai.DeliverySiteModel.GetFirstAnimationTime(/* … */);
        goto B7;

    B6:

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateBirthdayPartyProgressViewEventData>(/* … */);
        if (x23 == 0) goto B9;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B9:
        UnresolvedCall();
    }

    public void RebuildNavMeshSurface()
    {
        return;
    }

    private void RefreshBirthdayParty()
    {
        // Generated implementations: 3, 332 bytes total.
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
        CallConstructor<Mysekai.DeliverySiteController.<>c__DisplayClass36_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterBirthdayPartiesInSession(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        if (x22 != 0) goto B15;
        goto B12;

    B10:
        return;

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;

    B18:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        Mysekai.DeliverySiteView.RemoveDropItemView(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B18;

    B21:
        if (x0 == 0) goto B24;
        Mysekai.DeliverySiteModel.SetupDeliveryData(/* … */);
        if (x0 == 0) goto B24;
        TailCall(Sekai.Mysekai.DeliverySiteModel.UpdateSynchronizedData);

    B24:
        UnresolvedCall();
    }

    private void RemoveDropItem(MysekaiUniqueID uid)
    {
        if (x0 == 0) goto B3;
        Mysekai.DeliverySiteModel.RemoveDropItem(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.DeliverySiteView.RemoveDropItemView);

    B3:
        UnresolvedCall();
    }

    private void RemoveSynchronizedDropItems(BirthdayPartySiteData birthdayPartySiteData, int removeCount)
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
        // cmp w20, #1
        if (ArmCondition.LT) goto B25;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B29;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B29;
        // cmp w20, w8
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B13;

    B8:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B29;
        // cmp w20, w8
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B13;

    B12:
        if (x22 == 0) goto B29;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B26;
        Mysekai.DeliverySiteModel.RemoveDropItem(/* … */);
        if (x0 == 0) goto B26;
        Mysekai.DeliverySiteView.RemoveDropItemView(/* … */);
        goto B14;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask ScheduleExecuteSendGatherData()
    {
        // Async MoveNext: 3924 bytes, 248 blocks, 98 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.ClientConfig.Mysekai.get_DeliveryGatherAPIInterval x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.Mysekai.DeliverySiteController.PlayTotalRewardAnimation x1
        // Async call: Sekai.Mysekai.DeliverySiteController.PublishBirthdayPartyProgressView x3
        // Async call: Sekai.Mysekai.DeliverySiteController.ShowErrorAPIDialog x1
        // Async call: Sekai.Mysekai.DeliverySiteModel.RemoveGatherStack x1
        // Async call: Sekai.Mysekai.DeliverySiteModel.UpdateSynchronizedData x1
        // Async call: Sekai.Service.MysekaiBirthdayPartyGatherService..ctor x1
        // Async call: Sekai.Service.MysekaiBirthdayPartyGatherService.ExecuteGather x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x2
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 3, 3964 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetupBGM()
    {
        // Async MoveNext: 944 bytes, 49 blocks, 16 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.ClientConfig.Mysekai.get_DeliveryPhenomenaId x1
        // Async call: Sekai.Mysekai.MysekaiBGMManager.PlayBGMAsync x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Generated implementations: 2, 956 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupCollisionAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.SetupCollisionEvent);

    B5:
        UnresolvedCall();
    }

    private UniTask SetupField(int siteId)
    {
        // Async MoveNext: 1980 bytes, 129 blocks, 41 conditional branches.
        // Async call: CP.GameObjectUtility.DestroyInTransform x1
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: CP.GameObjectUtility.IsNull<object> x2
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.DeliverySiteController.SetupNavMeshField x1
        // Async call: Sekai.Mysekai.DeliverySiteView.Initialize x1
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
        // Generated implementations: 2, 1992 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        // fcmp s0, #0.0
        // fcmp s1, #0.0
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
        // Generated implementations: 2, 76 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.DeliverySiteController.<>c__DisplayClass34_0>(/* … */);
        if (x19 == 0) goto B40;
        UnresolvedCall();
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
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B40;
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
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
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

    private void ShowErrorAPIDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UIUtility.DestroyLiveTransition(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowSimpleMessageDialog);
    }

    public void ShowSite()
    {
        if (x0 == 0) goto B4;
        Mysekai.MysekaiSiteView.ShowSite(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B5;
        Mysekai.DeliveryPlaceObjectView.ResetView(/* … */);
        return;

    B4:
        UnresolvedCall();
        goto B14;

    B5:
        UnresolvedCall();
        goto B14;
        goto B8;
        goto B8;

    B8:
        // cmp w1, #1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogException);

    B13:
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Update()
    {
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B5;
        _ = Mysekai.MysekaiSiteModel.SiteCategory;
        // cmp w20, w0
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.Mysekai.DeliverySiteController.OnUpdateGatherDropItem);

    B4:
        return;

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

    // Generated implementations without a unique parent method: 6.
}
