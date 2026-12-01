// Sekai.AdditionalDownloadConfirmDialog
namespace Sekai;

class AdditionalDownloadConfirmDialog
{
    public AdditionalDownloadConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void OnClickCancel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        Common2ButtonDialog.OnClickCancel(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B11;
        // cmp x9, x1
        if (ArmCondition.NE) goto B9;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B12;

    B9:
        UnresolvedCall();

    B10:
        return;

    B11:

    B12:
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        Common2ButtonDialog.OnClickOK(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B11;
        // cmp x9, x1
        if (ArmCondition.NE) goto B9;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B12;

    B9:
        UnresolvedCall();

    B10:
        return;

    B11:

    B12:
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    private void OnExecuteBackKeyProcess()
    {
        TailJumpIndirect(x2);
    }

    public void Setup(string size, string messageKey, bool addBackKeyEvent = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B25;
        if (w8 == 0) goto B24;
        UnresolvedCall();
        PaletteUtility.GetColorCode(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B24;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B24;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B24;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B24;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x23 == 0) goto B25;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B26;

    B11:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        if (x22 == 0) goto B25;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (w20 == 0) goto B21;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B22;
        // cmp x9, x1
        if (ArmCondition.NE) goto B20;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B23;

    B20:
        UnresolvedCall();

    B21:
        return;

    B22:

    B23:
        TailCall(Unresolved);

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
    }

}
