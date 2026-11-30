// Sekai.MultiLive.Base.BaseMatchingOrganizer<object, object>
namespace Sekai.MultiLive.Base;

class BaseMatchingOrganizer<object, object>
{
    protected BaseMatchingOrganizer()
    {
        TailCall(System.Object..ctor);
    }

    protected void CancelCore()
    {
        CallIndirect(x9);
        MultiLive.Base.BaseMatchingOrganizer<object, object>.Destroy(/* … */);
        return;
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
        goto B28;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B17:
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B28;
        // cmp w8, #5
        if (ArmCondition.NE) goto B21;
        return Result();

    B21:
        _ = CP.Realtime.Room.IsJoining;
        if (w0 == 0) goto B26;
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B29;
        // fcmp s0, s2
        if (ArmCondition.PL) goto B27;
        return Result();

    B26:
        if (x0 == 0) goto B29;

    B27:
        CheerfulCarnival.MultiplayControllerBase<object>.CancelMatching(/* … */);

    B28:
        CallIndirect(x9);
        MultiLive.Base.BaseMatchingOrganizer<object, object>.Destroy(/* … */);
        return Result();

    B29:
        UnresolvedCall();
    }

    public void CreatePrivateRoom(IPrivateRoomCreateRequest request)
    {
        TailJumpIndirect(x3);
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B11;
        CheerfulCarnival.MultiplayControllerBase<object>.Destroy(/* … */);
        TailCall(Unresolved);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void GenerateReserveRoom(IPrivateRoomCreateRequest request, Action onCompleteReserve, Action<ErrorReason> onFailedReserve)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallIndirect(x9);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    public void JoinPrivateRoom(IPrivateRoomJoinRequest request)
    {
        TailJumpIndirect(x3);
    }

    protected virtual void OnComplete()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected virtual void OnFailed(ErrorReason errorReason)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (x8 == 0) goto B12;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B3:
        if (w8 == 0) goto B14;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.LogUtility.LogError(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        return;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B14:
        UnresolvedCall();
        goto B4;
    }

    public void OnFailedReserveRoom(ErrorReason errorReason)
    {
        TailJumpIndirect(x3);
    }

    protected virtual void OnJoinErrorCodeReceived(JoinErrorCode errorCode)
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B13;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B3:
        if (w8 == 0) goto B15;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.LogUtility.LogError(/* … */);
        CallIndirect(x9);
        // cmp w20, #1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B11;
        CallIndirect(x9);

    B11:
        return;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B15:
        UnresolvedCall();
        goto B4;
    }

    public void OnSuccessReserveRoom(string roomId, LiveRuleType liveRuleType)
    {
        // Generated implementations: 2, 316 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallIndirect(x9);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        CallConstructor<PostPrivateLiveRoomNumberAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B4;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    protected virtual void Setup()
    {
        CallIndirect(x9);
        return;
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

    public T get_MatchingController()
    {
        return Result();
    }

    public Status get_MatchingStatus()
    {
        return Result();
    }

    protected string get_ReservedRoomId()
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

    protected void set_MatchingController(T value)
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

}
