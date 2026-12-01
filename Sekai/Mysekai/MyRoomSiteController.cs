// Sekai.Mysekai.MyRoomSiteController
namespace Sekai.Mysekai;

class MyRoomSiteController
{
    public MyRoomSiteController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddCollisionSensorEvent()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.RoomController.AddCollisionSensorEvent);

    B3:
        UnresolvedCall();
    }

    private void CancelAndDisposeCts()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    private void ChangeTargetWall(MysekaiLayoutType next)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        Mysekai.MysekaiSiteView.GetWall(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.ChangeTargetWallEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B6:
        UnresolvedCall();
    }

    public UniTask CleanupCurrentSite(CancellationToken token)
    {
        // Async MoveNext: 812 bytes, 45 blocks, 17 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.HideTweetsEvent..ctor x1
        // Async call: Sekai.Mysekai.MysekaiUtility.HideMysekaiMultiplayUI x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 824 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void CullingWallFixture()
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
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B87;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B94;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B87;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B87;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B94;
        if (x8 == 0) goto B94;
        if (x0 == 0) goto B94;
        _ = Mysekai.MysekaiSiteModel.GridDataList;
        if (x0 == 0) goto B94;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B85;
        if ((w9 & (1UL << 0)) != 0) goto B107;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B107:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B90;
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (x0 == 0) goto B91;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B24;

    B23:
        Mysekai.FixtureController.SetRendererActive(/* … */);

    B24:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if ((w9 & (1UL << 0)) != 0) goto B108;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B108:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B57;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B54;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.Transform.forward;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B53;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B58;
        _ = UnityEngine.Transform.position;
        if (x19 == 0) goto B59;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B60;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        // fcmp s3, s4
        if (ArmCondition.LE) goto B111;
        goto B48;

    B111:
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:

    B48:
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B23;
        Mysekai.FixtureController.SetRendererActive(/* … */);
        goto B24;

    B50:

    B51:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B13;
        goto B92;

    B53:
        UnresolvedCall();
        goto B93;

    B54:
        UnresolvedCall();
        goto B93;

    B55:
        UnresolvedCall();
        goto B93;

    B56:
        UnresolvedCall();
        goto B93;

    B57:
        UnresolvedCall();
        goto B93;

    B58:
        UnresolvedCall();
        goto B93;

    B59:
        UnresolvedCall();
        goto B93;

    B60:
        UnresolvedCall();
        goto B93;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;

    B83:
        // cmp w1, #1
        if (ArmCondition.NE) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        goto B51;

    B85:

    B86:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B95;

    B87:
        return;

    B88:

    B89:
        UnresolvedCall();
        goto B104;

    B90:
        UnresolvedCall();
        goto B93;

    B91:
        UnresolvedCall();
        goto B93;

    B92:
        UnresolvedCall();

    B93:

    B94:
        UnresolvedCall();

    B95:
        UnresolvedCall();
        goto B89;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;

    B103:

    B104:
        // cmp w19, #1
        if (ArmCondition.NE) goto B106;
        UnresolvedCall();
        UnresolvedCall();
        goto B86;

    B106:
        UnresolvedCall();
        UnresolvedCall();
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

    private UniTask ForceChangeSiteNPC(CancellationToken token)
    {
        // Async MoveNext: 2496 bytes, 135 blocks, 53 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.AvatarDataStore.GetNPCsBySiteType x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 2508 bytes total.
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

    private UniTask HideNPCsFromCurrentSite(List<NPCAvatarPresenter> npcList)
    {
        // Async MoveNext: 1836 bytes, 109 blocks, 44 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceCancelFixtureAction x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.HideAndCancelObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.UpdateCurrentSiteType x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 1848 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void HideSite()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiSiteView.HideSite);

    B2:
        return;
    }

    public UniTask Initialize(MysekaiSiteType mysekaiSiteType)
    {
        // Async MoveNext: 2876 bytes, 174 blocks, 69 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSite x1
        // Async call: Sekai.Mysekai.FootSEController..ctor x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel..ctor x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.Initialize x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.UpdateWalkableGridPositionList x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetGridDataAll x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Generated implementations: 2, 2888 bytes total.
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

    private void OnDestroy()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    public UniTask OnEnterSite()
    {
        // Async MoveNext: 3316 bytes, 205 blocks, 73 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x11
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.EventDispatcher.Register x6
        // Async call: Sekai.Mysekai.FieldCameraManager.SetFarClipPlane x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.SetupFixtureCollisionEvent x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.SetupLockAtCameraBounds x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayPlayerController.ShowOtherPlayers x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x4
        // Async call: Sekai.Mysekai.NPCAvatarChangeSiteController.LotteryChangeSiteCharacters x1
        // Async call: Sekai.Mysekai.NavMeshField.SetUpMyRoomField x1
        // Async call: Sekai.Mysekai.RoomController.AddCollisionSensorEvent x1
        // Async call: Sekai.Mysekai.ShowTweetsEvent..ctor x1
        // Async call: Sekai.Mysekai.Site.SiteManager.HideOtherSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x6
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Camera.get_farClipPlane x1
        // Generated implementations: 2, 3328 bytes total.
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
        // Async MoveNext: 1284 bytes, 66 blocks, 21 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x8
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x2
        // Async call: Sekai.Mysekai.EventDispatcher.Remove x6
        // Async call: Sekai.Mysekai.FieldCameraManager.SetFarClipPlane x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.RemoveFixtureCollisionEvent x1
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetTargetUniqueID x1
        // Async call: Sekai.Mysekai.RoomController.RemoveCollisionSensorEvent x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x6
        // Generated implementations: 2, 1296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask OnFinishEnterAsync()
    {
        // Async MoveNext: 1040 bytes, 64 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.MyRoomSiteController.SetupLockAtCameraBounds x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.SetupScreenLayerMysekaiMyRoom x1
        // Async call: Sekai.Mysekai.RoomSitePerformExecutor.PlayRoomSiteExpansionPerformAsync x1
        // Generated implementations: 2, 1052 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnLayoutUpdate(MysekaiEventDataBase mysekaiEventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        // cmp w11, w10
        if (ArmCondition.LO) goto B12;
        // cmp x9, x8
        if (ArmCondition.NE) goto B12;
        // cmp w8, #0xa
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B13;
        Mysekai.MysekaiSiteView.ShowFixtureAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (x20 == 0) goto B13;
        Mysekai.FixtureManager.UpdateMotionAreaOverlapState(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (x20 == 0) goto B13;
        Mysekai.FixtureManager.UpdateCutsceneAreaWithinGridAll(/* … */);
        TailCall(Sekai.Mysekai.MyRoomSiteController.RebuildNavMeshSurface);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public UniTask OnPreRemoveSite(CancellationToken token)
    {
        // Async MoveNext: 1204 bytes, 72 blocks, 29 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.HUD.MysekaiGridManager.RemoveGridController x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.RemoveFixtureAll x1
        // Generated implementations: 2, 1216 bytes total.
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

    private void OnReceiveCameraRotationEvent(MysekaiEventDataBase database)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B19;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B8;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B19;
        // cmp w8, #3
        if (ArmCondition.NE) goto B11;

    B8:
        if (x20 == 0) goto B11;
        // cmp w11, w10
        if (ArmCondition.LO) goto B11;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B12;

    B11:
        return;

    B12:
        if (x0 == 0) goto B19;
        _ = Mysekai.SiteLayoutEditor.EditMode;
        if (w0 == 0) goto B20;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        Mysekai.MysekaiSiteModel.GetNextEditWallType(/* … */);
        TailCall(Sekai.Mysekai.MyRoomSiteController.ChangeTargetWall);

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditEventData>(/* … */);
        if (x20 == 0) goto B19;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B19:
        UnresolvedCall();
    }

    private void OnReceiveChangeGameStateEvent(MysekaiEventDataBase dataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B15;
        Mysekai.SiteLayoutEditor.SetupEvent(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.SiteLayoutEditor.ChangeState(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.FieldCamera.ChangeState);

    B12:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.SiteLayoutEditor.Finish);

    B15:
        UnresolvedCall();
    }

    private void OnReceiveChangeSiteEditStateEvent(MysekaiEventDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (x0 == 0) goto B14;
        // cmp w20, #4
        Mysekai.SiteLayoutEditor.ChangeState(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        // cmp w20, #4
        Mysekai.FieldCamera.ChangeState(/* … */);
        // cmp w20, #4
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B14;
        Mysekai.MysekaiSiteModel.GetFirstEditWallType(/* … */);
        TailCall(Sekai.Mysekai.MyRoomSiteController.ChangeTargetWall);

    B12:
        if (x8 == 0) goto B14;
        return;

    B14:
        UnresolvedCall();
    }

    private void OnReceiveHousingEditLayoutResponse(MysekaiEventDataBase dataBase)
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
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B31;
        // cmp w11, w10
        if (ArmCondition.LO) goto B31;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B31:
        return;

    B6:
        if (x0 == 0) goto B28;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        // cmp w21, w0
        if (ArmCondition.NE) goto B31;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B28;
        Mysekai.MysekaiSiteModel.GetPlacedFixtureUniqueIdList(/* … */);
        if (x8 == 0) goto B28;
        System.Linq.Enumerable.Except<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        Mysekai.FixtureManager.GetFixtures(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B28;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        Mysekai.MysekaiAfterEditNPCUtility.OnEdit(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        Mysekai.MyRoomSiteController.SetupFixtureCollisionEvent(/* … */);
        if (x0 == 0) goto B28;
        Mysekai.MysekaiSiteModel.UpdateWalkableGridPositionList(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (w8 == 0) goto B20;
        if (x20 == 0) goto B21;

    B18:
        if (x19 != 0) goto B24;
        goto B28;

    B20:
        UnresolvedCall();
        if (x20 != 0) goto B18;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B28;

    B24:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        Mysekai.MysekaiUtility.NoticeSaveLayout(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.SaveLayoutEventData>(/* … */);
        if (x20 == 0) goto B28;
        Mysekai.EventDispatcher.Publish(/* … */);
        return;

    B28:
        UnresolvedCall();
    }

    private void OnReceivePutFixtureEvent(FixtureController fixture)
    {
        if (x1 == 0) goto B4;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.ColorId;
        _ = Mysekai.FixtureController.UId;
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (x19 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.AddLayoutedPutCostData);

    B4:
        UnresolvedCall();
    }

    private void OnReceiveRemoveFixtureEvent(FixtureController fixture)
    {
        if (x1 == 0) goto B4;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.ColorId;
        _ = Mysekai.FixtureController.UId;
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (x19 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.RemoveLayoutedPutCostData);

    B4:
        UnresolvedCall();
    }

    private void OnReceiveUpdateMysekaiGameData(MysekaiEventDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B9;
        Mysekai.EventDispatcher.Publish(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void OpenScreenLayerSiteEditMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        Mysekai.MysekaiMultiplayPlayerController.ShowDisableSiteEditModeDialogIfNeeded(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        Mysekai.SiteEditModeUtility.OpenScreenLayerSiteEditMode(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B6:
        UnresolvedCall();
    }

    public UniTask<bool> PlayOtherSiteExpansionAnimationIfNeed()
    {
        // Async MoveNext: 4668 bytes, 320 blocks, 123 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiMissionUtility.ExpansionToMissionScreen x1
        // Async call: Sekai.Mysekai.MysekaiRankUtility.OpenCurrentMysekaiSiteLevelReleaseDialogAsync x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x6
        // Async call: Sekai.Mysekai.MysekaiSiteView.HideSite x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.ShowSite x1
        // Async call: Sekai.Mysekai.MysekaiTopicsManager.GetUnlockMasterMysekaiSiteLevel x1
        // Async call: Sekai.Mysekai.MysekaiTopicsManager.RemoveSiteExpansionTopic x1
        // Async call: Sekai.Mysekai.MysekaiTopicsManager.SaveUnlockSiteLevel x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetMysekaiRank x1
        // Async call: Sekai.Mysekai.Site.SiteActionExecutor.FadeOutMyRoomAsync x2
        // Async call: Sekai.Mysekai.Site.SiteActionExecutor.IsNeedSiteExpansionAction x1
        // Async call: Sekai.Mysekai.Site.SiteActionExecutor.RankUpMyRoomAction x1
        // Async call: Sekai.Mysekai.SiteLayoutEditor.Refresh x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x4
        // Generated implementations: 2, 4760 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlaySiteExpansionAnimationIfNeed()
    {
        // Async MoveNext: 3720 bytes, 249 blocks, 96 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.Mysekai.MysekaiRankUtility.OpenCurrentMysekaiSiteLevelReleaseDialogAsync x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x5
        // Async call: Sekai.Mysekai.MysekaiTopicsManager.GetUnlockMasterMysekaiSiteLevel x1
        // Async call: Sekai.Mysekai.MysekaiTopicsManager.RemoveSiteExpansionTopic x1
        // Async call: Sekai.Mysekai.MysekaiTopicsManager.SaveUnlockSiteLevel x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetMysekaiRank x1
        // Async call: Sekai.Mysekai.Site.SiteActionExecutor.FadeOutMyRoomAsync x1
        // Async call: Sekai.Mysekai.Site.SiteActionExecutor.IsNeedSiteExpansionAction x1
        // Async call: Sekai.Mysekai.Site.SiteActionExecutor.RankUpMyRoomAction x1
        // Async call: Sekai.Mysekai.SiteLayoutEditor.Refresh x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Generated implementations: 2, 3732 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PrepareForNextSite(CancellationToken token)
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B14:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        goto B8;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B16:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        Mysekai.MysekaiTutorialManager.TryExecuteProcess(/* … */);

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (w8 == 0) goto B11;
        return Result();

    B11:
        UnresolvedCall();
        return Result();

    B12:
        UnresolvedCall();
    }

    public void RebuildNavMeshSurface()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B15;
        Mysekai.MysekaiSiteView.ShowSite(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.MysekaiSiteView.ShowFixtureAll(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        if (x0 == 0) goto B15;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x20 == 0) goto B15;
        Mysekai.NavMeshField.RebuildNavMesh(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        // cmp w20, w0
        if (ArmCondition.EQ) goto B3;
        if (x0 == 0) goto B3;
        Mysekai.MysekaiSiteView.HideSite(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private UniTask Refresh()
    {
        // Async MoveNext: 2208 bytes, 139 blocks, 56 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.SetupLockAtCameraBounds x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.UpdateWalkableGridPositionList x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.RoomController.AddCollisionSensorEvent x1
        // Async call: Sekai.Mysekai.RoomController.RemoveCollisionSensorEvent x1
        // Async call: Sekai.Mysekai.SiteLayoutEditor.Refresh x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach x1
        // Generated implementations: 3, 2248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void RemoveCollisionSensorEvent()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.RoomController.RemoveCollisionSensorEvent);

    B3:
        UnresolvedCall();
    }

    private void RemoveFixtureCollisionEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        Mysekai.FixtureController.RemoveObjectCollisionTarget(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RemoveUnusedShowActionButtonStack()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x19 == 0) goto B12;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiMyRoom.RemoveUnusedShowActionButtonStack);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void SetCurrentFloorAppearanceId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w9 == 0) goto B30;
        Mysekai.SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(/* … */);
        if (x0 == 0) goto B9;

    B27:
        ApiData.UserMysekaiSiteHousingLayout.GetFloorAppearanceData(/* … */);
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceFloorId);

    B30:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(/* … */);
        if (x0 != 0) goto B27;

    B9:
        if (x0 == 0) goto B14;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        if (w9 == 0) goto B24;
        TailCall(Sekai.Mysekai.SiteLayoutUtility.SetDefaultFloorAppearanceId);

    B31:
        if (w9 == 0) goto B34;
        TailCall(Sekai.Mysekai.SiteLayoutUtility.SetFloorAppearanceIdFromFirstFloor);

    B33:
        if (w9 == 0) goto B23;
        TailCall(Sekai.Mysekai.SiteLayoutUtility.SetFloorAppearanceIdFromFirstFloor);

    B34:

    B23:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.SiteLayoutUtility.SetFloorAppearanceIdFromFirstFloor);

    B24:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.SiteLayoutUtility.SetDefaultFloorAppearanceId);

    B14:
        UnresolvedCall();
    }

    private void SetCurrentWallAppearanceId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w9 == 0) goto B30;
        Mysekai.SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(/* … */);
        if (x0 == 0) goto B9;

    B27:
        ApiData.UserMysekaiSiteHousingLayout.GetWallAppearanceData(/* … */);
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.SetSurfaceAppearanceWallId);

    B30:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(/* … */);
        if (x0 != 0) goto B27;

    B9:
        if (x0 == 0) goto B14;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        if (w9 == 0) goto B24;
        TailCall(Sekai.Mysekai.SiteLayoutUtility.SetDefaultWallAppearanceId);

    B31:
        if (w9 == 0) goto B34;
        TailCall(Sekai.Mysekai.SiteLayoutUtility.SetWallAppearanceIdFromFirstFloor);

    B33:
        if (w9 == 0) goto B23;
        TailCall(Sekai.Mysekai.SiteLayoutUtility.SetWallAppearanceIdFromFirstFloor);

    B34:

    B23:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.SiteLayoutUtility.SetWallAppearanceIdFromFirstFloor);

    B24:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.SiteLayoutUtility.SetDefaultWallAppearanceId);

    B14:
        UnresolvedCall();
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

    private UniTask SetupField()
    {
        // Async MoveNext: 2532 bytes, 147 blocks, 50 conditional branches.
        // Async call: CP.GameObjectUtility.DestroyInTransform x1
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<object> x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_AssetBundleName x2
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SitePosition x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.HideSite x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.Initialize x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.SetupRoom x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject..ctor x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.get_transform x4
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.set_name x1
        // Async call: UnityEngine.Transform.SetParent x1
        // Async call: UnityEngine.Transform.set_localPosition x2
        // Generated implementations: 2, 2544 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupFixtureCollisionEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        Mysekai.FixtureController.AddObjectCollisionTarget(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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

    private UniTask SetupNavMeshField()
    {
        // Async MoveNext: 2816 bytes, 182 blocks, 70 conditional branches.
        // Async call: CP.GameObjectUtility.DestroyInTransform x1
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetManager.LoadAssetBundleAsync x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.<>c__DisplayClass22_0..ctor x1
        // Async call: Sekai.Mysekai.NavMeshField.InitializeAsync x1
        // Async call: Sekai.Mysekai.NavMeshField.SetUpMyRoomField x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.GameObject..ctor x1
        // Async call: UnityEngine.GameObject.AddComponent<object> x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Object.set_name x1
        // Async call: UnityEngine.Transform.SetParent x1
        // Generated implementations: 4, 3328 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetupRoomView()
    {
        // Async MoveNext: 2556 bytes, 160 blocks, 64 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSiteLevel x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSites x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.UpdateRoomView x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.SetupRoom x1
        // Async call: Sekai.Mysekai.MysekaiTopicsManager.GetSiteUnlockedLevel x1
        // Async call: Sekai.Mysekai.MysekaiTopicsManager.HasTopic x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetMysekaiRank x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Math.Min x1
        // Generated implementations: 3, 2628 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupScreenLayerMysekaiMyRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenLayerMysekaiMyRoomBootData>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.ChangeUIScreen(/* … */);
        if (w8 == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI);

    B7:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI);

    B8:
        UnresolvedCall();
    }

    private UniTask SetupSiteLayoutEditor()
    {
        // Async MoveNext: 1072 bytes, 63 blocks, 26 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiUtility.GetMysekaiRank x1
        // Async call: Sekai.Mysekai.SiteLayoutEditor..ctor x1
        // Async call: Sekai.Mysekai.SiteLayoutEditor.Setup x1
        // Generated implementations: 2, 1084 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowNPCsInHomeSite(List<NPCAvatarPresenter> npcList, CancellationToken token)
    {
        // Async MoveNext: 1660 bytes, 84 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.Show x1
        // Async call: Sekai.Mysekai.NPCAvatarUtility.CreateCharacterRandomPosition x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 1672 bytes total.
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

    public void ShowSite()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiSiteView.ShowSite);

    B2:
        return;
    }

    public UniTask TutorialDeployFixture(GridPosition position, MysekaiLayoutType layoutType, int fixtureId, int colorId, Direction direction, CancellationToken ct)
    {
        // Async MoveNext: 992 bytes, 63 blocks, 26 conditional branches.
        // Async call: Sekai.Mysekai.MyRoomSiteController.RebuildNavMeshSurface x1
        // Async call: Sekai.Mysekai.SiteLayoutEditor.TutorialDeployFixture x1
        // Generated implementations: 2, 1004 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void TutorialMoveFixture(int fixtureId, GridPosition position)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.SiteLayoutEditor.TutorialMoveFixture);

    B5:
        UnresolvedCall();
    }

    public void TutorialRotateFixture(int fixtureId, Direction dir)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.SiteLayoutEditor.TutorialRotationFixture);

    B5:
        UnresolvedCall();
    }

    private UniTask UpdateRoomSite()
    {
        // Async MoveNext: 1104 bytes, 72 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.CullingWallFixture x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask UpdateRoomView(int siteLevel)
    {
        // Async MoveNext: 1064 bytes, 71 blocks, 29 conditional branches.
        // Async call: Sekai.Mysekai.MyRoomSiteController.SetCurrentFloorAppearanceId x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.SetCurrentWallAppearanceId x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.SetupRoom x1
        // Generated implementations: 2, 1076 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask UpdateSite()
    {
        // Async MoveNext: 4728 bytes, 347 blocks, 142 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x7
        // Async call: Sekai.Mysekai.FixtureController.Dispose x1
        // Async call: Sekai.Mysekai.FixtureManager.ClearCachedFixtureData x1
        // Async call: Sekai.Mysekai.FixtureManager.HideAllTransparentBlock x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.RebuildNavMeshSurface x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.RemoveUnusedShowActionButtonStack x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.SetupLockAtCameraBounds x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.SetupNavMeshField x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.SetupRoomView x1
        // Async call: Sekai.Mysekai.MyRoomSiteController.SetupSiteLayoutEditor x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.ClearAllTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.RemoveFixtureAll x1
        // Async call: Sekai.Mysekai.ObjectCollisionManager.ForceUpdate x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.TeleportIfCurrentPositionIsNotMovable x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.SetParent x1
        // Async call: Sekai.Mysekai.RoomController.AddCollisionSensorEvent x1
        // Async call: Sekai.Mysekai.RoomController.RemoveCollisionSensorEvent x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.Mysekai.SiteLayoutEditor.Refresh x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: UnityEngine.Component.get_transform x1
        // Generated implementations: 2, 4740 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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

    private void set_SiteModel(MysekaiSiteModel value)
    {
        TailCall(Unresolved);
    }

    private void set_SiteView(MysekaiSiteView value)
    {
        TailCall(Unresolved);
    }

}
