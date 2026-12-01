// Sekai.ApprovalPendingFriendListState
namespace Sekai;

class ApprovalPendingFriendListState
{
    public ApprovalPendingFriendListState(ScreenLayerFriend owner, ApprovalPendingFriendList ui)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void OnCancelReject(int targetDataIndex)
    {
        return;
    }

    private void OnCommunityReport(int dataIndex)
    {
        // Generated implementations: 2, 520 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<ApprovalPendingFriendListState.<>c__DisplayClass12_0>(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CommunityReportUtility.ShowCommunityReportDialog(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnDecideRejectAsync(int dataIndex)
    {
        // Async MoveNext: 1368 bytes, 81 blocks, 26 conditional branches.
        // Async call: Sekai.ApprovalPendingFriendList.Refresh x1
        // Async call: Sekai.ApprovalPendingFriendList.SetEnableAllItems x2
        // Async call: Sekai.ApprovalPendingFriendList.ViewData.get_UserId x1
        // Async call: Sekai.FriendUtility.RejectRequestAsync x1
        // Async call: Sekai.FriendUtility.TryFriendAPIErrorProcessAsync<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ScreenLayerFriend.RefreshTabBadge x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x2
        // Generated implementations: 2, 1380 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnOpenProfileAsync(int dataIndex)
    {
        // Async MoveNext: 456 bytes, 29 blocks, 10 conditional branches.
        // Async call: Sekai.ApprovalPendingFriendList.ViewData.get_UserId x2
        // Async call: Sekai.ScreenLayerFriend.OpenProfileOf x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x2
        // Generated implementations: 2, 468 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnOpenSearchId()
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.FriendUtility.ShowFindPlayerIdDialog);
    }

    private void OnSelectApprovalAsync(int dataIndex)
    {
        // Async MoveNext: 1352 bytes, 79 blocks, 25 conditional branches.
        // Async call: Sekai.ApprovalPendingFriendList.Refresh x1
        // Async call: Sekai.ApprovalPendingFriendList.SetEnableAllItems x2
        // Async call: Sekai.ApprovalPendingFriendList.ViewData.get_UserId x2
        // Async call: Sekai.FriendUtility.ApprovalRequestAsync x1
        // Async call: Sekai.FriendUtility.TryFriendAPIErrorProcessAsync<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ScreenLayerFriend.RefreshTabBadge x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x2
        // Generated implementations: 2, 1364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnSelectReject(int dataIndex)
    {
        // Generated implementations: 2, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<ApprovalPendingFriendListState.<>c__DisplayClass7_0>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.FriendUtility.ShowSelectableDialog);

    B4:
        UnresolvedCall();
    }

    private void Sekai.FSM.IState.OnEnter()
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        FriendUtility.CheckExistUpdateFriendRequestList(/* … */);
        if (w0 != 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B53;

    B4:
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
        UnresolvedCall();
        UnresolvedCall();
        FriendUtility.CheckExistUpdateFriendRequestList(/* … */);
        if (w0 == 0) goto B2;

    B5:
        FriendUtility.MathFriendRequestListLocalAndServer(/* … */);
        if (x0 == 0) goto B53;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B53;
        UnityEngine.GameObject.SetActive(/* … */);
        FriendUtility.GetValidateFriendRequests(/* … */);
        if (x0 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<ApprovalPendingFriendList.ViewData>(/* … */);
        if (x23 == 0) goto B53;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B10;
        goto B14;

    B13:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        if (x20 == 0) goto B53;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        UnresolvedCall();
        if (x20 != 0) goto B21;
        goto B53;

    B20:
        UnresolvedCall();
        if (x20 == 0) goto B53;

    B21:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        UnresolvedCall();
        if (x20 != 0) goto B27;
        goto B53;

    B26:
        UnresolvedCall();
        if (x20 == 0) goto B53;

    B27:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        UnresolvedCall();
        if (x20 != 0) goto B33;
        goto B53;

    B32:
        UnresolvedCall();
        if (x20 == 0) goto B53;

    B33:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        UnresolvedCall();
        if (x8 != 0) goto B39;
        goto B53;

    B38:
        UnresolvedCall();
        if (x8 == 0) goto B53;

    B39:
        if (x8 == 0) goto B53;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B53;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (w8 == 0) goto B45;
        if (x21 == 0) goto B46;

    B43:
        if (x20 != 0) goto B49;
        goto B53;

    B45:
        UnresolvedCall();
        if (x21 != 0) goto B43;

    B46:
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B53;

    B49:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B53;
        ApprovalPendingFriendList.Initialize(/* … */);
        return;

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
    }

    private void Sekai.FSM.IState.OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B33;
        ApprovalPendingFriendList.Finalize(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x20 != 0) goto B10;
        goto B33;

    B9:
        UnresolvedCall();
        if (x20 == 0) goto B33;

    B10:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x20 != 0) goto B16;
        goto B33;

    B15:
        UnresolvedCall();
        if (x20 == 0) goto B33;

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x20 != 0) goto B22;
        goto B33;

    B21:
        UnresolvedCall();
        if (x20 == 0) goto B33;

    B22:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x8 != 0) goto B28;
        goto B33;

    B27:
        UnresolvedCall();
        if (x8 == 0) goto B33;

    B28:
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        TailCall(UnityEngine.GameObject.SetActive);

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
    }

    private void Sekai.FSM.IState.OnUpdate()
    {
        return;
    }

}
