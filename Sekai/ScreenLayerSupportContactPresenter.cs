// Sekai.ScreenLayerSupportContactPresenter
namespace Sekai;

class ScreenLayerSupportContactPresenter
{
    public ScreenLayerSupportContactPresenter()
    {
        TailCall(System.Object..ctor);
    }

    private IMailerLauncher CreateMailerLauncher()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<iOSMailerLauncher>(/* … */);
        return Result();
    }

    private void DisableOperation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.DisableTapScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void EnableOperation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        ScreenManager.EnableTapScreen(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        // cmp w9, #1
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B16:
        UnresolvedCall();
    }

    private void OnErrorLaunchMailer()
    {
        if ((w8 & (1UL << 0)) == 0) goto B19;
        ScreenLayerSupportContactPresenter.EnableOperation(/* … */);
        if (x8 == 0) goto B13;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B3:
        if (w8 == 0) goto B15;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerSupportContactPresenter.EnableOperation(/* … */);
        if (x8 != 0) goto B2;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B15:
        UnresolvedCall();
        goto B4;

    B16:
        UnresolvedCall();
    }

    private void OnReadySendMail(string pageTitle, string contents)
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
        if (x8 == 0) goto B38;
        // cmp w8, #4
        if (ArmCondition.LO) goto B9;
        if (ArmCondition.NE) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (w8 == 0) goto B29;

    B7:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B30;
        goto B38;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        ApplicationLogger.CreateLogBinFile(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B23;

    B12:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B24;
        goto B38;

    B14:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B16:
        if (w8 == 0) goto B36;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B23:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B38;

    B24:
        ScreenManager.DisableTapScreen(/* … */);
        if (x8 == 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B38;
        goto B33;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B29:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B38;

    B30:
        ScreenManager.DisableTapScreen(/* … */);
        if (x8 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B38;

    B33:
        TailCall(Sekai.PluginBridge.MailerLauncher.Launch);

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B38:
        UnresolvedCall();
    }

    private void OnSuccessLaunchMailer()
    {
        TailCall(Sekai.ScreenLayerSupportContactPresenter.EnableOperation);
    }

    public void Setup(ScreenLayerSupportContactView view, SupportContactForm.Type type, MonoBehaviour tabEnabledParent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayerSupportContactModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B8;
        if (x0 == 0) goto B8;
        SupportContactForm.Initialize(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<iOSMailerLauncher>(/* … */);
        UnresolvedCall();
        CallConstructor<PluginBridge.MailerLauncher>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

}
