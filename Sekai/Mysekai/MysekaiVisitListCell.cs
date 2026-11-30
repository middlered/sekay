// Sekai.Mysekai.MysekaiVisitListCell
namespace Sekai.Mysekai;

class MysekaiVisitListCell
{
    public MysekaiVisitListCell()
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
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void Refresh(int dataIndex, FriendViewData data)
    {
        if (x0 == 0) goto B4;
        FriendItemView.Setup(/* … */);
        if (x19 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B4:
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
