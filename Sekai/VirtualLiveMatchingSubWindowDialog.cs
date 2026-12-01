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
        if (x8 == 0) goto B10;
        VirtualLive.MatchingOrganizer.CancelMatching(/* … */);
        if (w8 == 0) goto B11;

    B10:
        TailCall(Sekai.SubWindowDialog.CloseProcess);

    B11:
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
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B7;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B12;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B10;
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
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B7;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B12;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B10;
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
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        CallIndirect(x9);
        return;
    }

    private void OnMatchingError()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B7;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B12;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B10;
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
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B5;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        CallIndirect(x9);

    B3:
        return;

    B5:
        UnresolvedCall();
    }

    private void ShowLoadingContainer()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

}
