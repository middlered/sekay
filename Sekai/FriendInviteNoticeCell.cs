// Sekai.FriendInviteNoticeCell
namespace Sekai;

class FriendInviteNoticeCell
{
    public FriendInviteNoticeCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 2, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    public void EnableApproveContent()
    {
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void EnableRejectContent()
    {
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B5:
        UnresolvedCall();
    }

    public void Refresh(ReceiveFriendInviteViewData inviteViewData, string message)
    {
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B11;
        if (x8 == 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B11:
        UnresolvedCall();
    }

    public void SetEnableButton(bool enable)
    {
        if (x0 == 0) goto B3;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    public string get_InvitationId()
    {
        return Result();
    }

    public InvitationType get_InvitationType()
    {
        return Result();
    }

    public Action get_OnRequestApprove()
    {
        return Result();
    }

    public Action get_OnRequestReject()
    {
        return Result();
    }

    public string get_RoomId()
    {
        return Result();
    }

    private void set_InvitationId(string value)
    {
        TailCall(Unresolved);
    }

    private void set_InvitationType(InvitationType value)
    {
        return;
    }

    public void set_OnRequestApprove(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnRequestReject(Action value)
    {
        TailCall(Unresolved);
    }

    private void set_RoomId(string value)
    {
        TailCall(Unresolved);
    }

}
