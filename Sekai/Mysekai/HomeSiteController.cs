// Sekai.Mysekai.HomeSiteController
namespace Sekai.Mysekai;

class HomeSiteController
{
    public HomeSiteController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private int CalculateTargetActionCount(int totalCharacterCount)
    {
        if (w8 == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        // fcmp s1, s0
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        goto B2;
    }

    private bool CanExecuteNPCRandomFixtureAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = Mysekai.MysekaiMultiplayPlayerController.IsSoloPlayer;
        if (w0 == 0) goto B6;
        if (w8 == 0) goto B7;
        if (w8 == 0) goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B8:
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner);

    B9:
        UnresolvedCall();
    }

    public UniTask CleanupCurrentSite(CancellationToken token)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B13;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B10:
        if (x19 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        Mysekai.MysekaiUtility.HideMysekaiMultiplayUI(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.HideTweetsEvent>(/* … */);
        if (x19 == 0) goto B20;
        Mysekai.EventDispatcher.Publish(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (w8 == 0) goto B19;
        return Result();

    B19:
        UnresolvedCall();
        return Result();

    B20:
        UnresolvedCall();
    }

    public void DestroyObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        Mysekai.MysekaiSiteModel.RemoveAllLayoutedPutCostData(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B5;
        TailCall(UnityEngine.Object.Destroy);

    B5:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B6:
        UnresolvedCall();
    }

    private int ExecuteFixtureActionsForCharacters(List<int> characterIds, int targetActionCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B14;
        // cmp w8, #0
        // ccmp w20, #0, #4, gt
        if (x21 == 0) goto B11;
        if (w8 == 0) goto B13;
        goto B7;

    B6:
        // cmp w24, w8
        // ccmp w22, w20, #0, lt
        if (ArmCondition.GE) goto B13;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.HomeSiteController.TryExecuteFixtureActionForCharacter(/* … */);
        goto B6;

    B11:
        if (w8 != 0) goto B15;

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    private void ExecuteFixtureActionsWithRetry(List<int> characterIds, int targetActionCount)
    {
        Mysekai.HomeSiteController.ExecuteFixtureActionsForCharacters(/* … */);
        if (ArmCondition.LE) goto B2;
        TailCall(Sekai.Mysekai.HomeSiteController.ExecuteFixtureActionsForCharacters);

    B2:
        return;
    }

    public UniTask ExecuteNPCRandomFixtureAction()
    {
        // Async MoveNext: 1140 bytes, 74 blocks, 31 conditional branches.
        // Async call: Sekai.Mysekai.HomeSiteController.CalculateTargetActionCount x1
        // Async call: Sekai.Mysekai.HomeSiteController.CanExecuteNPCRandomFixtureAction x1
        // Async call: Sekai.Mysekai.HomeSiteController.ExecuteFixtureActionsWithRetry x1
        // Async call: Sekai.Mysekai.HomeSiteController.GetVisibleHomeSiteCharacterIds x1
        // Async call: Sekai.Mysekai.HomeSiteController.ShuffleCharacterIds x1
        // Async call: Sekai.Mysekai.HomeSiteController.WaitForNPCInitialization x1
        // Generated implementations: 2, 1152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public int GetCurrentTotalPutCost()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.GetTotalLayoutedCost);

    B2:
        UnresolvedCall();
    }

    public GridData[] GetGridDataAll()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.GetGridDataAll);

    B2:
        UnresolvedCall();
    }

    private List<int> GetVisibleHomeSiteCharacterIds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x0 == 0) goto B18;
        if (x20 == 0) goto B18;
        // cmp w8, #1
        if (x19 == 0) goto B12;
        if (ArmCondition.LT) goto B19;
        goto B8;

    B7:
        // cmp w21, w8
        if (ArmCondition.GE) goto B19;

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B18;
        _ = Mysekai.NPCAvatarPresenter.IsVisible;
        if (w0 == 0) goto B7;
        _ = Mysekai.NPCAvatarPresenter.CurrentSiteType;
        if (w0 != 0) goto B7;
        UnresolvedCall();
        goto B7;

    B12:
        if (ArmCondition.LT) goto B19;
        goto B15;

    B14:
        // cmp w21, w8
        if (ArmCondition.GE) goto B19;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B18;
        _ = Mysekai.NPCAvatarPresenter.IsVisible;
        if (w0 == 0) goto B14;
        _ = Mysekai.NPCAvatarPresenter.CurrentSiteType;
        if (w0 != 0) goto B14;

    B18:
        UnresolvedCall();

    B19:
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
        // Async MoveNext: 1424 bytes, 88 blocks, 34 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSite x1
        // Async call: Sekai.Mysekai.FootSEController..ctor x1
        // Async call: Sekai.Mysekai.HomeSiteController.ExecuteNPCRandomFixtureAction x1
        // Async call: Sekai.Mysekai.HomeSiteController.SetupField x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel..ctor x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.Initialize x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.UpdateWalkableGridPositionList x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetGridDataAll x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Generated implementations: 2, 1436 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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

    public UniTask OnEnterSite()
    {
        // Async MoveNext: 2024 bytes, 127 blocks, 49 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x1
        // Async call: Sekai.Mysekai.HomeSiteController.RegisterEvent x1
        // Async call: Sekai.Mysekai.HomeSiteController.SetupBGM x1
        // Async call: Sekai.Mysekai.HomeSiteController.SetupFixtureCollisionEvent x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayPlayerController.ShowOtherPlayers x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x4
        // Async call: Sekai.Mysekai.NPCAvatarChangeSiteController.LotteryChangeSiteCharacters x1
        // Async call: Sekai.Mysekai.ShowTweetsEvent..ctor x1
        // Async call: Sekai.Mysekai.Site.SiteManager.HideOtherSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Generated implementations: 2, 2036 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        Mysekai.PlayerStateActionData.SetTargetUniqueID(/* … */);
        Mysekai.HomeSiteController.RemoveEvent(/* … */);
        Mysekai.HomeSiteController.RemoveFixtureCollisionEvent(/* … */);
        if (w8 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    public UniTask OnFinishEnterAsync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.HomeSiteController.SetupScreenLayerMysekaiHome(/* … */);
        Mysekai.HomeSiteController.SetupLockAtCameraBounds(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x0 == 0) goto B8;
        Mysekai.FieldCamera.ChangeState(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (w8 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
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
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.NavMeshField.RebuildNavMesh);

    B12:
        return;

    B13:
        UnresolvedCall();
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

    private void OnReceiveCameraRotationEvent(MysekaiEventDataBase database)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditEventData>(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B8:
        UnresolvedCall();
    }

    private void OnReceiveChangeGameStateEvent(MysekaiEventDataBase dataBase)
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
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B14;
        Mysekai.SiteLayoutEditor.SetupEvent(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.SiteLayoutEditor.ChangeState(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.FieldCamera.ChangeState);

    B12:
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.SiteLayoutEditor.Finish);

    B14:
        UnresolvedCall();
    }

    private void OnReceiveChangeSiteEditStateEvent(MysekaiEventDataBase data)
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
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        goto B13;

    B10:
        goto B13;

    B11:
        goto B13;

    B12:
        // cmp w8, #0x13

    B13:
        if (x0 == 0) goto B22;
        Mysekai.SiteLayoutEditor.ChangeState(/* … */);
        // cmp w20, #0
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w20 == 0) goto B17;
        if (x0 == 0) goto B22;
        goto B19;

    B17:
        if (x0 == 0) goto B22;
        Mysekai.Site.SiteObjectManager.ShowAll(/* … */);

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x0 == 0) goto B22;
        TailCall(Sekai.Mysekai.FieldCamera.ChangeState);

    B22:
        UnresolvedCall();
    }

    private void OnReceiveChangeSiteEnvironmentEvent(MysekaiEventDataBase database)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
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
        if (x0 == 0) goto B23;
        Mysekai.SiteLayoutEditor.SetSiteEnvironment(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (w8 == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        goto B15;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        goto B18;

    B14:

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B23;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        CallConstructor<Mysekai.EnvironmentCrossFieldParam>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        Mysekai.SiteEnvironmentManager.CrossFade(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B23:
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
        if (x0 == 0) goto B28;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        // cmp w21, w0
        if (ArmCondition.NE) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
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
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        Mysekai.MysekaiAfterEditNPCUtility.OnEdit(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B28;
        Mysekai.MysekaiSiteModel.UpdateWalkableGridPositionList(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (w8 == 0) goto B19;
        if (x21 == 0) goto B20;

    B17:
        if (x20 != 0) goto B23;
        goto B28;

    B19:
        UnresolvedCall();
        if (x21 != 0) goto B17;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B28;

    B23:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        Mysekai.HomeSiteController.SetupFixtureCollisionEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        Mysekai.ObjectCollisionManager.ForceUpdate(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        Mysekai.MysekaiUtility.NoticeSaveLayout(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.SaveLayoutEventData>(/* … */);
        if (x19 == 0) goto B28;
        Mysekai.EventDispatcher.Publish(/* … */);
        return;

    B28:
        UnresolvedCall();
    }

    private void OnReceiveMysekaiRankUpEvent(MysekaiEventDataBase data)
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
        Mysekai.HomeSiteController.RefreshSite(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B10;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B10:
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
        Mysekai.HomeSiteController.RefreshSite(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B10;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B10:
        UnresolvedCall();
    }

    private void OpenScreenLayerSiteEditMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiGateUtility.IsVisitingCharacterFromGate(/* … */);
        if (w0 == 0) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B13;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        Mysekai.MysekaiMultiplayPlayerController.ShowDisableSiteEditModeDialogIfNeeded(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        return;

    B12:
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        Mysekai.SiteEditModeUtility.OpenScreenLayerSiteEditMode(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B13:
        UnresolvedCall();
    }

    public UniTask PrepareForNextSite(CancellationToken token)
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
        if (x0 == 0) goto B14;
        Mysekai.MysekaiSiteView.ShowSite(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.MysekaiSiteView.ShowFixtureAll(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.NavMeshField.RebuildNavMesh(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        // cmp w20, w0
        if (ArmCondition.EQ) goto B3;
        if (x0 == 0) goto B3;
        Mysekai.MysekaiSiteView.HideSite(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void RefreshSite()
    {
        // Generated implementations: 2, 444 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (x20 == 0) goto B17;
        Mysekai.SiteLayoutEditor.Refresh(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (x21 == 0) goto B17;
        MasterDataManager.GetMasterMysekaiSiteLayout(/* … */);
        if (x0 == 0) goto B10;
        goto B13;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B17;
        TailCall(Sekai.Mysekai.NavMeshField.SetUp);

    B17:
        UnresolvedCall();
    }

    private void RegisterEvent()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B11:
        UnresolvedCall();
    }

    private void RemoveEvent()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B11:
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
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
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

    private void RemovePutData(FixtureController target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B10;
        if (x19 == 0) goto B10;
        _ = Mysekai.FixtureController.UId;
        if (x21 == 0) goto B10;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B9;
        _ = Mysekai.FixtureController.UId;
        if (x20 == 0) goto B10;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.RemoveTileData);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private static List<int> RemoveSomeCharacterFixtureActionCharacterList(NPCAvatarPresenter character, List<int> allCharacterIds)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B51;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B10;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B51;
        // cmp w8, #3
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B51;
        if (w8 == 0) goto B22;
        if (x22 != 0) goto B26;
        goto B23;

    B10:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        goto B49;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B22:
        UnresolvedCall();
        if (x22 != 0) goto B26;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x21 == 0) goto B46;
        if (x19 == 0) goto B44;

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        goto B30;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;

    B44:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B38;
        goto B47;

    B46:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B53;

    B47:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B52;

    B49:
        return Result();

    B50:
        UnresolvedCall();
        goto B58;

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();

    B53:
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();

    B58:
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        goto B47;

    B71:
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
        TailCall(Sekai.ScreenLayerMysekaiHome.RemoveUnusedShowActionButtonStack);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void SetDitherObstacle(int siteLevel, float value)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.HomeSiteObstacleController.SetDither);

    B2:
        UnresolvedCall();
    }

    private UniTask SetupBGM()
    {
        // Async MoveNext: 1160 bytes, 67 blocks, 24 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.MysekaiBGMManager.PlayBGMAsync x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x2
        // Async call: Sekai.Mysekai.SiteEnvironmentUtility.GetSiteEnvironmentId x1
        // Generated implementations: 2, 1172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetupField()
    {
        // Async MoveNext: 3268 bytes, 196 blocks, 72 conditional branches.
        // Async call: CP.GameObjectUtility.DestroyInTransform x1
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<object> x1
        // Async call: Sekai.Mysekai.HomeSiteController.HideSite x1
        // Async call: Sekai.Mysekai.HomeSiteController.RefreshSite x1
        // Async call: Sekai.Mysekai.HomeSiteController.SetupNavMeshField x1
        // Async call: Sekai.Mysekai.HomeSiteController.SetupSiteLayoutEditor x1
        // Async call: Sekai.Mysekai.HomeSiteObstacleController..ctor x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_AssetBundleName x2
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SitePosition x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.Initialize x1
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
        // Generated implementations: 2, 3280 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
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

    private void SetupNavMeshField()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B9;
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B9;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (x19 == 0) goto B9;
        TailCall(Sekai.Mysekai.NavMeshField.Initialize);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void SetupScreenLayerMysekaiHome()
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
        CallConstructor<Mysekai.ScreenLayerMysekaiHomeBootData>(/* … */);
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
        // Async MoveNext: 1116 bytes, 66 blocks, 29 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiUtility.GetMysekaiRank x1
        // Async call: Sekai.Mysekai.SiteLayoutEditor..ctor x1
        // Async call: Sekai.Mysekai.SiteLayoutEditor.Setup x1
        // Generated implementations: 2, 1128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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

    private void ShuffleCharacterIds(List<int> characterIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B5:
        UnityEngine.Random.Range(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w20, #1
        if (ArmCondition.HI) goto B5;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private bool TryExecuteFixtureActionForCharacter(NPCAvatarPresenter character, HashSet<int> excludedCharacterIds)
    {
        // Generated implementations: 2, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B78;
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

    B78:
        UnresolvedCall();
        CallConstructor<Mysekai.HomeSiteController.<>c__DisplayClass39_0>(/* … */);
        if (x21 == 0) goto B64;
        UnresolvedCall();
        if (x0 == 0) goto B64;
        Mysekai.NPCAvatarPresenter.ExecuteRandomFixtureAction(/* … */);
        if (w0 == 0) goto B63;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B64;
        if (x23 == 0) goto B64;
        UnresolvedCall();
        Mysekai.HomeSiteController.RemoveSomeCharacterFixtureActionCharacterList(/* … */);
        if (x0 == 0) goto B64;
        // cmp w8, w9
        if (ArmCondition.GE) goto B63;
        if (x8 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x8 == 0) goto B64;
        if (x20 == 0) goto B64;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B14:
        if (x0 == 0) goto B64;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B63;
        // cmp w8, #3
        if (ArmCondition.NE) goto B63;
        if (x0 == 0) goto B64;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B64;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B63;
        if (x0 == 0) goto B64;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B64;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x23 != 0) goto B28;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B64;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if (x0 == 0) goto B53;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B54;
        if (x21 == 0) goto B66;
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);
        if (x20 == 0) goto B65;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x21 != 0) goto B37;

    B53:
        UnresolvedCall();
        goto B67;

    B54:
        if (x21 == 0) goto B62;

    B55:
        if (x9 == 0) goto B59;

    B57:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B60;
        if (ArmCondition.NE) goto B57;

    B59:
        UnresolvedCall();
        goto B61;

    B60:

    B61:
        CallIndirect(x8);

    B62:
        if (x20 != 0) goto B68;

    B63:
        return Result();

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        goto B67;

    B66:
        UnresolvedCall();

    B67:

    B68:
        UnresolvedCall();
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B55;
        goto B62;

    B77:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask TutorialDeployFixture(GridPosition position, MysekaiLayoutType layoutType, int fixtureId, int colorId, Direction direction, CancellationToken ct)
    {
        // Async MoveNext: 1072 bytes, 70 blocks, 30 conditional branches.
        // Async call: Sekai.Mysekai.NavMeshField.RebuildNavMesh x1
        // Async call: Sekai.Mysekai.SiteLayoutEditor.TutorialDeployFixture x1
        // Generated implementations: 2, 1084 bytes total.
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

    public void TutorialMoveFixture(int fixtureId, GridPosition position)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.SiteLayoutEditor.TutorialMoveFixture);

    B2:
        UnresolvedCall();
    }

    public void TutorialRotateFixture(int fixtureId, Direction dir)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.SiteLayoutEditor.TutorialRotationFixture);

    B2:
        UnresolvedCall();
    }

    public UniTask UpdateGateModelAsync(CancellationToken ct)
    {
        // Async MoveNext: 1660 bytes, 92 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.FixtureController.get_ColorId x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x2
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.HomeSiteController.RemovePutData x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.UpdateFixture x1
        // Async call: Sekai.Mysekai.ObjectCollisionManager.ForceUpdate x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1808 bytes total.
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

    public void UpdateObstacle(int siteLevel)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.HomeSiteObstacleController.UpdateView);

    B2:
        UnresolvedCall();
    }

    public UniTask UpdateSite()
    {
        // Async MoveNext: 6076 bytes, 437 blocks, 171 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x11
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSiteLevel x1
        // Async call: Sekai.Mysekai.EnvironmentCrossFieldParam..ctor x1
        // Async call: Sekai.Mysekai.FixtureController.Dispose x1
        // Async call: Sekai.Mysekai.FixtureManager.ClearCachedFixtureData x1
        // Async call: Sekai.Mysekai.FixtureManager.GetHouseView x1
        // Async call: Sekai.Mysekai.FixtureManager.HideAllTransparentBlock x1
        // Async call: Sekai.Mysekai.HomeSiteController.RebuildNavMeshSurface x1
        // Async call: Sekai.Mysekai.HomeSiteController.RemoveUnusedShowActionButtonStack x1
        // Async call: Sekai.Mysekai.HomeSiteController.SetupFixtureCollisionEvent x1
        // Async call: Sekai.Mysekai.HomeSiteController.SetupLockAtCameraBounds x1
        // Async call: Sekai.Mysekai.HomeSiteController.SetupSiteLayoutEditor x1
        // Async call: Sekai.Mysekai.HomeSiteController.UpdateObstacle x1
        // Async call: Sekai.Mysekai.HouseView.ResetAnimation x1
        // Async call: Sekai.Mysekai.MysekaiRankUtility.GetUnlockedMasterMysekaiRankRelease x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.ClearAllTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x3
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x4
        // Async call: Sekai.Mysekai.MysekaiSiteView.RemoveFixtureAll x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetMysekaiRank x1
        // Async call: Sekai.Mysekai.NavMeshField.SetUpAsync x1
        // Async call: Sekai.Mysekai.ObjectCollisionManager.ForceUpdate x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.TeleportIfCurrentPositionIsNotMovable x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.SetParent x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSiteId x2
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x4
        // Async call: Sekai.Mysekai.SiteEnvironmentManager.CrossFade x1
        // Async call: Sekai.Mysekai.SiteEnvironmentUtility.GetSiteEnvironmentId x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: UnityEngine.Component.get_transform x1
        // Generated implementations: 2, 6088 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask WaitForNPCInitialization()
    {
        // Async MoveNext: 1152 bytes, 65 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1272 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
