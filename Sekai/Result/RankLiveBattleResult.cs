// Sekai.Result.RankLiveBattleResult
namespace Sekai.Result;

class RankLiveBattleResult
{
    public RankLiveBattleResult()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void HideResult(CancellationToken token)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Sekai.TweenAwaiterExtention.ToAwaiter);
    }

    public void SetData(RankLiveBattleResult.Data data)
    {
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void ShowResult()
    {
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B34:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B28;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        // cmp w8, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B28;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B15;
        if (w8 != 0) goto B16;
        TailCall(Sekai.RankLive.Result.RankLiveScoreResultSoundController.PlayWinSe);

    B15:
        TailCall(Sekai.RankLive.Result.RankLiveScoreResultSoundController.PlayDrawSe);

    B14:
        TailCall(Sekai.RankLive.Result.RankLiveScoreResultSoundController.PlayLoseSe);

    B16:
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B18:
        if (w8 == 0) goto B26;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        TailCall(CP.LogUtility.LogError);

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B28:
        UnresolvedCall();
    }

}
