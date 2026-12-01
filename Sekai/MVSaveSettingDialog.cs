// Sekai.MVSaveSettingDialog
namespace Sekai;

class MVSaveSettingDialog
{
    public MVSaveSettingDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Setup(Action<int, int, int, double> onOk, int toggleIndexBy3DMV, int toggleIndexBy2DMV, int toggleIndexByOriginalMV)
    {
        // Generated implementations: 4, 472 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x0 == 0) goto B12;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x0 == 0) goto B12;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B12;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        TailCall(Sekai.MVSaveSettingDialog.SetupTotalDeleteSizeText);

    B12:
        UnresolvedCall();
    }

    private void SetupTotalDeleteSizeText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x0 == 0) goto B13;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x0 == 0) goto B13;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        MVSaveSettingUtility.GetAllCacheMVTotalSize(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Math.Round(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B10:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (x19 == 0) goto B13;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

}
