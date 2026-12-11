// Sekai.Common1ButtonDialog
namespace Sekai;

class Common1ButtonDialog
{
    public Common1ButtonDialog()
    {
        TailCall(Sekai.DialogBase..ctor);
    }

    public void ChangeWindowSizePreferredHeight(float width, float height)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B13;

    B8:

    B13:
        CallIndirect(x8);
        TailCall(Sekai.DialogBase.ChangeWindowSize);

    B10:
        UnresolvedCall();
    }

    private void Initialize(string messageBodyKey, string okButtonLabelKey, Action onClickOK)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (x0 == 0) goto B29;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x21 != 0) goto B12;
        goto B13;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B9:
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;

    B11:
        if (x21 == 0) goto B13;

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B13:
        Common1ButtonDialog.SetMessageBodyText(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        return;

    B15:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B17:
        if (w8 == 0) goto B23;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        TailCall(Sekai.Common1ButtonDialog.SetWordingText);

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B26:
        if (x0 == 0) goto B29;
        UI.CustomText.SetWordingText(/* … */);
        if (x21 != 0) goto B12;
        goto B13;

    B29:
        UnresolvedCall();
    }

    public void Initialize(string messageBodyKey, string okButtonLabelKey, Action onClickOK, DialogSize dialogSize = (DialogSize)3, bool allowCloseExternal = true)
    {
        DialogBase.SetupDialogSize(/* … */);
        DialogBase.SetActiveBackground(/* … */);
        DialogBase.SetCloseExternal(/* … */);
        TailCall(Sekai.Common1ButtonDialog.Initialize);
    }

    public void Initialize(string titleKey, string messageBodyKey, string okButtonLabelKey, Action onClickOK, DialogSize dialogSize = (DialogSize)3, bool allowCloseExternal = true)
    {
        DialogBase.Initialize(/* … */);
        TailCall(Sekai.Common1ButtonDialog.Initialize);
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
        if (x21 == 0) goto B13;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B15;

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B17;

    B13:
        return;

    B14:
        CallIndirect(x8);
        if (x20 != 0) goto B8;

    B15:
        UnresolvedCall();

    B16:

    B17:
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

    public string get_TitleKey()
    {
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        return Result();

    B9:
        UnresolvedCall();
    }

    public string get_TitleText()
    {
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    public void set_TitleKey(string value)
    {
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomText.SetWordingText);

    B8:
        UnresolvedCall();
    }

    public void set_TitleText(string value)
    {
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailJumpIndirect(x3);

    B8:
        UnresolvedCall();
    }

}
