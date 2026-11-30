// Sekai.VirtualBoothShop.Dialog.CollectionGachaDetailPage
namespace Sekai.VirtualBoothShop.Dialog;

class CollectionGachaDetailPage
{
    public CollectionGachaDetailPage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int gachaId)
    {
        Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachaById(/* … */);
        if (x0 == 0) goto B4;
        if (x0 == 0) goto B4;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B4:
        UnresolvedCall();
    }

}
