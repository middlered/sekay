// Sekai.MusicScoreMaker.OutGame.SaveDraft.SaveDraftDeleteExecutor
namespace Sekai.MusicScoreMaker.OutGame.SaveDraft;

class SaveDraftDeleteExecutor
{
    public SaveDraftDeleteExecutor(int slotNo)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public override UniTask<SaveDraftResult> ExecuteAsync(CancellationToken ct)
    {
        // Async MoveNext: 1988 bytes, 90 blocks, 32 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.ConfirmMusicScoreDeleteAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.ShowMusicScoreDeleteCompleted x1
        // Async call: Sekai.Service.MusicScoreSaveDraftDeleteService..ctor x1
        // Async call: Sekai.Service.MusicScoreSaveDraftServiceBase<__Il2CppFullySharedGenericType>.ExecuteAsync x1
        // Async call: System.Object..ctor x3
        // Async call: System.String.Format x1
        // Generated implementations: 2, 2080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
