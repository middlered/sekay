// Sekai.Mysekai.MysekaiBGMSelectListCell
namespace Sekai.Mysekai;

class MysekaiBGMSelectListCell
{
    public MysekaiBGMSelectListCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Mysekai.MysekaiBGMSelectListCellBase<__Il2CppFullySharedGenericType>..ctor);
    }

    public override void Setup(MysekaiBGMSelectListCellData cellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.MysekaiBGMSelectListCellBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        // cmp w9, #1
        if (ArmCondition.NE) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B13;
        TailCall(Sekai.UIPartsSpectrumAnalyzer.Show);

    B11:
        if (x0 == 0) goto B13;
        TailCall(Sekai.UIPartsSpectrumAnalyzer.Hide);

    B13:
        UnresolvedCall();
    }

    private void SetupSpectrumAnalyzer()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w9, #1
        if (ArmCondition.NE) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B21;
        UI.CustomTextMesh.SetDefaultFontEB(/* … */);
        if (x0 == 0) goto B21;
        UI.CustomTextMesh.set_FontSize(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x19 == 0) goto B21;
        goto B23;

    B14:
        if (x0 == 0) goto B21;
        UI.CustomTextMesh.SetDefaultFontDB(/* … */);
        if (x0 == 0) goto B21;
        UI.CustomTextMesh.set_FontSize(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x19 == 0) goto B21;

    B23:
        TailJumpIndirect(x2);

    B21:
        UnresolvedCall();
    }

}
