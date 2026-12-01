// Sekai.InvitationJoinOrganizer
namespace Sekai;

class InvitationJoinOrganizer
{
    public InvitationJoinOrganizer()
    {
        TailCall(System.Object..ctor);
    }

    public void Join(UserInvitation userInvitation, Action onJoin, Action<InvitationJoinOrganizer.ErrorReason> onFailed, InvitationJoinOrganizer.OptionalData option)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B6:
        ScreenManager.CloseDialogs(/* … */);
        if (x21 == 0) goto B14;
        _ = UserInvitation.InvitationType;
        // cmp w8, #2
        if (ArmCondition.LO) goto B11;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B12;
        if (w0 != 0) goto B13;
        TailCall(Sekai.InvitationJoinOrganizer.JoinMultiLive);

    B11:
        TailCall(Sekai.InvitationJoinOrganizer.JoinVirtualLive);

    B12:
        TailCall(Sekai.InvitationJoinOrganizer.JoinCheerfulLive);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void JoinCheerfulLive(UserInvitation userInvitation, Action onJoin, Action<InvitationJoinOrganizer.ErrorReason> onFailed)
    {
        // Generated implementations: 3, 636 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        _ = UserDataManager.IsMultiLivePenalty;
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B19;
        goto B18;

    B7:
        EventUtility.TryGetCheerfulCarnivalOwnTeamInSession(/* … */);
        if (w0 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B20;
        UnresolvedCall();
        if (x20 == 0) goto B20;
        InvitationUtility.DeserializeInviteOptionData<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PartyMatchingOrganizer>(/* … */);
        UnresolvedCall();
        MultiLiveMatchingSubWindowDialog.Create(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B20;
        MultiLiveMatchingSubWindowDialog.Setup(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PartyMatchingOrganizer.JoinPrivateRoomRequest>(/* … */);
        if (x25 == 0) goto B20;
        if (x19 == 0) goto B20;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        MultiLive.Base.BaseMatchingOrganizer<object, object>.JoinPrivateRoom(/* … */);
        goto B19;

    B16:
        if (x8 == 0) goto B19;

    B18:
        CallIndirect(x9);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void JoinMultiLive(UserInvitation userInvitation, Action onJoin, Action<InvitationJoinOrganizer.ErrorReason> onFailed)
    {
        // Generated implementations: 3, 628 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        _ = UserDataManager.IsMultiLivePenalty;
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B13;
        CallIndirect(x9);
        goto B13;

    B7:
        if (x21 == 0) goto B14;
        InvitationUtility.DeserializeInviteOptionData<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<MultiLive.MultiRoomMatchingOrganizer>(/* … */);
        UnresolvedCall();
        MultiLiveMatchingSubWindowDialog.Create(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B14;
        MultiLiveMatchingSubWindowDialog.Setup(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MultiLive.MultiRoomMatchingOrganizer.JoinPrivateRoomRequest>(/* … */);
        if (x23 == 0) goto B14;
        if (x19 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        MultiLive.Base.BaseMatchingOrganizer<object, object>.JoinPrivateRoom(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void JoinVirtualLive(UserInvitation userInvitation, Action onJoin, Action<InvitationJoinOrganizer.ErrorReason> onFailed)
    {
        // Generated implementations: 1, 100 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x22 == 0) goto B8;
        InvitationUtility.DeserializeInviteOptionData<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<VirtualLive.VirtualLiveLobbyStarter>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x26 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        VirtualLive.VirtualLiveLobbyStarter.ExecuteInviteJoin(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void OnFinishTutorialStoryPreTransition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowBackground);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

}
