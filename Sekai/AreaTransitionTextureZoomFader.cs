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
        // Generated implementations: 3, 152 bytes total.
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
        if (w8 == 0) goto B6;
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
        goto B39;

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
        if (x0 == 0) goto B39;

    B6:
        if (x21 == 0) goto B39;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.UI.Graphic.rectTransform;
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        if (x21 == 0) goto B39;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        if (w8 == 0) goto B15;
        if (w8 == 0) goto B16;

    B13:
        if (x21 != 0) goto B17;
        goto B39;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B16:
        UnresolvedCall();
        if (x21 == 0) goto B39;

    B17:
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B39;
        UnityEngine.RectTransform.set_pivot(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B39;
        _ = UnityEngine.RectTransform.pivot;
        if (x0 == 0) goto B39;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B39;
        _ = UnityEngine.RectTransform.pivot;
        if (x0 == 0) goto B39;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B26;
        if (w8 == 0) goto B26;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x22 == 0) goto B39;
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (w8 == 0) goto B32;
        if (x21 != 0) goto B36;
        goto B33;

    B32:
        UnresolvedCall();
        if (x21 != 0) goto B36;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        UnresolvedCall();

    B36:
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        _ = ScreenManager.Instance;
        TailCall(CP.SystemUtility.DelayCall);

    B39:
        UnresolvedCall();
    }

    private void KillScaleTween()
    {
        if (x0 == 0) goto B3;
        if (w8 == 0) goto B3;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B3:
        return;
    }

    public void SetTexture(Texture tex)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B2:
        UnresolvedCall();
    }

}
