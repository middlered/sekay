// Sekai.FriendInviteListItem
namespace Sekai;

class FriendInviteListItem
{
    public FriendInviteListItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B5:
        UnresolvedCall();
    }

    public void InviteFailed()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public void InviteSuccess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public void Inviting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public void Refresh(int dataIndex, FriendInviteViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B17;
        FriendItemView.Setup(/* … */);
        if (x20 == 0) goto B17;
        if (x0 == 0) goto B17;
        // cmp w8, #0
        // ccmn w9, #2, #2, ne
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w8, #1
        if (ArmCondition.GT) goto B21;
        if (w8 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        TailCall(Sekai.FriendInviteListItem.Inviting);

    B21:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #3
        if (ArmCondition.NE) goto B16;
        TailCall(Sekai.FriendInviteListItem.InviteFailed);

    B16:
        return;

    B7:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Behaviour.enabled;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Behaviour.enabled;
        // cmp w0, #0
        if (x0 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B17;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        TailCall(Sekai.FriendInviteListItem.InviteSuccess);

    B17:
        UnresolvedCall();
    }

    private void SetInviteButtonView(bool enable, bool isLoading, string textKey)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public FriendInviteViewData get_Data()
    {
        return Result();
    }

    public int get_DataIndex()
    {
        return Result();
    }

    public Action<int> get_OnInvite()
    {
        return Result();
    }

    private void set_Data(FriendInviteViewData value)
    {
        TailCall(Unresolved);
    }

    private void set_DataIndex(int value)
    {
        return;
    }

    public void set_OnInvite(Action<int> value)
    {
        TailCall(Unresolved);
    }

}
