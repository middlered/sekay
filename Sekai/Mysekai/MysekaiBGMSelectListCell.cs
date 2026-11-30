// Sekai.Mysekai.MysekaiBGMSelectListCell
namespace Sekai.Mysekai;

class MysekaiBGMSelectListCell
{
    public MysekaiBGMSelectListCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Mysekai.MysekaiBGMSelectListCellBase<__Il2CppFullySharedGenericType>..ctor);
    }

    public override void Setup(MysekaiBGMSelectListCellData cellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.MysekaiBGMSelectListCellBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        TailCall(Sekai.Mysekai.MysekaiBGMSelectListCell.SetupSpectrumAnalyzer);
    }

    private void SetupSpectrumAnalyzer()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (w9 == 0) goto B6;
        if (w8 == 0) goto B6;
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsSpectrumAnalyzer.Show);

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsSpectrumAnalyzer.Hide);

    B8:
        UnresolvedCall();
    }

    protected override void SetupTitleText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B14;
        if (x0 == 0) goto B21;
        UI.CustomTextMesh.SetDefaultFontEB(/* … */);
        if (x0 == 0) goto B21;
        UI.CustomTextMesh.set_FontSize(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x19 == 0) goto B21;
        goto B20;

    B14:
        if (x0 == 0) goto B21;
        UI.CustomTextMesh.SetDefaultFontDB(/* … */);
        if (x0 == 0) goto B21;
        UI.CustomTextMesh.set_FontSize(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x19 == 0) goto B21;

    B20:
        TailJumpIndirect(x2);

    B21:
        UnresolvedCall();
    }

}
