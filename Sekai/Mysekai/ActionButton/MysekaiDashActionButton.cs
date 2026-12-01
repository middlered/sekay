// Sekai.Mysekai.ActionButton.MysekaiDashActionButton
namespace Sekai.Mysekai.ActionButton;

class MysekaiDashActionButton
{
    public MysekaiDashActionButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if (x0 == 0) goto B3;
        UI.CustomImage.set_Alpha(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomImage.set_Alpha);

    B3:
        UnresolvedCall();
    }

    private void ChangeButtonColor(MysekaiDashActionButton.ButtonState state)
    {
        // Generated implementations: 1, 264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private void EffectActivate(bool immediately = false)
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ActionButton.MysekaiDashActionButton.ChangeButtonColor(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (w20 == 0) goto B13;
        if (x0 == 0) goto B13;
        DG.Tweening.TweenExtensions.Complete(/* … */);

    B13:
        if (x0 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        DG.Tweening.TweenExtensions.Restart(/* … */);

    B16:
        if (x0 == 0) goto B20;

    B17:
        TailCall(DG.Tweening.TweenExtensions.Restart);

    B18:
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DORotate(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B17;

    B20:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);
        TailCall(Unresolved);

    B21:
        UnresolvedCall();
    }

    private void EffectDeactivate(bool immediately = false)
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
        Mysekai.ActionButton.MysekaiDashActionButton.ChangeButtonColor(/* … */);
        DG.Tweening.TweenExtensions.Kill(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        if (x0 == 0) goto B13;
        UI.CustomImage.set_Alpha(/* … */);
        if (x0 == 0) goto B13;
        UI.CustomImage.set_Alpha(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (w19 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(DG.Tweening.TweenExtensions.Complete);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private Color GetIconColor(MysekaiDashActionButton.ButtonState state)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        // cmp w19, #1
        if (ArmCondition.NE) goto B2;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        return Result();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void HideWithAnimation()
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private void OnDestroy()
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
        if (x0 == 0) goto B8;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void OnPressInteractionOverride()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.NE) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        return;

    B12:
        Mysekai.ActionButton.MysekaiDashActionButton.ChangeButtonColor(/* … */);
        return;
    }

    private void OnReleaseInteractionOverride()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.NE) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        return;

    B12:
        Mysekai.ActionButton.MysekaiDashActionButton.ChangeButtonColor(/* … */);
        return;
    }

    private void ResetLineEffectAlpha()
    {
        if (x0 == 0) goto B3;
        UI.CustomImage.set_Alpha(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomImage.set_Alpha);

    B3:
        UnresolvedCall();
    }

    public void SetState(MysekaiDashActionButton.ButtonState state, bool effectImmediately = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        // cmp w22, w20
        if (ArmCondition.NE) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        return;

    B12:
        // cmp w20, #1
        if (ArmCondition.NE) goto B14;
        Mysekai.ActionButton.MysekaiDashActionButton.EffectActivate(/* … */);
        goto B15;

    B14:
        Mysekai.ActionButton.MysekaiDashActionButton.EffectDeactivate(/* … */);

    B15:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return;
    }

    public override void Setup(List<ValueTuple<PlayerActionButtonType, MysekaiUniqueID>> onShowButtonStack, Action onAction, CancellationToken cancellationToken)
    {
        // Generated implementations: 1, 228 bytes total.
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
        if (x20 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.MysekaiUtility.IsAllowedToChangeDashMode(/* … */);
        _ = UnityEngine.Component.gameObject;
        if ((w21 & (1UL << 0)) == 0) goto B16;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        Mysekai.ActionButton.MysekaiDashActionButton.SetState(/* … */);
        if (x0 == 0) goto B18;
        UI.CustomImage.set_Alpha(/* … */);
        if (x0 == 0) goto B18;
        UI.CustomImage.set_Alpha(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B18;
        TailCall(Unresolved);

    B16:
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public override void ShowObject(bool flag)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        Mysekai.ActionButton.MysekaiDashActionButton.SetState(/* … */);

    B7:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    public void ShowWithAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        Mysekai.ActionButton.MysekaiDashActionButton.EffectActivate(/* … */);
        goto B16;

    B15:
        Mysekai.ActionButton.MysekaiDashActionButton.EffectDeactivate(/* … */);

    B16:
        if (x0 == 0) goto B11;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    private void UpdateState(bool effectImmediately = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x20 == 0) goto B6;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiDashActionButton.SetState);

    B6:
        UnresolvedCall();
    }

}
