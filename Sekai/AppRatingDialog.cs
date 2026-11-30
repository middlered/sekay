// Sekai.AppRatingDialog
namespace Sekai;

class AppRatingDialog
{
    public AppRatingDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void OnClickNotSatisfied()
    {
        TailCall(Sekai.AppRatingDialog.OpenOninionDialog);
    }

    protected override void OnClickOK()
    {
        AppRatingDialog.OpenRatingNativeDialog(/* … */);
        TailJumpIndirect(x2);
    }

    private void OpenFeedbackSendCompleteDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void OpenFeedbackUrl()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = EnvironmentConfig.SekaiWebDomain;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        UnresolvedCall();
        System.String.Format(/* … */);
        _ = EnvironmentConfig.ClientVersion;
        System.String.Format(/* … */);
        _ = UnityEngine.SystemInfo.operatingSystem;
        System.String.Format(/* … */);
        _ = UnityEngine.SystemInfo.deviceModel;
        System.String.Format(/* … */);
        System.String.Format(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        if (w8 == 0) goto B17;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B17;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B17;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B17;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B17;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B17;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x0 == 0) goto B18;
        System.String.Replace(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Application.OpenURL(/* … */);
        AppRatingDialog.OpenFeedbackSendCompleteDialog(/* … */);
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    private void OpenOninionDialog()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void OpenRatingNativeDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterConfigToString(/* … */);
        UnityEngine.iOS.Device.RequestStoreReview(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Application.OpenURL(/* … */);

    B7:
        TailCall(Sekai.AppRatingDialog.OpenRatingThanksDialog);

    B8:
        UnresolvedCall();
    }

    private void OpenRatingThanksDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.RatingThanksDialog.Setup);

    B8:
        UnresolvedCall();
    }

    public void SetUp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);
    }

}
