// Sekai.HomeAreaInfo
namespace Sekai;

class HomeAreaInfo
{
    public HomeAreaInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void FadeIn()
    {
        // Generated implementations: 2, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        HomeAreaInfo.Init(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        TweenBase.SetCallback(/* … */);
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        _ = UnityEngine.CanvasGroup.alpha;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B10:
        UnresolvedCall();
    }

    public void FadeInAndOut()
    {
        // Generated implementations: 2, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        HomeAreaInfo.Init(/* … */);
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);
    }

    public void FadeOut()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        TweenBase.ClearCallback(/* … */);
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        _ = UnityEngine.CanvasGroup.alpha;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B10:
        UnresolvedCall();
    }

    private void Init()
    {
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        // fcmp s1, s0
        if (x0 == 0) goto B20;
        _ = TMPro.TMP_Text.transform;
        if (w8 == 0) goto B5;
        if (x20 != 0) goto B8;
        goto B20;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B20;

    B8:
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B20;
        _ = TMPro.TMP_Text.transform;
        if (x0 == 0) goto B20;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (w8 == 0) goto B15;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B18;
        goto B20;

    B15:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;

    B18:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.HomeAreaInfo.SetMarquee);

    B20:
        UnresolvedCall();
    }

    private void PlayLoopAnimation1()
    {
        // Generated implementations: 4, 120 bytes total.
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnStart<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.PrependCallback(/* … */);
        DG.Tweening.TweenSettingsExtensions.PrependInterval(/* … */);
        if (x0 == 0) goto B12;
        _ = TMPro.TMP_Text.transform;
        DG.Tweening.ShortcutExtensions.DOLocalMoveX(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.InsertCallback(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x21 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        UnresolvedCall();

    B11:
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B12:
        UnresolvedCall();
    }

    private void PlayLoopAnimation2()
    {
        // Generated implementations: 4, 120 bytes total.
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnStart<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.PrependCallback(/* … */);
        DG.Tweening.TweenSettingsExtensions.PrependInterval(/* … */);
        if (x0 == 0) goto B12;
        _ = TMPro.TMP_Text.transform;
        DG.Tweening.ShortcutExtensions.DOLocalMoveX(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.InsertCallback(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x21 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        UnresolvedCall();

    B11:
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B12:
        UnresolvedCall();
    }

    public void SetAreaName(string text)
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        TailCall(Sekai.HomeAreaInfo.Init);

    B2:
        UnresolvedCall();
    }

    private void SetMarquee()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        if (w8 == 0) goto B19;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B30;
        UnityEngine.Object.set_name(/* … */);
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        if (x20 == 0) goto B30;
        CallIndirect(x9);
        if (x0 == 0) goto B30;
        UnityEngine.Object.set_name(/* … */);
        if (x0 == 0) goto B30;
        _ = TMPro.TMP_Text.transform;
        if (x0 == 0) goto B30;
        _ = TMPro.TMP_Text.transform;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Transform.localPosition;
        if (x20 == 0) goto B30;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        HomeAreaInfo.PlayLoopAnimation1(/* … */);
        return;

    B19:
        if (x0 == 0) goto B30;
        _ = TMPro.TMP_Text.transform;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x20 == 0) goto B30;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B30;
        _ = TMPro.TMP_Text.transform;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x19 == 0) goto B30;
        TailCall(UnityEngine.Transform.set_localPosition);

    B30:
        UnresolvedCall();
    }

    private void Start()
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.RectTransform.sizeDelta;
        return;

    B2:
        UnresolvedCall();
    }

    public void VisibleCover(bool visible)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
