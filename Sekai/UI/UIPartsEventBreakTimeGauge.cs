// Sekai.UI.UIPartsEventBreakTimeGauge
namespace Sekai.UI;

class UIPartsEventBreakTimeGauge
{
    public UIPartsEventBreakTimeGauge()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CacheInitialPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        // cmp x9, x8
        if (w8 == 0) goto B20;

    B17:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B18:
        return;

    B19:
        if (w8 != 0) goto B17;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B8:
        if (x20 == 0) goto B6;
        _ = UnityEngine.RectTransform.anchoredPosition;
        return;

    B6:
        UnresolvedCall();
    }

    private void ChangeGaugeColor(bool isInBreak)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 0)) == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        goto B9;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        ColorUtility.Create(/* … */);

    B9:
        if (x21 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        // cmp w19, #0
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B12:
        UnresolvedCall();
    }

    private string FormatPercentageText(double value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public void Hide(bool useAnimation = true)
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        TailCall(Sekai.UI.UIPartsEventBreakTimeGauge.SetActive);
    }

    private void OnClickGauge()
    {
        if (x8 == 0) goto B7;
        CallIndirect(x9);
        if (x1 == 0) goto B6;
        UI.UIPartsEventBreakTimeGauge.UpdateBalloonMassage(/* … */);

    B6:

    B7:
        return;
    }

    private void OnClickInfoButton()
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
        TailCall(Sekai.EventBreakInfoDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (x0 == 0) goto B6;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B6:
        return;
    }

    private void SetActive(bool isActive, bool useAnimation = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.UIPartsEventBreakTimeGauge.CacheInitialPosition(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B5:
        return;

    B6:
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B8:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B11;
        TailCall(Sekai.UI.UIPartsEventBreakTimeGauge.SetPositionWithAnimation);

    B11:
        if (x22 == 0) goto B13;
        // cmp w19, #0
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B13:
        UnresolvedCall();
    }

    private void SetPositionWithAnimation(RectTransform rectTransform, bool isActive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B11:
        if (w22 == 0) goto B13;
        if (x20 == 0) goto B9;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        DG.Tweening.ShortcutExtensions46.DOAnchorPosY(/* … */);
        goto B14;

    B13:
        DG.Tweening.ShortcutExtensions46.DOAnchorPosY(/* … */);

    B14:
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private void SetPositionWithoutAnimation(RectTransform rectTransform, bool isActive)
    {
        if (x1 == 0) goto B5;
        // cmp w2, #0
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B5:
        UnresolvedCall();
    }

    public void SetupView(EventBreakTimeGaugeSetupConfig config)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
        UnresolvedCall();
        UI.UIPartsEventBreakTimeGauge.CacheInitialPosition(/* … */);
        if (x0 == 0) goto B20;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        if (x0 == 0) goto B20;
        UI.UIPartsCommonBalloon.Hide(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x8 == 0) goto B20;
        // fcmp s0, s1
        UI.UIPartsEventBreakTimeGauge.ChangeGaugeColor(/* … */);
        UI.UIPartsEventBreakTimeGauge.UpdateBreakRatioText(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        UI.UIPartsEventBreakTimeGauge.SetActive(/* … */);
        goto B19;

    B11:
        if (x0 == 0) goto B13;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B13:
        if (x0 == 0) goto B15;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B15:
        if (x0 == 0) goto B17;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B17:
        UI.UIPartsEventBreakTimeGauge.SetActive(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);

    B19:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B20:
        UnresolvedCall();
    }

    public void Show(bool useAnimation = true)
    {
        TailCall(Sekai.UI.UIPartsEventBreakTimeGauge.SetActive);
    }

    public void ShowBlinkEffect()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void UpdateBalloonMassage(EventBreakTimeViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        // fcmp s0, s1
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        if (x21 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B10:
        if (w8 == 0) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.GetFormat(/* … */);
        if (x19 == 0) goto B15;
        if (x0 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        CallIndirect(x9);

    B23:
        UI.UIPartsCommonBalloon.SetCanvas(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B26;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B26:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateBreakRatioText(EventBreakTimeViewData viewData)
    {
        // Generated implementations: 2, 380 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<UI.UIPartsEventBreakTimeGauge.<>c__DisplayClass32_0>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        goto B7;

    B6:

    B7:
        if (x21 == 0) goto B9;
        // fcmp s8, s0
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public void UpdateView(EventBreakTimeViewData viewData)
    {
        UI.UIPartsEventBreakTimeGauge.UpdateBreakRatioText(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = UnityEngine.CanvasGroup.blocksRaycasts;
        if (w0 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsEventBreakTimeGauge.UpdateBalloonMassage);

    B2:
        return;

    B4:
        UnresolvedCall();
    }

}
