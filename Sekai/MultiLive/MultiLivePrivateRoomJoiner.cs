// Sekai.MultiLive.MultiLivePrivateRoomJoiner
namespace Sekai.MultiLive;

class MultiLivePrivateRoomJoiner
{
    public MultiLivePrivateRoomJoiner()
    {
        TailCall(System.Object..ctor);
    }

    public void Cancel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.MultiLive.Base.BaseMatchingOrganizer<object, object>.CancelMatching);

    B4:
        UnresolvedCall();
    }

    private void CloseConnectingDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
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

    public void Dispose()
    {
        if (x19 == 0) goto B5;
        UnresolvedCall();
        TailCall(Unresolved);

    B5:
        return;
    }

    public void Failed()
    {
        return;
    }

    public void Join(int roomNumber, Action OnJoin, Action<ErrorReason> OnFailed, Action<IRoomIdJoinable.ProgressReason> OnProgress, MonoBehaviour parentObject)
    {
        // Generated implementations: 3, 712 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B15;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        CallConstructor<MultiLive.Base.BaseMatchingOrganizer<object, object>>(/* … */);
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        MultiLive.Base.BaseMatchingOrganizer<object, object>.JoinPrivateRoom(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        ConnectingSubWindowDialog.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B11;
        TailCall(Sekai.ConnectingSubWindowDialog.Setup);

    B11:
        UnresolvedCall();
    }

    private void JoinSuccess(Action OnJoin)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B10;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B8:
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (w8 == 0) goto B18;
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 == 0) goto B19;

    B14:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        CheerfulCarnival.MultiplayControllerBase<object>.CancelCore(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 != 0) goto B14;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.PushUIScreen(/* … */);
        if (x19 == 0) goto B17;
        CallIndirect(x8);
        return;

    B24:
        UnresolvedCall();
    }

    private void OnCancelConnectDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.MultiLive.Base.BaseMatchingOrganizer<object, object>.CancelMatching);

    B4:
        UnresolvedCall();
    }

}
