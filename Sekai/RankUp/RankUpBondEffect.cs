// Sekai.RankUp.RankUpBondEffect
namespace Sekai.RankUp;

class RankUpBondEffect
{
    public RankUpBondEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask Play(CancellationToken token)
    {
        // Async MoveNext: 1016 bytes, 60 blocks, 27 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Generated implementations: 2, 1028 bytes total.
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

    public void SetUp(int before, int after)
    {
        if (x0 == 0) goto B3;
        UIPartsBondRankBadge.Setup(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsBondRankBadge.Setup);

    B3:
        UnresolvedCall();
    }

}
