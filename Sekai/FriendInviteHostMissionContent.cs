// Sekai.FriendInviteHostMissionContent
namespace Sekai;

class FriendInviteHostMissionContent
{
    public FriendInviteHostMissionContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public bool IsReceivedGachaTicket(List<UserFriendInvitationCampaign> userFriendInvitationCampaigns)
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
        if (x19 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnityEngine.Debug.LogError(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B28;
        _ = UserFriendInvitationCampaign.InvitationType;
        if (w0 == 0) goto B19;
        // cmp w0, #1
        if (ArmCondition.NE) goto B24;
        if (x8 == 0) goto B34;
        if (w9 == 0) goto B33;
        if (x8 == 0) goto B32;
        // cmp w8, #3
        if (ArmCondition.LT) goto B5;
        goto B26;

    B19:
        if (x8 == 0) goto B29;
        if (w9 == 0) goto B31;
        if (x8 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        goto B26;

    B24:
        _ = UserFriendInvitationCampaign.InvitationType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        return Result();

    B28:
        UnresolvedCall();
        goto B35;

    B29:
        UnresolvedCall();
        goto B35;

    B30:
        UnresolvedCall();
        goto B35;

    B31:
        UnresolvedCall();
        goto B35;

    B32:
        UnresolvedCall();
        goto B35;

    B33:
        UnresolvedCall();
        goto B35;

    B34:
        UnresolvedCall();

    B35:

    B36:
        UnresolvedCall();
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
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

    public void Setup(MasterFriendInvitationCampaign master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UserDataManager.GetUserFriendInvitationCampaign(/* … */);
        if (x0 == 0) goto B8;
        if (x0 == 0) goto B10;
        CallIndirect(x9);

    B8:
        FriendInviteHostMissionContent.UpdateMissionView(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B9:
        return;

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
        // Generated implementations: 5, 324 bytes total.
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
        if ((w0 & (1UL << 0)) == 0) goto B67;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B65;
        TailJumpIndirect(x3);

    B67:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B11;
        if (x22 != 0) goto B15;
        goto B12;

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B15;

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
        if (x0 == 0) goto B19;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B25;
        goto B65;

    B21:
        if (x8 == 0) goto B65;
        if (w9 == 0) goto B66;
        if (x8 == 0) goto B65;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B65;

    B25:
        MasterDataManager.GetMasterFriendInvitationCampaigns(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B78;
        if (x1 != 0) goto B81;
        goto B79;

    B78:
        UnresolvedCall();
        if (x1 != 0) goto B81;

    B79:
        if (w9 != 0) goto B80;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B81:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B65;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B65;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        FriendInviteHostMissionContent.IsReceivedGachaTicket(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x27 == 0) goto B65;
        if (x8 == 0) goto B65;
        if (x0 == 0) goto B65;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B65;
        // cmp w26, w21
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        goto B53;

    B44:
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x27 == 0) goto B65;
        if (x8 == 0) goto B65;
        if (x0 == 0) goto B65;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B65;
        // cmp w26, w21
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:

    B53:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B65;
        CallIndirect(x9);
        if (w8 == 0) goto B57;
        if (x21 != 0) goto B61;
        goto B58;

    B57:
        UnresolvedCall();
        if (x21 != 0) goto B61;

    B58:
        if (w9 != 0) goto B60;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B61:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B65;
        if (x9 == 0) goto B65;
        if (x0 == 0) goto B65;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B65;
        // cmp w26, w20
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
