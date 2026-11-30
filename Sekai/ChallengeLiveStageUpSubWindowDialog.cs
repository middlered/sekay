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
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B3;
        TailCall(Sekai.SubWindowDialog.Close);

    B3:
        if (x0 == 0) goto B5;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public UniTask Setup(int characterId, int beforeRank, int afterRank)
    {
        // Async MoveNext: 1220 bytes, 78 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.RankUp.RankUpStage.Play x1
        // Async call: Sekai.RankUp.RankUpStage.Setup x1
        // Async call: Sekai.UserDataManager.CheckChallengeLivExStage x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
