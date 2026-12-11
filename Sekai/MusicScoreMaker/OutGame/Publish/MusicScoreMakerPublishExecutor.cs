// Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishExecutor
namespace Sekai.MusicScoreMaker.OutGame.Publish;

class MusicScoreMakerPublishExecutor
{
    public MusicScoreMakerPublishExecutor(MusicScorePreviewPlayData previewPlayData, MusicScoreMakerData musicScoreData, string baseMusicScoreId, MusicDifficulty recommendedDifficulty)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<bool> ExecuteAsync(CancellationToken ct)
    {
        // Async MoveNext: 1500 bytes, 65 blocks, 20 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishConfirmDialog.ShowAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishExecutor.ExecuteRequestAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishExecutor.ShowPublishCompletedDialogAsync x1
        // Async call: System.String.IsNullOrEmpty x1
        // Generated implementations: 2, 1592 bytes total.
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

    private UniTask<UserCustomMusicScorePublishedResponse> ExecuteRequestAsync(MusicScorePublishRequestData requestData)
    {
        // Async MoveNext: 2748 bytes, 178 blocks, 58 conditional branches.
        // Async call: Sekai.ApiData.UserCustomMusicScorePublishRequest..ctor x1
        // Async call: Sekai.MusicScoreMaker.Common.GZipJsonHelper.CompressJsonToString x2
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.NoteAndComboCountInfo.Calculate x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Utilities.DeepCopyHelper.ToJsonString<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.MusicScoreMaker.OutGame.Publish.CustomMusicScoreDerivationWorkNotUpdatedException.GetLocalizedMessage x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x3
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: Sekai.Service.CustomMusicScorePublishedService..ctor x1
        // Async call: Sekai.Service.CustomMusicScorePublishedService.ExecuteAsync x1
        // Async call: Sekai.WordingManager.Get x2
        // Async call: System.Enum.ToString x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 2840 bytes total.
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

    private UniTask<bool> ShowPublishCompletedDialogAsync(UserCustomMusicScorePublishedResponse publishedResponse, CancellationToken ct)
    {
        // Async MoveNext: 1668 bytes, 98 blocks, 36 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterMusicAll x1
        // Async call: Sekai.MasterMusicAllModel..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishCompletedDialog.ShowAsync x1
        // Async call: Sekai.MusicUtility.GetJacketResourceInfo x1
        // Async call: System.Enum.TryParse<__Il2CppFullySharedGenericStructType> x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 1760 bytes total.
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
