// Sekai.ChallengeLiveStageUpSubWindowDialog
namespace Sekai;

class ChallengeLiveStageUpSubWindowDialog
{
    public ChallengeLiveStageUpSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Close()
    {
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        TailCall(Sekai.SubWindowDialog.Close);

    B3:
        if (x0 == 0) goto B11;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public UniTask Setup(int characterId, int beforeRank, int afterRank)
    {
        // Async MoveNext: 1176 bytes, 75 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.RankUp.RankUpStage.Play x1
        // Async call: Sekai.RankUp.RankUpStage.Setup x1
        // Async call: Sekai.UserDataManager.CheckChallengeLivExStage x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
