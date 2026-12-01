// Sekai.MusicScoreMaker.OutGame.SaveDraft.SaveDraftUpdateExecutor
namespace Sekai.MusicScoreMaker.OutGame.SaveDraft;

class SaveDraftUpdateExecutor
{
    public SaveDraftUpdateExecutor(int slotNo, UserCustomMusicScoreDraft musicScoreDraft, MusicScoreMakerData musicScoreData, string baseMusicScoreId, int baseMusicDifficultyId = -1)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override UniTask<SaveDraftResult> ExecuteAsync(CancellationToken ct)
    {
        // Async MoveNext: 3420 bytes, 171 blocks, 62 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ApiData.UserCustomMusicScoreDraftUpdateRequest..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.CreateCompressedMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.ShowSaveDraftCompletedAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.SaveDraft.MusicScoreSaveDraftConfirmDialog.ShowAsync x1
        // Async call: Sekai.Service.MusicScoreSaveDraftServiceBase<__Il2CppFullySharedGenericType>.ExecuteAsync x1
        // Async call: Sekai.Service.MusicScoreSaveDraftUpdateService..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x4
        // Async call: System.String.Format x1
        // Generated implementations: 3, 3548 bytes total.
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
