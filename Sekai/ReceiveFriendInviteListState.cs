// Sekai.ReceiveFriendInviteListState
namespace Sekai;

class ReceiveFriendInviteListState
{
    public ReceiveFriendInviteListState(ScreenLayerFriend owner, ReceiveFriendInviteList ui)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void FinishNotice(string invitanionId, bool isApprove)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x21 == 0) goto B12;
        TailCall(Sekai.ScreenLayerInsertNoti.FakeFinishFriendInvite);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnApprove(int dataIndex)
    {
        // Generated implementations: 2, 400 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<ReceiveFriendInviteListState.<>c__DisplayClass9_0>(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        InvitationUtility.Delete(/* … */);
        UnresolvedCall();
        CallConstructor<InvitationJoinOrganizer>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B14;
        InvitationJoinOrganizer.Join(/* … */);
        if (x8 == 0) goto B14;
        ReceiveFriendInviteListState.FinishNotice(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void OnChangeSortDirection(SortOrderBy directionType)
    {
        // Generated implementations: 2, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B6;
        if (w8 == 0) goto B9;
        if (x21 != 0) goto B15;
        goto B10;

    B6:
        if (w8 == 0) goto B14;
        if (x21 != 0) goto B15;
        goto B18;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B15;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B16;
        goto B21;

    B14:
        UnresolvedCall();
        if (x21 == 0) goto B18;

    B15:
        if (x20 == 0) goto B21;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (x0 == 0) goto B21;
        TailCall(Sekai.ReceiveFriendInviteList.Refresh);

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B16;

    B21:
        UnresolvedCall();
    }

    private void OnFinishInviteRefreshAPI(APICore<EmptyRequest, GetUserInvitationResponse> core)
    {
        if (x1 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B5;
        ReceiveFriendInviteListState.RefreshInvitationList(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.ReceiveFriendInviteList.Initialize);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnRefreshList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.InvitationUtility.RequestList);
    }

    private void OnReject(int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        InvitationUtility.Delete(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        ReceiveFriendInviteListState.FinishNotice(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x0 == 0) goto B16;
        ReceiveFriendInviteList.Refresh(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void RefreshInvitationList()
    {
        // Generated implementations: 1, 24 bytes total.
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
        InvitationUtility.GetReceivedList(/* … */);
        if (x0 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<ReceiveFriendInviteViewData>(/* … */);
        if (x23 == 0) goto B15;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B17;

    B7:
        if (w8 == 0) goto B14;

    B8:
        if (x21 != 0) goto B12;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B13:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B14:
        UnresolvedCall();
        goto B8;

    B15:
        UnresolvedCall();
    }

    private void Sekai.FSM.IState.OnEnter()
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

    B2:
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        ReceiveFriendInviteListState.RefreshInvitationList(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B7;
        // cmp x9, x1
        if (ArmCondition.NE) goto B30;

    B7:
        UnresolvedCall();
        if (x20 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x20 != 0) goto B13;
        goto B28;

    B12:
        UnresolvedCall();
        if (x20 == 0) goto B28;

    B13:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x20 != 0) goto B18;
        goto B28;

    B17:
        UnresolvedCall();
        if (x20 == 0) goto B28;

    B18:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x8 != 0) goto B23;
        goto B28;

    B22:
        UnresolvedCall();
        if (x8 == 0) goto B28;

    B23:
        if (x0 == 0) goto B28;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B28;
        ReceiveFriendInviteList.Initialize(/* … */);
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B28;
        UIPartsSortOrder.Setup(/* … */);
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x20 != 0) goto B14;
        goto B7;

    B13:
        UnresolvedCall();
        if (x20 == 0) goto B7;

    B14:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x20 != 0) goto B19;
        goto B7;

    B18:
        UnresolvedCall();
        if (x20 == 0) goto B7;

    B19:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x20 != 0) goto B24;
        goto B7;

    B23:
        UnresolvedCall();
        if (x20 == 0) goto B7;

    B24:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B26;
        // cmp x9, x1
        if (ArmCondition.NE) goto B31;

    B26:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        ReceiveFriendInviteList.Finalize(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

    private void Sekai.FSM.IState.OnUpdate()
    {
        return;
    }

}
