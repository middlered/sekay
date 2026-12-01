// Sekai.FriendInviteHostMissionContent
namespace Sekai;

class FriendInviteHostMissionContent
{
    public FriendInviteHostMissionContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private bool IsReceivedFirstMissionRewardInPreviousCampaign(MasterFriendInvitationCampaignMission firstMission, bool isAchievedFirstMission)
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
        if (x21 == 0) goto B4;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B14;

    B4:
        if (x8 == 0) goto B23;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B8:
        if (w8 == 0) goto B22;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        if (w10 == 0) goto B24;
        if (x9 == 0) goto B23;
        if (x0 == 0) goto B23;
        UserDataManager.GetUserFriendInvitationCampaignMissionRewardCount(/* … */);
        // cmp w19, #0
        // cmp w8, #0
        return Result();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B22:
        UnresolvedCall();
        goto B9;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    private void OnClickCopyButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.GUIUtility.set_systemCopyBuffer(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B11;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B11:
        UnresolvedCall();
    }

    private void SetClosedInviteCode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void Setup(MasterFriendInvitationCampaign master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TimeUtility.IsWithinCurrentTime(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UserDataManager.GetUserFriendInvitationCampaign(/* … */);
        if (w21 == 0) goto B24;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B21;
        CallIndirect(x9);

    B21:
        if (x0 == 0) goto B10;
        goto B29;

    B23:
        return;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B10;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B10;

    B29:
        UnityEngine.Behaviour.set_enabled(/* … */);
        FriendInviteHostMissionContent.UpdateMissionView(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B10:
        UnresolvedCall();
    }

    private void UpdateInviteCode(UserFriendInvitationCampaign userData)
    {
        if (x1 == 0) goto B7;
        if (x0 == 0) goto B8;
        TailJumpIndirect(x3);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void UpdateMissionView()
    {
        // Generated implementations: 2, 64 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B65;
        MasterDataManager.GetMasterFriendInvitationCampaignMissionListInSession(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B91;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B65;
        TailJumpIndirect(x3);

    B91:
        if (w8 == 0) goto B93;
        if (x21 != 0) goto B15;
        goto B12;

    B93:
        UnresolvedCall();
        if (x21 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B65;
        if (x0 == 0) goto B65;
        UserDataManager.GetUserFriendInvitationCampaign(/* … */);
        if (x0 == 0) goto B94;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B94:
        if (x22 == 0) goto B96;

    B95:
        // cmp w25, w8
        goto B97;

    B21:
        if (x8 == 0) goto B65;
        if (w9 == 0) goto B66;
        if (x8 == 0) goto B65;
        if (x22 != 0) goto B95;

    B96:

    B97:
        FriendInviteHostMissionContent.IsReceivedFirstMissionRewardInPreviousCampaign(/* … */);
        // cmp w0, #0
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x26 == 0) goto B65;
        if (x0 == 0) goto B65;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w22, #0
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B65;
        CallIndirect(x9);
        if (w8 == 0) goto B57;
        if (x21 != 0) goto B102;
        goto B58;

    B57:
        UnresolvedCall();
        if (x21 != 0) goto B102;

    B58:
        if (w9 != 0) goto B60;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B102:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x9 == 0) goto B105;
        // cmp w25, w9
        if (x8 != 0) goto B62;
        goto B65;

    B105:
        if (x8 == 0) goto B65;

    B62:
        if (x0 == 0) goto B65;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B65;
        CallIndirect(x9);
        return;

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();
    }

}
