// Sekai.ScreenLayerHomeMemberIllustSetting
namespace Sekai;

class ScreenLayerHomeMemberIllustSetting
{
    public ScreenLayerHomeMemberIllustSetting()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        ScreenLayerHomeMemberIllustSettingPresenter.SetupModel(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B4:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        HomeMemberIllustConstants.ClearNewMemorialIllusts(/* … */);
        TailCall(Sekai.HomeMemberIllustConstants.RefreshHeaderMenuBadge);
    }

    protected override void OnInitComponent()
    {
        if (x0 == 0) goto B2;
        // cmp w8, #1
        TailCall(Sekai.ScreenLayerHomeMemberIllustSettingPresenter.SetupView);

    B2:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    public override void OnWillExit()
    {
        ScreenLayer.ScreenWillExitDone(/* … */);
        if (x0 == 0) goto B3;
        ScreenLayerHomeMemberIllustSettingPresenter.HasSlotChange(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        TailCall(Sekai.ScreenLayerHomeMemberIllustSetting.ShowSaveConfirmDialog);

    B3:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void ShowSaveConfirmDialog()
    {
        // Generated implementations: 5, 972 bytes total.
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
        if (x21 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x22 == 0) goto B14;
        ScreenManager.ShowMultiButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B12;
        goto B13;

    B11:
        return;

    B12:

    B13:
        TailCall(Sekai.HomeMemberIllustSaveConfirmDialog.SetupSlotPreview);

    B14:
        UnresolvedCall();
    }

}
