// Sekai.OptionDialog
namespace Sekai;

class OptionDialog
{
    public OptionDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public override void Close()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        DialogBase.Close(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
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

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        OptionDialog.Save(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B12;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (w8 != 0) goto B10;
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        OptionDialog.Save(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B12;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (w8 != 0) goto B10;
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
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B79;
        OptionLiveSetting.UpdateLocalData(/* … */);

    B7:
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B79;
        OptionVolumeSetting.UpdateLoacalData(/* … */);

    B12:
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B17;
        if (x0 == 0) goto B79;
        OptionSystemSetting.UpdateLoacalData(/* … */);

    B17:
        // cmp w8, #3
        if (ArmCondition.HI) goto B29;
        TailJumpIndirect(x10);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        TailCall(Sekai.OptionLiveSetting.Setup);

    B29:
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B79;
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B40:
        if (w8 == 0) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B43:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B80;
        UnresolvedCall();
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        CP.LogUtility.LogError(/* … */);
        return;
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        TailCall(Sekai.OptionVolumeSetting.Setup);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B79;
        UnresolvedCall();
        if (x0 == 0) goto B79;
        TailCall(Sekai.OptionSystemSetting.Setup);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B79;
        UnresolvedCall();
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        TailCall(Sekai.OptionCommunicationSetting.Setup);

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnTransitionTitle()
    {
        TailCall(Sekai.OptionDialog.Save);
    }

    private void Save()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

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
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B16;
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void Setup(int tabIndex = 0, bool canAssetSetting = false, bool canBlockListSetting = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        LiveSettingData.LoadFromStorage(/* … */);
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);
        return;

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

}
