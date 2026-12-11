// Sekai.CheerfulCarnival.MultiplayControllerBase<object>
namespace Sekai.CheerfulCarnival;

class MultiplayControllerBase<object>
{
    protected MultiplayControllerBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        TailJumpIndirect(x2);
    }

    public void CancelCore()
    {
        CallIndirect(x9);
        TailCall(Sekai.CheerfulCarnival.MultiplayControllerBase<object>.Destroy);
    }

    public void CancelMatching()
    {
        return;
    }

    public virtual void ClearEventAll()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B6:
        TailCall(Sekai.CheerfulCarnival.MultiplayControllerBase<object>.DestroyObject);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B8:
        if (x21 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        CP.Realtime.Room.DestroyRoom(/* … */);

    B11:
        CP.Realtime.MultiplayCore<object>.DestoryGroup(/* … */);
        CallIndirect(x9);
        UnresolvedCall();
        TailCall(Sekai.CheerfulCarnival.MultiplayControllerBase<object>.DestroyObject);

    B12:
        UnresolvedCall();
    }

    public void DestroyObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        CallIndirect(x9);
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B13:
        CallIndirect(x9);
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B16;
        TailCall(UnityEngine.Object.Destroy);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B8:
        return;

    B16:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    public virtual void Disconnect()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    protected bool HandOverKickedToScreenHook()
    {
        if (x8 == 0) goto B2;
        goto B4;

    B2:
        if (x8 == 0) goto B5;

    B4:
        CallIndirect(x9);
        return Result();

    B5:
        return Result();
    }

    public void InvokeDisconnectError()
    {
        CallIndirect(x9);
        TailJumpIndirect(x2);
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B11;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B7:
        if (x8 == 0) goto B12;
        if (x9 == 0) goto B11;
        // cmp w8, #3
        if (ArmCondition.NE) goto B11;
        CallIndirect(x9);
        TailJumpIndirect(x2);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    protected virtual void OnAuthFinished(bool isSuccess)
    {
        if ((w1 & (1UL << 0)) != 0) goto B3;
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;
    }

    protected virtual void OnDestroy()
    {
        return;
    }

    protected virtual void OnDisconnected()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected virtual void OnErrorDisconnected()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected virtual void OnException(MultiplayCoreConst.ExceptionStatus status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        CP.Realtime.Room.DestroyRoom(/* … */);

    B5:
        CP.Realtime.MultiplayCore<object>.DestoryGroup(/* … */);
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    protected virtual void OnOffline()
    {
        return;
    }

    public UniTask TimeToDisconnect(float disconnectTime, CancellationToken ctx)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public MultiplayCore get_Core()
    {
        return Result();
    }

    public CancellationToken get_Ctx()
    {
        return Result();
    }

    protected bool get_DoMatchingCancel()
    {
        return Result();
    }

    public bool get_InRoom()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B6:
        if (x19 == 0) goto B16;
        if (x8 == 0) goto B15;
        // cmp w8, #3
        if (ArmCondition.NE) goto B15;
        if (x8 == 0) goto B15;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x8 == 0) goto B16;
        if (x9 == 0) goto B16;
        // cmp w9, #0x34
        if (ArmCondition.NE) goto B15;
        // cmp w8, #5
        return Result();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    public bool get_IsJoining()
    {
        if (x0 == 0) goto B3;
        // cmp w8, #5
        if (ArmCondition.NE) goto B4;

    B3:
        return Result();

    B4:
        TailCall(CP.Realtime.Room.get_IsJoining);
    }

    public Action get_OnCatchDisconnected()
    {
        return Result();
    }

    public Action get_OnCatchErrorDisconnected()
    {
        return Result();
    }

    public TRoom get_Room()
    {
        return Result();
    }

    protected void set_Core(MultiplayCore value)
    {
        TailCall(Unresolved);
    }

    protected void set_Ctx(CancellationToken value)
    {
        TailCall(Unresolved);
    }

    protected void set_DoMatchingCancel(bool value)
    {
        return;
    }

    public void set_OnCatchDisconnected(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnCatchErrorDisconnected(Action value)
    {
        TailCall(Unresolved);
    }

    protected void set_Room(TRoom value)
    {
        TailCall(Unresolved);
    }

}
