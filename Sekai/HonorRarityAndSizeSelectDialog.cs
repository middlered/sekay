// Sekai.HonorRarityAndSizeSelectDialog
namespace Sekai;

class HonorRarityAndSizeSelectDialog
{
    public HonorRarityAndSizeSelectDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void Awake()
    {
        // Generated implementations: 4, 2576 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.Awake(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B11:
        UnresolvedCall();
    }

    public void ChangeDecideButtonSE(string seName)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomButton.ChangeOtherSE);

    B5:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Common2ButtonDialog.OnClickOK(/* … */);
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B5;
        // cmp w8, #0
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void OnSelectHonor(HonorSettingCell cell)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (x22 != 0) goto B9;
        goto B6;

    B5:
        UnresolvedCall();
        if (x22 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        if (x21 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (x19 == 0) goto B13;
        HonorSettingCell.set_IsSelected(/* … */);
        UnresolvedCall();
        return;

    B12:
        UnresolvedCall();
        goto B25;

    B13:
        UnresolvedCall();
        goto B25;
        goto B19;
        goto B19;
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        TailCall(CP.LogUtility.LogException);

    B24:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnToggleValueChanged(CustomToggle toggle, bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x21 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B2:
        if (x22 == 0) goto B16;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 != 0) goto B13;
        goto B16;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B2;

    B9:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B11:
        if (x0 == 0) goto B16;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B16;

    B13:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void Setup(HonorUtility.HonorGroupData data)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B114;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B114:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B68;
        if (w8 == 0) goto B116;
        if (x22 != 0) goto B117;
        goto B7;

    B116:
        UnresolvedCall();
        if (x22 != 0) goto B117;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B117:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B69;
        if (x9 == 0) goto B118;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B118:
        UnresolvedCall();
        goto B119;

    B16:

    B119:
        CallIndirect(x9);

    B120:
        if (x21 == 0) goto B57;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if (x21 == 0) goto B58;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B62;
        if (x8 == 0) goto B59;
        System.Int32.ToString(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B60;
        HonorSettingCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.HI) goto B39;

    B39:
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B61;
        _ = HonorUtility.HonorGroupData.MainViewData;
        if (x0 == 0) goto B65;
        if (x8 == 0) goto B66;
        // cmp w22, w8
        if (ArmCondition.NE) goto B45;
        HonorSettingCell.set_IsSelected(/* … */);
        UnresolvedCall();

    B45:
        if (x0 == 0) goto B67;
        UnresolvedCall();
        goto B120;

    B47:
        if (x20 == 0) goto B55;

    B48:
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);

    B55:
        if (x19 != 0) goto B70;

    B56:
        return;

    B57:
        UnresolvedCall();
        goto B112;

    B58:
        UnresolvedCall();
        goto B112;

    B59:
        UnresolvedCall();
        goto B112;

    B60:
        UnresolvedCall();
        goto B112;

    B61:
        UnresolvedCall();
        goto B112;

    B62:
        UnresolvedCall();
        goto B112;

    B63:
        UnresolvedCall();
        goto B112;

    B64:
        UnresolvedCall();
        goto B112;

    B65:
        UnresolvedCall();
        goto B112;

    B66:
        UnresolvedCall();
        goto B112;

    B67:
        UnresolvedCall();
        goto B112;

    B68:
        UnresolvedCall();
        goto B112;

    B69:
        UnresolvedCall();
        goto B112;

    B70:
        UnresolvedCall();
        goto B112;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;

    B80:
        goto B106;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;

    B101:
        // cmp w19, #1
        if (ArmCondition.NE) goto B105;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B48;
        goto B55;

    B105:
        UnresolvedCall();

    B106:
        // cmp w19, #1
        if (ArmCondition.NE) goto B113;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B111;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B110;
        UnresolvedCall();

    B110:
        CP.LogUtility.LogException(/* … */);
        goto B56;

    B111:
        UnresolvedCall();
        UnresolvedCall();

    B112:
        UnresolvedCall();

    B113:
        UnresolvedCall();
        UnresolvedCall();
    }

    public Action<HonorUtility.ViewData, HonorSlot> get_OnSelected()
    {
        return Result();
    }

    public void set_OnSelected(Action<HonorUtility.ViewData, HonorSlot> value)
    {
        TailCall(Unresolved);
    }

}
