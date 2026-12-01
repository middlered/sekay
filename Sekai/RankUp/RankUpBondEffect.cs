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
