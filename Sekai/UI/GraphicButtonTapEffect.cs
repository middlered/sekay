// Sekai.UI.GraphicButtonTapEffect
namespace Sekai.UI;

class GraphicButtonTapEffect
{
    public GraphicButtonTapEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual void Awake()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        PaletteUtility.GetColor(/* … */);
        UI.GraphicButtonTapEffect.SetDefaultColor(/* … */);
        PaletteUtility.GetColor(/* … */);
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;

    B6:

    B7:
        return;
    }

    private void FadeIn(float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions46.DOColor(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B5:
        DG.Tweening.ShortcutExtensions46.DOColor(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B7:
        return;
    }

    private void FadeOut(float duration, Action onComplete)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions46.DOColor(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B10:
        DG.Tweening.ShortcutExtensions46.DOColor(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B12:
        return;

    B4:
        UnresolvedCall();
    }

    public override void KillFadeTween()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        if (x0 == 0) goto B4;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B4:
        return;
    }

    public override void OnPressed()
    {
        CallIndirect(x9);
        TailCall(Sekai.UI.GraphicButtonTapEffect.FadeIn);
    }

    public override void OnReleased()
    {
        CallIndirect(x9);
        TailCall(Sekai.UI.GraphicButtonTapEffect.FadeOut);
    }

    public void RefreshColor()
    {
        PaletteUtility.GetColor(/* … */);
        UI.GraphicButtonTapEffect.SetDefaultColor(/* … */);
        PaletteUtility.GetColor(/* … */);
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    public override void ResetInteraction()
    {
        PaletteUtility.GetColor(/* … */);
        UI.GraphicButtonTapEffect.SetDefaultColor(/* … */);
        PaletteUtility.GetColor(/* … */);
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    public void SetDefaultColor(Color defaultColor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;
        if (w8 == 0) goto B10;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B6:
        if (w8 == 0) goto B13;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B8:
        if (x0 == 0) goto B15;
        TailJumpIndirect(x2);

    B17:
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B11:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (w8 != 0) goto B7;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void SetEffectColor(Color effectColor)
    {
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    public void SetEffectGraphic(Graphic effectGraphic)
    {
        TailCall(Unresolved);
    }

}
