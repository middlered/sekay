// Sekai.SuperVirtualLiveSettingsDialog
namespace Sekai;

class SuperVirtualLiveSettingsDialog
{
    public SuperVirtualLiveSettingsDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Check()
    {
        UnityEngine.Input.GetKeyDown(/* … */);
        if (w0 == 0) goto B2;
        TailCall(Sekai.DialogBase.ExecuteBackKeyProcess);

    B2:
        return;
    }

    protected override void OnClickOK()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B4;
        VirtualLiveSettingCommonPage.CollectCurrentSettings(/* … */);
        if (x0 == 0) goto B4;
        VirtualLiveSettingPage.CollectCurrentSettings(/* … */);
        if (x0 == 0) goto B4;
        VirtualLiveSettingWaitingRoomPage.CollectCurrentSettings(/* … */);
        ApplicationLocalSettings.SaveToStorage(/* … */);
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B4:
        UnresolvedCall();
    }

    public void OnSelectedTab(int index)
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        // cmp w8, #2
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public void Setup(SuperVirtualLiveSettingsDialog.PageType openPage = (SuperVirtualLiveSettingsDialog.PageType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B8;
        VirtualLiveSettingCommonPage.Initialize(/* … */);
        if (x0 == 0) goto B8;
        VirtualLiveSettingPage.Initialize(/* … */);
        if (x0 == 0) goto B8;
        VirtualLiveSettingWaitingRoomPage.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomIndexToggleGroup.set_SelectedIndex);

    B8:
        UnresolvedCall();
    }

    private void Update()
    {
        return;
    }

}
