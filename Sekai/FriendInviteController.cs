// Sekai.FriendInviteController
namespace Sekai;

class FriendInviteController
{
    public FriendInviteController()
    {
        TailCall(System.Object..ctor);
    }

    private List<FriendInviteViewData> CreateInviteList()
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
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        if (x20 == 0) goto B24;
        goto B16;

    B13:

    B14:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B15:
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.GE) goto B23;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<FriendInviteViewData>(/* … */);
        if (x23 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B14;
        CardMemorialUtility.CanShowOtherUserMemorialEffect(/* … */);
        goto B14;

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B23:
        FriendInviteController.Sort(/* … */);
        return Result();

    B24:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<FriendInviteViewData>(/* … */);
        if (x19 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x8 != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        if (x8 != 0) goto B31;
        goto B33;

    B31:
        if (x0 == 0) goto B33;
        CardMemorialUtility.CanShowOtherUserMemorialEffect(/* … */);

    B33:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
    }

    private void OnFinishFriendAPI(APICore<EmptyRequest, SuiteUser> core)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        FriendInviteController.CreateInviteList(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        FriendInviteList.Refresh(/* … */);
        if (x8 == 0) goto B9;
        if (x9 == 0) goto B10;
        CallIndirect(x9);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnInvite(FriendInviteViewData target, int dataIndex)
    {
        // Generated implementations: 1, 304 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        FriendInviteList.GetItem(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B11;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        FriendInviteListItem.Inviting(/* … */);

    B11:
        if (x9 == 0) goto B16;
        if (x9 == 0) goto B14;
        goto B15;

    B14:

    B15:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.InvitationUtility.Send);

    B16:
        UnresolvedCall();
    }

    public void Refresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.FriendUtility.RefreshFriend);
    }

    private void RefreshInviteList(bool isResetScroll)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.FriendUtility.RefreshFriend);
    }

    public void Setup(FriendInviteList inviteListComponent, InvitationType invitationType, string roomId, string optionData, Action<int> onFinishCreateContents)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        FriendInviteList.Initialize(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.FriendUtility.RefreshFriend);

    B6:
        UnresolvedCall();
    }

    private List<FriendInviteViewData> Sort(List<FriendInviteViewData> source)
    {
        // Generated implementations: 3, 72 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        if (x20 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x20 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x20 != 0) goto B22;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        CP.Extensions.LinqExtentions.NaturallyThenBy<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    public Action get_OnLoadFriendFailed()
    {
        return Result();
    }

    public void set_OnLoadFriendFailed(Action value)
    {
        TailCall(Unresolved);
    }

}
