// Sekai.ScreenLayerCollectionGachaResaleView
namespace Sekai;

class ScreenLayerCollectionGachaResaleView
{
    public ScreenLayerCollectionGachaResaleView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeGachaPage(int collectionGachaId)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.VirtualBoothShop.VirtualBoothShopPageBase.ShowPage);

    B5:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerCollectionGachaResaleModel model, Action<UIPartsLeftTabListCellBase.ViewData> onSelectTab)
    {
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B6;
        UI.UIPartsLeftTabListController.Initialize(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        TailCall(Sekai.VirtualBoothShop.VirtualBoothShopPageBase.ShowPage);

    B6:
        UnresolvedCall();
    }

}
