// Sekai.Common2ButtonDialog
namespace Sekai;

class Common2ButtonDialog
{
    public Common2ButtonDialog()
    {
        TailCall(Sekai.DialogBase..ctor);
    }

    private void Initialize(string messageBodyKey, string okButtonLabelKey, string cancelButtonLabelKey, Action onClickOK, Action onClickCancel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B38;
        UI.CustomTextMesh.SetWordingText(/* … */);
        goto B14;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B14;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B12:
        if (x0 == 0) goto B38;
        UI.CustomText.SetWordingText(/* … */);

    B14:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B17:
        if (x0 == 0) goto B38;
        UI.CustomTextMesh.SetWordingText(/* … */);
        goto B26;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B20:
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;
        goto B26;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B24:
        if (x0 == 0) goto B38;
        UI.CustomText.SetWordingText(/* … */);

    B26:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Common2ButtonDialog.SetMessageBodyText(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        return;

    B28:
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B30:
        if (w8 == 0) goto B36;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        TailCall(Sekai.Common2ButtonDialog.SetWordingText);

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B38:
        UnresolvedCall();
    }

    public virtual void Initialize(string messageBodyKey, string okButtonLabelKey, string cancelButtonLabelKey, Action onClickOK, Action onClickCancel, DialogSize dialogSize = (DialogSize)3, bool allowCloseExternal = true)
    {
        DialogBase.SetupDialogSize(/* … */);
        DialogBase.SetActiveBackground(/* … */);
        DialogBase.SetCloseExternal(/* … */);
        TailCall(Sekai.Common2ButtonDialog.Initialize);
    }

    public virtual void Initialize(string titleKey, string messageBodyKey, string okButtonLabelKey, string cancelButtonLabelKey, Action onClickOK, Action onClickCancel, DialogSize dialogSize = (DialogSize)3, bool allowCloseExternal = true)
    {
        DialogBase.Initialize(/* … */);
        TailCall(Sekai.Common2ButtonDialog.Initialize);
    }

    protected virtual void OnClickCancel()
    {
        CP.SystemUtility.SafeCallback(/* … */);
        TailJumpIndirect(x2);
    }

    protected virtual void OnClickOK()
    {
        CP.SystemUtility.SafeCallback(/* … */);
        TailJumpIndirect(x2);
    }

    protected override void OnCloseExternal()
    {
        TailJumpIndirect(x2);
    }

    protected override void OnHardwareBackKeyProcess()
    {
        TailJumpIndirect(x2);
    }

    public override void Open()
    {
        TailCall(Sekai.DialogBase.Open);
    }

    private void SetMessageBodyText()
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B8;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B16:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B8:
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B10:
        return;
    }

    public void SetMessageBodyText(string messageBody)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B14;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B14;

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B16;

    B13:
        CallIndirect(x8);
        if (x20 != 0) goto B8;

    B14:
        UnresolvedCall();

    B15:

    B16:
        TailJumpIndirect(x4);
    }

    public void SetWordingText(string key, object[] args)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B10;

    B8:
        return;

    B9:

    B10:
        CallIndirect(x8);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B17;
        if (x21 == 0) goto B27;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B24;

    B17:
        if (x21 == 0) goto B27;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B26;

    B23:

    B24:
        TailJumpIndirect(x3);

    B25:

    B26:
        TailJumpIndirect(x4);

    B27:
        UnresolvedCall();
    }

}
