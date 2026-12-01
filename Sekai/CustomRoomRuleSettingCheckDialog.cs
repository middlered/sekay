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
        if (x0 == 0) goto B84;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B84;

    B93:
        if (x0 == 0) goto B84;
        // cmp w21, w8
        if (ArmCondition.GE) goto B101;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B84;
        // cmp w21, w8
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B84;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B84;
        // cmp w21, w8
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x8 != 0) goto B93;
        goto B84;

    B101:
        if (x0 == 0) goto B84;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B84;

    B5:
        if (x0 == 0) goto B84;
        // cmp w21, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B84;
        // cmp w21, w8
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B84;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B84;
        // cmp w21, w8
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x8 != 0) goto B5;
        goto B84;

    B13:
        if (x0 == 0) goto B84;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B84;

    B16:
        if (x0 == 0) goto B84;
        // cmp w21, w8
        if (ArmCondition.GE) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B84;
        // cmp w21, w8
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B84;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B84;
        // cmp w21, w8
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x8 != 0) goto B16;
        goto B84;

    B24:
        if (x0 == 0) goto B84;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B84;

    B27:
        if (x0 == 0) goto B84;
        // cmp w21, w8
        if (ArmCondition.GE) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B84;
        // cmp w21, w8
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B84;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B84;
        // cmp w21, w8
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x8 != 0) goto B27;
        goto B84;

    B35:
        if (x21 == 0) goto B60;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B84;
        if (x20 == 0) goto B57;

    B39:
        // cmp w9, w10
        if (ArmCondition.GE) goto B50;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (x21 == 0) goto B84;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 == 0) goto B84;
        // cmp w21, w9
        if (ArmCondition.HS) goto B75;
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B84;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x8 == 0) goto B84;
        // cmp w21, w9
        if (ArmCondition.HS) goto B75;
        if (x0 == 0) goto B84;
        UIPartsCheckBox.SetEnableToggle(/* … */);
        if (x8 != 0) goto B39;
        goto B84;

    B50:
        if (x8 == 0) goto B84;
        if (x20 == 0) goto B59;

    B83:
        // cmp w24, w9
        if (ArmCondition.GE) goto B60;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (x21 == 0) goto B84;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B83;

    B84:
        UnresolvedCall();

    B57:
        // cmp w8, #1
        if (ArmCondition.GE) goto B84;
        if (x8 == 0) goto B84;

    B59:
        // cmp w8, #1
        if (ArmCondition.GE) goto B84;

    B60:
        if ((w8 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();

    B85:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B65;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Int32.ToString(/* … */);
        if (x20 != 0) goto B68;
        goto B84;

    B65:
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B84;

    B68:
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();

    B87:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B90;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Int32.ToString(/* … */);
        if (x19 != 0) goto B72;
        goto B84;

    B90:
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B84;

    B72:
        CallIndirect(x9);
        return;

    B75:
        UnresolvedCall();
    }

    public void Setup(CustomRoomSettingData initial, Nullable<int> inputTotalPowerMax, Nullable<int> inputTotalPowerMin)
    {
        CustomRoomRuleSettingCheckDialog.InitializeUI(/* … */);
        return;
    }

}
