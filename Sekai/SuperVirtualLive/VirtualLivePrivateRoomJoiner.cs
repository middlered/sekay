// Sekai.SuperVirtualLive.VirtualLivePrivateRoomJoiner
namespace Sekai.SuperVirtualLive;

class VirtualLivePrivateRoomJoiner
{
    public VirtualLivePrivateRoomJoiner()
    {
        TailCall(System.Object..ctor);
    }

    public void Cancel()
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

    private void DestroySVLControllers()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;

    B6:
        _ = SuperVirtualLive.LobbyMultiplayController.Instance;
        if (w8 == 0) goto B31;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;

    B8:
        if (w8 == 0) goto B35;

    B9:
        if (w8 == 0) goto B36;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B37;

    B11:
        _ = StreamingLive.LobbyMultiplayController.Instance;
        if (w8 == 0) goto B44;

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B45;

    B13:
        if (w8 == 0) goto B48;

    B14:
        if (w8 == 0) goto B49;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B50;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x0 == 0) goto B51;
        TailJumpIndirect(x3);

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B51;
        SuperVirtualLive.MatchingController.Disconnect(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B51;
        SuperVirtualLive.MatchingController.Destroy(/* … */);
        _ = SuperVirtualLive.LobbyMultiplayController.Instance;
        if (w8 != 0) goto B7;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B32:
        _ = SuperVirtualLive.LobbyMultiplayController.Instance;
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        _ = SuperVirtualLive.LobbyMultiplayController.Instance;
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        if (w8 != 0) goto B9;

    B35:
        UnresolvedCall();
        goto B9;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        _ = StreamingLive.LobbyMultiplayController.Instance;
        if (w8 != 0) goto B12;

    B44:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B45:
        _ = StreamingLive.LobbyMultiplayController.Instance;
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        _ = StreamingLive.LobbyMultiplayController.Instance;
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        if (w8 != 0) goto B14;

    B48:
        UnresolvedCall();
        goto B14;

    B49:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B50:
        return;

    B51:
        UnresolvedCall();
    }

    public void Dispose()
    {
        return;
    }

    public void Failed()
    {
        return;
    }

    public void Join(int roomNumber, Action OnJoin, Action<ErrorReason> OnFailed, Action<IRoomIdJoinable.ProgressReason> OnProgress, MonoBehaviour parentObject)
    {
        // Generated implementations: 2, 400 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.VirtualLivePrivateRoomJoiner.<>c__DisplayClass1_0>(/* … */);
        if (x23 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B7;
        VirtualLiveUtility.ShowTutorialStoryFromSelect(/* … */);
        if (w0 != 0) goto B8;
        goto B10;

    B7:
        UnresolvedCall();
        VirtualLiveUtility.ShowTutorialStoryFromSelect(/* … */);
        if (w0 == 0) goto B10;

    B8:
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private UniTaskVoid JoinSuccess(Nullable<int> virtualLiveId)
    {
        // Async MoveNext: 1932 bytes, 101 blocks, 39 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MasterDataManager.GetMasterVirtualLive x1
        // Async call: Sekai.VirtualLive.VirtualLiveAssetLoader..ctor x1
        // Async call: Sekai.VirtualLive.VirtualLiveAssetLoader.Download x1
        // Async call: Sekai.VirtualLive.VirtualLiveAssetLoader.SetupBootData x1
        // Async call: Sekai.VirtualLiveUtility.TransitionLobby x1
        // Async call: System.Action..ctor x4
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>.get_Value x1
        // Generated implementations: 5, 2540 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

}
