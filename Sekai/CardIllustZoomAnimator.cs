// Sekai.CardIllustZoomAnimator
namespace Sekai;

class CardIllustZoomAnimator
{
    public CardIllustZoomAnimator(string alphaTweenId)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private static Ease GetZoomEase(bool isZoomIn)
    {
        // cmp w0, #0
        return Result();
    }

    public void KillFrontAlpha()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(DG.Tweening.DOTween.Kill);
    }

    public static void TweenAnchoredPosition(RectTransform rect, Vector2 anchoredPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);
    }

    public void TweenFrontAlpha(bool isZoomIn, Action<float> setAlpha, TweenCallback onComplete)
    {
        // Generated implementations: 2, 68 bytes total.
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
        if (x23 == 0) goto B10;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        DG.Tweening.DOTween.Kill(/* … */);
        // cmp w19, #0
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetId<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B9;
        return;

    B9:
        TailCall(DG.Tweening.TweenSettingsExtensions.SetDelay<object>);

    B10:
        UnresolvedCall();
    }

    public static void TweenMemorialMovie(UIPartsCardIllustMemorialAnimation memorialAnimationParts, bool isZoomIn, Vector3 shrinkScale)
    {
        // Generated implementations: 1, 44 bytes total.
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
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B10;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B7:
        if (x8 == 0) goto B20;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B10:
        return;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B12:
        if (x21 == 0) goto B20;
        _ = CriMoviePlayer.Transform;
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B17:
        if (x0 == 0) goto B20;
        UIPartsCardIllustMemorialAnimation.SetCropEnabled(/* … */);

    B19:
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        // cmp w8, #0
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B20:
        UnresolvedCall();
    }

    public static void TweenSizeDelta(RectTransform rect, Vector2 sizeDelta, bool isZoomIn)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        DG.Tweening.ShortcutExtensions46.DOSizeDelta(/* … */);
        // cmp w19, #0
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);
    }

}
