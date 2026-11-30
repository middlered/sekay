// Sekai.Mysekai.HarvestButtonInteraction
namespace Sekai.Mysekai;

class HarvestButtonInteraction
{
    public HarvestButtonInteraction()
    {
        TailCall(Sekai.UI.GraphicButtonTapEffect..ctor);
    }

    private void ActiveCover(bool active)
    {
        if (w1 == 0) goto B3;
        _ = UI.ButtonViewInteractionBase.FadeInTime;
        if (x0 != 0) goto B4;
        goto B5;

    B3:
        _ = UI.ButtonViewInteractionBase.FadeOutTime;
        if (x0 == 0) goto B5;

    B4:
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        TailCall(Unresolved);
    }

    public override void OnPressed()
    {
        UI.GraphicButtonTapEffect.OnPressed(/* … */);
        _ = UI.ButtonViewInteractionBase.FadeInTime;
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        return;
    }

    public override void OnReleased()
    {
        UI.GraphicButtonTapEffect.OnReleased(/* … */);
        _ = UI.ButtonViewInteractionBase.FadeOutTime;
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        return;
    }

    public bool get_IsPress()
    {
        return Result();
    }

    public Action get_OnPressButton()
    {
        return Result();
    }

    public void set_IsPress(bool value)
    {
        return;
    }

    public void set_OnPressButton(Action value)
    {
        TailCall(Unresolved);
    }

}
