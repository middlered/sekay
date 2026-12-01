// Sekai.Mysekai.MysekaiMultiplayPlayerController
namespace Sekai.Mysekai;

class MysekaiMultiplayPlayerController
{
    public MysekaiMultiplayPlayerController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    private void ApplyRemoteAvatarMotionOnNewJoin(MysekaiAudienceAvatarInfo model, Player player, PlayerAvatarView playerView, PlayerActionState playerActionState)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        // cmp w22, #0x1c
        if (ArmCondition.EQ) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        if (x21 == 0) goto B17;
        if (x0 == 0) goto B17;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (w22 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        if (x0 == 0) goto B16;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        // cmp w8, w22
        if (ArmCondition.EQ) goto B16;

    B13:
        if (x0 == 0) goto B17;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        if (x19 == 0) goto B17;
        Mysekai.PlayerAvatarView.ChangeMotion(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void ApplyRemoteFixtureTimelineOnNewJoin(MysekaiAudienceAvatarInfo model, PlayerAvatarPresenter avatarPlayer, PlayerActionState playerActionState)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B23;
        // cmp w21, #0x1c
        if (ArmCondition.NE) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B25;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x9);
        if (x22 == 0) goto B22;
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        Mysekai.MysekaiUniqueID.Build(/* … */);
        if (x23 == 0) goto B26;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x1 == 0) goto B22;
        if (x19 == 0) goto B27;
        Mysekai.PlayerAvatarPresenter.ChangeStateUseTimelineFixture(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        goto B40;

    B25:
        UnresolvedCall();
        goto B40;

    B26:
        UnresolvedCall();
        goto B40;

    B27:
        UnresolvedCall();
        goto B40;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B39;
        UnresolvedCall();
        return;

    B39:
        UnresolvedCall();
        UnresolvedCall();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask<bool> CreatePlayerAsync(CancellationToken ct)
    {
        // Async MoveNext: 2064 bytes, 119 blocks, 39 conditional branches.
        // Async call: CP.Realtime.Room.get_MyPlayer x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x8
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Cysharp.Threading.Tasks.UniTask<__Il2CppFullySharedGenericType>.SuppressCancellationThrow x1
        // Async call: Sekai.Mysekai.AvatarDataStore.ExistsPlayer x2
        // Async call: Sekai.Mysekai.EventDispatcher.Register x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x2
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.Dispose x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_UserId x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.op_Equality x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 3, 2240 bytes total.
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

    private void DestroyNPC(NetworkObject nobj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B14;
        if (x9 == 0) goto B16;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B16:
        UnresolvedCall();
        goto B17;

    B9:

    B17:
        CallIndirect(x9);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.AvatarDataStore.DisposeNPCAll);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void DestroyPlayer(NetworkObject nobj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        if (x0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.AvatarDataStore.DisposeAvatar);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private PlayerAvatarView GetTouchPlayer(Ray ray)
    {
        // Generated implementations: 1, 76 bytes total.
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
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnityEngine.Physics.RaycastAll(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B23;
        if (x20 == 0) goto B24;

    B6:
        if (x19 == 0) goto B27;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.RaycastHit.collider;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B21;

    B20:

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        if (x20 != 0) goto B6;

    B24:
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void HideAllOtherPlayers()
    {
        // Generated implementations: 1, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public void HideOtherPlayersFromPlace(MysekaiSiteType place)
    {
        // Generated implementations: 1, 552 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
    }

    public void HidePlayerInfo()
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
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.HidePlayerInfo);

    B8:
        UnresolvedCall();
    }

    public void HidePlayerInfo(string userId)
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
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.HidePlayerInfo);

    B12:
        UnresolvedCall();
    }

    private UniTaskVoid InstantiatePlayer(NetworkObject nobj, GameObject gameObject)
    {
        // Async MoveNext: 3972 bytes, 258 blocks, 88 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.get_IsConnected x1
        // Async call: CP.Realtime.Room.GetPlayer x1
        // Async call: CP.Realtime.Room.get_MyPlayer x1
        // Async call: CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType> x4
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x10
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Avatar.AvatarInfoBase.get_NickName x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindPlayer x1
        // Async call: Sekai.Mysekai.AvatarFactory.CreatePlayerAvatar x1
        // Async call: Sekai.Mysekai.GameStateManager.get_CurrentType x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x4
        // Async call: Sekai.Mysekai.MysekaiMultiplayPlayerController.ApplyRemoteAvatarMotionOnNewJoin x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayPlayerController.ApplyRemoteFixtureTimelineOnNewJoin x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayPlayerController.OnChangePlayerStatusIconType x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayPlayerController.OnJoinNotice x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayPlayerController.RegisterPlayerHandler x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayPlayerController.SetupPlayerName x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayPlayerController.get_ShowsJoinNotice x1
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.ConvertNPCAvatarAITalkDataToNPCAvatarAITalkDataPayload x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_TalkData x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_TweetId x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeSubState x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.SetVisible x1
        // Async call: Sekai.Utility.AvatarUtility.CreateAudienceAvatarInfo x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.op_Equality x1
        // Async call: System.String.op_Inequality x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x2
        // Generated implementations: 3, 4008 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public bool IsMutedUserId(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains);

    B4:
        UnresolvedCall();
    }

    public void OnChangePlayerStatusIconType(string userId, PlayerPropertyConst.PlayerStatusIconType playerStatusIconType)
    {
        // Generated implementations: 1, 56 bytes total.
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
        if (x21 == 0) goto B15;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        if (x8 == 0) goto B15;
        if (w9 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B10:
        return;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B12:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.MysekaiPlayerHUD.SetupBusy(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void OnClickPlayer(MysekaiEventDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        // cmp w11, w10
        if (ArmCondition.LO) goto B16;
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        // cmp w8, #2
        if (ArmCondition.NE) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        _ = Mysekai.FieldCameraManager.View;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (x21 == 0) goto B17;
        UnityEngine.Camera.ViewportPointToRay(/* … */);
        Mysekai.MysekaiMultiplayPlayerController.GetTouchPlayer(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;
        if (x19 == 0) goto B17;
        if (x8 == 0) goto B15;
        CallIndirect(x9);

    B15:
        return;

    B16:
        TailCall(Sekai.Mysekai.MysekaiMultiplayPlayerController.HidePlayerInfo);

    B17:
        UnresolvedCall();
    }

    public void OnDestroyedPlayer(NetworkObject nobj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x20 == 0) goto B9;
        Mysekai.AvatarDataStore.DisposeNPC(/* … */);

    B6:
        if (w8 == 0) goto B8;
        return;

    B8:
        Mysekai.MysekaiMultiplayPlayerController.DestroyPlayer(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void OnInstantiatePlayer(NetworkObject nobj, GameObject gameObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;
    }

    public void OnJoinNotice(bool isOwner, string nickName)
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
        // cmp w19, #0
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp w19, #0
        TailCall(Sekai.Mysekai.MysekaiUtility.DefaultNotice);
    }

    public void OnLeaveOwnerNotice(string nickName)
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
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        _ = ClientConfig.Mysekai.GuestLeaveTimer;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.MysekaiUtility.DefaultNotice(/* … */);
        return;
    }

    public void OnPlayerChangeActionState(string userId, PlayerActionState state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.ChangeState);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void OnPlayerChangeActionSubState(string userId, PlayerActionState state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.ChangeSubState);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void OnPlayerChangeAvatar(string userId, AvatarInfoData avatarInfoData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<Avatar.AvatarData>(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.PlayerAvatarView.UpdateAvatar(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void OnPlayerChangePlace(string userId, MysekaiSiteType place)
    {
        // Generated implementations: 1, 56 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B42;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B42;
        if (x9 == 0) goto B51;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B11;

    B51:
        UnresolvedCall();
        CallIndirect(x9);
        if (w0 != 0) goto B16;
        goto B41;

    B52:
        CallIndirect(x9);
        if (w0 == 0) goto B41;

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.MysekaiMultiplayPlayerController.HideOtherPlayersFromPlace(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B42;
        if (x9 == 0) goto B54;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B54:
        UnresolvedCall();
        goto B55;

    B27:

    B55:
        CallIndirect(x9);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B41;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B32:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B56:
        if ((w9 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B43;
        Mysekai.NPCAvatarPresenter.SetChangeSiteData(/* … */);
        goto B32;

    B40:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B41:
        return;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        goto B46;
        goto B46;
        goto B46;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B41;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnReceiveChat(string userId, string userName, string message, long speakTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B22;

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
        if (x0 == 0) goto B22;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        Mysekai.Multi.ChatLogManager.AddChatMessage(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        Mysekai.Multi.ChatLogManager.GetLastChatMessage(/* … */);
        if (x24 == 0) goto B22;
        ScreenLayerMysekaiMultiplayUI.AddLog(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // fcmp s0, s1
        if (ArmCondition.LS) goto B21;

    B20:
        return;

    B21:
        TailCall(Sekai.Mysekai.MysekaiMultiplayPlayerController.ShowChatMessage);

    B22:
        UnresolvedCall();
    }

    public void OnReceiveMysekaiPhotoModeTripodSyncData(MysekaiPhotoModeTripodSyncData syncData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B7:
        return;

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.TripodManager.AddTripod);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.TripodManager.RemoveTripod);

    B13:
        UnresolvedCall();
    }

    public void OnReceiveNPCFixtureTimelineOccured(NPCFixtureTimelineOccuredPayload payload)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUniqueID.Build(/* … */);
        if (x20 == 0) goto B23;
        Mysekai.FixtureManager.GetFixture(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x27 == 0) goto B23;
        if (x25 == 0) goto B14;
        // cmp w8, #1
        if (x21 == 0) goto B17;
        if (ArmCondition.LT) goto B18;

    B29:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Int32.Parse(/* … */);
        if (x23 == 0) goto B23;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        _ = Mysekai.FixtureController.UId;
        if (x22 == 0) goto B23;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.NPCAvatarPresenter.UpdateNpcAvatarFixtureTimelineData(/* … */);
        UnresolvedCall();
        // cmp x20, x8
        if (ArmCondition.LT) goto B29;
        goto B18;

    B14:
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Int32.Parse(/* … */);
        if (x19 == 0) goto B23;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        UnresolvedCall();

    B17:
        if (ArmCondition.GE) goto B32;

    B18:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B20;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.Timeline.FixtureTimelineFactory.CreateFixtureTimelineForNPCAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B20:
        return;

    B32:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Int32.Parse(/* … */);
        if (x21 == 0) goto B23;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        _ = Mysekai.FixtureController.UId;
        if (x21 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.NPCAvatarPresenter.UpdateNpcAvatarFixtureTimelineData(/* … */);
        UnresolvedCall();
    }

    public void OnReceiveNPCTalkDataChanges(NPCTalkDataChangedPayload payload)
    {
        // Generated implementations: 1, 104 bytes total.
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
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.MysekaiTalkDataStore.SetTalkList);

    B10:
        UnresolvedCall();
    }

    public void OnReceivePlayerFixtureGimmickOccured(PlayerFixtureGimmickOccuredPayload payload)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUniqueID.Build(/* … */);
        if (x20 == 0) goto B7;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.FixtureController.SetAnimationTrigger);

    B7:
        UnresolvedCall();
    }

    public void OnReceivePlayerFixtureTimelineEndOccured(PlayerFixtureTimelineOccuredPayload payload)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        if (x0 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.MysekaiUniqueID.Build(/* … */);
        if (x22 == 0) goto B20;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.EQ) goto B18;

    B16:
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B20;
        Mysekai.PlayerAvatarView.SetParent(/* … */);

    B18:
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.ChangeStateUseTimelineFixtureEnd);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void OnReceivePlayerFixtureTimelineOccured(PlayerFixtureTimelineOccuredPayload payload, bool startedFixtureTimelineOccured = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.MysekaiUniqueID.Build(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.FixtureManager.GetFixture(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        // cmp x0, #0
        // ccmp x20, #0, #4, ne
        if (ArmCondition.NE) goto B9;

    B8:
        return;

    B9:
        Mysekai.FixtureController.IsUsingActionSlotFromLocateIndex(/* … */);
        if (w0 != 0) goto B12;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.ChangeStateUseTimelineFixture);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnReceiveStamp(string userId, int stampId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B11:
        return;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B17;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.ShowStamp);

    B17:
        UnresolvedCall();
    }

    public void OnRestorePlayer(Player player)
    {
        // Generated implementations: 1, 64 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B52;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B51;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B51;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;

    B9:
        if (x22 == 0) goto B51;
        if (x2 == 0) goto B52;
        if (x8 == 0) goto B51;
        Mysekai.MysekaiMultiplayPlayerController.RestoreAvatarMotion(/* … */);
        Mysekai.MysekaiMultiplayPlayerController.RestoreAvatarInfo(/* … */);
        Mysekai.MysekaiMultiplayPlayerController.RestorePlayerBusy(/* … */);
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        if (x8 == 0) goto B52;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        _ = Mysekai.GameStateManager.CurrentType;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B52;
        if (x9 == 0) goto B54;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B54:
        UnresolvedCall();
        goto B55;

    B28:

    B55:
        CallIndirect(x9);
        // cmp w25, w26
        // cmp w22, #2
        Mysekai.PlayerAvatarPresenter.SetVisible(/* … */);
        if (x8 == 0) goto B52;
        if ((w8 & (1UL << 0)) != 0) goto B42;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B52;
        if (x9 == 0) goto B58;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B58:
        UnresolvedCall();
        goto B59;

    B38:

    B59:
        CallIndirect(x9);
        // cmp x8, #0
        // ccmp x9, #0, #4, ne
        if (ArmCondition.EQ) goto B42;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #0x1c
        if (ArmCondition.NE) goto B42;
        Mysekai.PlayerAvatarPresenter.RestorePlayerAvatarUseTimelineFixtureState(/* … */);

    B42:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B52;
        if (x9 == 0) goto B61;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B61:
        UnresolvedCall();
        goto B62;

    B49:

    B62:
        CallIndirect(x9);
        Mysekai.MysekaiMultiplayPlayerController.OnReceiveMysekaiPhotoModeTripodSyncData(/* … */);

    B51:
        return;

    B52:
        UnresolvedCall();
    }

    public void OnReveiveNPCStateChanges(NPCStateChangedPayload payload)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ChangeState);

    B5:
        UnresolvedCall();
    }

    private void OnTapPlayer(MysekaiAudienceAvatarInfo info, PlayerAvatarView player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.EQ) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        Mysekai.GameStateManager.HasContext(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        Mysekai.GameStateManager.HasContext(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x19 == 0) goto B20;
        _ = Mysekai.PlayerAvatarView.IsVisible;
        if (w0 == 0) goto B19;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B20;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.ShowPlayerInfo);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void OnUpdateAvatarMotion(string userId, MasterAvatarMotion motion)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        if (x0 == 0) goto B9;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UserInformationModel.UserId;
        System.Int64.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B10;
        Mysekai.PlayerAvatarView.ChangeMotion(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void OnVisibleAvatarChange(string userId, bool isVisible)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        if (x0 == 0) goto B8;
        if (w20 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        _ = Mysekai.GameStateManager.CurrentType;
        if (x21 == 0) goto B11;
        // cmp w0, #2
        TailCall(Sekai.Mysekai.PlayerAvatarView.SetVisible);

    B8:
        return;

    B9:
        if (x21 == 0) goto B11;
        Mysekai.PlayerAvatarView.SetVisible(/* … */);
        TailCall(Sekai.Mysekai.MysekaiMultiplayPlayerController.HidePlayerInfo);

    B11:
        UnresolvedCall();
    }

    public void RegisterPlayerHandler(MysekaiAudienceAvatarInfo info, PlayerAvatarView player)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void RestoreAvatarInfo(MysekaiAudienceAvatarInfo model, Player player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.LO) goto B10;
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        Mysekai.Multi.RoomBase.GetAvatarInfo(/* … */);
        UnresolvedCall();
        CallConstructor<Avatar.AvatarData>(/* … */);
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B13;
        Avatar.AvatarData.CheckSameData(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B10:
        return;

    B11:
        if (x0 == 0) goto B13;
        TailCall(Sekai.SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set);

    B13:
        UnresolvedCall();
    }

    private void RestoreAvatarMotion(MysekaiAudienceAvatarInfo model, Player player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B14;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;
        // cmp w8, w20
        if (ArmCondition.EQ) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        if (x0 == 0) goto B14;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void RestorePlayerBusy(MysekaiAudienceAvatarInfo model, Player player, PlayerAvatarPresenter playerAvatarPresenter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B15;
        if (x0 == 0) goto B15;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B15;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        if (x19 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (w9 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B10:
        return;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B12:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.MysekaiPlayerHUD.SetupBusy(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public void SendChat(string message)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B18;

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
        if (x0 == 0) goto B18;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B18;
        if (x9 == 0) goto B20;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B10;

    B20:
        UnresolvedCall();
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B15;
        goto B18;

    B22:
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;

    B15:
        if (x1 == 0) goto B18;
        if (x20 == 0) goto B18;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.ShowChatBalloon);

    B18:
        UnresolvedCall();
    }

    public void SendStamp(int stampId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B17;
        if (x9 == 0) goto B19;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B6;

    B19:
        UnresolvedCall();
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B11;
        goto B17;

    B21:
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x20 == 0) goto B17;
        if (x0 == 0) goto B17;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.ShowStamp);

    B17:
        UnresolvedCall();
    }

    public void SetMuteUserId(string userId, bool isMute)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B8;
        if ((w21 & (1UL << 0)) != 0) goto B13;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x8 == 0) goto B13;
        goto B12;

    B8:
        if (w21 == 0) goto B13;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B12:
        CallIndirect(x9);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void SetPlayerGestureListenerHandler(MysekaiAudienceAvatarInfo info, PlayerAvatarView view)
    {
        TailCall(Sekai.Mysekai.MysekaiMultiplayPlayerController.RegisterPlayerHandler);
    }

    private void SetupPlayerName(MysekaiAudienceAvatarInfo info, PlayerAvatarView view)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.ScreenLayerMysekaiHUD.SetupPlayerName(/* … */);
        if (x19 == 0) goto B9;
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public void ShowChatMessage(string userId, string message)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B10:
        return;

    B11:
        if (x21 == 0) goto B13;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.ShowChatBalloon);

    B13:
        UnresolvedCall();
    }

    public bool ShowDisableSiteEditModeDialogIfNeeded(Action onClose, bool verifyAllPlayerPlaces = false)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B79;
        if (x22 == 0) goto B79;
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
        if (x0 == 0) goto B68;
        goto B13;

    B12:
        if (x22 == 0) goto B68;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if (x22 == 0) goto B69;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if ((w21 & (1UL << 0)) == 0) goto B30;
        if (x22 != 0) goto B38;
        goto B70;

    B30:
        if (x22 == 0) goto B77;
        if (x8 == 0) goto B76;
        if (x0 == 0) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B72;
        if (x0 == 0) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w19, w8
        if (ArmCondition.NE) goto B12;

    B38:
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #0x1b
        if (ArmCondition.EQ) goto B46;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #0x19
        if (ArmCondition.EQ) goto B46;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #0x1a
        if (ArmCondition.EQ) goto B46;
        _ = Mysekai.PlayerAvatarPresenter.CurrentSubState;
        // cmp w0, #0x1a
        if (ArmCondition.EQ) goto B46;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #0xa
        if (ArmCondition.EQ) goto B44;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #0x1c
        if (ArmCondition.NE) goto B12;

    B44:
        if (x22 != 0) goto B49;
        goto B56;

    B46:
        if (x22 != 0) goto B49;
        goto B56;

    B48:
        if (x22 == 0) goto B56;

    B49:
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        goto B55;

    B54:

    B55:
        CallIndirect(x8);

    B56:
        if (x21 != 0) goto B80;
        // cmp w23, #7
        if (ArmCondition.EQ) goto B59;
        if (w23 != 0) goto B67;

    B59:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B61;
        goto B67;

    B61:
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B79;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);

    B67:
        return Result();

    B68:
        UnresolvedCall();
        goto B78;

    B69:
        UnresolvedCall();
        goto B78;

    B70:
        UnresolvedCall();
        goto B78;

    B71:
        UnresolvedCall();
        goto B78;

    B72:
        UnresolvedCall();
        goto B78;

    B73:
        UnresolvedCall();
        goto B78;

    B74:
        UnresolvedCall();
        goto B78;

    B75:
        UnresolvedCall();
        goto B78;

    B76:
        UnresolvedCall();
        goto B78;

    B77:
        UnresolvedCall();

    B78:

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;

    B100:
        // cmp w1, #1
        if (ArmCondition.NE) goto B104;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B49;
        goto B56;

    B104:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ShowOtherPlayers(MysekaiSiteType place)
    {
        // Generated implementations: 1, 488 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void SyncMysekaiPhotoModeTripod()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        if (x21 == 0) goto B49;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        if (x0 == 0) goto B35;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (x21 == 0) goto B47;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x20 == 0) goto B46;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B61;

    B33:

    B61:
        CallIndirect(x9);
        Mysekai.MysekaiMultiplayPlayerController.OnReceiveMysekaiPhotoModeTripodSyncData(/* … */);
        if (x21 != 0) goto B13;

    B35:
        UnresolvedCall();
        goto B48;

    B36:
        if (x20 == 0) goto B44;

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

    B44:
        if (x19 != 0) goto B50;
        return;

    B46:
        UnresolvedCall();
        goto B48;

    B47:
        UnresolvedCall();

    B48:

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B37;
        goto B44;

    B64:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SyncOtherPlayerFixtureTimelineOccured()
    {
        if ((w8 & (1UL << 0)) != 0) goto B105;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B105:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        if (x21 == 0) goto B66;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        if (x0 == 0) goto B61;
        goto B14;

    B13:
        if (x21 == 0) goto B61;

    B14:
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
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if (x21 == 0) goto B64;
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
        if (x0 == 0) goto B62;
        if (x8 == 0) goto B63;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        if (x20 == 0) goto B65;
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
        CallIndirect(x9);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #0x1c
        if (ArmCondition.NE) goto B13;
        if ((w27 & (1UL << 0)) == 0) goto B42;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B70;
        Mysekai.PlayerAvatarView.SetParent(/* … */);
        goto B13;

    B42:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        Mysekai.MysekaiUniqueID.Build(/* … */);
        if (x21 == 0) goto B69;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.FixtureController.IsUsingActionSlotFromLocateIndex(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        Mysekai.MysekaiMultiplayPlayerController.OnReceivePlayerFixtureTimelineOccured(/* … */);
        goto B13;

    B50:
        if (x20 == 0) goto B58;

    B51:
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        CallIndirect(x8);

    B58:
        if (x19 != 0) goto B67;
        // cmp x9, x8
        if (ArmCondition.NE) goto B68;
        return;

    B61:
        UnresolvedCall();
        goto B83;

    B62:
        UnresolvedCall();
        goto B83;

    B63:
        UnresolvedCall();
        goto B83;

    B64:
        UnresolvedCall();
        goto B83;

    B65:
        UnresolvedCall();
        goto B83;

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        goto B83;

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B83;

    B70:
        UnresolvedCall();
        goto B83;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;

    B110:
        // cmp w1, #1
        if (ArmCondition.NE) goto B115;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        goto B83;

    B82:
        UnresolvedCall();
        UnresolvedCall();

    B83:
        goto B115;
        goto B114;
        UnresolvedCall();

    B114:
        goto B115;

    B87:
        UnresolvedCall();
        goto B115;
        goto B115;
        goto B115;
        goto B115;
        goto B115;
        goto B115;
        goto B115;
        goto B115;
        goto B115;
        goto B115;

    B115:
        // cmp w1, #1
        if (ArmCondition.NE) goto B117;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B51;
        goto B58;

    B117:
        UnresolvedCall();
        goto B87;
        if (w1 == 0) goto B87;
        UnresolvedCall();
    }

    public void UnregisterPlayerHandler(PlayerAvatarView player)
    {
        if (x1 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public bool get_IsSoloPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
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
        CallIndirect(x8);
        // cmp w0, #1
        return Result();

    B11:
        UnresolvedCall();
    }

    public Action<string, bool> get_OnChangePlayerMute()
    {
        return Result();
    }

    private bool get_ShowsJoinNotice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B12;
        if (x9 == 0) goto B15;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B7;

    B15:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B10:
        return Result();

    B16:
        TailJumpIndirect(x2);

    B12:
        UnresolvedCall();
    }

    public void set_OnChangePlayerMute(Action<string, bool> value)
    {
        TailCall(Unresolved);
    }

}
