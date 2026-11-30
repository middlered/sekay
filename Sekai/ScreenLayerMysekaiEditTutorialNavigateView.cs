// Sekai.ScreenLayerMysekaiEditTutorialNavigateView
namespace Sekai;

class ScreenLayerMysekaiEditTutorialNavigateView
{
    public ScreenLayerMysekaiEditTutorialNavigateView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AdjustCollider(float posx, float posy, float width, float height)
    {
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B6;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x20 == 0) goto B6;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x20 == 0) goto B6;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x19 == 0) goto B6;
        _ = UnityEngine.RectTransform.sizeDelta;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B6:
        UnresolvedCall();
    }

    public void Initialize(Vector2 screenSize)
    {
        TailCall(Sekai.ScreenLayerMysekaiEditTutorialNavigateView.Reset);
    }

    public void PlaySwipeNavigate(Vector2 from, Vector2 to)
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x21 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B15;
        if (w8 == 0) goto B16;

    B10:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x22 == 0) goto B17;
        UnityEngine.Transform.set_rotation(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnStart<object>(/* … */);
        if (x19 == 0) goto B17;
        _ = UnityEngine.RectTransform.sizeDelta;
        DG.Tweening.ShortcutExtensions46.DOSizeDelta(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B16:
        UnresolvedCall();
        goto B10;

    B17:
        UnresolvedCall();
    }

    public void PlayTapNavigate(Vector2 pos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B11;
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B11:
        UnresolvedCall();
    }

    public void Reset()
    {
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        UnresolvedCall();
    }

    public void SetupCircle(Vector2 pos)
    {
        if (x0 == 0) goto B13;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B13;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B13;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectTransform.sizeDelta;
        TailCall(Sekai.ScreenLayerMysekaiEditTutorialNavigateView.AdjustCollider);

    B13:
        UnresolvedCall();
    }

    public void SetupRect(Rect rect)
    {
        if (x0 == 0) goto B11;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B11;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B11;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.ScreenLayerMysekaiEditTutorialNavigateView.AdjustCollider);

    B11:
        UnresolvedCall();
    }

    public void StopFingerNavigate()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

}
