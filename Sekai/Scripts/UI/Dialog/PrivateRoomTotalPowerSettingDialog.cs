// Sekai.Scripts.UI.Dialog.PrivateRoomTotalPowerSettingDialog
namespace Sekai.Scripts.UI.Dialog;

class PrivateRoomTotalPowerSettingDialog
{
    public PrivateRoomTotalPowerSettingDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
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

    public void Setup(Nullable<int> totalPowerMax, Nullable<int> totalPowerMin, Action<Nullable<int>, Nullable<int>> onDecide)
    {
        // Generated implementations: 1, 560 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        Scripts.UI.Dialog.PrivateRoomTotalPowerSettingDialog.SetupTotalPowerMaxInputField(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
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
