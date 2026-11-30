// Sekai.CollectionGachaResaleShopTopListCell
namespace Sekai;

class CollectionGachaResaleShopTopListCell
{
    public CollectionGachaResaleShopTopListCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void RemoveAllAndAddListener(Action onClick)
    {
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void UpdateView(CollectionGachaResaleShopTopListCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B7:
        UnresolvedCall();
    }

}
