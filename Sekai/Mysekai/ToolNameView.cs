// Sekai.Mysekai.ToolNameView
namespace Sekai.Mysekai;

class ToolNameView
{
    public ToolNameView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void HideAnimation(float fadeTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    private void ShowAndHideToolNameAnimation()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        UI.UIPartsMarquee.Init(/* … */);
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.AppendCallback);

    B10:
        UnresolvedCall();
    }

    public void ShowAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        UI.UIPartsMarquee.Init(/* … */);
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B10:
        UnresolvedCall();
    }

    public void UpdateToolName(MasterMysekaiTool masterTool, bool isHide = false)
    {
        if (w2 == 0) goto B2;
        Mysekai.ToolNameView.ShowAndHideToolNameAnimation(/* … */);
        goto B3;

    B2:
        Mysekai.ToolNameView.ShowAnimation(/* … */);

    B3:
        if (x20 == 0) goto B5;
        TailCall(Sekai.Mysekai.ToolNameView.UpdateToolNameFrame);

    B5:
        UnresolvedCall();
    }

    private void UpdateToolNameFrame(string toolName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        _ = UnityEngine.Component.transform;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B10;
        if (x0 == 0) goto B15;
        // cmp x9, x8
        if (ArmCondition.NE) goto B15;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B15;
        UI.UIPartsMarquee.set_EnableMarquee(/* … */);
        if (x0 == 0) goto B15;
        goto B14;

    B10:
        if (x0 == 0) goto B15;
        // cmp x9, x8
        if (ArmCondition.NE) goto B15;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B15;
        UI.UIPartsMarquee.set_EnableMarquee(/* … */);
        if (x0 == 0) goto B15;

    B14:
        TailCall(Sekai.UI.UIPartsMarquee.Init);

    B15:
        UnresolvedCall();
    }

}
