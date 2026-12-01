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
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        if ((w8 & (1UL << 0)) == 0) goto B66;
        if (w8 == 0) goto B23;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B67;

    B54:
        _ = SuperVirtualLive.LobbyMultiplayController.Instance;
        if (w9 == 0) goto B70;

    B55:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;

    B56:
        if ((w8 & (1UL << 0)) == 0) goto B72;

    B57:
        if (w9 == 0) goto B73;

    B58:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B74;

    B59:
        _ = StreamingLive.LobbyMultiplayController.Instance;
        if (w9 == 0) goto B77;

    B60:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B45;

    B61:
        if ((w8 & (1UL << 0)) == 0) goto B79;

    B62:
        if (w9 == 0) goto B80;

    B63:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B50;

    B64:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x0 == 0) goto B51;
        TailJumpIndirect(x3);

    B66:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B54;

    B67:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B51;
        SuperVirtualLive.MatchingController.Disconnect(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B51;
        SuperVirtualLive.MatchingController.Destroy(/* … */);
        _ = SuperVirtualLive.LobbyMultiplayController.Instance;
        if (w9 != 0) goto B55;

    B70:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B56;

    B32:
        _ = SuperVirtualLive.LobbyMultiplayController.Instance;
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        _ = SuperVirtualLive.LobbyMultiplayController.Instance;
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B57;

    B72:
        UnresolvedCall();
        if (w9 != 0) goto B58;

    B73:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B59;

    B74:
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        _ = StreamingLive.LobbyMultiplayController.Instance;
        if (w9 != 0) goto B60;

    B77:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B61;

    B45:
        _ = StreamingLive.LobbyMultiplayController.Instance;
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        _ = StreamingLive.LobbyMultiplayController.Instance;
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B62;

    B79:
        UnresolvedCall();
        if (w9 != 0) goto B63;

    B80:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B64;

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
        // Generated implementations: 2, 524 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        // Async MoveNext: 1892 bytes, 98 blocks, 36 conditional branches.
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
        // Generated implementations: 5, 2500 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

}
