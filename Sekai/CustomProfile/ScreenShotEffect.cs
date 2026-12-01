// Sekai.CustomProfile.ScreenShotEffect
namespace Sekai.CustomProfile;

class ScreenShotEffect
{
    public ScreenShotEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Awake()
    {
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    public void Play(Texture tex, Action onComplete)
    {
        // Generated implementations: 1, 28 bytes total.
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
        if (x19 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B32;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x0 == 0) goto B32;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        if (x0 == 0) goto B32;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (x0 == 0) goto B32;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B32;
        _ = UnityEngine.Transform.position;
        if (x22 == 0) goto B32;
        UnityEngine.Transform.set_position(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B32;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMoveX(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B32;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMoveY(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B32;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B32:
        UnresolvedCall();
    }

}
