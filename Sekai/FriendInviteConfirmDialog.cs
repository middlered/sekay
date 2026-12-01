// Sekai.FriendInviteConfirmDialog
namespace Sekai;

class FriendInviteConfirmDialog
{
    public FriendInviteConfirmDialog()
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
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<PostUserFriendInvitationCampaignApi>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B5;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private string GetFinishMessage(APIState state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #0x12
        if (ArmCondition.NE) goto B5;

    B4:
        return Result();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterFriendInvitationCampaignInSession(/* … */);
        if (x0 == 0) goto B4;
        // cmp w9, w10
        return Result();

    B8:
        UnresolvedCall();
    }

    private void Initialize(Action onCancel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    protected override void OnClickOK()
    {
        FriendInviteConfirmDialog.ExecuteAPI(/* … */);
        TailJumpIndirect(x2);
    }

    private void OnFinishRegister(APICore<UserFriendInvitationCampaignRequest, UserFriendInvitationCampaignRegisterResponse> apiCore)
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        FriendInviteConfirmDialog.GetFinishMessage(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B11:
        UnresolvedCall();
    }

    public void Setup(int id, string code, string playerName, Action<APICore<UserFriendInvitationCampaignRequest, UserFriendInvitationCampaignRegisterResponse>> callBack, Action onCancel)
    {
        FriendInviteConfirmDialog.Initialize(/* … */);
        if (x0 == 0) goto B3;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B3;
        UI.CustomTextMesh.SetText(/* … */);
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
    }

}
