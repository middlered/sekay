// Sekai.FriendListItem
namespace Sekai;

class FriendListItem
{
    public FriendListItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 2, 264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B8;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B8:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        PlayerFrameListCell.Dispose(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.PlayerFrameListCell.Dispose);

    B3:
        UnresolvedCall();
    }

    public void Refresh(int dataIndex, FriendViewData data)
    {
        if (x0 == 0) goto B2;
        FriendItemView.Setup(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public void SetFavoriteToggle(bool disabled, bool isOn)
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Toggle.set_isOn);

    B5:
        UnresolvedCall();
    }

    public void SetInteractableContent(bool interactable)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B2:
        UnresolvedCall();
    }

}
