// Sekai.CommonBackground
namespace Sekai;

class CommonBackground
{
    public CommonBackground()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AlphaTween(bool endActive, Action<CrossFader.FinishedStatus> onFinished)
    {
        // Generated implementations: 4, 552 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);

    B9:
        if (x22 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B12:
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        DG.Tweening.DOTween.Kill(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.CanvasGroup.alpha;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        // cmp w28, #0
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetId<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnKill<object>);

    B29:
        goto B31;

    B30:
        // cmp x23, x8
        if (ArmCondition.GE) goto B12;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        if (x21 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B30;

    B27:
        UnresolvedCall();
    }

    public void Hide(Action<CrossFader.FinishedStatus> onFinished)
    {
        TailCall(Sekai.CommonBackground.AlphaTween);
    }

    public void Show(Action<CrossFader.FinishedStatus> onFinished)
    {
        TailCall(Sekai.CommonBackground.AlphaTween);
    }

}
