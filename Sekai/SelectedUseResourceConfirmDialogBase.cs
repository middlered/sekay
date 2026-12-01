// Sekai.SelectedUseResourceConfirmDialogBase
namespace Sekai;

class SelectedUseResourceConfirmDialogBase
{
    protected SelectedUseResourceConfirmDialogBase()
    {
        TailCall(Sekai.UseCurrencyDialog..ctor);
    }

    private void ExecuteSelectedViewAnimation(bool isOpen, float duration = 0)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        SelectedUseResourceConfirmDialogBase.OnInitialSelectedViewAnimation(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        DG.Tweening.DOTween.Sequence(/* … */);
        SelectedUseResourceConfirmDialogBase.GetContentHeightAnimationTween(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        SelectedUseResourceConfirmDialogBase.GetMessageBodyAnchorYTween(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        SelectedUseResourceConfirmDialogBase.GetSelectedViewAnchorYTween(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        // cmp w8, #0
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x22 == 0) goto B11;
        // cmp w28, #0
        _ = UnityEngine.RectTransform.anchoredPosition;
        DG.Tweening.ShortcutExtensions46.DOAnchorPosY(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        // cmp w28, #0
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B11:
        UnresolvedCall();
    }

    private Tween GetBottomUIPartsAnchorYTween(bool isOpen, float duration)
    {
        // cmp w8, #0
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        // cmp w20, #0
        _ = UnityEngine.RectTransform.anchoredPosition;
        DG.Tweening.ShortcutExtensions46.DOAnchorPosY(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B4:
        UnresolvedCall();
    }

    private Tween GetContentAnchorYAnimationTween(RectTransform rectTransform, float deltaY, float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        _ = UnityEngine.RectTransform.anchoredPosition;
        DG.Tweening.ShortcutExtensions46.DOAnchorPosY(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B4:
        UnresolvedCall();
    }

    private Tween GetContentHeightAnimationTween(bool isOpen, float duration)
    {
        // Generated implementations: 2, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #0
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.To(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);
    }

    private Tween GetMessageBodyAnchorYTween(bool isOpen, float duration)
    {
        if (x0 == 0) goto B5;
        // cmp w9, #0
        _ = TMPro.TMP_Text.rectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x20 == 0) goto B5;
        // cmp w19, #0
        _ = UnityEngine.RectTransform.anchoredPosition;
        DG.Tweening.ShortcutExtensions46.DOAnchorPosY(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B5:
        UnresolvedCall();
    }

    private Tween GetSelectedViewAnchorYTween(bool isOpen, float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x8, x1
        if (ArmCondition.NE) goto B10;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B9;
        // cmp w19, #0
        _ = UnityEngine.RectTransform.anchoredPosition;
        DG.Tweening.ShortcutExtensions46.DOAnchorPosY(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private Tween GetSelectedViewFadeTween(bool isOpen, float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #0
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);
    }

    public override void OnClickCheckBox(bool useJewel)
    {
        UseCurrencyDialog.GetExecuteGachaBehavior(/* … */);
        UseCurrencyDialog.SetupText(/* … */);
        CallIndirect(x9);
        // cmp w9, #1
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.activeSelf;
        SelectedUseResourceConfirmDialogBase.ExecuteSelectedViewAnimation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        goto B7;

    B4:
        if (w8 == 0) goto B7;

    B5:
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B7:
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    private void OnCompleteSelectedViewAnimation(bool isOpen)
    {
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    private void OnInitialSelectedViewAnimation()
    {
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B6:
        UnresolvedCall();
    }

    protected override void OnSetup(MasterGacha masterGacha, MasterGachaBehavior masterBehavior)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        if (x8 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        CallIndirect(x9);

    B7:
        _ = UseCurrencyDialog.LocalSettings;
        if (x21 == 0) goto B27;
        if (x0 == 0) goto B27;
        ApplicationLocalSettings.IsPriorityPaidJewelGacha(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x24 == 0) goto B27;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B27;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B14:
        CallIndirect(x9);
        if (w22 == 0) goto B46;
        _ = MasterGacha.ExistAnyGachaBonus;
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:

    B19:
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        if (w21 == 0) goto B22;
        goto B23;

    B22:

    B23:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B26:
        System.Object.GetType(/* … */);
        if (x0 != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        CallIndirect(x9);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B30:
        if (w8 == 0) goto B38;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B32;
        goto B33;
    }

    public void RemoveAllAndAddSelectButtonListener(Action action)
    {
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    protected override void SetBalloon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B23;
        _ = MasterGacha.Type;
        // cmp w8, #2
        if (ArmCondition.NE) goto B6;
        GachaUtility.GetBeginnerGachaEndTime(/* … */);
        goto B8;

    B6:
        if (x0 == 0) goto B23;

    B8:
        if (x8 == 0) goto B23;
        CallIndirect(x9);
        if (x8 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B14:
        if (x0 == 0) goto B23;
        UIPartsBalloon.set_Enable(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        System.DateTime.ToString(/* … */);
        System.String.Format(/* … */);
        if (x19 == 0) goto B23;
        UIPartsBalloon.set_MessageText(/* … */);

    B13:
        return;

    B23:
        UnresolvedCall();
    }

    private UniTask WaitSetupLayout(Action onFinish)
    {
        // Async MoveNext: 592 bytes, 30 blocks, 12 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Generated implementations: 2, 604 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
