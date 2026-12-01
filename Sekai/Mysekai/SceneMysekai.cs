// Sekai.Mysekai.SceneMysekai
namespace Sekai.Mysekai;

class SceneMysekai
{
    public SceneMysekai()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.SceneEntryPoint..ctor);
    }

    private GameObject CreateAvatarRoot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 == 0) goto B4;
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private GameObject CreateCutSceneRoot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 == 0) goto B7;
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B7;
        UnityEngine.Transform.set_position(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public UniTask CreateNPCs(bool visitingFromGate, CancellationToken ct)
    {
        // Async MoveNext: 1136 bytes, 67 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiGateController.SetupNpcVisitingAsync x1
        // Async call: System.Action..ctor x1
        // Generated implementations: 2, 1148 bytes total.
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

    private UniTask<bool> CreatePlayerAsync(CancellationToken ct)
    {
        // Async MoveNext: 676 bytes, 26 blocks, 8 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayController.CreatePlayerAsync x1
        // Generated implementations: 2, 768 bytes total.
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

    private void Dispose()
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
        Mysekai.SceneMysekai.SaveCharacterPositions(/* … */);
        if (x0 == 0) goto B7;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B42;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B42;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        Mysekai.HUD.MysekaiGridManager.DisposeEvents(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.MysekaiGateController.Dispose(/* … */);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        Mysekai.NPCAvatarChangeSiteController.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        Mysekai.AvatarDataStore.DisposeNPCAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        Mysekai.AvatarDataStore.DisposeAvatarAll(/* … */);
        Mysekai.SceneMysekai.DisposeSingletonInstances(/* … */);
        Scripts.Mysekai.Site.DoorTransitionerManager.Dispose(/* … */);
        _ = Mysekai.HarvestObjectDataManager.Instance;
        if (x0 == 0) goto B42;
        Mysekai.HarvestObjectDataManager.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        Mysekai.MysekaiMultiplayController.Dispose(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        Mysekai.Talk.MySekaiTalkEngine.DisposeEnv(/* … */);
        Mysekai.Talk.MySekaiTalkEngine.DisposeFixture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B35;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        Mysekai.MysekaiTutorialManager.ExitMysekai(/* … */);

    B35:
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B42;
        Mysekai.HarvestUserDataManager.ResetLocalBreakTimePointIncrease(/* … */);
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B42;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        Mysekai.FixtureManager.DisposeAll(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.DisposeEnv(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        AssetManager.ForceDisposeMysekaiAll(/* … */);
        _ = MagicaCloth.CreateSingleton<object>.Instance;
        if (x0 == 0) goto B42;
        UnityEngine.Behaviour.set_enabled(/* … */);
        Mysekai.SceneMysekai.RestoreTextureMipmapStreaming(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (x0 == 0) goto B42;
        Mysekai.TileDataPool.Dispose(/* … */);
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        Core.Rendering.RenderConfig.ApplyURP(/* … */);
        UnityEngine.Resources.UnloadUnusedAssets(/* … */);
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        System.GC.Collect(/* … */);
        System.GC.WaitForPendingFinalizers(/* … */);
        TailCall(System.GC.Collect);

    B42:
        UnresolvedCall();
    }

    private void DisposeSingletonInstances()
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
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B32;
        Mysekai.HarvestUserDataManager.Dispose(/* … */);
        Mysekai.EventBreakTimeNotificationManager.Dispose(/* … */);
        Mysekai.Notification.NotificationStore.ResetInstanceIfNeeded(/* … */);
        Mysekai.SceneMysekai.UnloadCommonSe(/* … */);
        if (w8 == 0) goto B47;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B5:
        if (w8 == 0) goto B31;

    B6:
        if (x0 == 0) goto B32;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B9;

    B8:
        UnityEngine.Object.Destroy(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B46:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B33;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B8;
        UnresolvedCall();
        goto B8;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        Mysekai.MysekaiSingletonDictionary.Clear(/* … */);
        return;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B31:
        UnresolvedCall();
        if (x0 != 0) goto B7;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        goto B35;

    B34:
        UnresolvedCall();

    B35:
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B26;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask ExecuteAppealReadAPI()
    {
        // Async MoveNext: 796 bytes, 33 blocks, 12 conditional branches.
        // Async call: Sekai.AppealUtility.FilterForReadAPI x1
        // Async call: Sekai.AppealUtility.GetAppealListByTargetType x1
        // Async call: Sekai.AppealUtility.GetUserAppealRequestAsync x1
        // Generated implementations: 2, 808 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ExecuteReviewIfNeeded()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        _ = Mysekai.MysekaiMultiplayController.SubmitEntryData;
        if (x0 == 0) goto B8;
        _ = Mysekai.MysekaiHousingCompetition.SubmitEntryData.ShouldReview;
        if (w0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<MysekaiHousingCompetitionVisitedBehaviour>(/* … */);
        if (x20 == 0) goto B9;
        MysekaiHousingCompetitionVisitedBehaviour.ExecuteReview(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void ExitScene()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.SceneMysekai.ExecuteReviewIfNeeded(/* … */);
        SceneEntryPoint.ExitScene(/* … */);
        Mysekai.SceneMysekai.Dispose(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.ScreenManager.RemoveSceneBackKeyHandler);

    B6:
        UnresolvedCall();
    }

    private void InitializeSomeCharacterCommunicationController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = System.Threading.CancellationTokenSource.Token;
        if (w9 == 0) goto B9;
        TailCall(Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationExecutor.Initialize);

    B9:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationExecutor.Initialize);

    B6:
        UnresolvedCall();
    }

    private void LoadCommonSe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        SoundManager.AddUnloadIgnoreSoundBundle(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.SoundManager.LoadSoundBundle);

    B5:
        UnresolvedCall();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        TailCall(Sekai.Mysekai.SceneMysekai.SaveCharacterPositions);
    }

    private void OnApplicationQuit()
    {
        TailCall(Sekai.Mysekai.SceneMysekai.Dispose);
    }

    private void OnDataMismatchError()
    {
        // Generated implementations: 1, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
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
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 == 0) goto B10;
        if (w8 == 0) goto B15;

    B9:
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowSimpleMessageDialog);

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B15:
        UnresolvedCall();
        goto B9;
    }

    private void OnExitLoadingScreen()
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
        ScreenManager.FadeOut(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.FadeIn);

    B8:
        UnresolvedCall();
    }

    private UniTask OnLoadEnvironment(CancellationToken ct)
    {
        // Async MoveNext: 1272 bytes, 76 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.MysekaiTalkDataStore.SetTalkList x1
        // Generated implementations: 2, 1284 bytes total.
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

    public UniTask RestoreNpcAsync(CancellationToken ct)
    {
        // Async MoveNext: 1456 bytes, 76 blocks, 30 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.get_IsConnected x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.MysekaiGateController.SetupNpcVisitingAsync x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x2
        // Generated implementations: 2, 1468 bytes total.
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

    private void RestoreTextureMipmapStreaming()
    {
        if (x8 == 0) goto B7;
        UnityEngine.QualitySettings.set_streamingMipmapsActive(/* … */);
        if (x8 == 0) goto B7;
        UnityEngine.QualitySettings.set_streamingMipmapsAddAllCameras(/* … */);
        if (x8 == 0) goto B7;
        UnityEngine.QualitySettings.set_streamingMipmapsMaxFileIORequests(/* … */);
        if (x8 == 0) goto B7;
        UnityEngine.QualitySettings.set_streamingMipmapsMaxLevelReduction(/* … */);
        if (x8 == 0) goto B7;
        UnityEngine.QualitySettings.set_streamingMipmapsMemoryBudget(/* … */);
        if (x8 == 0) goto B7;
        TailCall(UnityEngine.QualitySettings.set_streamingMipmapsRenderersPerFrame);

    B7:
        UnresolvedCall();
    }

    private void SaveCharacterPositions()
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
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B15;

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        _ = Mysekai.NPCAvatarPresenter.Position;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B7;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B21;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiCharacterPositionCacheData>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        Mysekai.MysekaiCharacterPositionCacheData.SaveToStorage(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B28;

    B27:
        UnresolvedCall();
        goto B29;

    B28:
        _ = Mysekai.NPCAvatarPresenter.Position;
        UnresolvedCall();

    B29:
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask SetupAsync(CancellationToken ct)
    {
        // Async MoveNext: 9616 bytes, 609 blocks, 238 conditional branches.
        // Async call: CP.LogUtility.WriteLog x10
        // Async call: CP.SingletonMonoBehaviour<object>.SetupInstance x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x14
        // Async call: CP.SystemUtility.GCCollect x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: Sekai.Core.Rendering.RenderConfig.ApplyMysekaiRP x1
        // Async call: Sekai.Mysekai.EffectManager.Setup x1
        // Async call: Sekai.Mysekai.EventBreakTimeNotificationManager.Initialize x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x1
        // Async call: Sekai.Mysekai.HarvestSiteResourceManager.Preload x1
        // Async call: Sekai.Mysekai.HarvestUserDataManager.StartProcess x1
        // Async call: Sekai.Mysekai.HarvestUserDataManager.get_Instance x2
        // Async call: Sekai.Mysekai.JoinMysekaiActionExecutor.JoinMysekai x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayNPCController.SyncNPCFixtureTimelineOccured x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiGateController..ctor x1
        // Async call: Sekai.Mysekai.MysekaiMagicaClothManager.RequestReset x1
        // Async call: Sekai.Mysekai.MysekaiMenuUIContent.ResetCachedButtonEvent x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayController.ExecuteEntryMysekaiRoomApi x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayController.Setup x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayController.SetupForMysekaiHousingCompetition x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayPlayerController.SyncMysekaiPhotoModeTripod x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayPlayerController.SyncOtherPlayerFixtureTimelineOccured x1
        // Async call: Sekai.Mysekai.MysekaiRoadDrawManager.Setup x1
        // Async call: Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.InitializeEnv x1
        // Async call: Sekai.Mysekai.NPCAvatarChangeSiteController.StartChangeSiteLoop x1
        // Async call: Sekai.Mysekai.SceneMysekai.CreateCutSceneRoot x1
        // Async call: Sekai.Mysekai.SceneMysekai.CreatePlayerAsync x1
        // Async call: Sekai.Mysekai.SceneMysekai.LoadCommonSe x1
        // Async call: Sekai.Mysekai.SceneMysekai.OnDataMismatchError x5
        // Async call: Sekai.Mysekai.SceneMysekai.SetupHeader x1
        // Async call: Sekai.Mysekai.SceneMysekai.SetupSiteRootAsync x1
        // Async call: Sekai.Mysekai.Site.SiteManager.Initialize x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.InitializeEnv x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.InitializeEnv x1
        // Async call: Sekai.MysekaiBootData.get_IsMysekaiHousingCompetitionSubmit x1
        // Async call: Sekai.OutGameBackgroundPlayer..ctor x1
        // Async call: Sekai.ScreenManager.AddScreen x3
        // Async call: Sekai.ScreenManager.get_Instance x5
        // Async call: Sekai.ScreenManager.set_EnableMysekaiBackKeyProcess x1
        // Async call: Sekai.SoundUtility.SetupGlobalSeSettings x1
        // Async call: Sekai.TimeUtility.GetCurrentTimestamp x1
        // Async call: Sekai.UserDataManager.UpdateCurrentJoinSceneTimeStamp x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject..ctor x1
        // Async call: UnityEngine.Object.set_name x1
        // Generated implementations: 4, 9952 bytes total.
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

    private UniTask SetupForTutorialAsync(CancellationToken ct)
    {
        // Async MoveNext: 6000 bytes, 379 blocks, 147 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.SetupInstance x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x14
        // Async call: CP.SystemUtility.GCCollect x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Core.Rendering.RenderConfig.ApplyMysekaiRP x1
        // Async call: Sekai.Mysekai.EffectManager.Setup x1
        // Async call: Sekai.Mysekai.EventBreakTimeNotificationManager.Initialize x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x1
        // Async call: Sekai.Mysekai.HarvestSiteResourceManager.Preload x1
        // Async call: Sekai.Mysekai.HarvestUserDataManager.StartProcess x1
        // Async call: Sekai.Mysekai.HarvestUserDataManager.get_Instance x2
        // Async call: Sekai.Mysekai.JoinMysekaiActionExecutor.JoinMysekai x1
        // Async call: Sekai.Mysekai.MysekaiMagicaClothManager.RequestReset x1
        // Async call: Sekai.Mysekai.MysekaiMenuUIContent.ResetCachedButtonEvent x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayController.Setup x1
        // Async call: Sekai.Mysekai.MysekaiRoadDrawManager.Setup x1
        // Async call: Sekai.Mysekai.MysekaiTalkDataStore.UpdateForTutorialTalkList x1
        // Async call: Sekai.Mysekai.MysekaiTutorialManager.ExecuteProcess x1
        // Async call: Sekai.Mysekai.MysekaiTutorialManager.SetupMysekai x1
        // Async call: Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.InitializeEnv x1
        // Async call: Sekai.Mysekai.SceneMysekai.CreateCutSceneRoot x1
        // Async call: Sekai.Mysekai.SceneMysekai.CreatePlayerAsync x1
        // Async call: Sekai.Mysekai.SceneMysekai.LoadCommonSe x1
        // Async call: Sekai.Mysekai.SceneMysekai.OnDataMismatchError x1
        // Async call: Sekai.Mysekai.SceneMysekai.SetupHeader x1
        // Async call: Sekai.Mysekai.SceneMysekai.SetupSiteRootAsync x1
        // Async call: Sekai.Mysekai.Site.SiteManager.Initialize x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.InitializeEnv x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.InitializeEnv x1
        // Async call: Sekai.OutGameBackgroundPlayer..ctor x1
        // Async call: Sekai.ScreenManager.AddScreen x4
        // Async call: Sekai.ScreenManager.FadeOut x1
        // Async call: Sekai.ScreenManager.get_Instance x7
        // Async call: Sekai.ScreenManager.set_EnableMysekaiBackKeyProcess x1
        // Async call: Sekai.SoundUtility.SetupGlobalSeSettings x1
        // Async call: Sekai.TimeUtility.GetCurrentTimestamp x1
        // Async call: Sekai.UserDataManager.UpdateCurrentJoinSceneTimeStamp x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject..ctor x1
        // Async call: UnityEngine.Object.set_name x1
        // Generated implementations: 3, 6140 bytes total.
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

    private void SetupHeader()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x19 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<ScreenLayerHeader.BoostData>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenManager.AddScreen);

    B12:
        UnresolvedCall();
    }

    private UniTask<bool> SetupSiteRootAsync(CancellationToken ct)
    {
        // Async MoveNext: 2880 bytes, 169 blocks, 56 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Sekai.AssetBundleNames.GetMysekaiSiteRootObjectAssetBundleName x1
        // Async call: Sekai.AssetBundleNames.GetMysekaiSiteRootObjectAssetName x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<object> x1
        // Async call: Sekai.Mysekai.FieldCameraManager.RegisterParent x1
        // Async call: Sekai.Mysekai.FieldCameraManager.SetupFieldCamera x1
        // Async call: Sekai.Mysekai.FieldCameraManager.get_View x1
        // Async call: Sekai.Mysekai.MysekaiMaterialWarmupDrawer.Create x1
        // Async call: Sekai.Mysekai.MysekaiMaterialWarmupDrawer.ExecuteWarmup x1
        // Async call: Sekai.Mysekai.Site.SiteObjectManager.Setup x1
        // Async call: Sekai.Mysekai.TreeFixtureDitherManager.Setup x1
        // Async call: Sekai.ScreenManager.SetBaseCamera x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.GameObject.get_gameObject x1
        // Async call: UnityEngine.GameObject.get_transform x2
        // Async call: UnityEngine.Object.get_name x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Object.set_name x1
        // Async call: UnityEngine.Transform.SetParent x1
        // Generated implementations: 2, 2972 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupTextureMipmapStreaming()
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

    B2:
        UnityEngine.QualitySettings.set_streamingMipmapsActive(/* … */);
        _ = UnityEngine.QualitySettings.streamingMipmapsActive;
        if (x20 == 0) goto B18;
        _ = UnityEngine.QualitySettings.streamingMipmapsAddAllCameras;
        if (x20 == 0) goto B18;
        _ = UnityEngine.QualitySettings.streamingMipmapsMaxFileIORequests;
        if (x20 == 0) goto B18;
        _ = UnityEngine.QualitySettings.streamingMipmapsMaxLevelReduction;
        if (x20 == 0) goto B18;
        _ = UnityEngine.QualitySettings.streamingMipmapsMemoryBudget;
        if (x20 == 0) goto B18;
        _ = UnityEngine.QualitySettings.streamingMipmapsRenderersPerFrame;
        if (x19 == 0) goto B18;
        UnityEngine.QualitySettings.set_streamingMipmapsActive(/* … */);
        _ = UnityEngine.SystemInfo.systemMemorySize;
        // cmp w0, #0xdad
        if (ArmCondition.GE) goto B11;
        _ = ClientConfig.Mysekai.TextureMipmapStreamingMemoryBudgetLowDevice;
        UnityEngine.QualitySettings.set_streamingMipmapsMemoryBudget(/* … */);
        _ = UnityEngine.QualitySettings.streamingMipmapsMemoryBudget;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B14;
        goto B13;

    B11:
        _ = ClientConfig.Mysekai.TextureMipmapStreamingMemoryBudgetMiddleDevice;
        UnityEngine.QualitySettings.set_streamingMipmapsMemoryBudget(/* … */);
        _ = UnityEngine.QualitySettings.streamingMipmapsMemoryBudget;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B14;

    B13:
        UnityEngine.QualitySettings.set_streamingMipmapsMemoryBudget(/* … */);

    B14:
        _ = UnityEngine.QualitySettings.streamingMipmapsActive;
        if (w0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x19 == 0) goto B18;
        System.Text.StringBuilder.AppendLine(/* … */);
        _ = UnityEngine.QualitySettings.streamingMipmapsActive;
        UnresolvedCall();
        System.String.Format(/* … */);
        System.Text.StringBuilder.AppendLine(/* … */);
        _ = UnityEngine.QualitySettings.streamingMipmapsAddAllCameras;
        UnresolvedCall();
        System.String.Format(/* … */);
        System.Text.StringBuilder.AppendLine(/* … */);
        _ = UnityEngine.QualitySettings.streamingMipmapsMaxFileIORequests;
        UnresolvedCall();
        System.String.Format(/* … */);
        System.Text.StringBuilder.AppendLine(/* … */);
        _ = UnityEngine.QualitySettings.streamingMipmapsMaxLevelReduction;
        UnresolvedCall();
        System.String.Format(/* … */);
        System.Text.StringBuilder.AppendLine(/* … */);
        _ = UnityEngine.QualitySettings.streamingMipmapsMemoryBudget;
        UnresolvedCall();
        System.String.Format(/* … */);
        System.Text.StringBuilder.AppendLine(/* … */);
        _ = UnityEngine.QualitySettings.streamingMipmapsRenderersPerFrame;
        UnresolvedCall();
        System.String.Format(/* … */);
        System.Text.StringBuilder.AppendLine(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void SetupVolume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B8;
        if (x8 != 0) goto B5;
        ApplicationLocalSettings.SetupSystemVolume(/* … */);
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B10;
        SoundManager.SetupVolume(/* … */);
        return;

    B8:
        UnresolvedCall();
        goto B22;

    B9:
        UnresolvedCall();
        goto B22;

    B10:
        UnresolvedCall();
        goto B22;
        goto B16;
        goto B16;
        goto B16;
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        TailCall(CP.LogUtility.LogException);

    B21:
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void Start()
    {
        if ((w8 & (1UL << 0)) == 0) goto B39;
        if (x8 == 0) goto B40;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B41;

    B3:
        if (w8 == 0) goto B42;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.LogUtility.WriteLog(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        SceneEntryPoint.Start(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        Core.Rendering.RenderConfig.ApplyMysekaiRP(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        MasterDataManager.DeleteMasterResourceBoxExceptMysekai(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        MasterDataManager.DeleteCostumeMastersForMysekai(/* … */);
        CP.SystemUtility.GCCollect(/* … */);
        if (x8 == 0) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B15:
        if (w8 == 0) goto B45;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.WriteLog(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B54;
        ScreenManager.set_EnableMysekaiBackKeyProcess(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        SoundManager.AddUnloadIgnoreSoundBundle(/* … */);
        Mysekai.TileDataPool.CreateInstance(/* … */);
        Mysekai.MysekaiResourceUtility.Initialize(/* … */);
        if (w8 == 0) goto B67;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B24:
        if (w8 == 0) goto B48;

    B25:
        Mysekai.SceneMysekai.SetupTextureMipmapStreaming(/* … */);
        Rendering.Mysekai.MysekaiRenderSettings.PostProcess.Reset(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B54;
        Mysekai.MysekaiQualitySettings.SetImageQuality(/* … */);
        Mysekai.MysekaiQualitySettings.SetFpsQuality(/* … */);
        Mysekai.SceneMysekai.SetupVolume(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        Mysekai.FixtureManager.CreateBlockFixtureViewManager(/* … */);
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if (x0 == 0) goto B54;
        Mysekai.HUD.MysekaiGridSettings.CreateMaterialClone(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        Mysekai.HUD.MysekaiGridManager.RegisterEvents(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        Mysekai.ObjectCollisionManager.Initialize(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        Mysekai.AvatarDataStore.Initialize(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:
        // cmp w8, #1
        if (ArmCondition.NE) goto B62;
        if (x0 == 0) goto B54;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();

    B61:
        goto B66;

    B39:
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
        if (x8 != 0) goto B2;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B42:
        UnresolvedCall();
        goto B4;

    B62:
        if (x0 == 0) goto B54;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();

    B65:

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B45:
        UnresolvedCall();
        goto B16;

    B67:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B48:
        UnresolvedCall();
        goto B25;

    B54:
        UnresolvedCall();
    }

    private void UnloadCommonSe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        SoundManager.RemoveUnloadIgnoreSoundBundle(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.SoundManager.UnloadSoundBundle);

    B5:
        UnresolvedCall();
    }

    private void Update()
    {
        _ = Mysekai.MysekaiDropItemManager.Instance;
        if (x0 == 0) goto B2;
        Mysekai.MysekaiDropItemManager.OnUpdate(/* … */);
        TailCall(Sekai.Mysekai.SceneMysekai.UpdateResolution);

    B2:
        UnresolvedCall();
    }

    private void UpdateResolution()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B14;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x20 != 0) goto B10;
        goto B12;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x20 == 0) goto B12;

    B10:
        _ = Rendering.Mysekai.MysekaiRenderSettings.ScreenRenderScale;
        if (x19 == 0) goto B12;
        return;

    B12:
        UnresolvedCall();
    }

    private static UniTask WaitCharacterSpawnedAsync(CancellationToken ct)
    {
        // Async MoveNext: 2112 bytes, 114 blocks, 43 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Cysharp.Threading.Tasks.TimeoutController..ctor x1
        // Async call: Cysharp.Threading.Tasks.TimeoutController.Timeout x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 4, 2736 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
