// Sekai.UI.ShadowButtonTapEffect
namespace Sekai.UI;

class ShadowButtonTapEffect
{
    public ShadowButtonTapEffect()
    {
        TailCall(Sekai.UI.ButtonViewInteractionBase..ctor);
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
        if (x8 == 0) goto B3;
        // cmp w9, #1
        if (ArmCondition.NE) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B3:
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B6:
        return;
    }

    public override void OnPressed()
    {
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B3:
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B3:
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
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
