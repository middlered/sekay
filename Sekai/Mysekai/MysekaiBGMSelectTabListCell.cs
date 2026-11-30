// Sekai.Mysekai.MysekaiBGMSelectTabListCell
namespace Sekai.Mysekai;

class MysekaiBGMSelectTabListCell
{
    public MysekaiBGMSelectTabListCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(FancyScrollView.FancyScrollRectCell<__Il2CppFullySharedGenericType>..ctor);
    }

    private void SetupIconImage()
    {
        if (x8 == 0) goto B8;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B4:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B8:
        UnresolvedCall();
    }

    private void SetupTitleText()
    {
        if (x8 == 0) goto B8;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B4:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B8:
        UnresolvedCall();
    }

    public override void UpdateContent(MysekaiBGMSelectTabListCellData cellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        Mysekai.MysekaiBGMSelectTabListCell.SetupTitleText(/* … */);
        Mysekai.MysekaiBGMSelectTabListCell.SetupIconImage(/* … */);
        if (x8 == 0) goto B18;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B18;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        goto B8;

    B7:

    B8:

    B9:
        if (x19 == 0) goto B18;
        if (w9 == 0) goto B15;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x21 == 0) goto B18;

    B14:
        CallIndirect(x9);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x21 != 0) goto B14;

    B18:
        UnresolvedCall();
    }

    private Graphic get_ContentGraphic()
    {
        if (x8 == 0) goto B8;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x8 == 0) goto B8;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        goto B6;

    B5:

    B6:

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

}
