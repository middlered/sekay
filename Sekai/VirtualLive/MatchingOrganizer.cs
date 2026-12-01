// Sekai.VirtualLive.MatchingOrganizer
namespace Sekai.VirtualLive;

class MatchingOrganizer
{
    public MatchingOrganizer()
    {
        TailCall(System.Object..ctor);
    }

    protected void CancelCore()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B9;
        SuperVirtualLive.MatchingController.Disconnect(/* … */);

    B8:
        VirtualLive.MatchingOrganizer.Destroy(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public bool CancelMatching()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = System.Threading.CancellationTokenSource.Token;
        if (w8 == 0) goto B8;
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B12;

    B6:
        // cmp w8, #4
        if (ArmCondition.NE) goto B13;
        return Result();

    B8:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B9:
        if (x0 == 0) goto B29;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B29;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B12:
        return Result();

    B13:
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        goto B21;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B17:
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B21;
        // cmp w8, #5
        if (ArmCondition.NE) goto B22;
        return Result();

    B21:
        VirtualLive.MatchingOrganizer.Destroy(/* … */);
        return Result();

    B22:
        _ = CP.Realtime.Room.IsJoining;
        if (w0 == 0) goto B27;
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B29;
        // fcmp s0, s2
        if (ArmCondition.PL) goto B28;
        return Result();

    B27:
        if (x0 == 0) goto B29;

    B28:
        SuperVirtualLive.MatchingController.CancelMatching(/* … */);
        VirtualLive.MatchingOrganizer.CancelCore(/* … */);
        return Result();

    B29:
        UnresolvedCall();
    }

    public void CreatePrivateRoom(string roomId, int inputRoomNumber, int virtualLiveId, int scheduleId, Action<Nullable<int>> onJoinComplete, Action onMatchingFailed)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B5;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x24 == 0) goto B5;
        SuperVirtualLive.MatchingController.ConnectPrivateRoom(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B5:
        UnresolvedCall();
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        _ = SuperVirtualLive.MatchingController.Exsits;
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B10;
        SuperVirtualLive.MatchingController.Destroy(/* … */);
        TailCall(Unresolved);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Disconnect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.SuperVirtualLive.MatchingController.Disconnect);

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

    public void GenerateReserveRoom(string roomId, int virtualLiveId, int scheduleId, Action<Nullable<int>> onCompleteReserve, Action onFailedReserve)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B4:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B7;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x23 == 0) goto B7;
        SuperVirtualLive.MatchingController.ReserveRoom(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void JoinPrivateRoom(int inputRoomNumber, Action<Nullable<int>> onJoinComplete, Action onMatchingFailed, MatchingOrganizer.Mode mode = (MatchingOrganizer.Mode)0)
    {
        // Generated implementations: 1, 528 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<VirtualLive.MatchingOrganizer.<>c__DisplayClass34_0>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<GetPrivateRoomNumberAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B5;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    protected virtual void OnComplete(int liveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallIndirect(x8);

    B4:
        return;
    }

    protected virtual void OnFailed()
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (x8 == 0) goto B14;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B3:
        if (w8 == 0) goto B16;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.LogUtility.LogError(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;

    B11:
        if (x8 == 0) goto B21;

    B12:
        TailJumpIndirect(x2);

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B16:
        UnresolvedCall();
        goto B4;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B19:
        if (x0 == 0) goto B22;
        SuperVirtualLive.MatchingController.Disconnect(/* … */);
        if (x8 != 0) goto B12;

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    public void OnFailedReserveRoom()
    {
        TailJumpIndirect(x2);
    }

    public void OnSuccessReserveRoom(string roomId)
    {
        // Generated implementations: 2, 284 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B16;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B8:
        if (x0 == 0) goto B12;
        SuperVirtualLive.MatchingController.Disconnect(/* … */);

    B16:
        VirtualLive.MatchingOrganizer.Destroy(/* … */);
        UnresolvedCall();
        CallConstructor<PostPrivateLiveRoomNumberAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B12;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    protected virtual void Setup()
    {
        SuperVirtualLive.MatchingController.GetOrCreateInstance(/* … */);
        UnresolvedCall();
        return;
    }

    public UniTask StartComeback(Action<Nullable<int>> onJoinComplete, Action onMatchingFailed)
    {
        // Async MoveNext: 1132 bytes, 63 blocks, 25 conditional branches.
        // Async call: Sekai.SuperVirtualLive.MatchingController.StartComeback x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1144 bytes total.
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

    public void StartPublicMaching(int virtualLiveId, int virtualLiveScheduleId, Action<Nullable<int>> onJoinComplete, Action onMatchingFailed, MatchingOrganizer.Mode mode = (MatchingOrganizer.Mode)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B5;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x22 == 0) goto B5;
        TailCall(Sekai.SuperVirtualLive.MatchingController.StartPublicMaching);

    B5:
        UnresolvedCall();
    }

    public ErrorReason get_ErrorReason()
    {
        return Result();
    }

    public int get_GeneratedRoomNumber()
    {
        return Result();
    }

    public bool get_IsJoining()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #4
        if (ArmCondition.NE) goto B4;

    B3:
        return Result();

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B8:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B6;
        // cmp w8, #5
        if (ArmCondition.EQ) goto B3;
        TailCall(CP.Realtime.Room.get_IsJoining);

    B12:
        UnresolvedCall();
    }

    public MatchingController get_MatchingController()
    {
        return Result();
    }

    public Status get_MatchingStatus()
    {
        return Result();
    }

    public string get_ReservedRoomId()
    {
        return Result();
    }

    public MatchingOrganizer.Mode get_VirtualLiveMode()
    {
        return Result();
    }

    protected void set_ErrorReason(ErrorReason value)
    {
        return;
    }

    protected void set_GeneratedRoomNumber(int value)
    {
        return;
    }

    protected void set_MatchingController(MatchingController value)
    {
        TailCall(Unresolved);
    }

    protected void set_MatchingStatus(Status value)
    {
        return;
    }

    protected void set_ReservedRoomId(string value)
    {
        TailCall(Unresolved);
    }

    private void set_VirtualLiveMode(MatchingOrganizer.Mode value)
    {
        return;
    }

}
