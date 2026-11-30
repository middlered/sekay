// Sekai.FriendInviteNoticeMonitor
namespace Sekai;

class FriendInviteNoticeMonitor
{
    public FriendInviteNoticeMonitor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private bool CheckRequestEnable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.IsActiveScreen(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private bool CheckTimerEnable()
    {
        // cmp w8, #0
        return Result();
    }

    private float GetPollingSec()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterConfigToFloat);

    B4:
        UnresolvedCall();
    }

    private void OnReceiveInvitationList(APICore<EmptyRequest, GetUserInvitationResponse> core)
    {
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B58;
        if (x8 == 0) goto B58;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B58;
        if (x0 == 0) goto B58;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B53;
        System.Int64.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x0 == 0) goto B54;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x20 == 0) goto B55;
        UnresolvedCall();
        if (x0 == 0) goto B56;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B8;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        if (x20 == 0) goto B58;
        // cmp w8, #0
        if (ArmCondition.LE) goto B48;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B58;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B29;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B30;
        goto B45;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B45;

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B58;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B58;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B44;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B45;

    B36:
        if (x8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B38:
        if (w8 == 0) goto B51;

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        CP.LogUtility.LogError(/* … */);
        goto B48;

    B44:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B36;

    B45:
        if (x21 == 0) goto B58;
        ScreenLayerInsertNoti.AddFriendInviteData(/* … */);
        if (x8 == 0) goto B48;
        CallIndirect(x9);

    B48:
        return;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B53:
        UnresolvedCall();
        goto B57;

    B54:
        UnresolvedCall();
        goto B57;

    B55:
        UnresolvedCall();
        goto B57;

    B56:
        UnresolvedCall();

    B57:

    B58:
        UnresolvedCall();
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Pause()
    {
        return;
    }

    private UniTask PollingInviteRequestAsync()
    {
        // Async MoveNext: 2128 bytes, 147 blocks, 63 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x2
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.FriendUtility.GetValidateFriendCount x1
        // Async call: Sekai.InvitationUtility.RequestList x1
        // Async call: Sekai.MasterDataManager.GetMasterConfigToFloat x1
        // Async call: Sekai.ScreenManager.IsActiveScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 2140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void RequestCurrentInvite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.InvitationUtility.RequestList);
    }

    public void Resume()
    {
        return;
    }

    public void Run()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

    public void Stop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask StopAsync()
    {
        // Async MoveNext: 1124 bytes, 69 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Generated implementations: 3, 1432 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_IsRequestCompletedOnce()
    {
        // cmp w8, #0
        return Result();
    }

    public Action get_OnCatchInvite()
    {
        return Result();
    }

    public Action get_OnFirstReuestFinished()
    {
        return Result();
    }

    public void set_OnCatchInvite(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnFirstReuestFinished(Action value)
    {
        TailCall(Unresolved);
    }

}
