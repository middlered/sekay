// Sekai.RankUp.RankUpStage
namespace Sekai.RankUp;

class RankUpStage
{
    public RankUpStage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if (x0 == 0) goto B3;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    public UniTask Play(CancellationToken token)
    {
        // Async MoveNext: 1140 bytes, 71 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.RankUp.RankUpCommonTitle.PlayAnimation x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Generated implementations: 2, 1152 bytes total.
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

    public UniTask Setup(int beforeRank, int afterRank, bool afterStageIsEx = false)
    {
        // Async MoveNext: 476 bytes, 27 blocks, 11 conditional branches.
        // Async call: Sekai.ChallengeLiveStageBadge.Setup x2
        // Generated implementations: 2, 488 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_CompleteAnimation()
    {
        return Result();
    }

}
