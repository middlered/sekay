// Sekai.SuperVirtualLive.LobbyFieldController
namespace Sekai.SuperVirtualLive;

class LobbyFieldController
{
    public LobbyFieldController()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void Awake()
    {
        ScreenLayer.Awake(/* … */);
        return;
    }

    public void EnableIconTap(bool isEnable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    private LiveScheduleStatus GetStatus(MasterVirtualLiveBeginnerSchedule schedule)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:

    B23:
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x19 == 0) goto B4;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B19;

    B4:
        return Result();

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B13:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B19;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        SuperVirtualLive.RoomBase.CheckRoomFlag(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B19:
        if (w8 == 0) goto B21;
        TailCall(Sekai.VirtualLiveUtility.GetLiveScheduleStatus);

    B21:
        UnresolvedCall();
        TailCall(Sekai.VirtualLiveUtility.GetLiveScheduleStatus);

    B22:
        UnresolvedCall();
    }

    private LiveScheduleStatus GetStatus(MasterVirtualLiveSchedule schedule)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:

    B23:
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x19 == 0) goto B4;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B19;

    B4:
        return Result();

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B13:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B19;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        SuperVirtualLive.RoomBase.CheckRoomFlag(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B19:
        if (w8 == 0) goto B21;
        TailCall(Sekai.VirtualLiveUtility.GetLiveScheduleStatus);

    B21:
        UnresolvedCall();
        TailCall(Sekai.VirtualLiveUtility.GetLiveScheduleStatus);

    B22:
        UnresolvedCall();
    }

    private LiveScheduleStatus GetStreamingLiveStatus()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        StreamingLive.Utility.StreamingLiveUtility.IsActiveLobbyEntranceView(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        StreamingLive.Utility.StreamingLiveUtility.IsActiveLobbyEntranceView(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        StreamingLive.Utility.StreamingLiveUtility.GetStageState(/* … */);
        // cmp w0, #3
        return Result();
    }

    private void OnChangeUserAvatar()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if (w0 == 0) goto B11;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B11;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B11;
        TailCall(Sekai.SuperVirtualLive.LobbyRoomBase.UpdateAvatar);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnClickIcon(VirtualLiveLobbyIcon icon)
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
        if (x20 == 0) goto B76;
        if (x8 == 0) goto B76;
        // cmp w8, #4
        if (ArmCondition.GT) goto B84;
        // cmp w8, #1
        if (ArmCondition.LE) goto B88;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B58;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B105;
        // cmp w8, #4
        if (ArmCondition.NE) goto B25;
        VirtualShopUtility.CanExecuteBoothShopAction(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B104;
        goto B41;

    B84:
        // cmp w8, #6
        if (ArmCondition.LE) goto B94;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B64;
        // cmp w8, #8
        if (ArmCondition.EQ) goto B106;
        // cmp w8, #9
        if (ArmCondition.NE) goto B25;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B76;
        ScreenManager.PushUIScreen(/* … */);
        if (x8 == 0) goto B76;
        if (x0 == 0) goto B76;
        TailCall(Sekai.SuperVirtualLive.LobbyRoomBase.ChangeLobbyStatus);

    B88:
        if (w8 == 0) goto B97;
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        EventUtility.TryCheerfulCarnivalEventFromVirtualLive(/* … */);
        if (w0 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B76;
        if (x0 == 0) goto B76;
        MasterDataManager.GetCheerfulCarnivalSummary(/* … */);
        if (x0 == 0) goto B76;
        if (w9 != 0) goto B92;
        UnresolvedCall();

    B92:
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w8 == 0) goto B70;
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B76;
        ScreenManager.Show1ButtonDialog<object>(/* … */);

    B25:
        return;

    B94:
        // cmp w8, #5
        if (ArmCondition.EQ) goto B32;
        // cmp w8, #6
        if (ArmCondition.NE) goto B25;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<ScreenLayerStreamingLiveGoodsShop.BootArgs>(/* … */);
        if (x20 == 0) goto B76;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B76;
        ScreenManager.PushUIScreen(/* … */);
        if (x8 == 0) goto B76;
        if (x0 == 0) goto B76;
        SuperVirtualLive.LobbyRoomBase.ChangeLobbyStatus(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B76;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B76;
        goto B51;

    B97:
        if (w8 != 0) goto B99;
        UnresolvedCall();

    B99:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B76;
        ScreenManager.PushUIScreen(/* … */);
        if (x8 == 0) goto B76;
        if (x0 == 0) goto B76;
        SuperVirtualLive.LobbyRoomBase.ChangeLobbyStatus(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B76;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B76;

    B51:
        TailCall(Unresolved);

    B32:
        VirtualShopUtility.CanExecuteBoothShopAction(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;

    B104:
        if (x8 == 0) goto B76;
        VirtualShopUtility.GetBootPageType(/* … */);
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B76;
        ScreenManager.PushUIScreen(/* … */);
        if (x8 == 0) goto B76;
        if (x0 == 0) goto B76;
        TailCall(Sekai.SuperVirtualLive.LobbyRoomBase.ChangeLobbyStatus);

    B58:
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B76;
        ScreenManager.PushUIScreen(/* … */);
        if (x8 == 0) goto B76;
        if (x0 == 0) goto B76;
        TailCall(Sekai.SuperVirtualLive.LobbyRoomBase.ChangeLobbyStatus);

    B64:
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B76;
        ScreenManager.PushUIScreen(/* … */);
        if (x8 == 0) goto B76;
        if (x0 == 0) goto B76;
        TailCall(Sekai.SuperVirtualLive.LobbyRoomBase.ChangeLobbyStatus);

    B105:
        VirtualShopUtility.CanExecuteBoothShopAction(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B104;

    B41:
        TailCall(Sekai.VirtualShopUtility.OpenTimeOverDialog);

    B106:
        if (w8 != 0) goto B108;
        UnresolvedCall();

    B108:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B76;
        ScreenManager.PushUIScreen(/* … */);
        if (x8 == 0) goto B76;
        if (x0 == 0) goto B76;
        TailCall(Sekai.SuperVirtualLive.LobbyRoomBase.ChangeLobbyStatus);

    B70:
        if (w9 != 0) goto B72;
        UnresolvedCall();

    B72:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B76;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B76;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B76;
        UnresolvedCall();
        return;

    B76:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Multiplay.LobbyFactory.UnloadSvlLobby);

    B4:
        return;
    }

    public void SetViewUIContents(bool isEnable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B18:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();

    B20:

    B21:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask Setup(LobbyCamera camera, MasterVirtualLive masterVirtualLive, LobbyInputHandler inputHandler, VirtualLiveBootData bootData, LobbyMultiplayControllerBase multiplayController)
    {
        // Async MoveNext: 1584 bytes, 103 blocks, 33 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Multiplay.LobbyFactory.CreateSvlLobbyAsync x1
        // Async call: Sekai.Multiplay.VirtualLiveLobbyOpeningCanvasView.UpdateStatus x1
        // Async call: Sekai.SuperVirtualLive.LobbyFieldController.GetStatus x2
        // Async call: Sekai.SuperVirtualLive.LobbyFieldController.SetupIcons x1
        // Async call: Sekai.SuperVirtualLive.LobbyFieldView.Setup x1
        // Async call: Sekai.VirtualLiveUtility.GetDisplayedBeginnerSchedule x1
        // Async call: Sekai.VirtualLiveUtility.GetDisplayedSchedule x1
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.set_position x1
        // Generated implementations: 2, 1596 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupIcons(LobbyCamera cam, LobbyInputHandler inputHandler, VirtualLiveBootData bootData)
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
        if (x23 == 0) goto B64;
        UnresolvedCall();
        if (x0 == 0) goto B64;
        goto B6;

    B5:
        if (x0 == 0) goto B64;

    B6:
        // cmp w1, w8
        if (ArmCondition.GE) goto B63;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B64;
        if (x8 == 0) goto B64;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (x19 == 0) goto B64;
        if (x0 == 0) goto B64;
        // cmp w8, #3
        if (ArmCondition.NE) goto B40;
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        _ = SuperVirtualLive.RoomBase.MyPlayerIsPurePrivateRoomMember;
        EventUtility.TryCheerfulCarnivalEventFromVirtualLive(/* … */);
        if (w0 == 0) goto B41;
        if ((w24 & (1UL << 0)) != 0) goto B41;
        EventUtility.IsAvailableTeamChange(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;

    B18:
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B64;
        if (x8 == 0) goto B64;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B30;
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B64;
        if (x8 == 0) goto B64;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B30;
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B64;
        if (x8 == 0) goto B64;
        // cmp w8, #5
        if (ArmCondition.NE) goto B34;

    B30:
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B64;
        if (x8 == 0) goto B64;
        VirtualShopUtility.IsOpenVirtualShop(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;

    B34:
        if (x8 == 0) goto B64;
        if (x25 != 0) goto B68;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B68:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B47;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B48;

    B40:
        EventUtility.TryCheerfulCarnivalEventFromVirtualLive(/* … */);

    B41:
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B64;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B64;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B64;
        goto B5;

    B47:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B48:
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B64;
        _ = UnityEngine.Component.transform;
        if (x24 == 0) goto B64;
        if (x0 == 0) goto B64;
        _ = UnityEngine.Transform.position;
        if (x25 == 0) goto B64;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B64;
        Multiplay.VirtualLiveLobbyIcon.Setup(/* … */);
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B64;
        if (x8 == 0) goto B64;
        if (x20 == 0) goto B64;
        if (x0 == 0) goto B64;
        EventSystemGestureListener.AddGestureHandler(/* … */);
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B64;
        UnresolvedCall();
        goto B5;

    B63:
        return;

    B64:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #4
        if (ArmCondition.NE) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B7:
        StreamingLive.Utility.StreamingLiveUtility.IsActiveLobbyEntranceView(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;

    B8:
        // cmp w1, w8
        if (ArmCondition.EQ) goto B17;
        goto B23;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        VirtualLiveUtility.GetDisplayedBeginnerSchedule(/* … */);
        SuperVirtualLive.LobbyFieldController.GetStatus(/* … */);
        // cmp w1, w8
        if (ArmCondition.EQ) goto B17;
        goto B23;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        VirtualLiveUtility.GetDisplayedSchedule(/* … */);
        SuperVirtualLive.LobbyFieldController.GetStatus(/* … */);
        // cmp w1, w8
        if (ArmCondition.NE) goto B23;

    B17:
        return;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B19:
        UnresolvedCall();
        StreamingLive.Utility.StreamingLiveUtility.IsActiveLobbyEntranceView(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        StreamingLive.Utility.StreamingLiveUtility.GetStageState(/* … */);
        // cmp w0, #3
        // cmp w1, w8
        if (ArmCondition.EQ) goto B17;

    B23:
        if (x0 == 0) goto B27;
        Multiplay.VirtualLiveLobbyOpeningCanvasView.UpdateStatus(/* … */);
        if (x0 == 0) goto B26;
        CallIndirect(x9);

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    private void UpdateContents()
    {
        if (x0 == 0) goto B4;
        Multiplay.VirtualLiveLobbyOpeningCanvasView.UpdateStatus(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public LiveScheduleStatus get_CurrentStatus()
    {
        return Result();
    }

    public VirtualLiveLobbyEnterArea get_EnterArea()
    {
        return Result();
    }

    public List<VirtualLiveLobbyIcon> get_Icons()
    {
        return Result();
    }

    public LobbyFieldView get_LobbyFieldView()
    {
        return Result();
    }

    public Action get_OnCheerfulCarnivalTeamChange()
    {
        return Result();
    }

    private void set_CurrentStatus(LiveScheduleStatus value)
    {
        return;
    }

    private void set_EnterArea(VirtualLiveLobbyEnterArea value)
    {
        TailCall(Unresolved);
    }

    public void set_OnCheerfulCarnivalTeamChange(Action value)
    {
        TailCall(Unresolved);
    }

}
