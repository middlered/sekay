// Sekai.CheerfulCarnival.CheerfulCarnivalPrivateRoomJoiner
namespace Sekai.CheerfulCarnival;

class CheerfulCarnivalPrivateRoomJoiner
{
    public CheerfulCarnivalPrivateRoomJoiner()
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
        TailCall(Unresolved);
    }

    public void Failed()
    {
        return;
    }

    public void Join(int roomNumber, Action OnJoin, Action<ErrorReason> OnFailed, Action<IRoomIdJoinable.ProgressReason> OnProgress, MonoBehaviour parentObject)
    {
        // Generated implementations: 4, 752 bytes total.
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
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B6;
        EventUtility.TryGetCheerfulCarnivalOwnTeamInSession(/* … */);
        if (w0 != 0) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PartyMatchingOrganizer>(/* … */);
        UnresolvedCall();
        EventUtility.TryGetCheerfulCarnivalOwnTeamInSession(/* … */);
        if (w0 == 0) goto B11;

    B7:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PartyMatchingOrganizer.JoinPrivateRoomRequest>(/* … */);
        if (x22 == 0) goto B13;
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        MultiLive.Base.BaseMatchingOrganizer<object, object>.JoinPrivateRoom(/* … */);

    B11:
        MultiLiveMatchingSubWindowDialog.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B13;
        MultiLiveMatchingSubWindowDialog.Setup(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void JoinCustomRoom(PrivateRoomNumberPayload payload, int roomNumber, Action OnJoin, Action<ErrorReason> OnFailed)
    {
        // Generated implementations: 2, 672 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MultiLive.MultiRoomMatchingOrganizer.JoinPrivateRoomRequest>(/* … */);
        if (x23 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        TailJumpIndirect(x4);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void JoinSuccess(Action OnJoin)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B4:
        if (w8 == 0) goto B12;

    B5:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B13;
        goto B16;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B10:
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B12:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B13:
        ScreenManager.PushUIScreen(/* … */);
        if (x19 == 0) goto B15;
        TailJumpIndirect(x2);

    B15:
        return;

    B16:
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

    public void SetCustomRoomJoiner(Action<PrivateRoomNumberPayload, MultiRoomMatchingOrganizer.JoinPrivateRoomRequest> joiner)
    {
        TailCall(Unresolved);
    }

    public void SetOnJoinedToCustomRoom(Action onJoined)
    {
        TailCall(Unresolved);
    }

}
