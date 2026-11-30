// Sekai.Mysekai.MysekaiConvertFurnitureItemSelectDetailView.RemainingCountInfo
namespace Sekai.Mysekai;

class MysekaiConvertFurnitureItemSelectDetailView.RemainingCountInfo
{
    public RemainingCountInfo()
    {
        TailCall(System.Object..ctor);
    }

    public void Hide()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomImage.Hide);

    B2:
        UnresolvedCall();
    }

    public void SetCountText(int cont)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B6:
        if (w8 == 0) goto B9;
        UnresolvedCall();
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomImage.Show);

    B2:
        UnresolvedCall();
    }

}
