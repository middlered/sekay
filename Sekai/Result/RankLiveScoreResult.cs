// Sekai.Result.RankLiveScoreResult
namespace Sekai.Result;

class RankLiveScoreResult
{
    public RankLiveScoreResult()
    {
        TailCall(Sekai.Result.ResultScreenBase..ctor);
    }

    public UniTask PlayCountUp(CancellationToken token)
    {
        // Async MoveNext: 1000 bytes, 51 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.RankLive.Result.RankLiveScoreResultSoundController.PlayResultCountUpLoopSe x1
        // Async call: Sekai.RankLive.Result.RankLiveScoreResultSoundController.PlayResultCountUpStopSe x1
        // Async call: Sekai.Result.RankLiveScoreResult.PlayCountUpPlayerScore x1
        // Async call: Sekai.Result.RankLiveScoreResult.PlayCountUpRivalScore x1
        // Generated implementations: 2, 1012 bytes total.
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

    public UniTask PlayCountUpPlayerScore(CancellationToken token)
    {
        // Async MoveNext: 676 bytes, 29 blocks, 10 conditional branches.
        // Async call: DG.Tweening.DOVirtual.Float x1
        // Async call: DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Generated implementations: 3, 792 bytes total.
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

    public UniTask PlayCountUpRivalScore(CancellationToken token)
    {
        // Async MoveNext: 676 bytes, 29 blocks, 10 conditional branches.
        // Async call: DG.Tweening.DOVirtual.Float x1
        // Async call: DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Generated implementations: 3, 792 bytes total.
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

    public UniTask PlayEndAnimation()
    {
        // Async MoveNext: 1020 bytes, 62 blocks, 26 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Result.RankLiveScoreResult.Unload x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1032 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayStartAnimation(CancellationToken token)
    {
        // Async MoveNext: 1000 bytes, 58 blocks, 25 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1012 bytes total.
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

    public UniTask PlayUpAnimation(CancellationToken token)
    {
        // Async MoveNext: 972 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Generated implementations: 2, 984 bytes total.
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

    public void SetData(RankLiveScoreResult.Data data)
    {
        UnresolvedCall();
        if (x0 == 0) goto B3;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B3;
        FillNumber.SetNumber(/* … */);
        Result.RankLiveScoreResult.SetupMusicInfo(/* … */);
        TailCall(Sekai.Result.RankLiveScoreResult.SetupWinLoseText);

    B3:
        UnresolvedCall();
    }

    private void SetupMusicInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UIPartsMusicDifficulty.Setup(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B6:
        if (x8 == 0) goto B19;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        MusicUtility.GetJacketResourceInfo(/* … */);
        if (w8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B11:
        if (w8 == 0) goto B18;

    B12:
        if (x19 == 0) goto B19;

    B13:
        TailCall(Sekai.UI.UITextureLoader.Load);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B15:
        return;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B18:
        UnresolvedCall();
        if (x19 != 0) goto B13;

    B19:
        UnresolvedCall();
    }

    private void SetupWinLoseText(RankLiveScoreResult.Data data)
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
        if (x20 == 0) goto B29;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        if (w8 != 0) goto B17;
        if (x0 == 0) goto B29;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B29;
        goto B14;

    B9:
        if (x0 == 0) goto B29;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 != 0) goto B14;
        goto B29;

    B12:
        if (x0 == 0) goto B29;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B29;

    B14:
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        TailJumpIndirect(x2);

    B17:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B19:
        if (w8 == 0) goto B27;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);
        return;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B29:
        UnresolvedCall();
    }

    private void Unload()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

}
