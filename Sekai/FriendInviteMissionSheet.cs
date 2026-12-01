// Sekai.FriendInviteMissionSheet
namespace Sekai;

class FriendInviteMissionSheet
{
    public FriendInviteMissionSheet()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MasterFriendInvitationCampaign campaignMaster)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<GetUserFriendInvitationCampaignApi>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B6;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void SetupContent(MasterFriendInvitationCampaign campaignMaster)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B23;
        if (x0 == 0) goto B23;
        UserDataManager.GetUserFriendInvitationCampaign(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (w9 == 0) goto B29;
        TimeUtility.IsWithinTime(/* … */);
        // cmp w0, #0
        // ccmp x21, #0, #0, ne
        if (ArmCondition.NE) goto B9;
        goto B11;

    B29:
        UnresolvedCall();
        TimeUtility.IsWithinTime(/* … */);
        // cmp w0, #0
        // ccmp x21, #0, #0, ne
        if (ArmCondition.EQ) goto B11;

    B9:
        if (x21 == 0) goto B17;
        _ = UserFriendInvitationCampaign.InvitationType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B17;

    B11:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        TailCall(Sekai.FriendInviteGuestMissionContent.Setup);

    B17:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        TailCall(Sekai.FriendInviteHostMissionContent.Setup);

    B23:
        UnresolvedCall();
    }

}
