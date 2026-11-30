// Sekai.VirtualLiveMatchingSubWindowDialog
namespace Sekai;

class VirtualLiveMatchingSubWindowDialog
{
    public VirtualLiveMatchingSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    protected override void CloseProcess()
    {
        if (x0 == 0) goto B2;
        VirtualLive.MatchingOrganizer.CancelMatching(/* … */);
        if (w0 == 0) goto B3;

    B2:
        TailCall(Sekai.SubWindowDialog.CloseProcess);

    B3:
        return;
    }

    public static VirtualLiveMatchingSubWindowDialog Create(Action onClose, DisplayLayerType type = (DisplayLayerType)4)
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
        if (x21 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
    }

    private void OnCreatePrivateRoomError()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B12;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B13;
        LiveTransitioner.Destroy(/* … */);

    B12:
        TailCall(Sekai.VirtualLiveMatchingSubWindowDialog.ShowError);

    B13:
        UnresolvedCall();
    }

    private void OnJoinPrivateRoomError()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B12;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B13;
        LiveTransitioner.Destroy(/* … */);

    B12:
        TailCall(Sekai.VirtualLiveMatchingSubWindowDialog.ShowError);

    B13:
        UnresolvedCall();
    }

    private void OnJoinRoom(Nullable<int> virtualLiveId)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        CallIndirect(x9);
        return;
    }

    private void OnMatchingError()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B12;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B13;
        LiveTransitioner.Destroy(/* … */);

    B12:
        TailCall(Sekai.VirtualLiveMatchingSubWindowDialog.ShowError);

    B13:
        UnresolvedCall();
    }

    public void SetupPrivateRoomCreate(string roomId, int inputRoomNumber, int virtualLiveId, int scheduleId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<VirtualLive.MatchingOrganizer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B4;
        VirtualLive.MatchingOrganizer.CreatePrivateRoom(/* … */);
        TailCall(Sekai.VirtualLiveMatchingSubWindowDialog.SetupViewOnly);

    B4:
        UnresolvedCall();
    }

    public void SetupPrivateRoomJoin(int inputRoomNumber)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<VirtualLive.MatchingOrganizer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B4;
        VirtualLive.MatchingOrganizer.JoinPrivateRoom(/* … */);
        TailCall(Sekai.VirtualLiveMatchingSubWindowDialog.SetupViewOnly);

    B4:
        UnresolvedCall();
    }

    public void SetupPublicMatching(int virtualLiveId, int virtualLiveScheduleId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<VirtualLive.MatchingOrganizer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B4;
        VirtualLive.MatchingOrganizer.StartPublicMaching(/* … */);
        TailCall(Sekai.VirtualLiveMatchingSubWindowDialog.SetupViewOnly);

    B4:
        UnresolvedCall();
    }

    public void SetupViewOnly()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
        UnresolvedCall();
    }

    private void ShowError(string messageKey)
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        return;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B8;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        CallIndirect(x9);
        return;

    B8:
        UnresolvedCall();
    }

    private void ShowLoadingContainer()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
