// Sekai.Mysekai.ScreenLayerMysekaiDeliveryView
namespace Sekai.Mysekai;

class ScreenLayerMysekaiDeliveryView
{
    public ScreenLayerMysekaiDeliveryView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B10;
        Mysekai.DeliveryActionButton.Dispose(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.MysekaiDeliveryCharacterCellGroup.Dispose(/* … */);
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        if (x0 == 0) goto B9;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void EnableDeliveryButton(bool isEnable)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void EnableInformationButton(bool isEnable)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    public void EnableMenuButton(bool isEnable)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiMenuUIContent.EnableMenuButton);

    B2:
        UnresolvedCall();
    }

    public void EnableSiteMap(bool isEnable)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiMenuUIContent.EnableSiteMap);

    B2:
        UnresolvedCall();
    }

    public void HideAddDeliveryText()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.Hide);

    B3:
        UnresolvedCall();
    }

    private void HideDashButton()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiDashActionButton.HideWithAnimation);

    B2:
        UnresolvedCall();
    }

    public void RegisterCharacterChangeAction(Action<int> action)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiDeliveryCharacterCellGroup.RegisterCharacterChangeAction);

    B2:
        UnresolvedCall();
    }

    public void RegisterDeliveryEndAction(Action onTapEnd)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.DeliveryActionButton.RegisterDeliveryEndAction);

    B2:
        UnresolvedCall();
    }

    public void RegisterDeliveryStartAction(Action onTapStart)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.DeliveryActionButton.RegisterDeliveryStartAction);

    B2:
        UnresolvedCall();
    }

    public void RemoveAllAndAddInformationListener(Action action)
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    public void SetActiveDeliveryContents(bool isActive)
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public void SetActiveInformationButton(bool isActive)
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    public void SetEnabledCharacterCellGroup(bool isEnabled)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiDeliveryCharacterCellGroup.SetEnabled);

    B2:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMenuUIContent.ContentData>(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.MysekaiMenuUIContent.Setup(/* … */);
        Mysekai.ScreenLayerMysekaiDeliveryView.SetupButtons(/* … */);
        if (w8 == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI);

    B7:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI);

    B8:
        UnresolvedCall();
    }

    private void SetupButtons()
    {
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        Mysekai.DeliveryActionButton.Setup(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiDashActionButton.ShowWithAnimation);

    B5:
        UnresolvedCall();
    }

    public void SetupCellGroup(List<MysekaiDeliveryCharacterCell.ViewData> cellViewDataList)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiDeliveryCharacterCellGroup.Setup);

    B2:
        UnresolvedCall();
    }

    private void SetupCommonUIContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMenuUIContent.ContentData>(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiMenuUIContent.Setup);

    B4:
        UnresolvedCall();
    }

    public void SetupDeliveryGaugeContents(float currentGaugeFill, int remainingCount, int memberBonus)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiDeliveryGaugeContents.Setup);

    B2:
        UnresolvedCall();
    }

    private void ShowDashButton()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiDashActionButton.ShowWithAnimation);

    B2:
        UnresolvedCall();
    }

    private void UnregisterAllButtonsAction()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.DeliveryActionButton.Dispose);

    B2:
        UnresolvedCall();
    }

    public void UpdateCellGroup(List<MysekaiDeliveryCharacterCell.ViewData> cellViewDataList)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiDeliveryCharacterCellGroup.UpdateView);

    B2:
        UnresolvedCall();
    }

    public void UpdateDeliveryGauge(float currentGaugeFill, int beforeRequirePoint, int afterRequirePoint, int beforeDeliveryPoint, int afterDeliveryPoint, float animationTime)
    {
        if (x0 == 0) goto B4;
        Mysekai.MysekaiDeliveryGaugeContents.UpdateFill(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.MysekaiDeliveryGaugeContents.UpdateRemainingPoint(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiDeliveryGaugeContents.UpdateAddedDeliveryPoint);

    B4:
        UnresolvedCall();
    }

    public void UpdateEnableButtons(DeliveryActionStateType state, MysekaiBirthdayDeliveryViewData selectedData)
    {
        if (x0 == 0) goto B8;
        // cmp w1, #0
        Mysekai.MysekaiDeliveryCharacterCellGroup.SetEnabled(/* … */);
        if (x0 == 0) goto B8;
        // cmp w19, #0
        Mysekai.MysekaiMenuUIContent.EnableMenuButton(/* … */);
        if (x0 == 0) goto B8;
        // cmp w19, #0
        Mysekai.MysekaiMenuUIContent.EnableSiteMap(/* … */);
        if (x21 == 0) goto B8;
        if (x0 == 0) goto B8;
        // cmp w8, #0
        // ccmp w19, #2, #2, gt
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        // cmp w19, #0
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
    }

}
