// Sekai.Result.MultiLiveResultScoreGauge
namespace Sekai.Result;

class MultiLiveResultScoreGauge
{
    public MultiLiveResultScoreGauge()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Clear()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetMemberScore(int[] scoreArray)
    {
        if (x0 == 0) goto B11;
        Core.Live.ScoreGaugeCalculator.CalculateMultiGaugeProgress(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B9;

    B4:
        // cmp w21, w9
        if (ArmCondition.GE) goto B10;
        // cmp w21, w9
        if (ArmCondition.GE) goto B10;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x8 != 0) goto B4;
        goto B11;

    B9:
        // cmp w8, #0
        if (ArmCondition.GT) goto B11;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void Setup(int scoreS, int scoreA, int scoreB, int scoreC)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Result.MultiLiveResultScoreGauge.SetupGaugeRank(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.Live.ScoreGaugeCalculator.Create(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B7:
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        // cmp x20, x8
        if (ArmCondition.LT) goto B7;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(MultiLiveScoreData scoreInfo)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.Result.MultiLiveResultScoreGauge.Setup);

    B2:
        UnresolvedCall();
    }

    private void SetupGaugeRank()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B6:
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B14;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s9, s0
        // fcmp s9, #0.0
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B14;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s9, s0
        // fcmp s9, #0.0
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B14;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s9, s0
        // fcmp s9, #0.0
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x19 == 0) goto B14;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s9, s0
        // fcmp s9, #0.0
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B14:
        UnresolvedCall();
    }

    private void SetupGaugeRankPosition(RectTransform t, float value)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x19 == 0) goto B3;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s8, s0
        // fcmp s8, #0.0
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B3:
        UnresolvedCall();
    }

}
