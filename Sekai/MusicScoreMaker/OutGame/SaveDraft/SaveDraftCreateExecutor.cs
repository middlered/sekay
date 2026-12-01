// Sekai.MusicScoreMaker.OutGame.SaveDraft.SaveDraftCreateExecutor
namespace Sekai.MusicScoreMaker.OutGame.SaveDraft;

class SaveDraftCreateExecutor
{
    public SaveDraftCreateExecutor(int slotNo, MusicScoreMakerData musicScoreData, string baseMusicScoreId, int baseMusicDifficultyId = -1)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override UniTask<SaveDraftResult> ExecuteAsync(CancellationToken ct)
    {
        // Async MoveNext: 3392 bytes, 162 blocks, 59 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ApiData.UserCustomMusicScoreDraftCreateRequest..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.CreateCompressedMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.ShowSaveDraftCompletedAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.SaveDraft.MusicScoreSaveDraftConfirmDialog.ShowAsync x1
        // Async call: Sekai.Service.MusicScoreSaveDraftCreateService..ctor x1
        // Async call: Sekai.Service.MusicScoreSaveDraftServiceBase<__Il2CppFullySharedGenericType>.ExecuteAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x4
        // Async call: System.String.Format x1
        // Generated implementations: 3, 3520 bytes total.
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
