// Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoModel
namespace Sekai.MusicScoreMaker.OutGame.Common;

class MusicScoreInfoModel
{
    public MusicScoreInfoModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Common.MusicScoreInfoViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public bool AddPreviewCurrentMusicTime(float time)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.SyncPreviewTimeWithMusic);

    B3:
        UnresolvedCall();
    }

    private void ApplyBaseMusicScoreData(MusicScoreData musicScoreData)
    {
        if (x1 != 0) goto B2;

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 != 0) goto B4;

    B4:
        if (x0 == 0) goto B13;
        MusicScoreMaker.OutGame.Common.LiveMusicInfo.ApplyFromMusicScoreData(/* … */);
        if (x8 == 0) goto B13;
        if (x9 == 0) goto B13;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.ApplyToViewData(/* … */);
        if (x8 == 0) goto B13;
        if (x8 != 0) goto B10;
        if (x8 == 0) goto B12;

    B10:
        if (x0 == 0) goto B13;

    B11:
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.SetCurrentMusicTime);

    B12:
        if (x0 != 0) goto B11;

    B13:
        UnresolvedCall();
    }

    public void ApplyContentType(Defines.ContentType contentType)
    {
        // cmp w8, w1
        if (ArmCondition.EQ) goto B4;
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void ApplyForDetail()
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoViewData.ApplyViewType);

    B6:
        UnresolvedCall();
    }

    public void ApplyForList()
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoViewData.ApplyViewType);

    B6:
        UnresolvedCall();
    }

    public void ApplyLiveMusicInfo()
    {
        if (x1 != 0) goto B2;

    B2:
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.Common.LiveMusicInfo.ApplyFromMusicScoreData(/* … */);
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        return;

    B6:
        UnresolvedCall();
    }

    public void ApplyMusicScoreData(MusicScoreData musicScoreData)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x1 != 0) goto B2;

    B2:
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.Common.LiveMusicInfo.ApplyFromMusicScoreData(/* … */);
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.ApplyToViewData);

    B6:
        UnresolvedCall();
    }

    private void ApplyToViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();

    B80:
        if (x1 != 0) goto B82;
        if (x1 == 0) goto B53;

    B82:
        if (x0 == 0) goto B77;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoViewData.ApplyPreviewInfo(/* … */);
        if (x8 == 0) goto B77;
        if (x1 != 0) goto B10;

    B10:
        if (x0 == 0) goto B77;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoViewData.Apply(/* … */);
        if (x0 != 0) goto B13;
        if (x0 == 0) goto B16;

    B13:
        _ = MusicScoreMaker.OutGame.MusicScoreData.HasBaseMusicScore;
        if (w0 == 0) goto B16;
        // cmp w8, #0x10
        // ccmp w8, #0x16, #4, ne
        if (x20 != 0) goto B17;
        goto B77;

    B16:
        if (x20 == 0) goto B77;

    B17:
        MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.ShouldEnableDecideButton(/* … */);
        if (x20 == 0) goto B77;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.ShouldEnableLockButton(/* … */);
        if (x20 == 0) goto B77;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        if (x8 != 0) goto B24;
        if (x8 == 0) goto B76;

    B24:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        if (x0 == 0) goto B77;
        _ = UserInformationModel.UserId;
        // cmp x22, x0
        if (x20 != 0) goto B29;
        goto B77;

    B28:
        if (x20 == 0) goto B77;

    B29:
        MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.ShouldShowBookmarkButton(/* … */);
        if (x20 == 0) goto B77;
        if (x8 == 0) goto B32;
        goto B34;

    B32:
        if (x8 == 0) goto B34;
        // cmp w8, #0xa

    B34:
        if (x20 == 0) goto B77;
        MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.ShouldShowMusicScoreReviewButton(/* … */);
        if (x8 != 0) goto B37;
        if (x8 == 0) goto B77;

    B37:
        if (x20 == 0) goto B77;
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();

    B40:
        // cmp w8, #0x11
        if (ArmCondition.HI) goto B42;
        goto B43;

    B42:

    B43:
        UnresolvedCall();
        if (x0 == 0) goto B77;
        // cmp x9, #0
        if (x8 == 0) goto B48;
        if (x1 == 0) goto B48;
        UnresolvedCall();
        if (x0 != 0) goto B49;
        goto B50;

    B48:
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B49:
        MusicScoreMaker.OutGame.MusicScoreData.GetDisplayAuthorName(/* … */);
        if (x0 != 0) goto B51;

    B50:

    B51:
        if (x20 == 0) goto B77;
        TailCall(Unresolved);

    B53:
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B77;
        MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.ApplyEmpty(/* … */);
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B77;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoViewData.ApplyEmpty(/* … */);
        if (x20 == 0) goto B77;
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:
        // cmp w8, #1
        if (ArmCondition.NE) goto B67;
        if (x8 != 0) goto B63;
        if (x8 == 0) goto B78;

    B63:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        if (x0 == 0) goto B77;
        _ = UserInformationModel.UserId;
        // cmp x22, x0
        if (x20 != 0) goto B68;
        goto B77;

    B67:
        if (x20 == 0) goto B77;

    B68:
        if ((w8 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        UnresolvedCall();

    B70:
        // cmp w8, #0x11
        if (ArmCondition.HI) goto B72;
        goto B73;

    B72:

    B73:
        UnresolvedCall();
        if (x0 == 0) goto B77;
        UnresolvedCall();
        if (x20 == 0) goto B77;
        TailCall(Unresolved);

    B76:
        if (x20 != 0) goto B29;

    B77:
        UnresolvedCall();

    B78:
        if (x20 != 0) goto B68;
        goto B77;
    }

    private float CalculateLoopedTime(float currentTime)
    {
        if (x8 != 0) goto B2;
        if (x8 == 0) goto B3;

    B2:
        UnresolvedCall();
        return Result();

    B3:
        UnresolvedCall();
        return Result();
    }

    public void ClearBaseMusicScoreData()
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x1 != 0) goto B2;

    B2:
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.Common.LiveMusicInfo.ApplyFromMusicScoreData(/* … */);
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.ApplyToViewData);

    B6:
        UnresolvedCall();
    }

    public UniTask CreateMusicScoreDataAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 980 bytes, 62 blocks, 23 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateMusicScoreMakerDataForPreviewAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.SetMusicScoreData x2
        // Async call: System.String.IsNullOrEmpty x1
        // Generated implementations: 2, 992 bytes total.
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

    public void DisableReadyPreviewPlaying()
    {
        return;
    }

    public void Dispose()
    {
        if (x19 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    public void EnableReadyPreviewPlaying()
    {
        return;
    }

    public UniTask ExecuteDeleteCustomMusicScoreBookmark()
    {
        // Async MoveNext: 1300 bytes, 88 blocks, 38 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreData.SetIsBookmarked x1
        // Async call: Sekai.Service.DeleteCustomMusicScoreBookmarkService..ctor x1
        // Async call: Sekai.Service.DeleteCustomMusicScoreBookmarkService.ExecuteAsync x1
        // Generated implementations: 2, 1312 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ExecutePostCustomMusicScoreBookmark()
    {
        // Async MoveNext: 1300 bytes, 88 blocks, 38 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreData.SetIsBookmarked x1
        // Async call: Sekai.Service.CustomMusicScoreBookmarkService..ctor x1
        // Async call: Sekai.Service.CustomMusicScoreBookmarkService.ExecuteAsync x1
        // Generated implementations: 2, 1312 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ExecutePostCustomMusicScoreReview()
    {
        // Async MoveNext: 1108 bytes, 66 blocks, 27 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreData.SetIsReviewed x1
        // Async call: Sekai.Service.CustomMusicScoreReviewService..ctor x1
        // Async call: Sekai.Service.CustomMusicScoreReviewService.ExecuteAsync x1
        // Generated implementations: 2, 1120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask FetchAndApplyBaseMusicScoreDataAsync(CancellationToken ct)
    {
        // Async MoveNext: 1472 bytes, 82 blocks, 34 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.ApplyBaseMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.ConvertToMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateBookmarkedIdSet x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.SetPlaying x1
        // Async call: Sekai.Service.CustomMusicScorePublishedSearchByIdService..ctor x1
        // Async call: Sekai.Service.CustomMusicScorePublishedSearchByIdService.ExecuteAsync x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 2, 1484 bytes total.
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

    private string GetDecideButtonWordingKey()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #0x11
        if (ArmCondition.HI) goto B4;
        return Result();

    B4:
        return Result();
    }

    public Nullable<int> GetReleaseConditionId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 != 0) goto B4;
        if (x8 == 0) goto B15;

    B4:
        if (w8 == 0) goto B8;
        MusicUtility.HasSpecifiedMusic(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B6:

    B7:
        return Result();

    B8:
        UnresolvedCall();
        MusicUtility.HasSpecifiedMusic(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 != 0) goto B11;
        if (x8 == 0) goto B16;

    B11:
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B16;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    private void HandlePreviewLoop(float currentTime)
    {
        if (x8 != 0) goto B2;
        if (x8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        if (x19 == 0) goto B6;
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.SetCurrentMusicTime);

    B5:
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private bool IsPreviewTimeExceeded(float time)
    {
        if (x8 != 0) goto B2;
        if (x8 == 0) goto B3;

    B2:
        // fcmp s1, s0
        return Result();

    B3:
        // fcmp s1, s0
        return Result();
    }

    public bool NeedsReleaseConditionCheck()
    {
        // cmp w8, #0x17
        return Result();
    }

    public void RefreshData()
    {
        if (x1 != 0) goto B2;

    B2:
        if (x0 == 0) goto B6;
        MusicScoreMaker.OutGame.Common.LiveMusicInfo.ApplyFromMusicScoreData(/* … */);
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.ApplyToViewData);

    B6:
        UnresolvedCall();
    }

    public void ResetScorePlayback()
    {
        if (x9 == 0) goto B6;
        if (x9 != 0) goto B3;
        if (x9 == 0) goto B5;

    B3:
        if (x0 == 0) goto B6;

    B4:
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.SetCurrentMusicTime);

    B5:
        if (x0 != 0) goto B4;

    B6:
        UnresolvedCall();
    }

    public void SetIsValidBookmark(bool isValidBookmark)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w1 != 0) goto B5;

    B2:
        if (x20 != 0) goto B10;
        goto B13;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B2;

    B5:
        if (x8 != 0) goto B7;
        if (x8 == 0) goto B12;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UserInformationModel.UserId;
        // cmp x21, x0
        if (x20 == 0) goto B13;

    B10:
        MusicScoreMaker.OutGame.Common.MusicScoreInfoModel.ShouldShowBookmarkButton(/* … */);
        if (x20 == 0) goto B13;
        return;

    B12:
        if (x20 != 0) goto B10;

    B13:
        UnresolvedCall();
    }

    public void SetPreviewPlaying(bool isPlaying)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.SetPlaying);

    B3:
        UnresolvedCall();
    }

    private bool ShouldEnableDecideButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w10, #0x16
        if (ArmCondition.HI) goto B22;
        // tst w11, w12
        if (ArmCondition.EQ) goto B10;
        if (x9 != 0) goto B6;
        if (x9 == 0) goto B22;

    B6:
        if (w8 != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:

    B9:
        TailCall(Sekai.MusicUtility.HasSpecifiedMusic);

    B10:
        // cmp w10, #0x10
        if (ArmCondition.EQ) goto B15;
        // cmp w10, #0x16
        if (ArmCondition.NE) goto B22;
        if (x9 == 0) goto B18;
        // cmp w10, #1
        if (ArmCondition.EQ) goto B20;
        goto B22;

    B15:
        if (x8 == 0) goto B23;
        if ((w9 & (1UL << 0)) == 0) goto B25;

    B17:
        return Result();

    B18:
        if (x9 == 0) goto B22;
        if ((w10 & (1UL << 0)) == 0) goto B26;

    B20:
        if (w9 != 0) goto B9;
        goto B7;

    B22:
        return Result();

    B23:
        if (x8 == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B25:
        return Result();

    B26:
        return Result();
    }

    private bool ShouldEnableLockButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        // cmp w9, #0x16
        if (ArmCondition.NE) goto B10;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B13;
        goto B16;

    B6:
        if (x10 == 0) goto B16;
        // cmp w9, #0x16
        if (ArmCondition.NE) goto B10;
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B13;

    B10:
        // cmp w9, #0x15
        // ccmp w9, #0, #4, ls
        if (ArmCondition.EQ) goto B16;
        if (x8 != 0) goto B13;
        if (x8 == 0) goto B17;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        MusicUtility.HasSpecifiedMusic(/* … */);
        return Result();

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    private bool ShouldShowBaseMusicScoreButton()
    {
        if (x0 != 0) goto B2;
        if (x0 == 0) goto B4;

    B2:
        _ = MusicScoreMaker.OutGame.MusicScoreData.HasBaseMusicScore;
        if (w0 == 0) goto B4;
        // cmp w8, #0x10
        // ccmp w8, #0x16, #4, ne

    B4:
        return Result();
    }

    private bool ShouldShowBookmarkButton()
    {
        if (x8 != 0) goto B2;
        if (x8 == 0) goto B10;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x8 != 0) goto B7;
        if (x8 == 0) goto B11;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UserInformationModel.UserId;
        // cmp x19, x0
        return Result();

    B10:
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private bool ShouldShowBookmarkButtonVisible()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x8 != 0) goto B5;
        if (x8 == 0) goto B9;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UserInformationModel.UserId;
        // cmp x19, x0
        return Result();

    B8:
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private bool ShouldShowDeleteButton()
    {
        if (x8 == 0) goto B2;

    B1:
        return Result();

    B2:
        if (x8 == 0) goto B1;
        // cmp w8, #0xa
        return Result();
    }

    private bool ShouldShowMusicScoreReviewButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 != 0) goto B4;
        if (x9 == 0) goto B5;

    B4:
        // cmp w9, #0x10
        // ccmp w9, #0x16, #4, ne
        if (ArmCondition.NE) goto B6;

    B5:
        return Result();

    B6:
        if (x8 != 0) goto B8;
        if (x8 == 0) goto B14;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UserInformationModel.UserId;
        // cmp x20, x0
        if (ArmCondition.EQ) goto B5;
        if (x8 != 0) goto B13;
        if (x8 == 0) goto B14;

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public bool SyncPreviewTimeWithMusic(float scoreTime)
    {
        if (x8 != 0) goto B2;
        if (x8 == 0) goto B9;

    B2:
        // fcmp s1, s0
        if (ArmCondition.LS) goto B6;

    B3:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.SetCurrentMusicTime(/* … */);
        return Result();

    B6:
        if (x8 == 0) goto B11;

    B7:
        if (x19 == 0) goto B11;
        UnresolvedCall();
        MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.SetCurrentMusicTime(/* … */);
        return Result();

    B9:
        // fcmp s0, s1
        if (ArmCondition.LT) goto B3;
        if (x8 != 0) goto B7;

    B11:
        UnresolvedCall();
    }

    public MusicScoreData get_AppliedMusicScoreData()
    {
        if (x0 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public float get_CurrentLiveMusicSec()
    {
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B4;
        if (x9 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public float get_CurrentMusicTime()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public bool get_IsLiveMusicDownloaded()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsPlayingPreview()
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    internal bool get_IsReadyPreviewPlaying()
    {
        return Result();
    }

    private bool get_IsValidBookmark()
    {
        return Result();
    }

    public bool get_IsViewingBaseMusicScore()
    {
        // cmp x8, #0
        return Result();
    }

    public string get_LiveMusicBundleName()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public string get_LiveMusicCueName()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public float get_LiveMusicFillerSec()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public float get_PreviewStartTimeSec()
    {
        if (x8 != 0) goto B2;
        if (x8 == 0) goto B3;

    B2:
        return Result();

    B3:
        return Result();
    }

    private bool get_ShouldPlayingPreview()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public float get_StartLiveMusicSec()
    {
        if (x8 == 0) goto B5;
        if (x8 != 0) goto B3;
        if (x8 == 0) goto B4;

    B3:
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public MusicScoreInfoViewData get_ViewData()
    {
        return Result();
    }

    private void set_IsReadyPreviewPlaying(bool value)
    {
        return;
    }

    private void set_IsValidBookmark(bool value)
    {
        return;
    }

}
