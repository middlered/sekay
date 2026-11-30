// Sekai.ScreenLayerSupportContactTitlePresenter
namespace Sekai;

class ScreenLayerSupportContactTitlePresenter
{
    public ScreenLayerSupportContactTitlePresenter()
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

    public void EnableOperation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;

    B3:
        ScreenManager.EnableTapScreen(/* … */);
        if (x8 == 0) goto B8;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    private void OnErrorLaunchMailer()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;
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
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;

    B8:
        ScreenManager.EnableTapScreen(/* … */);
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B12:
        if (w8 == 0) goto B23;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B23:
        UnresolvedCall();
        goto B13;

    B24:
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
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;

    B3:
        ScreenManager.EnableTapScreen(/* … */);
        if (x8 == 0) goto B8;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public void Setup(ScreenLayerSupportContacTitletView view, SupportContactForm.Type type, MonoBehaviour tabEnabledParent, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayerSupportContactTitleModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B7;
        ScreenLayerSupportContacTitletView.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<iOSMailerLauncher>(/* … */);
        UnresolvedCall();
        CallConstructor<PluginBridge.MailerLauncher>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

}
