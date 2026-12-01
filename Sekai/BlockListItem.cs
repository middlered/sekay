// Sekai.BlockListItem
namespace Sekai;

class BlockListItem
{
    public BlockListItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 1, 108 bytes total.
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

    private void OnDestroy()
    {
        TailCall(Unresolved);
    }

    public void Refresh(int dataIndex, BlockUserViewData data)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.BlockUserItemView.Setup);

    B5:
        UnresolvedCall();
    }

    public void SetInteractableContent(bool interactable)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B5:
        UnresolvedCall();
    }

}
