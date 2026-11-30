// Sekai.UIPartsAnimationDotGroup
namespace Sekai;

class UIPartsAnimationDotGroup
{
    public UIPartsAnimationDotGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Play()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        if (x22 != 0) goto B8;
        goto B13;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B13;

    B8:
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x20 == 0) goto B13;
        _ = UnityEngine.Transform.localPosition;
        DG.Tweening.ShortcutExtensions.DOLocalJump(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B10;

    B12:
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B13:
        UnresolvedCall();
    }

    private void Start()
    {
        TailCall(Sekai.UIPartsAnimationDotGroup.Play);
    }

    public void Stop()
    {
        DG.Tweening.TweenExtensions.Kill(/* … */);
        TailCall(Unresolved);
    }

}
