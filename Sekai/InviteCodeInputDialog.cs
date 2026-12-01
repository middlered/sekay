// Sekai.InviteCodeInputDialog
namespace Sekai;

class InviteCodeInputDialog
{
    public InviteCodeInputDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void ExecuteAPI()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x21 == 0) goto B9;
        // cmp w8, #0
        if (ArmCondition.GT) goto B10;
        if (x0 == 0) goto B9;
        CallIndirect(x9);

    B10:
        UnresolvedCall();
        CallConstructor<GetUserFriendInvitationCampaignVerifyApi>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B9;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void Initialize(string initText)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.Initialize(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x0 == 0) goto B13;
        goto B12;

    B9:
        if (x0 == 0) goto B13;
        TMPro.TMP_InputField.set_text(/* … */);
        if (x0 == 0) goto B13;

    B12:
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B13:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x9 == 0) goto B14;
        // cmp w9, w8
        if (ArmCondition.GE) goto B15;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B14;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B13;
        return;

    B13:
        TailCall(Sekai.InviteCodeInputDialog.ExecuteAPI);

    B14:
        UnresolvedCall();
    }

    private void OnFinishVerifyApi(APICore<UserFriendInvitationCampaignRequest, UserFriendInvitationCampaignResponse> apiCore)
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
        if (x20 == 0) goto B29;
        if (x8 == 0) goto B29;
        // cmp w8, #0xa
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B20;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.ShowDialog<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x21 == 0) goto B29;
        FriendInviteConfirmDialog.Setup(/* … */);
        TailJumpIndirect(x2);

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterFriendInvitationCampaignInSession(/* … */);
        if (x0 == 0) goto B22;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B24;
        if (w8 == 0) goto B27;

    B17:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B28;

    B18:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B29;

    B19:
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B20:
        if (w8 != 0) goto B17;
        goto B27;

    B22:
        if (w8 != 0) goto B17;
        goto B27;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        TimeUtility.IsWithinCurrentTime(/* … */);
        // cmp w0, #0
        if (w8 != 0) goto B17;

    B27:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B18;

    B28:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x20 != 0) goto B19;

    B29:
        UnresolvedCall();
    }

    public void Setup(int id, Action<APICore<UserFriendInvitationCampaignRequest, UserFriendInvitationCampaignRegisterResponse>> callBack, string initText)
    {
        // Generated implementations: 1, 216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        InviteCodeInputDialog.Initialize(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

}
