// Sekai.SuperVirtualLive.SuperVirtualLiveController
namespace Sekai.SuperVirtualLive;

class SuperVirtualLiveController
{
    public SuperVirtualLiveController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<LoginStatusKeeper>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B4:
        TailCall(Sekai.Core.VirtualLive.VirtualLiveController..ctor);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B6:
        UnresolvedCall();
        TailCall(Sekai.Core.VirtualLive.VirtualLiveController..ctor);
    }

    private void ExitAfterTransition()
    {
        // Generated implementations: 2, 452 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B31;
        ScreenManager.EnableTapScreen(/* … */);
        if (x8 == 0) goto B31;
        // cmp w9, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B31;
        SuperVirtualLive.LiveMultiplayController.ReturnVirtualLiveLobby(/* … */);
        if (x8 == 0) goto B31;

    B9:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B19;
        if (w8 != 0) goto B21;
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.SuperVirtualLiveController.<>c__DisplayClass48_0>(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B31;

    B17:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B31;
        TailCall(Sekai.Core.VirtualLive.SoloPlayController.LeaveLive);

    B19:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B31;
        TailCall(Sekai.Core.VirtualLive.PaidVirtualLivePlayController.LeaveLive);

    B21:
        if (w8 == 0) goto B25;
        Live.ScreenConfig.ResetResolution(/* … */);
        if (w8 == 0) goto B26;

    B23:
        if (x8 != 0) goto B27;
        goto B31;

    B25:
        UnresolvedCall();
        Live.ScreenConfig.ResetResolution(/* … */);
        if (w8 != 0) goto B23;

    B26:
        UnresolvedCall();
        if (x8 == 0) goto B31;

    B27:
        if (x8 == 0) goto B31;
        // cmp w8, #1
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B31:
        UnresolvedCall();
    }

    private void ExitProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        SuperVirtualLive.PlayerManager.Destroy(/* … */);

    B8:
        if (w8 == 0) goto B10;
        TailCall(Sekai.Live.ScreenConfig.ResetResolution);

    B10:
        UnresolvedCall();
        TailCall(Sekai.Live.ScreenConfig.ResetResolution);

    B11:
        UnresolvedCall();
    }

    private void ExitTransition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.HI) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.UIUtility.PlayLiveTransition);

    B7:
        if (x8 == 0) goto B9;
        // cmp w12, w11
        if (ArmCondition.HS) goto B13;

    B9:
        if (w8 == 0) goto B14;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B11:
        if (x20 == 0) goto B16;
        SuperVirtualLive.GyroFrontView.SetFinishCover(/* … */);
        TailCall(Sekai.SuperVirtualLive.SuperVirtualLiveController.ExitAfterTransition);

    B13:
        // cmp x10, x9
        if (w8 != 0) goto B10;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B15:
        TailCall(Sekai.SuperVirtualLive.SuperVirtualLiveController.ExitAfterTransition);

    B16:
        UnresolvedCall();
    }

    private void InitializePlayerManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B7;
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.Transform.set_position);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private bool IsReachedVirtualLiveStartTime(MasterVirtualLive virtualLive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        // cmp w8, #5
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        CallIndirect(x9);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp x19, x8
        return Result();

    B8:
        UnresolvedCall();
    }

    private UniTask LeavePaidLive()
    {
        // Async MoveNext: 4564 bytes, 264 blocks, 105 conditional branches.
        // Async call: CP.API.APIUtility.ExecuteGetModuleMaintenance x1
        // Async call: CP.Realtime.MultiplayCore<object>.get_InRoom x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x3
        // Async call: Sekai.Core.VirtualLive.VirtualLiveController.ShowModuleMaintenanceDialog x1
        // Async call: Sekai.Live.ScreenConfig.ResetResolution x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.SuperVirtualLive.ConnectionStorageCache.Delete x3
        // Async call: Sekai.SuperVirtualLive.GyroFrontView.SetFinishCover x2
        // Async call: Sekai.SuperVirtualLive.SuperVirtualLiveController.RequestSceneAsync x3
        // Async call: Sekai.VirtualLive.MatchingOrganizer..ctor x1
        // Async call: Sekai.VirtualLive.MatchingOrganizer.Destroy x1
        // Async call: Sekai.VirtualLive.MatchingOrganizer.Disconnect x1
        // Async call: Sekai.VirtualLive.MatchingOrganizer.StartComeback x1
        // Async call: System.Action..ctor x3
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x2
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 9, 5408 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnApplicationFocus(bool hasFocus)
    {
        return;
    }

    private void OnDestroyedPlayer(NetworkObject nobj)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.SuperVirtualLive.PlayerManager.OnDestroyedPlayer);

    B2:
        UnresolvedCall();
    }

    protected override void OnDisconnectExit()
    {
        SuperVirtualLive.SuperVirtualLiveController.ExitProcess(/* … */);
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void OnEmoteAction(int actionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x21 == 0) goto B11;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B11;

    B9:
        TailCall(Sekai.Core.VirtualLive.VirtualLiveLogManager.SetAvatarMotionUsage);

    B10:
        CallIndirect(x8);
        if (x0 != 0) goto B9;

    B11:
        UnresolvedCall();
    }

    protected override void OnErrorExit()
    {
        SuperVirtualLive.SuperVirtualLiveController.ExitProcess(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void OnErrorStartAPI()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.SuperVirtualLive.PlayerManager.Destroy);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    protected override void OnExit()
    {
        // Generated implementations: 1, 420 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B14;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B6:
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        VirtualLive.MultiplayExtensions.IsConnecting(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x8 == 0) goto B16;
        VirtualLive.MultiplayExtensions.IsRejoining(/* … */);
        if (w0 == 0) goto B14;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B14:
        if (x20 == 0) goto B16;
        TailJumpIndirect(x2);

    B16:
        UnresolvedCall();
    }

    private void OnInstantiatePlayer(NetworkObject nobj, GameObject gameObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B20;
        if (w8 == 0) goto B12;
        if (x24 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B20;
        // cmp w11, w10
        if (ArmCondition.LO) goto B20;
        // cmp x9, x8
        if (ArmCondition.NE) goto B20;
        SuperVirtualLive.LiveRoomBase.ClearLobbyProperty(/* … */);

    B12:
        if (x24 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B17;
        // cmp w12, w11
        if (ArmCondition.HS) goto B19;

    B17:
        if (x21 == 0) goto B20;

    B18:
        SuperVirtualLive.PlayerManager.OnInstantiatedPlayer(/* … */);
        return;

    B19:
        // cmp x10, x9
        if (x21 != 0) goto B18;

    B20:
        UnresolvedCall();
    }

    private void OnItemAction(int itemId, VirtualLiveCurrencyType currencyType)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.VirtualLive.AvatarManager.OnItemAction);

    B2:
        UnresolvedCall();
    }

    private void OnJumpAction(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x19 == 0) goto B11;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

    protected override void OnLoad()
    {
        // Generated implementations: 12, 2820 bytes total.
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
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B119;
        Core.VirtualLive.VLResourceManager.Load(/* … */);
        if (x20 == 0) goto B119;
        Core.VirtualLive.VLResourceManager.InstanceMusicVideoModel(/* … */);
        if (x0 == 0) goto B119;
        Core.VirtualLive.StageManager.Load(/* … */);
        if (x0 == 0) goto B119;
        Core.VirtualLive.AvatarManager.Load(/* … */);
        if (x0 == 0) goto B119;
        Core.VirtualLive.StageManager.Reset(/* … */);
        if (x8 == 0) goto B119;
        if (x9 == 0) goto B119;
        if (x0 == 0) goto B119;
        Core.VirtualLive.VLResourceManager.RegisterMusicVideoCameraModel(/* … */);
        if (x0 == 0) goto B119;
        Core.VirtualLive.VLResourceManager.RegisterMusicVideoCharacterModel(/* … */);
        if (x0 == 0) goto B119;
        Core.VirtualLive.VLResourceManager.RegisterMusicVideoLightModel(/* … */);
        if (x0 == 0) goto B119;
        Core.VirtualLive.LivePerformanceManager.Load(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B119;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B119;
        UnresolvedCall();
        if (x8 == 0) goto B119;
        if (x0 == 0) goto B119;
        UnresolvedCall();
        if (x8 == 0) goto B119;
        // cmp w8, #3
        if (ArmCondition.HI) goto B49;
        TailJumpIndirect(x10);
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.VirtualLiveAPIManager>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B119;
        if (x8 == 0) goto B119;
        if (x0 == 0) goto B119;
        Core.VirtualLive.VirtualLiveAPIManager.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B119;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B119;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B119;
        _ = System.Threading.CancellationTokenSource.Token;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        Cysharp.Threading.Tasks.UniTask.WaitUntil(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.ContinueWith(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B119;
        TailCall(Sekai.Core.VirtualLive.LivePerformanceManager.StartLive);
        if (x20 == 0) goto B119;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x8 == 0) goto B35;
        // cmp w12, w11
        if (ArmCondition.HS) goto B50;

    B35:
        goto B51;
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.VirtualLiveAPIManager>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B119;
        if (x9 == 0) goto B119;
        // cmp w10, #4
        if (ArmCondition.NE) goto B40;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B119;

    B40:
        if (x8 == 0) goto B119;
        if (x0 == 0) goto B119;
        Core.VirtualLive.VirtualLiveAPIManager.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B119;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B119;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B119;
        _ = System.Threading.CancellationTokenSource.Token;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        Cysharp.Threading.Tasks.UniTask.WaitUntil(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.ContinueWith(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B119;
        Core.VirtualLive.LivePerformanceManager.StartLive(/* … */);

    B49:
        return;

    B50:
        // cmp x10, x9

    B51:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B119;
        UnresolvedCall();
        if (x20 == 0) goto B119;
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        if (x8 == 0) goto B57;
        // cmp w12, w11
        if (ArmCondition.HS) goto B58;

    B57:
        goto B59;

    B58:
        // cmp x10, x9

    B59:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B119;
        UnresolvedCall();
        if (x20 == 0) goto B119;
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        if (x8 == 0) goto B65;
        // cmp w12, w11
        if (ArmCondition.HS) goto B66;

    B65:
        goto B67;

    B66:
        // cmp x10, x9

    B67:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B119;
        UnresolvedCall();
        if (x20 == 0) goto B119;
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();

    B71:
        if (x8 == 0) goto B73;
        // cmp w12, w11
        if (ArmCondition.HS) goto B74;

    B73:
        goto B75;

    B74:
        // cmp x10, x9

    B75:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x27 == 0) goto B119;
        UnresolvedCall();
        if (x20 == 0) goto B119;
        if ((w8 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();

    B79:
        if (x8 == 0) goto B81;
        // cmp w12, w11
        if (ArmCondition.HS) goto B82;

    B81:
        goto B83;

    B82:
        // cmp x10, x9

    B83:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x27 == 0) goto B119;
        if (x0 == 0) goto B86;
        UnresolvedCall();

    B86:
        if (x20 == 0) goto B119;
        if ((w8 & (1UL << 0)) != 0) goto B89;
        UnresolvedCall();

    B89:
        if (x8 == 0) goto B91;
        // cmp w12, w11
        if (ArmCondition.HS) goto B92;

    B91:
        goto B93;

    B92:
        // cmp x10, x9

    B93:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B119;
        UnresolvedCall();
        if (x20 == 0) goto B119;
        if ((w8 & (1UL << 0)) != 0) goto B97;
        UnresolvedCall();

    B97:
        if (x8 == 0) goto B99;
        // cmp w12, w11
        if (ArmCondition.HS) goto B100;

    B99:
        goto B101;

    B100:
        // cmp x10, x9

    B101:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B119;
        if (x0 == 0) goto B104;
        UnresolvedCall();

    B104:
        if (x0 == 0) goto B106;
        UnresolvedCall();

    B106:
        if (x20 == 0) goto B119;
        if ((w8 & (1UL << 0)) != 0) goto B109;
        UnresolvedCall();

    B109:
        if (x8 == 0) goto B111;
        // cmp w12, w11
        if (ArmCondition.HS) goto B112;

    B111:
        goto B113;

    B112:
        // cmp x10, x9

    B113:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B119;
        UnresolvedCall();
        if (x0 == 0) goto B119;
        SuperVirtualLive.PlayerControllerBase.SendTransformForce(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B119;
        if ((w8 & (1UL << 0)) != 0) goto B118;
        UnresolvedCall();

    B118:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B119:
        UnresolvedCall();
    }

    protected void OnMaintenanceExit()
    {
        TailCall(Sekai.SuperVirtualLive.SuperVirtualLiveController.ExitProcess);
    }

    private void OnMessageAction(int quantity, string message, bool isAnonymous, VirtualLiveCurrencyType currencyType)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.VirtualLive.AvatarManager.OnMessageAction);

    B2:
        UnresolvedCall();
    }

    private void OnPenlightColorLeftAction(PenlightColorData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x21 == 0) goto B14;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B14;
        Core.VirtualLive.VirtualLiveLogManager.SetPenlightColorChangeUsage(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void OnPenlightColorRightAction(PenlightColorData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x21 == 0) goto B14;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B14;
        Core.VirtualLive.VirtualLiveLogManager.SetPenlightColorChangeUsage(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void OnRejoinCompleted()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B19;
        // cmp w11, w10
        if (ArmCondition.LO) goto B19;
        // cmp x9, x8
        if (ArmCondition.NE) goto B19;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B19;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #3
        if (ArmCondition.EQ) goto B18;
        if (x19 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B19;
        // cmp w11, w10
        if (ArmCondition.LO) goto B19;
        // cmp x9, x8
        if (ArmCondition.NE) goto B19;
        SuperVirtualLive.RoomBase.ChangePlace(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void OnStampAction(int stampId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x21 == 0) goto B11;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B11;

    B9:
        TailCall(Sekai.Core.VirtualLive.VirtualLiveLogManager.SetStampUsage);

    B10:
        CallIndirect(x8);
        if (x0 != 0) goto B9;

    B11:
        UnresolvedCall();
    }

    private void OnStartLive(long time)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.VirtualLive.LivePerformanceManager.StartLive);

    B2:
        UnresolvedCall();
    }

    protected override void OnSystemPause(bool pause)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B6;
        _ = UnityEngine.Time.realtimeSinceStartup;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x0 == 0) goto B5;
        Core.VirtualLive.LivePerformanceManager.OnPause(/* … */);

    B5:
        return;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if (w8 == 0) goto B11;
        _ = UnityEngine.Time.realtimeSinceStartup;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 == 0) goto B13;
        // fcmp s1, s0
        if (ArmCondition.GT) goto B14;

    B11:
        if (x0 != 0) goto B16;
        goto B5;

    B13:
        UnresolvedCall();
        // fcmp s1, s0
        if (ArmCondition.LE) goto B11;

    B14:
        System.Guid.NewGuid(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B5;

    B16:
        Core.VirtualLive.LivePerformanceManager.OnResume(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    protected override void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        Core.VirtualLive.LockOnModule.Update(/* … */);
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x20 == 0) goto B17;
        Core.LiveMonitorManager.SetTime(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Core.SekaiGlobalFlipBookProjector.SetTime(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        Core.CharacterModel.set_MusicTime(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x0 == 0) goto B17;
        Core.VirtualLive.LivePerformanceManager.OnUpdate(/* … */);
        if (w0 == 0) goto B16;
        if (x0 == 0) goto B12;
        Core.VirtualLive.SoloPlayController.Update(/* … */);

    B12:
        if (x0 == 0) goto B14;
        Core.VirtualLive.PaidVirtualLivePlayController.Update(/* … */);

    B14:
        if (x0 == 0) goto B17;
        TailCall(Sekai.SuperVirtualLive.PlayerManager.UpdateManager);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void OnUpdateCheerPoint(UserVirtualLiveUpdateResponse response)
    {
        TailCall(Sekai.UsageHistoryData.SaveToStorage);
    }

    public override void OnUpdateSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B13;
        _ = ApplicationLocalSettings.VirtualLiveOtherPlayerName;
        if (x21 == 0) goto B13;
        SuperVirtualLive.PlayerManager.UpdateAllNameLabel(/* … */);
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B12;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B9:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        SuperVirtualLive.PlayerView.UpdateCameraRootSettings(/* … */);

    B12:
        _ = ApplicationLocalSettings.VirtualLiveQuality;
        TailCall(Sekai.SuperVirtualLive.SuperVirtualLiveController.UpdateQuality);

    B13:
        UnresolvedCall();
    }

    protected override void PreExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B4:
        if (x0 == 0) goto B96;
        LoginStatusKeeper.Stop(/* … */);
        if (x0 == 0) goto B96;
        Core.VirtualLive.LivePerformanceManager.Unload(/* … */);
        if (x0 == 0) goto B96;
        Core.VirtualLive.VirtualLiveCameraManager.Unload(/* … */);
        Core.XR.SekaiXRManager.Unload(/* … */);
        UnityEngine.Screen.set_sleepTimeout(/* … */);
        CP.FramerateUtility.SetFrameRate(/* … */);
        if (x8 == 0) goto B96;
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        if (x21 == 0) goto B96;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x9 == 0) goto B96;
        // cmp w12, w10
        if (ArmCondition.LO) goto B96;
        // cmp x12, x8
        if (ArmCondition.NE) goto B96;
        if (x12 == 0) goto B30;
        if (x9 == 0) goto B96;
        if (x9 == 0) goto B96;
        // cmp w13, w10
        if (ArmCondition.LO) goto B96;
        // cmp x10, x8
        if (ArmCondition.NE) goto B96;
        if (x8 == 0) goto B96;
        if (w8 == 0) goto B27;
        if (x8 != 0) goto B28;
        goto B96;

    B24:
        if (x0 == 0) goto B96;
        SuperVirtualLive.PlayerManager.FinalizeLive(/* … */);
        if (x0 == 0) goto B96;
        SuperVirtualLive.PlayerManager.Destroy(/* … */);
        goto B89;

    B27:
        if (x8 == 0) goto B96;

    B28:
        if (x0 == 0) goto B96;
        Core.VirtualLive.VirtualLiveLogManager.SendLog(/* … */);

    B30:
        if (x9 == 0) goto B96;
        if (x0 == 0) goto B96;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B40;
        if (x22 == 0) goto B96;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x0 == 0) goto B96;
        // cmp w11, w10
        if (ArmCondition.LO) goto B96;
        // cmp x9, x8
        if (ArmCondition.NE) goto B96;
        SuperVirtualLive.RoomBase.ChangePlace(/* … */);

    B40:
        if (x0 == 0) goto B96;
        SuperVirtualLive.PlayerManager.FinalizeLive(/* … */);
        if (x22 == 0) goto B96;
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (x8 == 0) goto B96;
        // cmp w12, w11
        if (ArmCondition.LO) goto B96;
        // cmp x10, x9
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        if (x22 == 0) goto B96;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        if (x8 == 0) goto B96;
        // cmp w12, w11
        if (ArmCondition.LO) goto B96;
        // cmp x10, x9
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        if (x22 == 0) goto B96;
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        if (x8 == 0) goto B96;
        // cmp w12, w11
        if (ArmCondition.LO) goto B96;
        // cmp x10, x9
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        if (x22 == 0) goto B96;
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        if (x8 == 0) goto B96;
        // cmp w12, w11
        if (ArmCondition.LO) goto B96;
        // cmp x10, x9
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        if (x22 == 0) goto B96;
        if ((w8 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();

    B68:
        if (x8 == 0) goto B96;
        // cmp w12, w11
        if (ArmCondition.LO) goto B96;
        // cmp x10, x9
        if (ArmCondition.NE) goto B96;
        if (x0 == 0) goto B73;
        UnresolvedCall();

    B73:
        if (x22 == 0) goto B96;
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();

    B76:
        if (x8 == 0) goto B96;
        // cmp w12, w11
        if (ArmCondition.LO) goto B96;
        // cmp x10, x9
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        if (x22 == 0) goto B96;
        if ((w8 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();

    B82:
        if (x20 == 0) goto B96;
        // cmp w11, w10
        if (ArmCondition.LO) goto B96;
        // cmp x9, x8
        if (ArmCondition.NE) goto B96;
        if (x0 == 0) goto B87;
        UnresolvedCall();

    B87:
        if (x0 == 0) goto B89;
        UnresolvedCall();

    B89:
        if (x0 == 0) goto B92;
        UnresolvedCall();
        if (x0 == 0) goto B96;
        UnresolvedCall();

    B92:
        if (x0 == 0) goto B96;
        Core.VirtualLive.AvatarManager.OnExit(/* … */);
        if (x0 == 0) goto B96;
        Core.VirtualLive.StageManager.Unload(/* … */);
        if (x0 == 0) goto B96;
        Core.VirtualLive.VLResourceManager.Unload(/* … */);
        Core.Live.LiveAssetBundleUtility.Release(/* … */);
        TailCall(Sekai.UsageHistoryData.SaveToStorage);

    B96:
        UnresolvedCall();
    }

    protected UniTask RequestSceneAsync(SceneManager.Scene nextScene)
    {
        // Async MoveNext: 1068 bytes, 64 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.APIManager.WaitAllAPIFinished x1
        // Async call: Sekai.SceneManager.RequestScene x1
        // Generated implementations: 2, 1080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void Setup()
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
        Core.Live.LiveAssetBundleUtility.Setup(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B213;
        _ = ApplicationLocalSettings.VirtualLiveQuality;
        WaterEyePresetLoader.LoadPresetTable(/* … */);
        if (w8 == 0) goto B36;
        if (w8 == 0) goto B37;

    B5:
        if (w8 == 0) goto B38;

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B213;
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (x0 == 0) goto B213;
        SuperVirtualLive.PlayerManager.InitializeLive(/* … */);
        _ = SuperVirtualLive.LobbyMultiplayController.Exsits;
        if (w0 == 0) goto B12;
        _ = SuperVirtualLive.LobbyMultiplayController.Instance;
        if (x0 == 0) goto B213;
        CallIndirect(x9);

    B12:
        SuperVirtualLive.LiveMultiplayController.GetOrCreateInstance(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B213;
        SuperVirtualLive.LiveMultiplayController.Setup(/* … */);
        if (x22 == 0) goto B213;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B213;
        UnresolvedCall();
        if (x22 == 0) goto B213;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x8 == 0) goto B20;
        // cmp w12, w11
        if (ArmCondition.HS) goto B39;

    B20:
        goto B40;

    B21:
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        // fcmp s0, s1
        if (x8 == 0) goto B213;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B32;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B194;
        if (w8 != 0) goto B33;
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.SoloPlayController>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B213;
        Core.VirtualLive.SoloPlayController.Setup(/* … */);
        if (x8 == 0) goto B213;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B33;

    B32:
        SuperVirtualLive.SuperVirtualLiveController.InitializePlayerManager(/* … */);

    B33:
        if (x0 == 0) goto B213;

    B34:
        SuperVirtualLive.PlayerManager.InitializeLive(/* … */);
        if (x0 == 0) goto B213;
        SuperVirtualLive.PlayerManager.CreateOfflinePlayer(/* … */);
        goto B130;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B38:
        UnresolvedCall();
        goto B6;

    B39:
        // cmp x10, x9

    B40:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B213;
        UnresolvedCall();
        if (x22 == 0) goto B213;
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (x8 == 0) goto B46;
        // cmp w12, w11
        if (ArmCondition.HS) goto B47;

    B46:
        goto B48;

    B47:
        // cmp x10, x9

    B48:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B213;
        UnresolvedCall();
        if (x22 == 0) goto B213;
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        if (x8 == 0) goto B54;
        // cmp w12, w11
        if (ArmCondition.HS) goto B55;

    B54:
        goto B56;

    B55:
        // cmp x10, x9

    B56:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B213;
        UnresolvedCall();
        if (x22 == 0) goto B213;
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:
        if (x8 == 0) goto B62;
        // cmp w12, w11
        if (ArmCondition.HS) goto B63;

    B62:
        goto B64;

    B63:
        // cmp x10, x9

    B64:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x28 == 0) goto B213;
        UnresolvedCall();
        if (x22 == 0) goto B213;
        if ((w8 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();

    B68:
        if (x8 == 0) goto B70;
        // cmp w12, w11
        if (ArmCondition.HS) goto B71;

    B70:
        goto B72;

    B71:
        // cmp x10, x9

    B72:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x28 == 0) goto B213;
        UnresolvedCall();
        if (x22 == 0) goto B213;
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();

    B76:
        if (x8 == 0) goto B78;
        // cmp w12, w11
        if (ArmCondition.HS) goto B79;

    B78:
        goto B80;

    B79:
        // cmp x10, x9

    B80:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B213;
        UnresolvedCall();
        if (x22 == 0) goto B213;
        if ((w8 & (1UL << 0)) != 0) goto B84;
        UnresolvedCall();

    B84:
        if (x8 == 0) goto B86;
        // cmp w12, w11
        if (ArmCondition.HS) goto B87;

    B86:
        goto B88;

    B87:
        // cmp x10, x9

    B88:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x28 == 0) goto B213;
        UnresolvedCall();
        if (x22 == 0) goto B213;
        if ((w8 & (1UL << 0)) != 0) goto B92;
        UnresolvedCall();

    B92:
        if (x8 == 0) goto B94;
        // cmp w12, w11
        if (ArmCondition.HS) goto B95;

    B94:
        goto B96;

    B95:
        // cmp x10, x9

    B96:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x28 == 0) goto B213;
        UnresolvedCall();
        if (x22 == 0) goto B213;
        if ((w8 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();

    B100:
        if (x8 == 0) goto B102;
        // cmp w12, w11
        if (ArmCondition.HS) goto B103;

    B102:
        goto B104;

    B103:
        // cmp x10, x9

    B104:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B213;
        UnresolvedCall();
        if (x22 == 0) goto B213;
        if ((w8 & (1UL << 0)) != 0) goto B108;
        UnresolvedCall();

    B108:
        if (x8 == 0) goto B110;
        // cmp w12, w11
        if (ArmCondition.HS) goto B111;

    B110:
        goto B112;

    B111:
        // cmp x10, x9

    B112:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B213;
        UnresolvedCall();
        if (x22 == 0) goto B213;
        if ((w8 & (1UL << 0)) != 0) goto B116;
        UnresolvedCall();

    B116:
        if (x8 == 0) goto B118;
        // cmp w12, w11
        if (ArmCondition.HS) goto B119;

    B118:
        goto B120;

    B119:
        // cmp x10, x9

    B120:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B213;
        UnresolvedCall();
        if (x21 == 0) goto B213;
        if ((w8 & (1UL << 0)) != 0) goto B124;
        UnresolvedCall();

    B124:
        if (x8 == 0) goto B126;
        // cmp w12, w11
        if (ArmCondition.HS) goto B127;

    B126:
        goto B128;

    B127:
        // cmp x10, x9

    B128:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B213;
        UnresolvedCall();

    B130:
        UnityEngine.Resources.Load<object>(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B213;
        Core.VirtualLive.VirtualLiveCheerMessageCanvas.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.VLResourceManager>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B213;
        Core.VirtualLive.VLResourceManager.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.StageManager>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B213;
        Core.VirtualLive.StageManager.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.AvatarManager>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B213;
        Core.VirtualLive.AvatarManager.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.LockOnModule>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B136;
        UnresolvedCall();

    B136:
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B213;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B213;
        Core.VirtualLive.VirtualLiveCameraManager.Setup(/* … */);
        if (x8 == 0) goto B213;
        UnityEngine.Resources.Load<object>(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B213;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B213;
        // cmp w11, w10
        if (ArmCondition.LO) goto B213;
        // cmp x9, x8
        if (ArmCondition.NE) goto B213;
        SuperVirtualLive.GyroFrontView.SetTargetCamera(/* … */);
        if (x8 == 0) goto B213;
        SuperVirtualLive.GyroFrontView.SetBackgroundImage(/* … */);
        if (x0 == 0) goto B213;
        CallIndirect(x9);
        if (w8 != 0) goto B147;
        UnresolvedCall();

    B147:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B213;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B213;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B213;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B213;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B213;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B213;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B213;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B213;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B213;
        UnresolvedCall();
        if (x0 == 0) goto B213;
        ScreenLayerVirtualLiveFrontView.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B213;
        CallIndirect(x9);
        if (x8 == 0) goto B213;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B162;
        if (x0 == 0) goto B213;
        ScreenLayerVirtualLiveFrontView.SetTapBalloon(/* … */);

    B162:
        if (x8 == 0) goto B213;
        if (x0 == 0) goto B213;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B213;
        if (x9 == 0) goto B213;
        SuperVirtualLive.GyroFrontView.SetupScreenShotCamera(/* … */);
        if (w8 != 0) goto B168;
        UnresolvedCall();

    B168:
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B213;
        if (x0 == 0) goto B213;
        ScreenManager.SetBaseCamera(/* … */);
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.LivePerformanceManager>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B213;
        Core.VirtualLive.LivePerformanceManager.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B213;
        UnresolvedCall();
        if (x0 == 0) goto B213;
        SuperVirtualLive.PlayerManager.SetupLivePlayerController(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.VirtualLiveLogManager>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B213;
        Core.VirtualLive.VirtualLiveLogManager.Setup(/* … */);
        if (x0 == 0) goto B213;
        LoginStatusKeeper.Run(/* … */);
        if (w8 != 0) goto B177;
        UnresolvedCall();

    B177:
        SekaiCharacterReflectionOffSettings.Clear(/* … */);
        LiveTransitioner.SafeFinish(/* … */);
        if (w8 == 0) goto B186;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B187;

    B179:
        if (x8 == 0) goto B213;
        if (x0 == 0) goto B213;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if ((w0 & (1UL << 0)) == 0) goto B188;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B213;
        if ((w8 & (1UL << 0)) != 0) goto B185;
        UnresolvedCall();

    B185:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B192;

    B186:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B179;

    B187:
        CallIndirect(x9);
        goto B193;

    B188:
        if ((w8 & (1UL << 0)) != 0) goto B190;
        UnresolvedCall();

    B190:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.SuperVirtualLiveController.<ShowDisconnectedError>d__32>(/* … */);
        if (x20 == 0) goto B213;
        UnresolvedCall();

    B192:
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B193:
        return;

    B194:
        SuperVirtualLive.ConnectionStorageCache.LoadFromStorage(/* … */);
        _ = StreamingLive.LobbyMultiplayController.Exsits;
        if (w0 == 0) goto B197;
        _ = StreamingLive.LobbyMultiplayController.Instance;
        if (x0 == 0) goto B213;
        CallIndirect(x9);

    B197:
        _ = SuperVirtualLive.LobbyMultiplayController.Exsits;
        if (w0 == 0) goto B200;
        _ = SuperVirtualLive.LobbyMultiplayController.Instance;
        if (x0 == 0) goto B213;
        CallIndirect(x9);

    B200:
        if ((w8 & (1UL << 0)) != 0) goto B202;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B202:
        if (w8 != 0) goto B204;
        UnresolvedCall();

    B204:
        TemporaryCacheDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B207;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B208;
        goto B210;

    B207:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B210;

    B208:
        if (x0 == 0) goto B213;
        SuperVirtualLive.PlayerManager.Destroy(/* … */);
        UnresolvedCall();

    B210:
        SuperVirtualLive.SuperVirtualLiveController.InitializePlayerManager(/* … */);
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.PaidVirtualLivePlayController>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B213;
        Core.VirtualLive.PaidVirtualLivePlayController.Setup(/* … */);
        if (x8 == 0) goto B213;
        if (x0 != 0) goto B34;

    B213:
        UnresolvedCall();
    }

    private IEnumerator ShowDisconnectedError()
    {
        // Generated implementations: 6, 384 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.SuperVirtualLiveController.<ShowDisconnectedError>d__32>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private void UpdateQuality(VLQuality quality)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, w20
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (x0 == 0) goto B10;
        Core.VirtualLive.VirtualLiveCameraManager.OnUpdateRenderQuality(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        // cmp w12, w11
        if (ArmCondition.LO) goto B10;
        // cmp x10, x9
        if (ArmCondition.NE) goto B10;
        TailCall(Sekai.SuperVirtualLive.GyroFrontView.SetBackgroundImage);

    B10:
        UnresolvedCall();
    }

    private UniTask WaitCoreConnectingAsync(Action endAction)
    {
        // Async MoveNext: 1148 bytes, 68 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 3, 1288 bytes total.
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

    public override long get_CurrentLiveElapsedTime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B17;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B3:
        if (x19 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B19;
        // cmp w11, w10
        if (ArmCondition.LO) goto B19;
        // cmp x9, x8
        if (ArmCondition.NE) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        return Result();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B18:
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        return Result();

    B19:
        UnresolvedCall();
    }

    public override IMultiplayLive get_MultiplayController()
    {
        return Result();
    }

    public LiveRoom get_MultiplayRoom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B6;

    B5:
        return Result();

    B6:
        // cmp x9, x8
        return Result();
    }

    public override LiveRoomBase get_MultiplayRoomBase()
    {
        if (x19 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B6;

    B5:
        return Result();

    B6:
        // cmp x10, x9
        return Result();
    }

    public LivePerformanceManager get_PerformanceManager()
    {
        return Result();
    }

    public override IPlayerManager get_PlayerManager()
    {
        return Result();
    }

    public override IStageManager get_Stage()
    {
        return Result();
    }

    public override IVLResourceManager get_VlResource()
    {
        return Result();
    }

    protected override void set_MultiplayController(IMultiplayLive value)
    {
        TailCall(Unresolved);
    }

    protected void set_PerformanceManager(LivePerformanceManager value)
    {
        TailCall(Unresolved);
    }

}
