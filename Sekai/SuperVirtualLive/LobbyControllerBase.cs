// Sekai.SuperVirtualLive.LobbyControllerBase
namespace Sekai.SuperVirtualLive;

class LobbyControllerBase
{
    public LobbyControllerBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeBlockStatus(long userId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B17;

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        System.Int64.ToString(/* … */);
        if (x20 != 0) goto B10;
        goto B15;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        System.Int64.ToString(/* … */);
        if (x20 == 0) goto B15;

    B10:
        SuperVirtualLive.PlayerManager.GetPlayerView(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x20 == 0) goto B15;
        SuperVirtualLive.PlayerView.UpdatePlayerNameText(/* … */);

    B13:
        if (x0 == 0) goto B15;
        Multiplay.VirtualLiveLobbyChatWindow.UpdateContent(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public virtual void CheckGoToAfterEvent()
    {
        return;
    }

    public virtual void CheckGoToLive()
    {
        return;
    }

    protected void CloseWaitingDialog()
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
        ScreenManager.GetActiveDialog(/* … */);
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
        if (x19 == 0) goto B12;
        TailJumpIndirect(x2);

    B12:
        UnresolvedCall();
    }

    public void CoreSceneExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        CallIndirect(x9);

    B7:
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    protected void CreateLobbyPlayerHudManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B17;
        TailCall(UnityEngine.Object.DontDestroyOnLoad);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B10:
        return;

    B17:
        UnresolvedCall();
        TailCall(UnityEngine.Object.DontDestroyOnLoad);

    B12:
        UnresolvedCall();
    }

    protected void CreatePlayerManager()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B23;

    B20:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B3:
        if (w8 == 0) goto B15;

    B4:
        UnresolvedCall();
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B6:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B19;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B24;
        TailCall(UnityEngine.Object.DontDestroyOnLoad);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B15:
        UnresolvedCall();
        goto B4;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B17:
        return;

    B24:
        UnresolvedCall();
        TailCall(UnityEngine.Object.DontDestroyOnLoad);

