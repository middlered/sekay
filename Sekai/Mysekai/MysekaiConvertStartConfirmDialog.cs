// Sekai.Mysekai.MysekaiConvertStartConfirmDialog
namespace Sekai.Mysekai;

class MysekaiConvertStartConfirmDialog
{
    public MysekaiConvertStartConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void RefreshPassExpirationWarning()
    {
        if (x8 == 0) goto B3;
        Mysekai.MysekaiConvertStartConfirmViewModel.IsShowsPassExpirationWarning(/* … */);
        if (x19 == 0) goto B4;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void RefreshView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B28;
        Mysekai.UIPartsMysekaiConvertItem.Setup(/* … */);
        if (x8 == 0) goto B28;
        if (x21 == 0) goto B28;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B13;
        goto B28;

    B12:
        CallIndirect(x8);
        if (x20 == 0) goto B28;

    B13:
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (w8 == 0) goto B21;

    B18:
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (x20 != 0) goto B22;
        goto B28;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B21:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (x20 == 0) goto B28;

    B22:
        UIPartsBalloon.set_Enable(/* … */);
        if (x8 == 0) goto B28;
        Mysekai.MysekaiConvertStartConfirmViewModel.GetShortenByJoinedPassMessage(/* … */);
        if (x20 == 0) goto B28;
        UIPartsBalloon.set_MessageText(/* … */);
        if (x8 == 0) goto B27;
        Mysekai.MysekaiConvertStartConfirmViewModel.IsShowsPassExpirationWarning(/* … */);
        if (x19 == 0) goto B28;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    public void Setup(MysekaiConvertStartConfirmViewModel viewModel)
    {
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiConvertStartConfirmDialog.RefreshView);
    }

    protected override void Update()
    {
        DialogBase.Update(/* … */);
        if (x8 == 0) goto B3;
        Mysekai.MysekaiConvertStartConfirmViewModel.IsShowsPassExpirationWarning(/* … */);
        if (x19 == 0) goto B4;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

}
