// Sekai.UI.ShadowButtonTapEffect
namespace Sekai.UI;

class ShadowButtonTapEffect
{
    public ShadowButtonTapEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        _ = UnityEngine.Transform.localPosition;
        return;

    B2:
        UnresolvedCall();
    }

    private void KillPressTween()
    {
        if (x0 == 0) goto B3;
        if (w8 == 0) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B3:
        if (x0 == 0) goto B6;
        if (w8 == 0) goto B6;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B6:
        return;
    }

    public override void OnPressed()
    {
        if (x0 == 0) goto B3;
        if (w8 == 0) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B3:
        if (x0 == 0) goto B6;
        if (w8 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        _ = UnityEngine.Component.transform;
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions.DOLocalMoveY(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        TailCall(Unresolved);
    }

    public override void OnReleased()
    {
        if (x0 == 0) goto B3;
        if (w8 == 0) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B3:
        if (x0 == 0) goto B6;
        if (w8 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        _ = UnityEngine.Component.transform;
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions.DOLocalMoveY(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        TailCall(Unresolved);
    }

    protected override float get_FadeInTime()
    {
        return Result();
    }

    protected override float get_FadeOutTime()
    {
        return Result();
    }

}
