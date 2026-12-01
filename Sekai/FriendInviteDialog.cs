// Sekai.FriendInviteDialog
namespace Sekai;

class FriendInviteDialog
{
    public FriendInviteDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<FriendInviteController>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void OnClickRefreshButton()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.FriendInviteController.Refresh);

    B5:
        UnresolvedCall();
    }

    public void Setup(InvitationType category, string roomId, string optionData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        FriendInviteController.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

}
