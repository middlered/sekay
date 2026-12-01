// Sekai.Mysekai.BulkHarvestTargetSettingDialog
namespace Sekai.Mysekai;

class BulkHarvestTargetSettingDialog
{
    public BulkHarvestTargetSettingDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void OnClickOK()
    {
        Mysekai.BulkHarvestTargetSettingDialog.SaveCheckedTargetIds(/* … */);
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);
    }

    private void OnSiteTabChanged(int tabIndex)
    {
        TailCall(Sekai.Mysekai.BulkHarvestTargetSettingDialog.ShowSelectedTab);
    }

    private void SaveCheckedTargetIds()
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

    B2:
        if (x8 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B22;

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B37;
        // cmn w21, #1
        if (ArmCondition.EQ) goto B6;
        Mysekai.BulkHarvestCheckBoxListView.GetCheckedTargetIds(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B6;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B37;
        // cmn w8, #1
        if (ArmCondition.NE) goto B39;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B15;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        if (x0 == 0) goto B41;
        Mysekai.BulkHarvestTargetSettingViewModel.SaveCheckedTargetIds(/* … */);
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.ChangeBulkHarvestTargetSettingEventData>(/* … */);
        if (x19 == 0) goto B38;
        Mysekai.EventDispatcher.Publish(/* … */);
        goto B27;

    B35:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B36:
        return;

    B37:
        UnresolvedCall();
        goto B40;

    B38:
        UnresolvedCall();
        goto B40;

    B39:
        Mysekai.BulkHarvestCheckBoxListView.GetCheckedTargetIds(/* … */);
        UnresolvedCall();

    B40:

    B41:
        UnresolvedCall();
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B56;
        goto B56;
        goto B51;
        goto B56;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        goto B60;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B36;
        UnresolvedCall();

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(int initialSiteId = -1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.BulkHarvestTargetSettingViewModel>(/* … */);
        UnresolvedCall();
        Mysekai.BulkHarvestTargetSettingDialog.SetupCheckBoxListViews(/* … */);
        TailCall(Sekai.Mysekai.BulkHarvestTargetSettingDialog.SetupSiteTabs);
    }

    private void SetupCheckBoxListViews()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        goto B11;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B10:
        return;

    B11:
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B35;
        if (x20 == 0) goto B35;
        if (x9 == 0) goto B19;

    B16:

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.LT) goto B22;
        goto B10;

    B21:
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.GE) goto B10;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B31;
        goto B35;

    B30:
        CallIndirect(x8);
        if (x0 == 0) goto B35;

    B31:
        if (x22 == 0) goto B35;
        Mysekai.BulkHarvestCheckBoxListView.Setup(/* … */);
        if (x0 == 0) goto B35;
        UnresolvedCall();
        if (x9 != 0) goto B16;
        goto B19;

    B35:
        UnresolvedCall();
    }

    private void SetupSiteTabs(int initialSiteId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w9 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B42;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B42;

    B6:
        if (x8 == 0) goto B43;
        if (x21 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x22 == 0) goto B43;
        if (x23 == 0) goto B43;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w8, #1
        if (ArmCondition.GE) goto B18;
        goto B36;

    B17:
        CallIndirect(x8);
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;

    B18:
        goto B20;

    B19:
        UI.CustomIndexToggleGroup.DisableToggle(/* … */);
        // cmp w24, w8
        if (ArmCondition.GE) goto B36;

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w24, w0
        if (ArmCondition.GE) goto B19;
        goto B27;

    B26:
        CallIndirect(x8);
        // cmp w24, w0
        if (ArmCondition.GE) goto B19;

    B27:
        UI.CustomIndexToggleGroup.EnableToggle(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B34;
        goto B43;

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B43;

    B34:
        if (x25 == 0) goto B43;
        UI.CustomToggle.SetCaptionText(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B20;

    B36:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B43;
        Mysekai.BulkHarvestTargetSettingViewModel.ResolveInitialTabIndex(/* … */);
        // cmp w0, w8
        if ((w20 & (1UL << 31)) != 0) goto B40;
        // cmp w20, w8
        if (ArmCondition.GE) goto B40;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        Mysekai.BulkHarvestTargetSettingDialog.ShowSelectedTab(/* … */);

    B40:
        if (x0 == 0) goto B43;
        UIPartsDialogTabGroup.Setup(/* … */);

    B42:
        return;

    B43:
        UnresolvedCall();
    }

    public static void Show(int initialSiteId = -1)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B11:
        return;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B13:
        if (x20 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<Mysekai.BulkHarvestTargetSettingViewModel>(/* … */);
        UnresolvedCall();
        Mysekai.BulkHarvestTargetSettingDialog.SetupCheckBoxListViews(/* … */);
        TailCall(Sekai.Mysekai.BulkHarvestTargetSettingDialog.SetupSiteTabs);

    B17:
        UnresolvedCall();
    }

    private void ShowSelectedTab(int selectedIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        // cmp w19, w21
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:
        return;
    }

}
