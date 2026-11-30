// Sekai.Mysekai.Multi.MysekaiMultiplayRoomController
namespace Sekai.Mysekai.Multi;

class MysekaiMultiplayRoomController
{
    public MysekaiMultiplayRoomController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    private void CancelRepeatMysekaiOwnerJoinCheck()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        TailCall(Unresolved);
    }

    private void CreateRoom(bool isOffline)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B8;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CallConstructor<CP.Realtime.Room>(/* … */);
        Mysekai.Multi.MysekaiMultiplayRoomController.GetMysekaiOwnerId(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.OnlineMysekaiRoom>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        CP.Realtime.MultiplayCore<object>.TakeOverRoomModule(/* … */);
        if (x8 == 0) goto B11;
        return;

    B11:
        UnresolvedCall();
    }

    public UniTaskVoid DestroySpawnedNPC(CancellationToken token)
    {
        // Async MoveNext: 1408 bytes, 79 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.DestroySpawnedNpcImmediately x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 3, 1448 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void DestroySpawnedNpcImmediately()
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
        if (x0 == 0) goto B49;
        if (x0 == 0) goto B49;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #6
        if (ArmCondition.NE) goto B15;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B49;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B15;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B49;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B49;
        if (x8 == 0) goto B15;
        CallIndirect(x9);

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x21 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B51;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B22;
        goto B49;

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x22 != 0) goto B28;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B49;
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
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x20 == 0) goto B49;
        UnresolvedCall();
        if (x0 == 0) goto B50;
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B46;
        goto B49;

    B45:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;

    B46:
        Mysekai.AvatarDataStore.DisposeNPCAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        Mysekai.ObjectCollisionManager.ForceUpdate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.ActionButtonEventData>(/* … */);
        if (x19 == 0) goto B49;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
    }

    public void Disconnect(Action onLeave)
    {
        Mysekai.Multi.MysekaiMultiplayRoomController.StopRejoin(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B12;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B9:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x19 == 0) goto B12;
        TailJumpIndirect(x2);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void DisconnectAndShowsErrorDialog()
    {
        Mysekai.Multi.MysekaiMultiplayRoomController.StopRejoin(/* … */);
        Mysekai.Multi.MysekaiMultiplayRoomController.Disconnect(/* … */);
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.OpenErrorDialog);
    }

    private void ExecuteRoomMigration()
    {
        // Generated implementations: 2, 440 bytes total.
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
        if (x0 == 0) goto B13;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B13;
        if (w8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiRoomMigrateRequest>(/* … */);
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        System.Int64.Parse(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UserInformationModel.UserId;
        UnresolvedCall();
        CallConstructor<Api.PostUserMysekaiRoomMigrateApi>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private string GetMysekaiOwnerId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B4:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsVisiting(/* … */);
        if (w0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        Mysekai.MysekaiMultiplayController.GetMysekaiHousingCompetitionSubmitData(/* … */);
        if (x0 == 0) goto B27;

    B8:
        goto B21;

    B9:
        if (w8 == 0) goto B14;
        Mysekai.MysekaiMultiplayController.IsExhibitionMode(/* … */);
        if (w0 == 0) goto B15;
        goto B26;

    B12:
        if (x8 == 0) goto B27;
        return Result();

    B14:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsExhibitionMode(/* … */);
        if (w0 != 0) goto B26;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w19 == 0) goto B22;
        if (x0 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = UserInformationModel.UserId;

    B21:
        System.Int64.ToString(/* … */);
        return Result();

    B22:
        if (x0 == 0) goto B27;
        if (w8 == 0) goto B26;
        if (x8 == 0) goto B27;
        goto B8;

    B26:
        return Result();

    B27:
        UnresolvedCall();
    }

    public static bool IsOwner()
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
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B28;

    B12:
        if (x8 == 0) goto B45;
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B47;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B48;

    B16:
        if (w8 == 0) goto B49;

    B17:
        goto B25;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B19:
        if (w8 == 0) goto B8;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:

    B25:
        CP.LogUtility.LogError(/* … */);

    B26:
        return Result();

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;

    B28:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x19 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B53;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        if (x8 == 0) goto B52;
        System.Int64.ToString(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x21 == 0) goto B52;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B51;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B46:
        if (w8 == 0) goto B15;

    B47:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B48:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B49:
        UnresolvedCall();
        goto B17;

    B50:

    B51:
        CallIndirect(x8);
        System.String.op_Equality(/* … */);
        return Result();

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
    }

    public UniTask JoinMysekai()
    {
        // Async MoveNext: 1256 bytes, 75 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.OpenErrorDialog x1
        // Async call: Sekai.Mysekai.MysekaiUtility.JoinSelectMysekai x1
        // Async call: Sekai.UserInformationModel.get_UserId x1
        // Async call: System.Action..ctor x1
        // Async call: UnityEngine.Application.get_internetReachability x1
        // Generated implementations: 2, 1268 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if ((w1 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B10;

    B5:
        _ = UnityEngine.Time.realtimeSinceStartup;
        goto B13;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B8:
        if (x0 == 0) goto B14;
        CallIndirect(x9);

    B10:
        if (x8 == 0) goto B14;
        // cmp w9, #1
        if (ArmCondition.LT) goto B13;
        TailCall(Unresolved);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void OnConnectFailed()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        UnresolvedCall();
        Mysekai.Multi.MysekaiMultiplayRoomController.StopRejoin(/* … */);
        Mysekai.Multi.MysekaiMultiplayRoomController.Disconnect(/* … */);
        Mysekai.Multi.MysekaiMultiplayRoomController.OpenErrorDialog(/* … */);
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.ShowLoading);
    }

    private void OnConnected()
    {
        if (w8 == 0) goto B4;
        // cmp w8, #2
        if (ArmCondition.NE) goto B8;

    B2:
        if (x0 == 0) goto B9;
        TailJumpIndirect(x2);

    B4:
        if (x0 == 0) goto B7;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B7;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B7:
        UnresolvedCall();
        Mysekai.Multi.MysekaiMultiplayRoomController.ShowLoading(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B2;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B5:
        UnresolvedCall();
        TailCall(CP.SingletonMonoBehaviour<object>.OnDestroy);
    }

    private void OnDisconnected()
    {
        if (w8 == 0) goto B5;
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B4:
        TailCall(Unresolved);

    B5:
        Mysekai.Multi.MysekaiMultiplayRoomController.ShowLoading(/* … */);
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.StartRejoin);
    }

    private void OnErrorDisconnected()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        Mysekai.Multi.MysekaiMultiplayRoomController.ShowLoading(/* … */);
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.StartRejoin);
    }

    private void OnErrorForceTermination()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #5
        // ccmp w8, #0, #4, ne
        if (ArmCondition.NE) goto B25;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (w8 == 0) goto B27;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (x21 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B55;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B43;

    B16:
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x20 == 0) goto B54;
        // cmp w21, w8
        if (ArmCondition.HS) goto B53;
        if (x9 == 0) goto B54;
        // cmp w11, #1
        if (ArmCondition.LT) goto B24;

    B21:
        // cmp w10, w15, sxtb
        if (ArmCondition.LS) goto B53;
        // cmp w14, w10
        if (ArmCondition.HS) goto B53;
        if (ArmCondition.NE) goto B21;

    B24:
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B31;

    B25:
        return;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B28:
        if (x0 == 0) goto B54;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B31:
        if (x8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B33:
        if (w8 == 0) goto B51;

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CP.LogUtility.LogError(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B44;
        if (w8 == 0) goto B45;

    B40:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        goto B48;

    B42:

    B43:
        CallIndirect(x8);
        Mysekai.Multi.MysekaiMultiplayRoomController.CreateRoom(/* … */);
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.ShowLoading);

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B40;

    B45:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;

    B46:
        if (x0 == 0) goto B54;
        CallIndirect(x9);

    B48:
        Mysekai.Multi.MysekaiMultiplayRoomController.ShowLoading(/* … */);
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.StartRejoin);

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
    }

    private void OnException(MultiplayCoreConst.ExceptionStatus status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B7;
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B6:
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B11;
        CP.Realtime.MultiplayCore<object>.ForceShutdown(/* … */);
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        Mysekai.Multi.MysekaiMultiplayRoomController.ShowLoading(/* … */);
        Mysekai.Multi.MysekaiMultiplayRoomController.StartRejoin(/* … */);
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.ShowLoading);

    B11:
        UnresolvedCall();
    }

    private void OnOffline()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        UnresolvedCall();
        if (x0 == 0) goto B11;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B11;
        if (w8 == 0) goto B9;
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B9;
        if (w8 == 0) goto B10;

    B9:
        return;

    B10:
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.ExecuteRoomMigration);

    B11:
        UnresolvedCall();
    }

    private void OnRejoinRoom()
    {
        Mysekai.Multi.MysekaiMultiplayRoomController.ShowLoading(/* … */);
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnRejoinRoomFailed()
    {
        Mysekai.Multi.MysekaiMultiplayRoomController.ShowLoading(/* … */);
        return;
    }

    public void OpenErrorDialog()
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
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B6;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private UniTask Rejoin()
    {
        // Async MoveNext: 5220 bytes, 329 blocks, 124 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.get_InRoom x1
        // Async call: CP.Realtime.Room.RoomIdIsValid x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MasterDataManager.GetMasterConfigToInt x1
        // Async call: Sekai.MultiplayCore.Connect x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.CreateRoom x2
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.Disconnect x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.OpenErrorDialog x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.ShowLoading x2
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.StopRejoin x4
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_CurrentState x1
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Keys x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.All<__Il2CppFullySharedGenericType> x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x4
        // Async call: System.TimeSpan.FromSeconds x3
        // Generated implementations: 6, 5408 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask RepeatMysekaiOwnerJoinCheckWithInterval()
    {
        // Async MoveNext: 1384 bytes, 71 blocks, 23 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.ClientConfig.Mysekai.get_GuestLeaveTimer x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 3, 1528 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetCoreCallback()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public void SetSyncPlayerEnabled(bool enabled)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B35;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (w19 == 0) goto B22;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        Mysekai.MysekaiMultiplayPlayerController.SyncOtherPlayerFixtureTimelineOccured(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        Mysekai.MysekaiMultiplayPlayerController.SyncMysekaiPhotoModeTripod(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B36;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 != 0) goto B24;
        goto B34;

    B21:
        CallIndirect(x8);
        if (w19 != 0) goto B12;

    B22:
        return;

    B23:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B34;

    B24:
        if (x19 == 0) goto B34;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B34;
        if (x19 == 0) goto B34;
        TailCall(Sekai.Mysekai.MysekaiMultiplayPlayerController.ShowOtherPlayers);

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

    public void Setup(bool isOffline = false)
    {
        if (x8 == 0) goto B4;
        // cmp w9, #1
        if (ArmCondition.LT) goto B3;
        UnresolvedCall();

    B3:
        Mysekai.Multi.MysekaiMultiplayRoomController.SetCoreCallback(/* … */);
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.CreateRoom);

    B4:
        UnresolvedCall();
    }

    private void SetupForceTermination()
    {
        if (x8 == 0) goto B4;
        // cmp w9, #1
        if (ArmCondition.LT) goto B3;
        TailCall(Unresolved);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void ShowLoading(bool showsLoading)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.EnableGestureLayer(/* … */);
        Mysekai.MysekaiUtility.EnableJoyStick(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B10;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.DisableTapScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        TailCall(Sekai.ScreenManager.ShowNetworkIndicatorScreen);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.EnableTapScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        TailCall(Sekai.ScreenManager.ReleaseNetworkIndicatorScreen);

    B15:
        UnresolvedCall();
    }

    private void StartRejoin()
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
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B10:
        if (w8 != 0) goto B3;
        Mysekai.Multi.MysekaiMultiplayRoomController.StopRejoin(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void StopRejoin()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B12;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B10:
        if (x0 == 0) goto B12;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B12:
        return;
    }

    private bool TryDisconnectCore()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        return Result();

    B8:
        UnresolvedCall();
    }

    public MultiplayCore get_Core()
    {
        return Result();
    }

    public static bool get_Exsits()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public Action get_OnError()
    {
        return Result();
    }

    public Action get_OnRejoinCompleted()
    {
        return Result();
    }

    public IMysekaiRoom get_Room()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public void set_OnError(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnRejoinCompleted(Action value)
    {
        TailCall(Unresolved);
    }

}
