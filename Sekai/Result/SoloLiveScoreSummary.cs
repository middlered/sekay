// Sekai.Result.SoloLiveScoreSummary
namespace Sekai.Result;

class SoloLiveScoreSummary
{
    public SoloLiveScoreSummary()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask PlayEndAnimation(CancellationToken token)
    {
        // Async MoveNext: 732 bytes, 34 blocks, 11 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenCallback..ctor x1
        // Async call: DG.Tweening.TweenSettingsExtensions.OnComplete<object> x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Generated implementations: 3, 784 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayGaugeAnimation(CancellationToken ct)
    {
        // Async MoveNext: 1032 bytes, 66 blocks, 29 conditional branches.
        // Async call: Sekai.Result.SoloLiveResultScoreGauge.EaseToTotalScore x1
        // Generated implementations: 2, 1044 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayStartAnimation(CancellationToken ct)
    {
        // Async MoveNext: 1044 bytes, 61 blocks, 28 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1056 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetData(SoloLiveScoreSummary.Data data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x19 == 0) goto B20;
        // cmp w9, #0
        System.String.Format(/* … */);
        if (x0 == 0) goto B20;
        AtlasImage.set_SpriteName(/* … */);
        // cmp w8, #0
        System.String.Format(/* … */);
        if (x22 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B7:
        if (x0 == 0) goto B20;
        AtlasImage.set_SpriteName(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B7;

    B9:
        ResultUtility.GetScoreRankImageName(/* … */);
        if (x21 == 0) goto B20;
        AtlasImage.set_SpriteName(/* … */);
        ResultUtility.GetScoreRankLineImageName(/* … */);
        if (x21 == 0) goto B20;
        AtlasImage.set_SpriteName(/* … */);
        ResultUtility.GetScoreRankColor(/* … */);
        if (x21 == 0) goto B20;
        CallIndirect(x9);
        if (x21 == 0) goto B20;
        Result.SoloLiveResultScoreGauge.SetupGaugeRank(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x21 == 0) goto B20;
        if (x0 == 0) goto B20;
        Core.Live.ScoreGaugeCalculator.CalculateGaugeProgress(/* … */);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        TailCall(Sekai.SoloLiveScoreSummarySEPlayer.Initialize);

    B20:
        UnresolvedCall();
    }

}
