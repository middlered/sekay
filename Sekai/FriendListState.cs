// Sekai.FriendListState
namespace Sekai;

class FriendListState
{
    public FriendListState(ScreenLayerFriend owner, FriendList ui)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void OnChangeFavoriteStatus(int dataIndex, bool isFavorite)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w19 == 0) goto B5;
        if (x0 == 0) goto B10;
        goto B7;

    B5:
        if (x0 == 0) goto B10;

    B7:
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

    private void OnChangeSortDirection(SortOrderBy directionType)
    {
        FriendListState.Sort(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.FriendList.Refresh);

    B2:
        UnresolvedCall();
    }

    private void OnChangeSortType()
    {
        // cmp w8, #0
        FriendListState.Sort(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B2;
        FriendList.Refresh(/* … */);
        TailCall(Sekai.FriendListState.RefreshSortButtonView);

    B2:
        UnresolvedCall();
    }

    private void OnOpenProfileAsync(int dataIndex)
    {
        // Async MoveNext: 456 bytes, 29 blocks, 10 conditional branches.
        // Async call: Sekai.FriendViewData.get_UserId x2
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

    private void OnUpdateFriendList()
    {
        FriendListState.RefreshAllData(/* … */);
        FriendListState.Sort(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.FriendList.Refresh);

    B2:
        UnresolvedCall();
    }

    private void RefreshAllData()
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
        FriendUtility.GetValidateFriends(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<FriendViewData>(/* … */);
        if (x22 == 0) goto B9;
        FriendViewData.ApplyOtherUserMemorialEffect(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B14;

    B17:
        return;

    B18:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private void RefreshSortButtonView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (w8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        goto B8;

    B6:
        goto B8;

    B7:

    B8:
        if (x0 == 0) goto B10;
        TailCall(Sekai.UIPartsSortFilterButton.set_TextKey);

    B10:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        FriendListState.RefreshAllData(/* … */);
        if (x0 == 0) goto B30;
        _ = FriendList.OnChangeSortType;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B30;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B30;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B30;
        UIPartsSortOrder.Setup(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x20 != 0) goto B17;
        goto B30;

    B16:
        UnresolvedCall();
        if (x20 == 0) goto B30;

    B17:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x20 != 0) goto B23;
        goto B30;

    B22:
        UnresolvedCall();
        if (x20 == 0) goto B30;

    B23:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B25;
        // cmp x9, x1
        if (ArmCondition.NE) goto B32;

    B25:
        UnresolvedCall();
        FriendListState.RefreshSortButtonView(/* … */);
        FriendListState.Sort(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (x19 == 0) goto B30;
        FriendList.Initialize(/* … */);
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        goto B6;

    B5:
        if (x0 == 0) goto B15;

    B6:
        // cmp w20, w9
        if (ArmCondition.GE) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w8, w21
        goto B5;

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B15;
        if (x20 == 0) goto B31;
        goto B21;

    B67:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B82;
        if (x0 == 0) goto B15;

    B31:
        // cmp w21, w8
        if (ArmCondition.LT) goto B67;

    B32:
        FriendUtility.FavoriteAsync(/* … */);

    B33:
        if (x20 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B59;
        UnresolvedCall();
        if (x0 == 0) goto B59;
        UnresolvedCall();
        if (x20 != 0) goto B40;
        goto B15;

    B69:
        UnresolvedCall();

    B70:
        if (x0 == 0) goto B15;

    B21:
        // cmp w21, w8
        if (ArmCondition.GE) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.NE) goto B70;
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        if (x8 != 0) goto B69;
        goto B15;

    B39:
        UnresolvedCall();
        if (x20 == 0) goto B15;

    B40:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B86;
        UnresolvedCall();
        if (x0 == 0) goto B59;
        UnresolvedCall();
        if (x0 == 0) goto B59;
        UnresolvedCall();
        if (x0 != 0) goto B87;
        goto B15;

    B86:
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B87:
        _ = FriendList.OnChangeSortType;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B15;
        UnityEngine.Events.UnityEvent.RemoveListener(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B52;
        // cmp x9, x1
        if (ArmCondition.NE) goto B84;

    B52:
        UnresolvedCall();
        if (x0 == 0) goto B15;
        FriendList.Finalize(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B82:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B60;

    B15:
        UnresolvedCall();

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();

    B84:
        UnresolvedCall();
    }

    private void Sekai.FSM.IState.OnUpdate()
    {
        return;
    }

    private static List<FriendViewData> Sort(List<FriendViewData> data, FriendListState.SortType sortType, SortOrderBy orderType)
    {
        // Generated implementations: 2, 56 bytes total.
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

    B2:
        if (x22 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B6;
        if (x23 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x23 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (w8 == 0) goto B13;
        if (x24 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x24 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        // cmp w21, #1
        if (ArmCondition.EQ) goto B25;
        if (w21 != 0) goto B31;
        if (x23 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        FriendUtility.NameSort(/* … */);

    B22:
        if (x0 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        FriendUtility.NameSort(/* … */);
        goto B31;

    B25:
        if (x23 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        FriendUtility.DateSort(/* … */);

    B28:
        if (x0 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        FriendUtility.DateSort(/* … */);

    B31:
        if (x1 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;
        if (x20 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B35:
        if (x1 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;
        if (x20 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B39:
        return Result();

    B40:
        UnresolvedCall();
    }

}
