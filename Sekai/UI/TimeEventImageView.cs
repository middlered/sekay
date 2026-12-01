// Sekai.UI.TimeEventImageView
namespace Sekai.UI;

class TimeEventImageView
{
    public TimeEventImageView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Close()
    {
        TailCall(DG.Tweening.TweenExtensions.Restart);
    }

    private void OnDestroy()
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        if (x19 == 0) goto B10;

    B4:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B4;

    B10:
        UnresolvedCall();
    }

    public void Play(TimeEventType timeEventType)
    {
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w20, #3
        if (ArmCondition.EQ) goto B22;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B21;
        // cmp w20, #1
        if (ArmCondition.NE) goto B23;
        if (x0 == 0) goto B18;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 != 0) goto B15;
        goto B18;

    B21:
        if (x0 == 0) goto B18;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 != 0) goto B15;
        goto B18;

    B22:
        if (x0 == 0) goto B18;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 != 0) goto B15;
        goto B18;

    B23:
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B18;

    B15:
        CallIndirect(x9);
        if (x0 == 0) goto B18;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.set_localScale(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Restart);

    B18:
        UnresolvedCall();
    }

    private void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetAutoKill<object>(/* … */);
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.UI.Graphic.rectTransform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetAutoKill<object>(/* … */);
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

}
