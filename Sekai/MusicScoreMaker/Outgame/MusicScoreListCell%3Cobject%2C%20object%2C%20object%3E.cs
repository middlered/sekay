// Sekai.MusicScoreMaker.Outgame.MusicScoreListCell<object, object, object>
namespace Sekai.MusicScoreMaker.Outgame;

class MusicScoreListCell<object, object, object>
{
    protected MusicScoreListCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void ChangeHighlightDisplay(bool isHighlight)
    {
        if (x0 == 0) goto B4;
        MusicScoreMaker.Outgame.MusicScoreListCellContentsBase.ChangeVisible(/* … */);
        if (x0 == 0) goto B4;
        MusicScoreMaker.Outgame.MusicScoreListCellContentsBase.ChangeVisible(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public Sequence DoChangeHighlightDisplay(bool isHighlight, float duration)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        DG.Tweening.DOTween.Sequence(/* … */);
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        DG.Tweening.DOTween.Sequence(/* … */);
        if (x0 == 0) goto B9;

    B6:
        MusicScoreMaker.Outgame.MusicScoreListCellContentsBase.DoChangeHighlight(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B9;
        MusicScoreMaker.Outgame.MusicScoreListCellContentsBase.DoChangeHighlight(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public Tween DoMovePosition(float deltaY, float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x8, x1
        if (ArmCondition.NE) goto B7;

    B5:
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public void Initialize()
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B8;
        // cmp x9, x8
        if (w8 == 0) goto B9;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.RectTransform.set_pivot);

    B8:
        if (w8 != 0) goto B5;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void InitializeFadeAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        UnresolvedCall();
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B12;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B10:
        if (x0 == 0) goto B15;
        UnityEngine.CanvasGroup.set_alpha(/* … */);

    B12:
        if (x0 == 0) goto B15;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Transform.set_localScale);

    B15:
        UnresolvedCall();
    }

    public void MovePosition(float deltaY)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x8, x1
        if (ArmCondition.NE) goto B7;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public UniTask PlayFadeInAnimationAsync(float cellDelay, float underLineDelay, CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ResetFadeAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        UnresolvedCall();
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B12;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B10:
        if (x0 == 0) goto B17;
        UnityEngine.CanvasGroup.set_alpha(/* … */);

    B12:
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.Transform.set_localScale);

    B17:
        UnresolvedCall();
    }

    public void ResetNeutralView()
    {
        if (x0 == 0) goto B5;
        MusicScoreMaker.Outgame.MusicScoreListCellContentsBase.ChangeVisible(/* … */);
        if (x0 == 0) goto B5;
        MusicScoreMaker.Outgame.MusicScoreListCellContentsBase.ChangeVisible(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void ResetPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x8, x1
        if (ArmCondition.NE) goto B7;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public void SetActiveUnderLine(bool isActive)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public Vector2 get_HighlightedSize()
    {
        return Result();
    }

}
