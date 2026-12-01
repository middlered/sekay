// Sekai.Scripts.Mysekai.Site.SiteWipeController
namespace Sekai.Scripts.Mysekai.Site;

class SiteWipeController
{
    public SiteWipeController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        return;
    }

    public void FadeIn(float duration, Vector2 position, Action onFinished, float targetScale, float currentScale)
    {
        // Generated implementations: 3, 172 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;
        if (w8 == 0) goto B12;

    B7:
        if (x21 == 0) goto B13;

    B8:
        UnityEngine.Material.SetFloat(/* … */);
        Scripts.Mysekai.Site.SiteWipeController.SetPosition(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B11:
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B8;

    B13:
        UnresolvedCall();
    }

    public void FadeOut(float duration, Vector2 position, Action onFinished, float targetScale, float currentScale)
    {
        // Generated implementations: 3, 172 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;
        if (w8 == 0) goto B12;

    B7:
        if (x21 == 0) goto B13;

    B8:
        UnityEngine.Material.SetFloat(/* … */);
        Scripts.Mysekai.Site.SiteWipeController.SetPosition(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B11:
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B8;

    B13:
        UnresolvedCall();
    }

    private void Initialize()
    {
        return;
    }

    public void SetPosition(Vector2 position)
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        if (x20 != 0) goto B8;
        goto B10;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        if (x20 == 0) goto B10;

    B8:
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Material.SetFloat);

    B10:
        UnresolvedCall();
    }

}
