// Sekai.RankUp.RankUpCommonTitle
namespace Sekai.RankUp;

class RankUpCommonTitle
{
    public RankUpCommonTitle()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        Extensions.AnimatorExtensions.PlayAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B4:
        return;
    }

    public UniTask PlayAnimation(CancellationToken token)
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

}
