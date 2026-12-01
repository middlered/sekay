// Sekai.ScreenLayerMysekaiDeliveryInformationPresenter
namespace Sekai;

class ScreenLayerMysekaiDeliveryInformationPresenter
{
    public ScreenLayerMysekaiDeliveryInformationPresenter()
    {
        TailCall(System.Object..ctor);
    }

    public void ChangeView()
    {
        if (x0 == 0) goto B8;
        ScreenLayerMysekaiDeliveryInformationView.Dispose(/* … */);
        if (x0 == 0) goto B8;
        ScreenLayerMysekaiDeliveryInformationModel.LoadFixtures(/* … */);
        if (x0 == 0) goto B8;
        ScreenLayerMysekaiDeliveryInformationModel.LoadRewards(/* … */);
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        // cmp w10, w11
        if (ArmCondition.HS) goto B9;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerMysekaiDeliveryInformationView.UpdateView);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenLayerMysekaiDeliveryInformationView.Dispose);

    B5:
        UnresolvedCall();
    }

    private void OnClickInformationButton()
    {
        if (x0 == 0) goto B2;
        ScreenLayerMysekaiDeliveryInformationModel.GetTutorialSlideBundleName(/* … */);
        TailCall(Sekai.TutorialUtility.ShowTutorialSlide);

    B2:
        UnresolvedCall();
    }

    private void OnClickLeftButton()
    {
        if (x20 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B14;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B4:
        ScreenLayerMysekaiDeliveryInformationPresenter.ChangeView(/* … */);
        if (x19 != 0) goto B9;
        goto B12;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerMysekaiDeliveryInformationPresenter.ChangeView(/* … */);
        if (x19 == 0) goto B12;

    B9:
        if (x0 == 0) goto B12;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B12:
        UnresolvedCall();
    }

    private void OnClickRewardInfoButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp w9, w10
        if (ArmCondition.HS) goto B13;
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.MysekaiBirthdayRewardListDialog.Setup);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    private void OnClickRightButton()
    {
        if (x20 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B14;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B4:
        ScreenLayerMysekaiDeliveryInformationPresenter.ChangeView(/* … */);
        if (x19 != 0) goto B9;
        goto B12;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerMysekaiDeliveryInformationPresenter.ChangeView(/* … */);
        if (x19 == 0) goto B12;

    B9:
        if (x0 == 0) goto B12;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B12:
        UnresolvedCall();
    }

    public void OnInitComponent()
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LE) goto B4;
        TailCall(Sekai.ScreenLayerMysekaiDeliveryInformationPresenter.SetupSwitchButtons);

    B4:
        TailCall(Sekai.ScreenLayerMysekaiDeliveryInformationPresenter.ChangeView);

    B5:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerMysekaiDeliveryInformationView view, int[] birthdayPartyIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ScreenLayerMysekaiDeliveryInformationModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B6;
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B6:
        UnresolvedCall();
    }

    private void SetupSwitchButtons()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w9, #2
        if (ArmCondition.LT) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.ScreenLayerMysekaiDeliveryInformationView.SetupSwitchButtons);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

}
