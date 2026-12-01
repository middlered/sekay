// Sekai.AreaTransitionTextureZoomFader
namespace Sekai;

class AreaTransitionTextureZoomFader
{
    public AreaTransitionTextureZoomFader()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        // cmp x9, x8
        // cmp x9, x8
        TailCall(Unresolved);

    B4:
        TailCall(Unresolved);
    }

    public void FadeIn(float duration, Action onFinished)
    {
        // Generated implementations: 3, 164 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B10:
        UnresolvedCall();
    }

    public void FadeOut(float duration, Vector2 position, Action onFinished)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B37;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B37;

    B6:
        if (x21 == 0) goto B37;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.UI.Graphic.rectTransform;
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B37;
        if (x21 == 0) goto B37;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B13:
        if (x21 != 0) goto B17;
        goto B37;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B16:
        UnresolvedCall();
        if (x21 == 0) goto B37;

    B17:
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B37;
        UnityEngine.RectTransform.set_pivot(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B37;
        _ = UnityEngine.RectTransform.pivot;
        if (x0 == 0) goto B37;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B37;
        _ = UnityEngine.RectTransform.pivot;
        if (x0 == 0) goto B37;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x22 == 0) goto B37;
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (w8 == 0) goto B47;
        if (x1 == 0) goto B33;

    B46:
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (w8 == 0) goto B49;

    B38:
        _ = ScreenManager.Instance;
        TailCall(CP.SystemUtility.DelayCall);

    B47:
        UnresolvedCall();
        if (x1 != 0) goto B46;

    B33:
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (w8 != 0) goto B38;

    B49:
        UnresolvedCall();
        goto B38;

    B37:
        UnresolvedCall();
    }

    private void KillScaleTween()
    {
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B3:
        return;
    }

    public void SetTexture(Texture tex)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B5:
        UnresolvedCall();
    }

}
