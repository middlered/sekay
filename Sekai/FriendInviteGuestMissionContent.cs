// Sekai.FriendInviteGuestMissionContent
namespace Sekai;

class FriendInviteGuestMissionContent
{
    public FriendInviteGuestMissionContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private MasterFriendInvitationCampaignMission GetGuestMission()
    {
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B4:
        if (x19 == 0) goto B9;
        _ = MasterFriendInvitationCampaignMission.InvitationType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B8;
        // cmp w21, w8
        if (ArmCondition.LT) goto B4;

    B7:

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private bool IsSupportedGuestMission(MasterFriendInvitationCampaignMission mission)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        _ = MasterFriendInvitationCampaignMission.GuestMissionType;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.HS) goto B15;
        return Result();

    B15:
        FriendInviteGuestMissionContent.LogUnsupportedGuestMission(/* … */);
        return Result();
    }

    private void LogUnsupportedGuestMission(MasterFriendInvitationCampaignMission mission)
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

    B2:
        if (x19 == 0) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B5;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B37;
        if (w8 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B36;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B36;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        // cmp w8, #4
        if (ArmCondition.LS) goto B36;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B13:
        if (w8 == 0) goto B28;

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B15:
        if (w8 == 0) goto B30;

    B16:
        goto B25;

    B17:
        if (x8 == 0) goto B19;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B19:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B21:
        if (w8 == 0) goto B33;

    B22:
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B23:
        if (w8 == 0) goto B35;

    B24:

    B25:
        CP.LogUtility.LogError(/* … */);
        return;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B30:
        UnresolvedCall();
        goto B16;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B35:
        UnresolvedCall();
        goto B24;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
    }

    private void OnClickRegisterButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.InstantiateDialog<object>(/* … */);
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        InviteCodeInputDialog.Setup(/* … */);
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    private void OnClickTransitionButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        if (x20 == 0) goto B29;
        _ = MasterFriendInvitationCampaignMission.InvitationType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B11;
        // cmp x22, x8
        if (ArmCondition.LT) goto B6;

    B9:
        goto B12;

    B10:
        goto B12;

    B11:
        _ = MasterFriendInvitationCampaignMission.GuestMissionType;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        // cmn w9, #3
        if (ArmCondition.HI) goto B25;
        // cmp w8, #3
        if (ArmCondition.NE) goto B24;
        if (w22 != 0) goto B29;
        _ = MasterFriendInvitationCampaignMission.TargetId;
        FriendInviteGuestMissionContent.PushEventStoryScreen(/* … */);
        return;

    B24:
        FriendInviteGuestMissionContent.LogUnsupportedGuestMission(/* … */);
        return;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    private void OnFinishRegister(APICore<UserFriendInvitationCampaignRequest, UserFriendInvitationCampaignRegisterResponse> apiCore)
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

    B2:
        if (x21 == 0) goto B41;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B41;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B41;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        if (x21 == 0) goto B41;
        // cmp w8, #1
        if (x20 == 0) goto B22;
        if (ArmCondition.LT) goto B33;
        goto B44;

    B43:
        // cmp w23, w8
        if (ArmCondition.GE) goto B30;

    B44:
        if (x26 == 0) goto B41;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;
        if (x26 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.LT) goto B43;

    B46:
        UnresolvedCall();
        // cmp x27, x8
        if (ArmCondition.LT) goto B46;
        goto B43;

    B21:
        return;

    B22:
        if (ArmCondition.LT) goto B37;
        goto B25;

    B48:
        // cmp w23, w8
        if (ArmCondition.GE) goto B30;

    B25:
        if (x25 == 0) goto B41;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;
        if (x8 == 0) goto B41;
        // cmp w8, #0
        if (ArmCondition.LE) goto B48;
        goto B41;

    B30:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;
        if (x20 != 0) goto B49;
        goto B41;

    B33:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;

    B49:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UIUtility.ShowRewardDialog(/* … */);
        goto B38;

    B37:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;

    B38:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        UserDataManager.GetUserFriendInvitationCampaign(/* … */);
        TailCall(Sekai.FriendInviteGuestMissionContent.UpdateMissionView);

    B41:
        UnresolvedCall();
    }

    private void PushEventStoryScreen(int eventId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #0
        if (ArmCondition.LE) goto B8;
        EventUtility.GetMasterEventStandbyScreenDisplayInSession(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, w19
        if (ArmCondition.NE) goto B7;
        EventUtility.TryPushTopScreenForEventInSession(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        return;

    B7:
        TailCall(Sekai.EventUtility.CheckEventDownloadAndChangeScreen);

    B8:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;
    }

    private void SetCodeEnteredButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B5:
        UnresolvedCall();
    }

    private void SetDisableButton()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void Setup(MasterFriendInvitationCampaign master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        FriendInviteGuestMissionContent.UpdateTransitionButton(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UserDataManager.GetUserFriendInvitationCampaign(/* … */);
        if (x0 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B17;
        UI.CustomTextMesh.SetWordingText(/* … */);
        goto B16;

    B11:
        return;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.IsFriendInvitationCampaignProgressInSession(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x0 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B16:
        TailCall(Sekai.FriendInviteGuestMissionContent.UpdateMissionView);

    B17:
        UnresolvedCall();
    }

    private void UpdateMissionView(UserFriendInvitationCampaign userData)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterFriendInvitationCampaignMissionListInSession(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x22 != 0) goto B73;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B73:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B75;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;

    B75:
        if (x0 != 0) goto B78;
        goto B46;

    B20:
        if (x8 == 0) goto B46;
        if (w9 == 0) goto B47;
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;

    B78:
        goto B81;

    B79:
        // cmp w27, w23
        UnityEngine.GameObject.SetActive(/* … */);

    B80:
        if (x0 == 0) goto B46;

    B81:
        // cmp w21, w8
        if (ArmCondition.GE) goto B95;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B85;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B80;
        goto B86;

    B85:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B80;

    B86:
        if (x22 == 0) goto B46;
        // cmp w27, #0
        if (ArmCondition.GT) goto B92;
        if (x20 == 0) goto B46;
        // cmp w21, w8
        if (ArmCondition.GE) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B46;
        goto B92;

    B43:

    B92:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B46;
        // cmp w27, #0
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w27, #1
        if (ArmCondition.LT) goto B80;
        if (x0 == 0) goto B46;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 != 0) goto B79;

    B46:
        UnresolvedCall();

    B95:
        return;

    B47:
        UnresolvedCall();
    }

    private void UpdateTransitionButton()
    {
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B8;
        if (x22 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x21 == 0) goto B11;
        _ = MasterFriendInvitationCampaignMission.InvitationType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B9;
        // cmp x23, x8
        if (ArmCondition.LT) goto B5;

    B8:

    B9:
        FriendInviteGuestMissionContent.IsSupportedGuestMission(/* … */);
        if (x20 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

}
