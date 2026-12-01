// Sekai.HonorBackgroundAndWordSelectDialog
namespace Sekai;

class HonorBackgroundAndWordSelectDialog
{
    public HonorBackgroundAndWordSelectDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void ChangeDecideButtonSE(string seName)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomButton.ChangeOtherSE);

    B2:
        UnresolvedCall();
    }

    private void ChangeToggle()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B35;
        _ = UIPartsHonorSettingCellBase<object>.IsSelected;
        _ = UIPartsHonorSettingCellBase<object>.IsLock;
        if (x8 == 0) goto B36;
        // cmp w8, #0
        UIPartsHonorSettingHonorFrame.Setup(/* … */);
        UIPartsHonorSettingCellBase<object>.set_IsSelected(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B37;
        _ = UIPartsHonorSettingCellBase<object>.IsSelected;
        _ = UIPartsHonorSettingCellBase<object>.IsLock;
        if (x8 == 0) goto B38;
        // cmp w8, #0
        UIPartsHonorSettingBackground.Setup(/* … */);
        UIPartsHonorSettingCellBase<object>.set_IsSelected(/* … */);
        goto B16;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;

    B31:
        UnityEngine.GameObject.SetActive(/* … */);

    B32:
        return;

    B33:
        if (x0 != 0) goto B31;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        goto B39;

    B36:
        UnresolvedCall();
        goto B39;

    B37:
        UnresolvedCall();
        goto B39;

    B38:
        UnresolvedCall();

    B39:
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B53;
        goto B57;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B26;
        goto B59;

    B56:
        UnresolvedCall();
        goto B61;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ClearCells()
    {
        // Generated implementations: 3, 252 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);

    B11:
        if (x20 == 0) goto B20;
        if (w8 == 0) goto B15;
        if (x21 != 0) goto B19;
        goto B16;

    B15:
        UnresolvedCall();
        if (x21 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);

    B20:
        if (x20 == 0) goto B29;
        if (w8 == 0) goto B24;
        if (x21 != 0) goto B28;
        goto B25;

    B24:
        UnresolvedCall();
        if (x21 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);

    B29:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private void InitializeSizeToggles(HonorSlot initialSlot)
    {
        // Generated implementations: 2, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B15;
        // cmp w20, #1
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B15;
        // cmp w20, #1
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B15;
        // cmp w20, #1
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B15:
        UnresolvedCall();
    }

    private void OnClickBackground(UIPartsHonorSettingBackground obj)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 != 0) goto B10;
        goto B12;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B12;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (x19 == 0) goto B12;
        TailCall(Sekai.UIPartsHonorSettingCellBase<object>.set_IsSelected);

    B12:
        UnresolvedCall();
    }

    private void OnClickHonorFrame(UIPartsHonorSettingHonorFrame obj)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x22 == 0) goto B7;

    B3:
        if (x21 != 0) goto B10;
        goto B24;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B24;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (x20 == 0) goto B24;
        UIPartsHonorSettingCellBase<object>.set_IsSelected(/* … */);
        _ = UIPartsHonorSettingHonorFrame.Rarity;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UIPartsHonorSettingHonorWord.ChangeRarity(/* … */);
        goto B13;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        // Generated implementations: 3, 252 bytes total.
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
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B11:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B27;

    B14:
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B16:
        if (w8 == 0) goto B25;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B25:
        UnresolvedCall();
        goto B17;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;

    B27:
        Common2ButtonDialog.OnClickOK(/* … */);
        if (w8 == 0) goto B30;
        if (x22 != 0) goto B34;
        goto B31;

    B30:
        UnresolvedCall();
        if (x22 != 0) goto B34;

    B31:
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B37;
        if (x22 != 0) goto B41;
        goto B38;

    B37:
        UnresolvedCall();
        if (x22 != 0) goto B41;

    B38:
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B41:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x9 == 0) goto B56;
        if (x20 == 0) goto B56;
        if (x10 == 0) goto B56;
        if (x8 == 0) goto B49;
        if (x25 == 0) goto B50;

    B46:
        if (x11 == 0) goto B56;
        if (w9 != 0) goto B51;
        goto B54;

    B49:
        if (x25 != 0) goto B46;

    B50:
        if (w9 == 0) goto B54;

    B51:
        if (x12 == 0) goto B54;
        if (x12 == 0) goto B56;

    B54:
        if (x12 == 0) goto B22;
        CallIndirect(x8);
        goto B22;

    B56:
        UnresolvedCall();
    }

    private void OnClickWord(UIPartsHonorSettingHonorWord obj)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 != 0) goto B10;
        goto B12;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B12;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (x19 == 0) goto B12;
        TailCall(Sekai.UIPartsHonorSettingCellBase<object>.set_IsSelected);

    B12:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        // Generated implementations: 2, 168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);

    B11:
        if (x19 == 0) goto B15;
        if (w8 == 0) goto B16;
        if (x20 != 0) goto B20;
        goto B17;

    B15:
        return;

    B16:
        UnresolvedCall();
        if (x20 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach);
    }

    private void OnToggleValueChanged(CustomToggle toggle, bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (x22 == 0) goto B16;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 != 0) goto B13;
        goto B16;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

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

    public void Setup(HonorUtility.HonorGroupData groupData, bool useSizeSelector, HonorSlot initialSlot = (HonorSlot)1, MasterHonor selectedHonor, MasterHonorBackground selectedBackground, MasterHonorWord selectedWord)
    {
        // Generated implementations: 5, 248 bytes total.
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
        UnresolvedCall();

    B2:
        HonorBackgroundAndWordSelectDialog.ClearCells(/* … */);
        HonorBackgroundAndWordSelectDialog.InitializeSizeToggles(/* … */);
        if (x0 == 0) goto B151;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x23 == 0) goto B152;
        if (w8 == 0) goto B7;
        if (x24 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x24 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B153;
        // cmp w8, #0
        if (ArmCondition.LE) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B155;
        if (x8 == 0) goto B156;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B157;
        MasterDataManager.GetMasterHonorMap(/* … */);
        if (x0 == 0) goto B43;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B163;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B19:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B141;
        UnresolvedCall();
        if (x8 == 0) goto B142;
        // cmp w8, w23
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        CallConstructor<HonorUtility.ViewData>(/* … */);
        UnresolvedCall();
        goto B19;

    B30:

    B31:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 != 0) goto B164;
        if (w8 == 0) goto B38;
        if (x24 != 0) goto B42;
        goto B39;

    B35:
        if (x8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B38:
        UnresolvedCall();
        if (x24 != 0) goto B42;

    B39:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        HonorUtility.FindMasterHonorBackgrounds(/* … */);
        HonorUtility.FindMasterHonorWords(/* … */);
        if (x8 != 0) goto B67;
        if (w8 == 0) goto B59;
        if (x22 != 0) goto B63;
        goto B60;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B166;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B137;

    B59:
        UnresolvedCall();
        if (x22 != 0) goto B63;

    B60:
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B63:
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B66;
        if (x27 == 0) goto B167;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B154;

    B66:

    B67:
        if (x27 == 0) goto B158;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B69:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B84;
        if ((w9 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B74;
        goto B75;

    B73:
        if ((w9 & (1UL << 0)) != 0) goto B75;

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        if (x28 == 0) goto B139;
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x8 == 0) goto B140;
        if (x0 == 0) goto B140;
        // cmp x21, #0
        // cmp w8, #0
        UIPartsHonorSettingHonorFrame.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp x8, x9
        if (ArmCondition.NE) goto B82;
        UIPartsHonorSettingCellBase<object>.set_IsSelected(/* … */);

    B82:
        if (x0 == 0) goto B138;
        UnresolvedCall();
        goto B69;

    B84:

    B85:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B159;
        if (w8 == 0) goto B89;
        if (x25 != 0) goto B93;
        goto B90;

    B89:
        UnresolvedCall();
        if (x25 != 0) goto B93;

    B90:
        if (w9 != 0) goto B92;
        UnresolvedCall();

    B92:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B93:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B101;
        _ = UIPartsHonorSettingHonorFrame.Rarity;
        if (x0 == 0) goto B102;

    B95:
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B160;
        if (x0 == 0) goto B160;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B115;
        if (x9 == 0) goto B103;
        // cmp w8, #1
        if (ArmCondition.GE) goto B104;
        goto B115;

    B101:
        if (x0 != 0) goto B95;

    B102:
        UnresolvedCall();
        goto B274;

    B103:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B115;

    B104:

    B105:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x26 == 0) goto B143;
        if (x0 == 0) goto B144;
        UserDataManager.HasHonorBackground(/* … */);
        if (w8 != 0) goto B109;
        UnresolvedCall();

    B109:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x8 == 0) goto B145;
        if (x0 == 0) goto B145;
        // cmp w8, #0
        UIPartsHonorSettingBackground.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp x8, x9
        if (ArmCondition.NE) goto B113;
        UIPartsHonorSettingCellBase<object>.set_IsSelected(/* … */);

    B113:
        if (x0 == 0) goto B146;
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.LT) goto B105;

    B115:
        if (x0 == 0) goto B161;
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B162;
        if (x8 == 0) goto B120;
        if (x8 == 0) goto B165;

    B120:
        if (x0 == 0) goto B154;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B136;
        if (x9 == 0) goto B125;
        // cmp w8, #1
        if (ArmCondition.GE) goto B126;
        goto B136;

    B125:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B136;

    B126:

    B127:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B147;
        if (x0 == 0) goto B148;
        UserDataManager.HasHonorWord(/* … */);
        if (w8 != 0) goto B131;
        UnresolvedCall();

    B131:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B149;
        UIPartsHonorSettingHonorWord.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp x8, x9
        if (ArmCondition.NE) goto B134;
        UIPartsHonorSettingCellBase<object>.set_IsSelected(/* … */);

    B134:
        if (x0 == 0) goto B150;
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.LT) goto B127;

    B136:

    B137:
        return;

    B138:
        UnresolvedCall();
        goto B274;

    B139:
        UnresolvedCall();
        goto B274;

    B140:
        UnresolvedCall();
        goto B274;

    B141:
        UnresolvedCall();
        goto B274;

    B142:
        UnresolvedCall();
        goto B274;

    B143:
        UnresolvedCall();
        goto B274;

    B144:
        UnresolvedCall();
        goto B274;

    B145:
        UnresolvedCall();
        goto B274;

    B146:
        UnresolvedCall();
        goto B274;

    B147:
        UnresolvedCall();
        goto B274;

    B148:
        UnresolvedCall();
        goto B274;

    B149:
        UnresolvedCall();
        goto B274;

    B150:
        UnresolvedCall();
        goto B274;

    B151:
        UnresolvedCall();
        goto B274;

    B152:
        UnresolvedCall();
        goto B274;

    B153:
        UnresolvedCall();
        goto B274;

    B154:
        UnresolvedCall();
        goto B274;

    B155:
        UnresolvedCall();
        goto B274;

    B156:
        UnresolvedCall();
        goto B274;

    B157:
        UnresolvedCall();
        goto B274;

    B158:
        UnresolvedCall();
        goto B274;

    B159:
        UnresolvedCall();
        goto B274;

    B160:
        UnresolvedCall();
        goto B274;

    B161:
        UnresolvedCall();
        goto B274;

    B162:
        UnresolvedCall();
        goto B274;

    B163:
        UnresolvedCall();
        goto B274;

    B164:
        UnresolvedCall();
        goto B274;

    B165:
        UnresolvedCall();
        goto B274;

    B166:
        UnresolvedCall();
        goto B274;

    B167:
        UnresolvedCall();
        goto B274;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B258;
        goto B263;
        goto B263;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B258;
        goto B258;
        goto B258;
        goto B258;
        goto B258;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B256;

    B256:
        goto B267;
        goto B258;

    B258:
        // cmp w25, #1
        if (ArmCondition.NE) goto B261;
        UnresolvedCall();
        UnresolvedCall();
        goto B31;

    B261:
        UnresolvedCall();
        goto B267;
        goto B263;

    B263:
        // cmp w25, #1
        if (ArmCondition.NE) goto B266;
        UnresolvedCall();
        UnresolvedCall();
        goto B85;

    B266:
        UnresolvedCall();

    B267:
        // cmp w25, #1
        if (ArmCondition.NE) goto B276;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B273;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B271;
        UnresolvedCall();

    B271:
        CP.LogUtility.LogException(/* … */);
        if (x0 == 0) goto B275;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B137;

    B273:
        UnresolvedCall();
        UnresolvedCall();

    B274:

    B275:
        UnresolvedCall();
        UnresolvedCall();

    B276:
        UnresolvedCall();
        UnresolvedCall();
    }

    public Action<HonorUtility.HonorCustomizeSelect> get_OnSelected()
    {
        return Result();
    }

    public HonorSlot get_SelectSlotType()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        UnresolvedCall();
    }

    public void set_OnSelected(Action<HonorUtility.HonorCustomizeSelect> value)
    {
        TailCall(Unresolved);
    }

}
