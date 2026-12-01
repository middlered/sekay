// Sekai.Dialog.CustomRoomRuleSettingDialog
namespace Sekai.Dialog;

class CustomRoomRuleSettingDialog
{
    public CustomRoomRuleSettingDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private MusicDifficulty[] GetSelectedDifficulties()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B17;
        if (x19 == 0) goto B10;
        goto B6;

    B5:
        if (x8 == 0) goto B17;

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B15;
        if (x9 == 0) goto B17;
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        goto B5;

    B10:
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;

    B12:
        if (x11 == 0) goto B17;
        if ((w11 & (1UL << 0)) != 0) goto B17;
        // cmp w10, w9
        if (ArmCondition.LT) goto B12;

    B15:
        if (x19 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    private void InitializeUI(CustomRoomSettingData initial)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Dialog.CustomRoomRuleSettingDialog.SetupDifficultyCheckBox(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomIndexToggleGroup.SetSelectedIndexWithoutNotify(/* … */);
        if (x8 == 0) goto B10;

    B7:
        // cmp w21, w9
        if (ArmCondition.GE) goto B11;
        if (x0 == 0) goto B10;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 != 0) goto B7;

    B10:
        UnresolvedCall();

    B11:
        if (x21 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B22;
        goto B16;

    B15:
        if (x8 == 0) goto B10;

    B16:
        // cmp x21, x8
        if (ArmCondition.GE) goto B23;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (x8 == 0) goto B10;
        // cmp x21, x9
        if (ArmCondition.HS) goto B24;
        if (x0 == 0) goto B10;
        UIPartsCheckBox.set_Check(/* … */);
        goto B15;

    B22:
        // cmp w8, #0
        if (ArmCondition.GT) goto B10;

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        TailCall(CP.SystemUtility.SafeCallback);
    }

    private void OnEndEditTotalPowerMax(string input)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B18;
        // cmp w9, w11
        // cmp w9, w10
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B14;
        goto B12;

    B18:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B19;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Int32.ToString(/* … */);
        goto B24;

    B13:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        WordingManager.Get(/* … */);

    B24:
        if (x20 == 0) goto B14;

    B12:
        TMPro.TMP_InputField.set_text(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void OnEndEditTotalPowerMin(string input)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B18;
        // cmp w9, w11
        // cmp w9, w10
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B14;
        goto B12;

    B18:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B19;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Int32.ToString(/* … */);
        goto B24;

    B13:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        WordingManager.Get(/* … */);

    B24:
        if (x20 == 0) goto B14;

    B12:
        TMPro.TMP_InputField.set_text(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void OnMusicSettingIndexChanged(int index)
    {
        return;
    }

    private void OnPlayerInfoSettingIndexChanged(int index)
    {
        // cmp w1, #0
        return;
    }

    private void OnScoreSelectTypeIndexChanged(int index)
    {
        return;
    }

    private void OnScoreTypeIndexChanged(int index)
    {
        return;
    }

    public void Setup(Nullable<int> totalPowerMax, Nullable<int> totalPowerMin, CustomRoomSettingData initial, Action<CustomRoomSettingData, Nullable<int>, Nullable<int>> onDecide)
    {
        // Generated implementations: 1, 1168 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B11;
        UnresolvedCall();
        Dialog.CustomRoomRuleSettingDialog.InitializeUI(/* … */);
        Dialog.CustomRoomRuleSettingDialog.SetupTotalPowerMaxInputField(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    private void SetupDifficultyCheckBox()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);
    }

    private void SetupTotalPowerMaxInputField(Nullable<int> totalPowerMax, Nullable<int> totalPowerMin)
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
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w8, w10
        // cmp w8, w9
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Int32.ToString(/* … */);
        if (x20 != 0) goto B10;
        goto B33;

    B7:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B33;

    B10:
        TMPro.TMP_InputField.set_text(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B38;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w8, w10
        // cmp w8, w9
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Int32.ToString(/* … */);
        if (x20 != 0) goto B18;
        goto B33;

    B38:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B33;

    B18:
        TMPro.TMP_InputField.set_text(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B33;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B33;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B33;
        TMPro.TMP_InputField.set_contentType(/* … */);
        if (x0 == 0) goto B33;
        TMPro.TMP_InputField.set_contentType(/* … */);
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B33;
        if (x20 == 0) goto B33;
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B33;
        if (x20 == 0) goto B33;
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        return;

    B33:
        UnresolvedCall();
    }

}
