// Sekai.MultiLive.MultiRoomMatchingOrganizer
namespace Sekai.MultiLive;

class MultiRoomMatchingOrganizer
{
    public MultiRoomMatchingOrganizer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.MultiLive.Base.BaseMatchingOrganizer<object, object>..ctor);
    }

    public void ClearCallbacks()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void CreatePrivateRoom(MultiRoomMatchingOrganizer.CreatePrivateRoomRequest createPrivateRoomRequest)
    {
        // Generated implementations: 4, 1532 bytes total.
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
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PrivateRoomNumberPatchRequest>(/* … */);
        if (x8 == 0) goto B8;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x21 == 0) goto B8;
        if (x8 == 0) goto B8;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PatchPrivateRoomNumberAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B8;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public override void Disconnect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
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

    public void JoinCustomRoom(PrivateRoomNumberPayload response, MultiRoomMatchingOrganizer.JoinPrivateRoomRequest request)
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
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallIndirect(x9);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        goto B7;

    B6:

    B7:
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        _ = System.Threading.CancellationTokenSource.Token;
        UnresolvedCall();
        if (x19 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void JoinPrivateRoom(int roomNumber, Action onJoinComplete, Action<ErrorReason> onMatchingFailed)
    {
        // Generated implementations: 2, 1452 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B7;
        _ = UnityEngine.Application.internetReachability;
        if (w0 == 0) goto B8;

    B12:
        UnresolvedCall();
        CallConstructor<GetPrivateRoomNumberAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B11;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B10;

    B7:
        UnresolvedCall();
        _ = UnityEngine.Application.internetReachability;
        if (w0 != 0) goto B12;

    B8:
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void LeaveRoom()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x20 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B3;
        CP.Realtime.Room.Leave(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    protected override void OnCreatePrivateRoom(IPrivateRoomCreateRequest request)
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
        TailCall(Sekai.MultiLive.MultiRoomMatchingOrganizer.CreatePrivateRoom);
    }

    protected override void OnJoinPrivateRoom(IPrivateRoomJoinRequest request)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        TailCall(Sekai.MultiLive.MultiRoomMatchingOrganizer.JoinPrivateRoom);
    }

    protected override UniTask PublishReserveRoomRequest(IPrivateRoomCreateRequest request, IReserveRoomHandler resultHandler)
    {
        // Async MoveNext: 1548 bytes, 93 blocks, 39 conditional branches.
        // Async call: Sekai.MultiLive.MultiLiveRoomMatchingController.ReserveRoom x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1560 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void SetupMatchingController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        MultiLive.MultiLiveRoomMatchingController.BootInitialize(/* … */);
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void StartMatching(MasterMultiLiveLobby master, Action onCompleteAction, Action<ErrorReason> onFailedAction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B7;
        _ = MasterMultiLiveLobby.MatchingLogicType;
        // cmp w0, #1
        if (ArmCondition.HI) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B7;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x21 == 0) goto B7;
        MultiLive.MultiLiveRoomMatchingController.StartPublicPartyMatching(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        _ = MasterMultiLiveLobby.MatchingLogicType;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.NotImplementedException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

}
