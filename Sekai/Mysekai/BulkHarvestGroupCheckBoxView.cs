// Sekai.Mysekai.BulkHarvestGroupCheckBoxView
namespace Sekai.Mysekai;

class BulkHarvestGroupCheckBoxView
{
    public BulkHarvestGroupCheckBoxView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CollectCheckedTargetIds(List<int> destination)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B15;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B28;
        _ = Mysekai.BulkHarvestTargetSettingCheckBox.Check;
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x8 == 0) goto B5;
        UnresolvedCall();
        goto B5;

    B15:

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B26;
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
        if (x19 == 0) goto B28;
        _ = Mysekai.BulkHarvestTargetSettingCheckBox.Check;
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B16;
        UnresolvedCall();
        goto B29;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();

    B29:

    B30:
        UnresolvedCall();
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private BulkHarvestTargetSettingCheckBox CreateCheckBox()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B6;

    B3:
        Mysekai.BulkHarvestTargetSettingCheckBox.SetVisible(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void OnClickAllCheckBox(bool isChecked)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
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
        if (x0 == 0) goto B16;
        Mysekai.BulkHarvestTargetSettingCheckBox.set_CheckDefaultValue(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x8 == 0) goto B15;
        CallIndirect(x9);

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickTargetCheckBox(bool isChecked)
    {
        _ = Mysekai.BulkHarvestGroupCheckBoxView.IsAllChecked;
        if (x20 == 0) goto B4;
        Mysekai.BulkHarvestTargetSettingCheckBox.set_CheckDefaultValue(/* … */);
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void SetAllCheck(bool isChecked)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B21;
        Mysekai.BulkHarvestTargetSettingCheckBox.set_CheckDefaultValue(/* … */);

    B8:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        Mysekai.BulkHarvestTargetSettingCheckBox.set_CheckDefaultValue(/* … */);
        goto B10;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetVisible(bool isVisible)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public bool Setup(BulkHarvestTargetSettingViewModel viewModel, int siteId, MasterMysekaiSiteBulkHarvestTargetGroup targetGroup)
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

    B2:
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w9 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B8:

    B9:
        return Result();

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B11:
        if (x0 == 0) goto B73;
        Mysekai.BulkHarvestTargetSettingCheckBox.SetVisible(/* … */);
        if (w9 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B19;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B16:
        if (x23 == 0) goto B73;
        if (x0 == 0) goto B73;
        CallIndirect(x9);

    B19:
        if (x0 == 0) goto B73;
        Mysekai.BulkHarvestTargetSettingCheckBox.SetupAsAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B73;
        Mysekai.BulkHarvestTargetSettingCheckBox.set_OnCheckValueChanged(/* … */);
        if (x23 == 0) goto B73;
        if (x21 == 0) goto B73;
        Mysekai.BulkHarvestTargetSettingViewModel.GetTargets(/* … */);
        if (x0 == 0) goto B73;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x9);

    B31:
        if (x24 == 0) goto B67;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B54;
        if (x24 == 0) goto B68;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();

    B48:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B70;
        Mysekai.BulkHarvestTargetSettingCheckBox.SetVisible(/* … */);
        Mysekai.BulkHarvestTargetSettingCheckBox.Setup(/* … */);
        if (x25 == 0) goto B69;
        Mysekai.BulkHarvestTargetSettingViewModel.IsChecked(/* … */);
        Mysekai.BulkHarvestTargetSettingCheckBox.set_CheckDefaultValue(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.BulkHarvestTargetSettingCheckBox.set_OnCheckValueChanged(/* … */);
        if (x0 == 0) goto B71;
        UnresolvedCall();
        goto B31;

    B54:
        if (x21 == 0) goto B62;

    B55:
        if (x9 == 0) goto B59;

    B57:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B60;
        if (ArmCondition.NE) goto B57;

    B59:
        UnresolvedCall();
        goto B61;

    B60:

    B61:
        CallIndirect(x8);

    B62:
        if (x20 != 0) goto B74;
        // cmp w22, #7
        if (ArmCondition.EQ) goto B65;
        if (w22 != 0) goto B9;

    B65:
        _ = Mysekai.BulkHarvestGroupCheckBoxView.IsAllChecked;
        if (x20 == 0) goto B73;
        Mysekai.BulkHarvestTargetSettingCheckBox.set_CheckDefaultValue(/* … */);
        goto B9;

    B67:
        UnresolvedCall();
        goto B72;

    B68:
        UnresolvedCall();
        goto B72;

    B69:
        UnresolvedCall();
        goto B72;

    B70:
        UnresolvedCall();
        goto B72;

    B71:
        UnresolvedCall();

    B72:

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;

    B85:
        // cmp w1, #1
        if (ArmCondition.NE) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B55;
        goto B62;

    B88:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_IsAllChecked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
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
        if (x0 == 0) goto B14;
        _ = Mysekai.BulkHarvestTargetSettingCheckBox.Check;
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B18;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B21;
        goto B13;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public Action get_OnCheckValueChanged()
    {
        return Result();
    }

    public void set_OnCheckValueChanged(Action value)
    {
        TailCall(Unresolved);
    }

}
