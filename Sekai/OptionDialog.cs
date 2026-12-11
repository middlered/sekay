// Sekai.OptionDialog
namespace Sekai;

class OptionDialog
{
    public OptionDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void ActivateCurrentPage()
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

    B2:
        // cmp w8, #1
        if (ArmCondition.LE) goto B11;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B21;
        // cmp w8, #4
        if (ArmCondition.NE) goto B29;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B41;
        UnresolvedCall();
        if (x0 == 0) goto B41;
        TailCall(Sekai.OptionCommunicationSetting.Setup);

    B11:
        if (w8 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.NE) goto B29;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B41;
        TailCall(Sekai.OptionLiveSetting.Setup);

    B17:
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B41;
        TailCall(Sekai.OptionVolumeSetting.Setup);

    B21:
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B41;
        UnresolvedCall();
        if (x0 == 0) goto B41;
        TailCall(Sekai.OptionSystemSetting.Setup);

    B26:
        if (w9 == 0) goto B36;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B37;

    B28:
        return;

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B41;
        if (x0 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B43;

    B32:
        if (w8 == 0) goto B42;
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        CP.LogUtility.LogError(/* … */);
        return;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B37:
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B41;
        TailCall(Sekai.OptionCustomScoreSetting.Setup);

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Close()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        DialogBase.Close(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        DialogBase.Close(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetActiveDialog(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x19 == 0) goto B12;
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void DeactivateCurrentPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.LE) goto B8;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B16;
        // cmp w8, #4
        if (ArmCondition.NE) goto B26;
        if (x0 != 0) goto B23;
        goto B27;

    B8:
        if (w8 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if (x0 == 0) goto B27;
        OptionLiveSetting.UpdateLocalData(/* … */);
        if (x0 != 0) goto B23;
        goto B27;

    B13:
        if (x0 == 0) goto B27;
        OptionVolumeSetting.UpdateLoacalData(/* … */);
        if (x0 != 0) goto B23;
        goto B27;

    B16:
        if (x0 == 0) goto B27;
        OptionSystemSetting.UpdateLoacalData(/* … */);
        if (x0 != 0) goto B23;
        goto B27;

    B19:
        if (w9 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B21:
        if (x0 == 0) goto B27;
        OptionCustomScoreSetting.UpdateLocalData(/* … */);
        if (x0 == 0) goto B27;

    B23:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        TailCall(UnityEngine.GameObject.SetActive);

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        OptionDialog.Save(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B7;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B12;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B13;
        CP.SystemUtility.SafeCallback(/* … */);

    B12:
        TailCall(Sekai.Common1ButtonDialog.OnClickOK);

    B13:
        UnresolvedCall();
    }

    private void OnPushedListManagementButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        OptionDialog.Save(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B7;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B12;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B13;
        CP.SystemUtility.SafeCallback(/* … */);

    B12:
        TailJumpIndirect(x2);

    B13:
        UnresolvedCall();
    }

    public void OnSelectedTab(int index)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B99;
        return;

    B99:
        OptionDialog.DeactivateCurrentPage(/* … */);
        OptionDialog.ActivateCurrentPage(/* … */);
        TailCall(Sekai.OptionDialog.UpdateTabLines);
    }

    private void OnTransitionTitle()
    {
        TailCall(Sekai.OptionDialog.Save);
    }

    private void Save()
    {
        if ((w8 & (1UL << 0)) == 0) goto B30;
        if (w8 == 0) goto B31;

    B28:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;
        goto B2;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B2;

    B32:
        if (x0 == 0) goto B16;
        OptionCustomScoreSetting.UpdateLocalData(/* … */);

    B2:
        if (x0 == 0) goto B16;
        OptionLiveSetting.UpdateLocalData(/* … */);
        if (x0 == 0) goto B16;
        OptionVolumeSetting.UpdateLoacalData(/* … */);
        if (x0 == 0) goto B16;
        OptionSystemSetting.UpdateLoacalData(/* … */);
        if (x0 == 0) goto B16;
        OptionCommunicationSetting.UpdateLocalData(/* … */);
        OptionDialog.UpdateServerData(/* … */);
        LiveSettingData.SaveToStorage(/* … */);
        ApplicationLocalSettings.SaveToStorage(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B23;
        if (w9 == 0) goto B24;

    B20:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B16;
        TailCall(Unresolved);

    B23:
        UnresolvedCall();
        if (w9 != 0) goto B20;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B25:
        return;

    B16:
        UnresolvedCall();
    }

    public void Setup(int tabIndex = 0, bool canAssetSetting = false, bool canBlockListSetting = false, bool showCustomScoreTab = false, bool showCommunicationTab = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        LiveSettingData.LoadFromStorage(/* … */);
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B22;
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (w24 == 0) goto B12;

    B8:
        if (x0 == 0) goto B5;
        UI.CustomIndexToggleGroup.EnableToggle(/* … */);
        if (w23 != 0) goto B14;

    B10:
        if (x0 == 0) goto B5;
        UI.CustomIndexToggleGroup.DisableToggle(/* … */);
        goto B16;

    B22:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (w24 != 0) goto B8;

    B12:
        if (x0 == 0) goto B5;
        UI.CustomIndexToggleGroup.DisableToggle(/* … */);
        if (w23 == 0) goto B10;

    B14:
        if (x0 == 0) goto B5;
        UI.CustomIndexToggleGroup.EnableToggle(/* … */);

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        // cmp w19, #0
        // cmp w8, #0
        TailCall(Sekai.UI.CustomIndexToggleGroup.InitializeSelectIndex);

    B5:
        UnresolvedCall();
    }

    private void UpdateServerData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        OptionSystemSetting.IsDisplayLoginStatus(/* … */);
        if (x0 == 0) goto B10;
        OptionCommunicationSetting.GetFriendRequestStatus(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B10;
        // cmp w8, w19
        if (ArmCondition.NE) goto B9;
        _ = UserConfig.FriendRequestStatus;
        // cmp w20, w0
        if (ArmCondition.NE) goto B9;
        return;

    B9:
        TailCall(Sekai.UserInformationUtility.UpdateUserConfig);

    B10:
        UnresolvedCall();
    }

    private void UpdateTabLines()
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

    B2:
        if (x8 == 0) goto B17;
        if (x21 == 0) goto B17;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);
        goto B8;

    B7:

    B8:
        if (x20 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        goto B13;

    B11:
        UnresolvedCall();

    B12:
        // cmp w21, w8
        if (ArmCondition.GE) goto B18;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B12;
        if (x0 != 0) goto B11;

    B17:
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B17;
        if (w8 == 0) goto B49;
        goto B22;

    B21:
        if (x0 == 0) goto B17;

    B22:
        // cmp w22, w8
        if (ArmCondition.GE) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;
        goto B28;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B28:
        if (x21 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (x0 != 0) goto B33;
        goto B17;

    B32:

    B33:
        goto B35;

    B34:
        if (x0 == 0) goto B17;

    B35:
        // cmp w21, w8
        if (ArmCondition.GE) goto B49;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B40;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        goto B41;

    B40:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;

    B41:
        if (x8 == 0) goto B17;
        if (w9 == 0) goto B47;
        // cmn w9, #1
        if (ArmCondition.EQ) goto B47;
        // cmp w21, w8
        if (ArmCondition.EQ) goto B47;
        if (x22 == 0) goto B17;
        UIPartsDialogTab.ShowLine(/* … */);
        goto B34;

    B47:
        if (x22 == 0) goto B17;
        UIPartsDialogTab.HideLine(/* … */);
        goto B34;

    B49:
        return;
    }

}
