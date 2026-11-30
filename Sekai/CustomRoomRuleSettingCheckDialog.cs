// Sekai.CustomRoomRuleSettingCheckDialog
namespace Sekai;

class CustomRoomRuleSettingCheckDialog
{
    public CustomRoomRuleSettingCheckDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void InitializeUI(CustomRoomSettingData initial, Nullable<int> inputTotalPowerMax, Nullable<int> inputTotalPowerMin)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B75;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B75;

    B5:
        if (x0 == 0) goto B75;
        // cmp w21, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B75;
        // cmp w21, w8
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B75;
        // cmp w21, w8
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x8 != 0) goto B5;
        goto B75;

    B13:
        if (x0 == 0) goto B75;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B75;

    B16:
        if (x0 == 0) goto B75;
        // cmp w21, w8
        if (ArmCondition.GE) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B75;
        // cmp w21, w8
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B75;
        // cmp w21, w8
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x8 != 0) goto B16;
        goto B75;

    B24:
        if (x0 == 0) goto B75;
        // tst w8, #1
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B75;

    B27:
        if (x0 == 0) goto B75;
        // cmp w21, w8
        if (ArmCondition.GE) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B75;
        // tst w8, #1
        // cmp w21, w8
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B75;
        // tst w8, #1
        // cmp w21, w8
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x8 != 0) goto B27;
        goto B75;

    B35:
        if (x21 == 0) goto B60;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B75;
        if (x20 == 0) goto B57;

    B39:
        // cmp w9, w10
        if (ArmCondition.GE) goto B50;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (x21 == 0) goto B75;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 == 0) goto B75;
        // cmp w21, w9
        if (ArmCondition.HS) goto B78;
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x8 == 0) goto B75;
        // cmp w21, w9
        if (ArmCondition.HS) goto B78;
        if (x0 == 0) goto B75;
        UIPartsCheckBox.SetEnableToggle(/* … */);
        if (x8 != 0) goto B39;
        goto B75;

    B50:
        if (x8 == 0) goto B75;
        if (x20 == 0) goto B59;

    B53:
        // cmp w25, w9
        if (ArmCondition.GE) goto B60;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (x21 == 0) goto B75;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B53;
        goto B75;

    B57:
        // cmp w8, #1
        if (ArmCondition.GE) goto B75;
        if (x8 == 0) goto B75;

    B59:
        // cmp w8, #1
        if (ArmCondition.GE) goto B75;

    B60:
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        if (w8 == 0) goto B65;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Int32.ToString(/* … */);
        if (x20 != 0) goto B68;
        goto B75;

    B65:
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B75;

    B68:
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();

    B70:
        UnresolvedCall();
        if (w8 == 0) goto B73;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B75;

    B72:
        CallIndirect(x9);
        return;

    B73:
        if (w8 == 0) goto B76;
        WordingManager.Get(/* … */);
        if (x19 != 0) goto B72;

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x19 != 0) goto B72;
        goto B75;

    B78:
        UnresolvedCall();
    }

    public void Setup(CustomRoomSettingData initial, Nullable<int> inputTotalPowerMax, Nullable<int> inputTotalPowerMin)
    {
        CustomRoomRuleSettingCheckDialog.InitializeUI(/* … */);
        return;
    }

}