    B19:
        UnresolvedCall();
    }

    protected void DestroyLobbyPlayerHudManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B14;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B16;
        TailCall(Sekai.SuperVirtualLive.LobbyPlayerHUDManager.Destroy);

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    protected void DestroyPlayerManager()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        SuperVirtualLive.PlayerManager.Destroy(/* … */);
        TailCall(Unresolved);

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

    public void ErrorExit()
    {
        // Generated implementations: 1, 384 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.ScreenManager.FadeOut);

    B6:
        UnresolvedCall();
    }

    public void Exit()
    {
        // Generated implementations: 1, 184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.ScreenManager.FadeOut);

    B6:
        UnresolvedCall();
    }

    protected UniTask ExitCore(MenuScreenType returnScreenType = (MenuScreenType)2)
    {
        // Async MoveNext: 1308 bytes, 82 blocks, 32 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.get_InRoom x1
        // Async call: Sekai.SuperVirtualLive.LobbyControllerBase.DestroyLobbyPlayerHudManager x1
        // Async call: Sekai.SuperVirtualLive.LobbyControllerBase.DestroyPlayerManager x1
        // Async call: Sekai.SuperVirtualLive.MultiplayControllerBase.ExitRoom x1
        // Generated implementations: 2, 1320 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ExitLive()
    {
        // Generated implementations: 1, 156 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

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
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.GetCurrentUIScreenType(/* … */);
        // cmp w8, #0x6e
        if (ArmCondition.NE) goto B11;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B15;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B15:
        UnresolvedCall();
    }

    protected void ExitOnGroupChange()
    {
        // Generated implementations: 1, 184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.UIUtility.PlayLiveTransition);
    }

    public UniTask<bool> Initialize()
    {
        // Async MoveNext: 9716 bytes, 587 blocks, 195 conditional branches.
        // Async call: CP.FramerateUtility.SetFrameRate x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.Realtime.MultiplayCore<object>.get_InRoom x1
        // Async call: CP.Realtime.Room.get_MyPlayer x1
        // Async call: CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x9
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x1
        // Async call: Sekai.ApplicationLocalSettings.get_VirtualLiveQuality x1
        // Async call: Sekai.AssetBundleManager.ExistsBundleFile x1
        // Async call: Sekai.AssetBundleNames.GetLobbyBGMName x3
        // Async call: Sekai.AssetBundleNames.GetVirtualLiveSEBundleName x1
        // Async call: Sekai.EventUtility.GetUserTeamPointsRequestAsync x1
        // Async call: Sekai.EventUtility.TryCheerfulCarnivalEventFromVirtualLive x1
        // Async call: Sekai.Live.ScreenConfig.DownResolution x1
        // Async call: Sekai.LiveTransitioner.Finish x1
        // Async call: Sekai.LiveTransitioner.get_Exists x1
        // Async call: Sekai.Multiplay.ScreenLayerVirtualLiveLobbyHUD.Initialize x1
        // Async call: Sekai.PostUserVirtualLiveWaitingRoomLogAPI.Setting..ctor x1
        // Async call: Sekai.ScreenLayerCheerfulCarnivalAnnounce.Setup x1
        // Async call: Sekai.ScreenManager.AddScreen x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x4
        // Async call: Sekai.ScreenManager.SetBaseCamera x1
        // Async call: Sekai.ScreenManager.get_Instance x6
        // Async call: Sekai.Service.VirtualLiveLogDataService..ctor x1
        // Async call: Sekai.SoundManager.AddUnloadIgnoreSoundBundle x1
        // Async call: Sekai.SoundManager.IsLoadedSoundBundle x1
        // Async call: Sekai.SoundManager.LoadSoundBundle x3
        // Async call: Sekai.SoundManager.PlayVRBGM x2
        // Async call: Sekai.SuperVirtualLive.LobbyControllerBase.CreateLobbyPlayerHudManager x1
        // Async call: Sekai.SuperVirtualLive.LobbyControllerBase.CreatePlayerManager x1
        // Async call: Sekai.SuperVirtualLive.LobbyControllerBase.InitializeError x2
        // Async call: Sekai.SuperVirtualLive.LobbyControllerBase.OnFinishTransition x1
        // Async call: Sekai.SuperVirtualLive.LobbyControllerBase.SetupVirtualLiveWaitingRoomLog x1
        // Async call: Sekai.SuperVirtualLive.LobbyFieldController.Setup x1
        // Async call: Sekai.SuperVirtualLive.LobbyInputHandler.Initialize x1
        // Async call: Sekai.SuperVirtualLive.MultiplayControllerBase.CheckConnectionStatus x1
        // Async call: Sekai.SuperVirtualLive.PlayerControllerBase.SendTransformForce x1
        // Async call: Sekai.SuperVirtualLive.PlayerManager.InitializeLobby x1
        // Async call: Sekai.SuperVirtualLive.PlayerManager.SetupLobbyPlayerController x1
        // Async call: Sekai.SuperVirtualLive.RoomBase.ChangePlace x1
        // Async call: Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobby.Setup x1
        // Async call: Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.Setup x1
        // Async call: Sekai.TimeUtility.IsPassedCurrentTime x1
        // Async call: Sekai.VirtualLiveUtility.CheckMaintenanceAsync x1
        // Async call: System.Action..ctor x9
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x10
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x9
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.MonoBehaviour.StartCoroutine x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.set_position x1
        // Generated implementations: 5, 10124 bytes total.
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

    protected void InitializeError()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.FadeOut(/* … */);
        _ = LiveTransitioner.Exists;
        if (w0 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B11;
        LiveTransitioner.Finish(/* … */);

    B11:
        if (x0 == 0) goto B13;
        TailCall(Sekai.SuperVirtualLive.MultiplayControllerBase.ShowDisconnectErrorDialog);

    B13:
        UnresolvedCall();
    }

    protected void OnApplicationPause(bool pause)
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
        if ((w20 & (1UL << 0)) == 0) goto B5;
        _ = UnityEngine.Time.realtimeSinceStartup;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B4:
        return;

    B5:
        if (x0 == 0) goto B15;
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.SetupPrivateRoomInfo(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = UnityEngine.Time.realtimeSinceStartup;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        System.Guid.NewGuid(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();
        return;

    B15:
        UnresolvedCall();
    }

    protected void OnChangePlace(string userId, PlayerPropertyConst.Place place)
    {
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B9;
        System.String.op_Equality(/* … */);
        // cmp w19, #2
        if (ArmCondition.NE) goto B7;
        if (w0 == 0) goto B7;
        // cmp w8, #4
        if (ArmCondition.NE) goto B7;

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.SuperVirtualLive.PlayerManager.OnPlayerChangePlace);

    B9:
        UnresolvedCall();
    }

    protected void OnDestroyedPlayer(NetworkObject nobj)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.SuperVirtualLive.PlayerManager.OnDestroyedPlayer);

    B5:
        UnresolvedCall();
    }

    protected void OnDragPad(Vector2 direction)
    {
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        // fcmp s2, s3
        if (ArmCondition.MI) goto B13;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SuperVirtualLive.PlayerControllerBase.MoveTo);

    B13:
        return;

    B7:
        UnresolvedCall();
    }

    protected void OnEmoteAction(int actionId)
    {
        if (x0 == 0) goto B2;
        SuperVirtualLive.LobbyPlayerController.SetEmote(/* … */);

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.PostUserVirtualLiveWaitingRoomLogAPI.Setting.SetAvatarMotionUsage);

    B4:
        UnresolvedCall();
    }

    protected void OnFinishTransition()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        TailCall(Sekai.SuperVirtualLive.LobbyControllerBase.SendLog);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobby.OnFinishTransitionEvent(/* … */);
        TailCall(Sekai.SuperVirtualLive.LobbyControllerBase.SendLog);

    B8:
        UnresolvedCall();
    }

    protected void OnInstantiatePlayer(NetworkObject nobj, GameObject gameObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        SuperVirtualLive.PlayerManager.OnInstantiatedPlayer(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    protected void OnRefreshPrivateRoomView(Player masterClient)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.SetupPrivateRoomInfo);

    B5:
        UnresolvedCall();
    }

    protected void OnRejoinCompleted()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #4
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B15;
        SuperVirtualLive.PlayerControllerBase.SendTransformForce(/* … */);
        goto B10;

    B5:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;

    B10:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        SuperVirtualLive.RoomBase.ChangePlace(/* … */);

    B13:
        if (x0 == 0) goto B15;
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.Setup(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    protected void OnSpeak(string message)
    {
        if (x0 == 0) goto B2;
        SuperVirtualLive.LobbyPlayerController.SendChat(/* … */);

    B2:
        if (x8 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
    }

    protected void OnStampAction(int stampId)
    {
        if (x0 == 0) goto B2;
        SuperVirtualLive.LobbyPlayerController.UseStamp(/* … */);

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.PostUserVirtualLiveWaitingRoomLogAPI.Setting.SetStampUsage);

    B4:
        UnresolvedCall();
    }

    protected void OnTapGround(Vector3 tapPosition)
    {
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.AI.NavMeshAgent.Raycast(/* … */);
        if (x20 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.AI.NavMeshHit.position;
        if (x20 == 0) goto B9;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B9;
        Multiplay.VirtualLiveLobbyChatWindow.HideChatButtonList(/* … */);
        if (x0 == 0) goto B8;
        SuperVirtualLive.PlayerControllerBase.MoveTo(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void OnUpdateSettings()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B12;
        _ = ApplicationLocalSettings.VirtualLiveQuality;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B18;
        if (w19 != 0) goto B19;
        if (w8 != 0) goto B17;

    B6:
        UnresolvedCall();

    B17:
        Live.ScreenConfig.DownResolution(/* … */);
        TailCall(CP.FramerateUtility.SetFrameRate);

    B18:
        if (w8 != 0) goto B17;
        goto B6;

    B19:
        if (w8 != 0) goto B17;
        goto B6;

    B12:
        UnresolvedCall();
    }

    protected void OnVirtualPadUp()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.SuperVirtualLive.PlayerControllerBase.MoveFinish);

    B2:
        return;
    }

    protected void OpenWaitingDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
    }

    protected virtual void PreExit()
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
        AssetBundleNames.GetVirtualLiveSEBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        SoundManager.UnloadSoundBundle(/* … */);

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        SoundManager.StopVRBGM(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        SoundManager.CleanupVirtualLive3DPlayers(/* … */);
        if (x0 == 0) goto B30;
        SuperVirtualLive.LobbyFieldController.OnExit(/* … */);
        if (w9 == 0) goto B40;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;

    B17:
        if (x0 == 0) goto B19;

    B18:
        SuperVirtualLive.PlayerManager.FinalizeLobby(/* … */);

    B19:
        UnresolvedCall();
        if (x0 == 0) goto B21;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B21:
        SuperVirtualLive.LobbyControllerBase.SendLog(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        Live.ScreenConfig.ResetResolution(/* … */);
        CP.FramerateUtility.SetFrameRate(/* … */);
        return;

    B40:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;
        ScreenManager.RemoveScreen(/* … */);
        if (x0 != 0) goto B18;
        goto B19;

    B30:
        UnresolvedCall();
    }

    public void PreSetupMultiplayController(LobbyMultiplayControllerBase controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    protected UniTask RequestScene(SceneManager.Scene nextScene, Action onFinishRequestScene)
    {
        // Async MoveNext: 1048 bytes, 63 blocks, 26 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.APIManager.WaitAllAPIFinished x1
        // Async call: Sekai.SceneManager.RequestScene x1
        // Generated implementations: 2, 1060 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected void SendLog(VirtualLiveLogAccessType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B63;
        if (w20 != 0) goto B9;
        if (x8 == 0) goto B19;
        if (x21 == 0) goto B19;
        _ = CP.Realtime.Room.MyPlayer;
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();

    B59:
        if (x22 == 0) goto B65;
        if (x0 == 0) goto B19;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w9, #1
        // ccmp w8, #1, #0, eq
        if (x23 != 0) goto B66;
        goto B19;

    B63:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        return;

    B65:
        if (x23 == 0) goto B19;

    B66:

    B9:
        if (x21 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B19;
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x1 == 0) goto B19;
        if (x0 == 0) goto B19;
        Service.VirtualLiveLogDataService.SendLog(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    protected void SetupVirtualLiveWaitingRoomLog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x19 == 0) goto B20;
        if (x20 == 0) goto B20;
        // cmp w9, #7
        if (ArmCondition.HI) goto B17;
        // tst w10, w11
        if (ArmCondition.EQ) goto B10;
        if (w8 == 0) goto B34;
        VirtualLiveUtility.GetDisplayedSchedule(/* … */);
        if (x0 == 0) goto B15;

    B24:
        goto B16;

    B34:
        UnresolvedCall();
        VirtualLiveUtility.GetDisplayedSchedule(/* … */);
        if (x0 != 0) goto B24;

    B15:

    B16:

    B17:
        return;

    B10:
        // cmp w9, #1
        if (ArmCondition.NE) goto B17;
        if (w8 == 0) goto B38;
        VirtualLiveUtility.GetDisplayedBeginnerSchedule(/* … */);
        if (x0 != 0) goto B24;
        goto B15;

    B38:
        UnresolvedCall();
        VirtualLiveUtility.GetDisplayedBeginnerSchedule(/* … */);
        if (x0 != 0) goto B24;
        goto B15;

    B20:
        UnresolvedCall();
    }

    protected void ShowTutorialDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    public virtual UniTask StartLobby()
    {
        // Async MoveNext: 200 bytes, 10 blocks, 5 conditional branches.
        // Generated implementations: 2, 212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void TitleExit()
    {
        // Generated implementations: 1, 316 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.ScreenManager.FadeOut);

    B6:
        UnresolvedCall();
    }

    protected virtual void Update()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B5;
        SuperVirtualLive.PlayerManager.UpdateManager(/* … */);
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    protected void UpdateQuality(VLQuality quality)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B15;
        if (w19 != 0) goto B16;
        if (w8 != 0) goto B14;

    B5:
        UnresolvedCall();

    B14:
        Live.ScreenConfig.DownResolution(/* … */);
        TailCall(CP.FramerateUtility.SetFrameRate);

    B15:
        if (w8 != 0) goto B14;
        goto B5;

    B16:
        if (w8 != 0) goto B14;
        goto B5;
    }

    public ScreenLayerCheerfulCarnivalAnnounce get_AnnounceUI()
    {
        return Result();
    }

    public VirtualLiveLobbyChatWindow get_ChatWindow()
    {
        return Result();
    }

    public VirtualLiveLobbyEnterArea get_EnterArea()
    {
        return Result();
    }

    public LobbyInputHandler get_InputHandler()
    {
        return Result();
    }

    public ScreenLayerVirtualLiveLobbyHUD get_LayerHUD()
    {
        return Result();
    }

    public LobbyCamera get_LobbyCamera()
    {
        return Result();
    }

    public LobbyFieldView get_LobbyFieldView()
    {
        return Result();
    }

    protected LobbyPlayerHUDManager get_LobbyPlayerHUDManager()
    {
        return Result();
    }

    public LobbyRoomBase get_LobbyRoomBase()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public LobbyMultiplayControllerBase get_MultiplayControllerBase()
    {
        return Result();
    }

    public PlayerManager get_PlayerManager()
    {
        return Result();
    }

    protected void set_AnnounceUI(ScreenLayerCheerfulCarnivalAnnounce value)
    {
        TailCall(Unresolved);
    }

    protected void set_ChatWindow(VirtualLiveLobbyChatWindow value)
    {
        TailCall(Unresolved);
    }

    protected void set_EnterArea(VirtualLiveLobbyEnterArea value)
    {
        TailCall(Unresolved);
    }

    protected void set_LobbyFieldView(LobbyFieldView value)
    {
        TailCall(Unresolved);
    }

    protected void set_LobbyPlayerHUDManager(LobbyPlayerHUDManager value)
    {
        TailCall(Unresolved);
    }

    protected void set_PlayerManager(PlayerManager value)
    {
        TailCall(Unresolved);
    }

}
