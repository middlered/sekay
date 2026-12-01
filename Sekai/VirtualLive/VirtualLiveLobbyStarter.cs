// Sekai.VirtualLive.VirtualLiveLobbyStarter
namespace Sekai.VirtualLive;

class VirtualLiveLobbyStarter
{
    public VirtualLiveLobbyStarter()
    {
        TailCall(System.Object..ctor);
    }

    private UniTask CreateData(GameObject commandObj, VirtualLiveSelectData.Setting setting, VirtualLiveLobbyStarter.RoomType roomType, VirtualLiveAssetLoader bootedVLAssetLoader)
    {
        // Async MoveNext: 1964 bytes, 109 blocks, 41 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.VirtualLiveUtility.GetNewestSchedule x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 2, 1976 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Execute(GameObject commandObj, int virtualLiveId, VirtualLiveLobbyStarter.RoomType roomType, VirtualLiveAssetLoader bootedVLAssetLoader)
    {
        // Async MoveNext: 1648 bytes, 89 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.MasterDataManager.GetMasterVirtualLive x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.VirtualLive.VirtualLiveLobbyStarter.CreateData x1
        // Async call: Sekai.VirtualLive.VirtualLiveLobbyStarter.PreDownload x1
        // Async call: Sekai.VirtualLiveUtility.GetNewestSchedule x1
        // Async call: System.Action..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1784 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void ExecuteInviteJoin(GameObject commandObj, int virtualLiveId, int virtualLiveScheduleId, int virtualLiveBeginnerScheduleId, int privateRoomNumber, Action onJoinSuccess, Action<VirtualLiveLobbyStarter.ErrorReason> onJoinFailed)
    {
        // Async MoveNext: 1828 bytes, 100 blocks, 34 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.MasterDataManager.GetMasterVirtualLive x1
        // Async call: Sekai.MasterDataManager.GetMasterVirtualLiveBeginnerSchedule x1
        // Async call: Sekai.MasterDataManager.GetMasterVirtualLiveSchedule x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.VirtualLive.VirtualLiveLobbyStarter.CreateData x1
        // Async call: Sekai.VirtualLive.VirtualLiveLobbyStarter.PreDownload x1
        // Async call: System.Action..ctor x3
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 2024 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void InviteJoin(Action onJoinSuccess, Action<VirtualLiveLobbyStarter.ErrorReason> onJoinFailed)
    {
        // Generated implementations: 4, 988 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.VirtualLiveUtility.ShowTutorialStoryFromSelect);

    B6:
        UnresolvedCall();
    }

    private void OnFinishTutorial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        VirtualLiveMatchingSubWindowDialog.Create(/* … */);
        if (x8 == 0) goto B9;
        if (x8 != 0) goto B11;
        if (x8 == 0) goto B9;

    B11:
        if (x0 == 0) goto B9;
        VirtualLiveMatchingSubWindowDialog.SetupPublicMatching(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        TailJumpIndirect(x2);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnInterruption()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.VirtualLiveUtility.InterruptionLoading);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.VirtualLiveUtility.InterruptionLoading);
    }

    private void OnJoinRoom(Nullable<int> virtualLiveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.VirtualLiveUtility.TransitionLobby);
    }

    private void PreDownload(Action onFinish, Action onError, bool isCheck = true, DisplayLayerType downloadDialoglayerType = (DisplayLayerType)4, Action onDownloadCancel)
    {
        // Generated implementations: 3, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B5;
        VirtualLive.VirtualLiveAssetLoader.Download(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B5:
        UnresolvedCall();
    }

    private void ShowMatchingMenu(VirtualLiveLobbyStarter.RoomType roomType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B10;
        // cmp w20, #2
        if (ArmCondition.NE) goto B15;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B18;
        TailCall(Sekai.ScreenLayerPrivateRoomJoin.Setup);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B18;
        TailCall(Sekai.VirtualLivePrivateRoomCreateDialog.Setup);

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(Sekai.VirtualLiveUtility.ShowTutorialStory);

    B18:
        UnresolvedCall();
    }

}
