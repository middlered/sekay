// Sekai.BondRankUpDialog
namespace Sekai;

class BondRankUpDialog
{
    public BondRankUpDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Close()
    {
        if (x8 == 0) goto B6;
        if ((w9 & (1UL << 0)) == 0) goto B3;
        RankUp.RankUpBond.DestroyLive2D(/* … */);
        TailCall(Sekai.SubWindowDialog.Close);

    B3:
        if (x0 == 0) goto B5;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public UniTask Setup(int characterId1, int characterId2, int beforeRank, int afterRank)
    {
        // Async MoveNext: 1776 bytes, 117 blocks, 46 conditional branches.
        // Async call: Sekai.RankUp.RankUpBond.Play x1
        // Async call: Sekai.RankUp.RankUpBond.Setup x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Canvas.get_sortingOrder x1
        // Async call: UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1788 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
