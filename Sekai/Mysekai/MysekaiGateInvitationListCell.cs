// Sekai.Mysekai.MysekaiGateInvitationListCell
namespace Sekai.Mysekai;

class MysekaiGateInvitationListCell
{
    public MysekaiGateInvitationListCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int index, MysekaiGateInvitationListCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        Mysekai.ContentList.UIPartsItemThumbnailListViewItem.Setup(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UI.CustomImage.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B7:
        UnresolvedCall();
    }

}
