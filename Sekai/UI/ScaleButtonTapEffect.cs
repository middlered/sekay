// Sekai.UI.ScaleButtonTapEffect
namespace Sekai.UI;

class ScaleButtonTapEffect
{
    public ScaleButtonTapEffect()
    {
        UnityEngine.AnimationCurve.Linear(/* … */);
        UnresolvedCall();
        UnityEngine.AnimationCurve.Linear(/* … */);
        UnresolvedCall();
        TailCall(Sekai.UI.ButtonViewInteractionBase..ctor);
    }

    public override void OnButtonViewDisabled()
    {
        UI.ButtonViewInteractionBase.OnButtonViewDisabled(/* … */);
        if (x0 == 0) goto B5;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B5:
        return;
    }

    public override void OnButtonViewEnabled()
    {
        UI.ButtonViewInteractionBase.OnButtonViewEnabled(/* … */);
        if (x0 == 0) goto B2;
        _ = UnityEngine.Transform.localScale;
        return;

    B2:
        UnresolvedCall();
    }

    public override void OnPressed()
    {
        UI.ButtonViewInteractionBase.OnPressed(/* … */);
        TailCall(Sekai.UI.ScaleButtonTapEffect.Play);
    }

    public override void OnReleased()
    {
        UI.ButtonViewInteractionBase.OnReleased(/* … */);
        TailCall(Sekai.UI.ScaleButtonTapEffect.Reset);
    }

    private void Play()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        TailCall(Unresolved);
    }

    private void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        TailCall(Unresolved);
    }

}
