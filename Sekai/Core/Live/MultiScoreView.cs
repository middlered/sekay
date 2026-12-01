// Sekai.Core.Live.MultiScoreView
namespace Sekai.Core.Live;

class MultiScoreView
{
    static MultiScoreView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public MultiScoreView()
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

    public void ChangeScoreCalculator(ScoreGaugeCalculator newCalculator)
    {
        TailCall(Unresolved);
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;

    B4:
        // cmp w20, w9
        if (ArmCondition.GE) goto B18;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x22 == 0) goto B17;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x8 == 0) goto B17;
        // cmp w20, w9
        if (ArmCondition.HS) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B12:
        if (x22 != 0) goto B16;
        goto B17;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B15:
        UnresolvedCall();
        if (x22 == 0) goto B17;

    B16:
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if (x8 != 0) goto B4;

    B17:
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B17;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x0 == 0) goto B17;
        NumberView.Setup(/* … */);
        if (x0 == 0) goto B17;
        NumberView.Setup(/* … */);
        if (x0 == 0) goto B17;
        NumberView.Setup(/* … */);
        if (x0 == 0) goto B17;
        NumberView.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x19 == 0) goto B17;
        TailCall(UnityEngine.Transform.set_localScale);

    B27:
        UnresolvedCall();
    }

    public void Setup(MultiLiveBootData bootData)
    {
        // Generated implementations: 2, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (w9 == 0) goto B15;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Core.Live.MultiScoreView.SetupGaugeRankPosition(/* … */);
        if (x8 == 0) goto B14;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B15;
        Core.Live.MultiScoreView.SetupGaugeRankPosition(/* … */);
        if (x8 == 0) goto B14;
        // cmp w9, #2
        if (ArmCondition.LS) goto B15;
        Core.Live.MultiScoreView.SetupGaugeRankPosition(/* … */);
        if (x8 == 0) goto B14;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B15;
        Core.Live.MultiScoreView.SetupGaugeRankPosition(/* … */);
        if (x20 == 0) goto B14;
        Core.Live.ScoreGaugeCalculator.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Core.Live.MultiScoreView.Clear);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void SetupGaugeRankPosition(Transform t, float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        _ = UnityEngine.Transform.localPosition;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s8, s4
        // fcmp s8, #0.0
        TailCall(UnityEngine.Transform.set_localPosition);

    B6:
        UnresolvedCall();
    }

    private void UpdateAddNumberAlpha(float alpha)
    {
        if (x0 == 0) goto B3;
        NumberView.UpdateAlpha(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.NumberView.UpdateAlpha);

    B3:
        UnresolvedCall();
    }

    public void UpdateScore(ref LiveScore[] multiScores, ScoreRank scoreRank, int addScore)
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
        if (x8 == 0) goto B38;
        // cmp w9, #1
        if (ArmCondition.LT) goto B9;
        if (x10 == 0) goto B38;

    B57:
        if (x8 == 0) goto B10;
        if (ArmCondition.NE) goto B57;
        goto B10;

    B9:

    B10:
        if (x0 == 0) goto B38;
        Core.Live.ScoreGaugeCalculator.CalculateMultiGaugeProgress(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B21;

    B14:
        // cmp w25, w9
        if (ArmCondition.GE) goto B22;
        // cmp w25, w9
        if (ArmCondition.GE) goto B22;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x24 == 0) goto B38;
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if (x8 != 0) goto B14;
        goto B38;

    B21:
        // cmp w8, #0
        if (ArmCondition.GT) goto B38;

    B22:
        if (x0 == 0) goto B38;
        NumberView.UpdateNumber(/* … */);
        if (x0 == 0) goto B38;
        NumberView.UpdateNumber(/* … */);
        if (x8 == 0) goto B38;
        // cmp w9, w21
        if (ArmCondition.LE) goto B28;
        if (ArmCondition.LS) goto B55;
        goto B29;

    B28:

    B29:
        if (x0 == 0) goto B38;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        ColorUtility.GetScoreRankColor(/* … */);
        if (x22 == 0) goto B38;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B54;
        if (x0 == 0) goto B38;

    B59:
        // cmp w21, w8
        if (ArmCondition.GE) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        DG.Tweening.TweenExtensions.Kill(/* … */);
        if (x0 != 0) goto B59;

    B38:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        if (w0 == 0) goto B65;
        // cmp w2, #1
        if (ArmCondition.LT) goto B62;
        System.Array.Clear(/* … */);

    B62:
        if ((w8 & (1UL << 0)) != 0) goto B64;

    B63:
        UnresolvedCall();

    B64:
        if (x21 == 0) goto B38;
        UnityEngine.Transform.set_localScale(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMoveX(/* … */);
        if (x21 == 0) goto B38;
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions.DOLocalMoveX(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (x21 == 0) goto B38;
        UnresolvedCall();
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (x21 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        NumberView.UpdateNumber(/* … */);
        if (x0 == 0) goto B38;
        NumberView.UpdateNumber(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        if (x20 == 0) goto B38;
        UnresolvedCall();

    B54:
        return;

    B65:
        if ((w8 & (1UL << 0)) == 0) goto B63;
        goto B64;

    B55:
        UnresolvedCall();
    }

}
