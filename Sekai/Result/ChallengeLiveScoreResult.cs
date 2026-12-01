// Sekai.Result.ChallengeLiveScoreResult
namespace Sekai.Result;

class ChallengeLiveScoreResult
{
    public ChallengeLiveScoreResult()
    {
        TailCall(Sekai.Result.ResultScreenBase..ctor);
    }

    public UniTask PlayColorfulPassAnimation(CancellationToken token)
    {
        // Async MoveNext: 1112 bytes, 78 blocks, 31 conditional branches.
        // Async call: Sekai.ColorfulPassUtility.HasColorfulPass x1
        // Async call: Sekai.LiveResultChallengePointScreen.Play x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 2, 1124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayEndAnimation(CancellationToken token)
    {
        // Async MoveNext: 804 bytes, 39 blocks, 12 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions.DOLocalMoveX x1
        // Async call: DG.Tweening.TweenCallback..ctor x1
        // Async call: DG.Tweening.TweenSettingsExtensions.OnComplete<object> x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.Transform.get_localPosition x1
        // Generated implementations: 3, 856 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayGaugeCountUpFirst(CancellationToken token)
    {
        // Async MoveNext: 1620 bytes, 107 blocks, 45 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ChallengeLiveStageGauge.AddCountUp x1
        // Async call: Sekai.ChallengeLiveStageGauge.Countup x1
        // Async call: Sekai.ColorfulPassUtility.GetCurrentColorfulPass x1
        // Async call: Sekai.ColorfulPassUtility.HasColorfulPass x1
        // Generated implementations: 2, 1632 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayGaugeCountUpForColorfulPass(CancellationToken token)
    {
        // Async MoveNext: 1060 bytes, 65 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ChallengeLiveStageGauge.AddCountUp x1
        // Async call: Sekai.ColorfulPassUtility.GetCurrentColorfulPass x1
        // Async call: Sekai.ColorfulPassUtility.HasColorfulPass x1
        // Generated implementations: 2, 1072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayStartAnimation(CancellationToken token)
    {
        // Async MoveNext: 988 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Result.ResultScreenBase.SetActive x1
        // Generated implementations: 2, 1000 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetData(ChallengeLiveScoreResult.Data data)
    {
        UnresolvedCall();
        if (x19 == 0) goto B25;
        if (x0 == 0) goto B25;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B25;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B25;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B25;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B25;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B25;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B25;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B25;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        if (x0 != 0) goto B17;
        goto B25;

    B27:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B25;

    B17:
        UnityEngine.GameObject.SetActive(/* … */);

    B18:
        // cmp w8, w9
        if (ArmCondition.GE) goto B21;
        if (x0 == 0) goto B25;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);

    B21:
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        ChallengeLiveStageGauge.Setup(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B25;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B25:
        UnresolvedCall();
    }

    public void SetupAutoLiveView()
    {
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void SetupNormalView()
    {
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void ShowFastRateFlick(int fastCount, int lateCount, int flick)
    {
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B14;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B14;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B14;
        CallIndirect(x9);
        if (w9 == 0) goto B8;
        if (w8 == 0) goto B11;
        if (x0 == 0) goto B14;
        UI.ImageFilled.set_FillAmount(/* … */);
        return;

    B8:
        if (w8 == 0) goto B13;
        if (x0 != 0) goto B12;

    B14:
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B14;

    B12:
        UI.ImageFilled.set_FillAmount(/* … */);
        return;

    B13:
        if (x0 != 0) goto B12;
        goto B14;
    }

}
