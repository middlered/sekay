// Sekai.FriendInviteGuestMissionContent
namespace Sekai;

class FriendInviteGuestMissionContent
{
    public FriendInviteGuestMissionContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClickGotoStoryButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterFriendInvitationCampaignMissionListInSession(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x22 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B48;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        goto B59;

    B48:
        System.Linq.Enumerable.ElementAtOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B46;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);

    B52:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Linq.Enumerable.ElementAtOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B46;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);

    B56:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Linq.Enumerable.ElementAtOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B46;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B46;
        goto B70;

    B19:
        if (x22 == 0) goto B46;
        if (x8 == 0) goto B46;
        if (w9 == 0) goto B47;
        if (x8 == 0) goto B46;
        // cmp w9, w8

    B59:
        System.Linq.Enumerable.ElementAtOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B46;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);

    B26:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        goto B63;

    B28:
        if (x22 == 0) goto B46;
        if (x8 == 0) goto B46;
        if (w9 == 0) goto B47;
        if (x8 == 0) goto B46;
        // cmp w9, w8

    B63:
        System.Linq.Enumerable.ElementAtOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B46;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);

    B35:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        goto B67;

    B37:
        if (x21 == 0) goto B46;
        if (x8 == 0) goto B46;
        if (w9 == 0) goto B47;
        if (x8 == 0) goto B46;
        // cmp w9, w8

    B67:
        System.Linq.Enumerable.ElementAtOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B46;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B46;

    B70:
        UnityEngine.GameObject.SetActive(/* … */);

    B45:
        return;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
    }

}
