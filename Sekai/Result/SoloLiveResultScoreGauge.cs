// Sekai.Result.SoloLiveResultScoreGauge
namespace Sekai.Result;

class SoloLiveResultScoreGauge
{
    public SoloLiveResultScoreGauge()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public Vector2 CalculateDimension()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        return Result();

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;

    B9:
        if (x19 == 0) goto B11;
        _ = UnityEngine.RectTransform.anchoredPosition;
        _ = UnityEngine.RectTransform.sizeDelta;
        return Result();

    B11:
        UnresolvedCall();
    }

    public void Clear()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public UniTask EaseToTotalScore(int score, float duration, CancellationToken ct, Action onFinished)
    {
        // Async MoveNext: 1000 bytes, 45 blocks, 13 conditional branches.
        // Async call: DG.Tweening.DOVirtual.Float x1
        // Async call: DG.Tweening.TweenCallback..ctor x1
        // Async call: DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: DG.Tweening.TweenSettingsExtensions.OnComplete<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.Core.Live.ScoreGaugeCalculator.CalculateGaugeProgress x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1096 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void Setup(int scoreS, int scoreA, int scoreB, int scoreC)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Result.SoloLiveResultScoreGauge.SetupGaugeRank(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.Live.ScoreGaugeCalculator.Create(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    public void Setup(MasterPlayLevelScore scoreInfo)
    {
        if (x1 == 0) goto B5;
        TailCall(Sekai.Result.SoloLiveResultScoreGauge.Setup);

    B5:
        UnresolvedCall();
    }

    public void Setup(ScoreGaugeCalculator calc)
    {
        Result.SoloLiveResultScoreGauge.SetupGaugeRank(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public void Setup(int totalScore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Result.SoloLiveResultScoreGauge.SetupGaugeRank(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.Live.ScoreGaugeCalculator.Create(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    private void SetupGaugeRank()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Result.SoloLiveResultScoreGauge.SetupGaugeRankPosition(/* … */);
        Result.SoloLiveResultScoreGauge.SetupGaugeRankPosition(/* … */);
        Result.SoloLiveResultScoreGauge.SetupGaugeRankPosition(/* … */);
        TailCall(Sekai.Result.SoloLiveResultScoreGauge.SetupGaugeRankPosition);
    }

    private void SetupGaugeRankPosition(RectTransform t, float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x19 == 0) goto B6;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s8, s0
        // fcmp s8, #0.0
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void UpdateTotalScore(int score)
    {
        if (x0 == 0) goto B3;
        Core.Live.ScoreGaugeCalculator.CalculateGaugeProgress(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

}
