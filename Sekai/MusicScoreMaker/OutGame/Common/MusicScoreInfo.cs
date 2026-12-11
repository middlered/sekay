// Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo
namespace Sekai.MusicScoreMaker.OutGame.Common;

class MusicScoreInfo
{
    public MusicScoreInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Common.MusicScoreInfoModel>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private bool AdvancePreviewTime()
    {
        if (x0 == 0) goto B14;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.IsLiveMusicDownloaded;
        if (w0 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = Sound.IngameBGMPlayer.CurrentStatus;
        // cmp w0, #2
        if (ArmCondition.NE) goto B35;
        if (x0 == 0) goto B14;
        _ = Sound.IngameBGMPlayer.CurrentPositionSeconds;
        if (x0 == 0) goto B14;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.LiveMusicFillerSec;
        if (x0 == 0) goto B14;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.SyncPreviewTimeWithMusic);

    B35:
        _ = UnityEngine.Time.deltaTime;
        if (x19 == 0) goto B14;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.AddPreviewCurrentMusicTime);

    B14:
        UnresolvedCall();
    }

    private UniTask ApplyDetailInfoModeAsync(CancellationToken ct)
    {
        // Async MoveNext: 1284 bytes, 80 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.SetOnBackUIScreenForDetailInfo x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.ApplyDetailInfoMode x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1296 bytes total.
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

    public void ApplyMusicScoreData(MusicScoreData musicScoreData, bool prepareSyncPlayback = true)
    {
        if (x0 == 0) goto B8;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.ApplyMusicScoreData(/* … */);
        if (x0 == 0) goto B8;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoView.Refresh(/* … */);
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.PublishMusicScoreChangeEvents(/* … */);
        if (w21 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void CancelPrepareSyncPlayback()
    {
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    private UniTask ClearDetailInfoModeAsync(CancellationToken ct, bool playPreview = true)
    {
        // Async MoveNext: 1460 bytes, 112 blocks, 51 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x2
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.PrepareSyncPlaybackAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.PublishMusicScoreChangeEvents x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.ClearBaseMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.RefreshExcludingPreview x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoView.Hide x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.Refresh x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.RefreshContent x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.SetCurrentMusicTime x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 1472 bytes total.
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

    private void ClearMusicScoreChangeEvents()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Common.PreviewBackgroundVisibilityChangeEvent>(/* … */);
        if (x20 == 0) goto B5;
        OutGameEventDispatcher.Publish<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Common.DifficultyBackgroundChangeEvent>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Sekai.OutGameEventDispatcher.Publish<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
    }

    public UniTask CloseMusicScoreInfo()
    {
        // Async MoveNext: 1024 bytes, 65 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ClearDetailInfoModeAsync x1
        // Generated implementations: 2, 1036 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Dispose()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.ClearMusicScoreChangeEvents(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.DisposeIngameBGMPlayer(/* … */);
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoView.Dispose(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.Dispose);

    B4:
        UnresolvedCall();
    }

    private void DisposeIngameBGMPlayer(bool resumeOutGameBgm = true)
    {
        // cmp x0, #0
        // ccmp w1, #0, #4, ne
        if (ArmCondition.EQ) goto B8;
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.TryGetScreenLayerBgmType(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        // cmp w8, #9
        // ccmp w8, #0, #4, ne
        if (ArmCondition.NE) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B7;
        OutGameController.PlayBgm(/* … */);

    B7:

    B8:
        if (x0 == 0) goto B10;
        Sound.IngameBGMPlayer.Dispose(/* … */);

    B10:
        TailCall(Unresolved);
    }

    public UniTask FadeInAsync(float duration = 0.2, CancellationToken ct)
    {
        // Async MoveNext: 1088 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1100 bytes total.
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

    public UniTask FadeOutAsync(float duration = 0.2, CancellationToken ct)
    {
        // Async MoveNext: 1088 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1100 bytes total.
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

    public UniTask HandleMusicScoreDeletedAsync(string deletedId, string wordingKey)
    {
        // Async MoveNext: 1532 bytes, 97 blocks, 41 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ClearDetailInfoModeAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.PrepareSyncPlaybackAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.get_IsDetailInfoMode x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.ShowMusicScoreDeletedError x1
        // Generated implementations: 2, 1544 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void InitializeInAnimation()
    {
        if (x0 == 0) goto B10;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.InitializeInAnimation);

    B10:
        UnresolvedCall();
    }

    private UniTask OnBookMarkButtonClicked()
    {
        // Async MoveNext: 3444 bytes, 224 blocks, 96 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.DialogUtility.ShowCommonSubWindowDialog x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.HandleMusicScoreDeletedAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.PlayBookmarkAnimation x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.IsBookmarkCountLimitReached x1
        // Async call: Sekai.UI.CustomSelectableDefine.PlaySE x1
        // Async call: Sekai.WordingManager.Get x1
        // Generated implementations: 2, 3456 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask OnConfirmedLiveMusicDownload(string assetBundleName)
    {
        // Async MoveNext: 1624 bytes, 96 blocks, 41 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.AssetManager.DownloadAssetBundleAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.LiveMusicInfo.ApplyFromMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.PrepareSyncPlaybackAsync x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1636 bytes total.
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

    private void OnDestroy()
    {
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.Dispose);
    }

    private void OnLockButtonClicked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.GetReleaseConditionId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B9;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoView.ShowReleaseConditionsBalloon(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private UniTask OnMusicScoreReviewButtonClicked()
    {
        // Async MoveNext: 2900 bytes, 195 blocks, 81 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.HandleMusicScoreDeletedAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.RefreshMusicScoreReviewButton x3
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.ShowReviewedBalloon x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreData.SetIsReviewed x1
        // Async call: Sekai.UserDataManager.SetCustomMusicScoreBookmarkReviewed x2
        // Generated implementations: 2, 2912 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void OnPause()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B11;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoView.OnPause(/* … */);
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.DisposeIngameBGMPlayer(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        UnresolvedCall();

    B10:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ClearMusicScoreChangeEvents);

    B11:
        UnresolvedCall();
    }

    private void OnPreviewLooped()
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Common.MusicScoreInfo.<>c__DisplayClass59_0>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.IsLiveMusicDownloaded;
        if (w0 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = Sound.IngameBGMPlayer.CurrentStatus;
        // cmp w0, #2
        if (ArmCondition.NE) goto B29;
        // cmp w8, #2
        if (ArmCondition.NE) goto B32;

    B29:
        if (x20 == 0) goto B31;
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.FadeInPreviewOnLoop);

    B31:
        return;

    B32:
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        UnresolvedCall();
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.<>c__DisplayClass59_0.<OnPreviewLooped>g__PrepareLiveMusicOnLoopAsync|0(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B16:
        UnresolvedCall();
    }

    public void OnResume()
    {
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B19;
        // cmp w8, #2
        if (ArmCondition.NE) goto B46;
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.SetOnBackUIScreenForDetailInfo(/* … */);
        if (x0 == 0) goto B19;

    B46:
        MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.RefreshData(/* … */);
        if (x0 == 0) goto B19;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoView.OnResume(/* … */);
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.PublishMusicScoreChangeEvents(/* … */);
        if (x0 == 0) goto B19;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.AppliedMusicScoreData;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    public void OnResumeForDetail()
    {
        if (x0 == 0) goto B10;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.RefreshData(/* … */);
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.SetupForDetail(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.OnResume);

    B10:
        UnresolvedCall();
    }

    private void OnShowBaseMusicScore()
    {
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        if (x0 == 0) goto B4;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public UniTask PlayMusicScorePreviewInAnimation(CancellationToken ct)
    {
        // Async MoveNext: 1096 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1108 bytes total.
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

    private UniTask<bool> PrepareLiveMusicAsync(CancellationToken cancellationToken, float fadeInDurationSec = 0)
    {
        // Async MoveNext: 1652 bytes, 93 blocks, 33 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.DisposeIngameBGMPlayer x3
        // Async call: Sekai.Sound.IngameBGMPlayer..ctor x1
        // Async call: Sekai.Sound.IngameBGMPlayer.PlayFromPositionAsync x1
        // Async call: Sekai.SoundManager.StopBGM x1
        // Async call: System.String.Concat x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Generated implementations: 2, 1744 bytes total.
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

    private UniTask PrepareSyncPlaybackAsync(MusicScoreData musicScoreData)
    {
        // Async MoveNext: 5048 bytes, 316 blocks, 135 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.DisposeIngameBGMPlayer x2
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.PrepareLiveMusicAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.UpdatePreviewWithMusicSync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.SetCurrentMusicTime x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.SetPlaying x4
        // Async call: System.String.Concat x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 5060 bytes total.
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

    private void PublishMusicScoreChangeEvents()
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Common.PreviewBackgroundVisibilityChangeEvent>(/* … */);
        if (x21 == 0) goto B10;
        OutGameEventDispatcher.Publish<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.AppliedMusicScoreData;
        if (x0 == 0) goto B6;
        goto B21;

    B6:

    B21:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Common.DifficultyBackgroundChangeEvent>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.OutGameEventDispatcher.Publish<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
    }

    private void RestoreBackUIOverride()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Unresolved);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void SetOnBackUIScreenForDetailInfo()
    {
        // Generated implementations: 1, 208 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void Setup(MusicScoreData musicScoreData, Defines.ContentType contentType, Func<CancellationToken, UniTask> onPreEnterDetailAsync, Func<CancellationToken, UniTask> onPostExitDetailAsync, Action<string, bool> onBookMarkButtonClicked, Action onToCreatorButtonClicked, bool isValidBookmark = true, Action onDecideButtonClicked, Action onDeleteButtonClicked, Action<string> onMusicScoreDeleted, Action<string> onMusicScoreReviewed)
    {
        // Generated implementations: 5, 620 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.SetIsValidBookmark(/* … */);
        if (x0 == 0) goto B15;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.ApplyContentType(/* … */);
        if (x0 == 0) goto B15;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.ApplyMusicScoreData(/* … */);
        if (x0 == 0) goto B15;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.ApplyForList(/* … */);
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B15;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoView.Setup(/* … */);
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.PublishMusicScoreChangeEvents(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void SetupForDetail()
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Common.MusicScoreInfo.<>c__DisplayClass29_0>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.PublishMusicScoreChangeEvents(/* … */);
        if (x0 == 0) goto B13;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.AppliedMusicScoreData;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        return;

    B13:
        UnresolvedCall();
    }

    public void SetupForDetail(MusicScoreData musicScoreData, Defines.ContentType contentType, Action onToCreatorButtonClicked, Action onDecideButtonClicked, Action onDeleteButtonClicked, Action<string> onMusicScoreDeleted)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B13;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.ApplyContentType(/* … */);
        if (x0 == 0) goto B13;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.ApplyMusicScoreData(/* … */);
        if (x0 == 0) goto B13;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.ApplyForDetail(/* … */);
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B13;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoView.Setup(/* … */);
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if (x20 == 0) goto B13;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoView.ApplyDetailInfoMode(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.SetupForDetail);

    B13:
        UnresolvedCall();
    }

    private static bool ShouldResumeOutGameBgm()
    {
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.TryGetScreenLayerBgmType(/* … */);
        if (w8 == 0) goto B2;
        // cmp w8, #9
        // ccmp w8, #0, #4, ne

    B2:
        return Result();
    }

    private bool ShouldSyncWithLiveMusic()
    {
        if (x0 == 0) goto B7;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.IsLiveMusicDownloaded;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = Sound.IngameBGMPlayer.CurrentStatus;
        // cmp w0, #2

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private UniTask ShowBaseMusicScoreAsync(CancellationToken ct)
    {
        // Async MoveNext: 3864 bytes, 248 blocks, 100 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.ApplyDetailInfoModeAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.PrepareSyncPlaybackAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo.PublishMusicScoreChangeEvents x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.RefreshExcludingPreview x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.ShowMusicScoreDeletedError x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.Refresh x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x2
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 3876 bytes total.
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

    private void ShowLiveMusicDownloadConfirmationDialog()
    {
        // Generated implementations: 1, 216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B18;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.LiveMusicBundleName;
        if (x21 == 0) goto B18;
        UnresolvedCall();
        if (x20 == 0) goto B18;
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B17;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B18;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = AssetBundleManager.TotalDownloadFileSize;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        System.Math.Round(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = System.Globalization.CultureInfo.InvariantCulture;
        System.Double.ToString(/* … */);
        if (x19 == 0) goto B18;
        AdditionalDownloadConfirmDialog.Setup(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public IngameBGMPlayer TakeIngameBGMPlayer()
    {
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static bool TryGetScreenLayerBgmType(out ScreenLayerBgmType bgmType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        if (w0 == 0) goto B10;
        ScreenManager.TryGetScreenLayerData(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B13;

    B9:
        return Result();

    B10:
        ScreenManager.GetCurrentUIScreenType(/* … */);
        if (w0 == 0) goto B14;
        ScreenManager.TryGetScreenLayerData(/* … */);
        if (w0 == 0) goto B14;
        if (x8 != 0) goto B9;

    B13:
        UnresolvedCall();

    B14:
        return Result();
    }

    private void Update()
    {
        if (x0 == 0) goto B11;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.IsPlayingPreview;
        if (w0 == 0) goto B10;
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.AdvancePreviewTime(/* … */);
        if (w0 == 0) goto B26;
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.OnPreviewLooped(/* … */);

    B26:
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.UpdateFade(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.SyncWithMusicPlayback);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void UpdateFade()
    {
        if (x0 == 0) goto B2;
        _ = Sound.IngameBGMPlayer.IsFading;
        if ((w0 & (1UL << 0)) != 0) goto B39;

    B2:
        if (w8 != 0) goto B39;
        if (x0 == 0) goto B16;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.PreviewStartTimeSec;
        if (x0 == 0) goto B16;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.CurrentMusicTime;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B39;
        if (x0 == 0) goto B11;
        Sound.IngameBGMPlayer.StartFadeOut(/* … */);

    B11:
        if (x20 == 0) goto B39;
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.FadeOutPreviewOnLoop);

    B39:
        return;

    B16:
        UnresolvedCall();
    }

    private void UpdatePreviewPlayback()
    {
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.AdvancePreviewTime(/* … */);
        if (w0 == 0) goto B13;
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.OnPreviewLooped(/* … */);

    B13:
        MusicScoreMaker.OutGame.Common.MusicScoreInfo.UpdateFade(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.SyncWithMusicPlayback);

    B5:
        return;
    }

    private bool UpdatePreviewWithMusicSync()
    {
        if (x0 == 0) goto B4;
        _ = Sound.IngameBGMPlayer.CurrentPositionSeconds;
        if (x0 == 0) goto B4;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.LiveMusicFillerSec;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.SyncPreviewTimeWithMusic);

    B4:
        UnresolvedCall();
    }

    public MusicDifficulty get_AppliedDifficulty()
    {
        if (x0 == 0) goto B18;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.AppliedMusicScoreData;
        if (x0 == 0) goto B3;

    B3:
        return Result();

    B18:
        UnresolvedCall();
    }

    public MusicScoreData get_AppliedMusicScoreData()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.get_AppliedMusicScoreData);

    B2:
        return Result();
    }

    public bool get_IsDetailInfoMode()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoViewData.get_IsDetailInfoMode);

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 7.
}
