// Sekai.ScoreView
namespace Sekai;

class ScoreView
{
    public ScoreView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public float CalculateGaugeProgress(LiveScore score)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.Live.ScoreGaugeCalculator.CalculateGaugeProgress);

    B5:
        UnresolvedCall();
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

    B2:
        if (x0 == 0) goto B28;
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if (x0 == 0) goto B28;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x20 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        ColorUtility.Create(/* … */);
        ColorUtility.Create(/* … */);
        NumberView.Setup(/* … */);
        if (x20 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        ColorUtility.Create(/* … */);
        ColorUtility.Create(/* … */);
        NumberView.Setup(/* … */);
        if (x20 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        ColorUtility.Create(/* … */);
        ColorUtility.Create(/* … */);
        NumberView.Setup(/* … */);
        if (x20 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        ColorUtility.Create(/* … */);
        ColorUtility.Create(/* … */);
        NumberView.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x19 == 0) goto B28;
        TailCall(UnityEngine.Transform.set_localScale);

    B28:
        UnresolvedCall();
    }

    private void CreateAddScoreAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.localPosition;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.TweenMove>(/* … */);
        if (x22 == 0) goto B16;
        CP.TweenMove.Move(/* … */);
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B7:
        if (w8 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.TweenFloat>(/* … */);
        if (x22 == 0) goto B16;
        CP.Tween.SetEasing(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B11:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.DelayCall>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B14:
        // cmp w8, #2
        if (ArmCondition.LS) goto B17;
        UnresolvedCall();
        TailCall(Unresolved);

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(LiveMusicData musicData)
    {
        // Generated implementations: 2, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = UnityEngine.SpriteRenderer.size;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        ScoreView.SetupGaugeRankPosition(/* … */);
        ScoreView.SetupGaugeRankPosition(/* … */);
        ScoreView.SetupGaugeRankPosition(/* … */);
        ScoreView.SetupGaugeRankPosition(/* … */);
        if (x20 == 0) goto B8;
        Core.Live.ScoreGaugeCalculator.Create(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.localScale;
        // fcmp s1, #0.0
        UnresolvedCall();
        CallConstructor<CP.TweenFloat.ValueChangeCallback>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.Tween.Callback>(/* … */);
        UnresolvedCall();
        ScoreView.CreateAddScoreAnimation(/* … */);
        TailCall(Sekai.ScoreView.Clear);

    B8:
        UnresolvedCall();
    }

    private void SetupGaugeRankPosition(Transform t, float value)
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.localPosition;
        if (x19 == 0) goto B4;
        _ = UnityEngine.Transform.localPosition;
        // fcmp s8, s0
        // fcmp s8, #0.0
        TailCall(UnityEngine.Transform.set_localPosition);

    B4:
        UnresolvedCall();
    }

    public void SetupScore(LiveScore score)
    {
        TailCall(Sekai.ScoreView.UpdateScore);
    }

    private void UpdateAddNumberAlpha(float alpha)
    {
        if (x0 == 0) goto B25;
        // fcmp s0, s2
        // fcmp s0, #0.0
        // fcmp s2, s1
        if (ArmCondition.EQ) goto B12;
        if (x9 == 0) goto B25;
        // cmp w10, #1
        if (ArmCondition.LT) goto B30;
        // cmp x8, #2
        if (ArmCondition.HS) goto B6;
        goto B9;

    B6:

    B7:
        if (ArmCondition.NE) goto B7;
        if (x11 == 0) goto B30;

    B9:

    B10:
        if (ArmCondition.NE) goto B10;

    B30:
        NumberView.UpdateColor(/* … */);

    B12:
        if (x0 == 0) goto B25;
        // fcmp s0, s2
        // fcmp s0, #0.0
        // fcmp s1, s0
        if (ArmCondition.NE) goto B15;
        return;

    B15:
        if (x8 == 0) goto B25;
        // cmp w10, #1
        if (ArmCondition.LT) goto B24;
        // cmp x9, #2
        if (ArmCondition.HS) goto B19;
        goto B22;

    B19:

    B20:
        if (ArmCondition.NE) goto B20;
        if (x11 == 0) goto B24;

    B22:

    B23:
        if (ArmCondition.NE) goto B23;

    B24:
        TailCall(Sekai.NumberView.UpdateColor);

    B25:
        UnresolvedCall();
    }

    public void UpdateScore(ref LiveScore score, int addScore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B30;
        Core.Live.ScoreGaugeCalculator.CalculateGaugeProgress(/* … */);
        if (x0 == 0) goto B30;
        // cmp w8, w9
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if (x0 == 0) goto B30;
        NumberView.UpdateNumber(/* … */);
        if (x0 == 0) goto B30;
        NumberView.UpdateNumber(/* … */);
        // cmp w8, w21
        if (ArmCondition.EQ) goto B17;
        if (x8 == 0) goto B30;
        // cmp w21, w9
        if (ArmCondition.GE) goto B11;
        if (ArmCondition.HS) goto B35;
        goto B12;

    B11:

    B12:
        if (x0 == 0) goto B30;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        ColorUtility.GetScoreRankColor(/* … */);
        if (x22 == 0) goto B30;
        UnityEngine.SpriteRenderer.set_color(/* … */);

    B17:
        // cmp w19, #1
        if (ArmCondition.LT) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x21 == 0) goto B30;
        UnityEngine.Transform.set_localScale(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B30;
        UnityEngine.Transform.set_localScale(/* … */);

    B25:
        if (x8 == 0) goto B30;

    B27:
        // cmp w21, w9
        if (ArmCondition.GE) goto B31;
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        if (x8 != 0) goto B27;

    B30:
        UnresolvedCall();

    B31:
        if (x0 == 0) goto B30;
        NumberView.UpdateNumber(/* … */);
        if (x0 == 0) goto B30;
        TailCall(Sekai.NumberView.UpdateNumber);

    B34:
        return;

    B35:
        UnresolvedCall();
    }

}
