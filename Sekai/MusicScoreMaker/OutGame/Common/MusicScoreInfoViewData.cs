// Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoViewData
namespace Sekai.MusicScoreMaker.OutGame.Common;

class MusicScoreInfoViewData
{
    public MusicScoreInfoViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.MusicScoreDetailInfoViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void ApplyPreviewInfo(MusicScoreData musicScoreData)
    {
        if (x1 == 0) goto B3;
        if (x19 != 0) goto B4;
        goto B9;

    B3:
        if (x19 == 0) goto B9;

    B4:
        if (x0 == 0) goto B9;
        MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.Apply(/* … */);
        if (x8 == 0) goto B9;
        if (x20 == 0) goto B8;
        return;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void ApplyViewType(MusicScoreInfo.ViewType viewType)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public string get_ChildMusicScoreAuthorName()
    {
        return Result();
    }

    public string get_ChildMusicScoreTitle()
    {
        return Result();
    }

    public MusicScoreInfo.ViewType get_CurrentViewType()
    {
        return Result();
    }

    public string get_DecideButtonWordingKey()
    {
        return Result();
    }

    public MusicScoreDetailInfoViewData get_DetailInfoViewData()
    {
        return Result();
    }

    public bool get_IsBookMarkButtonVisible()
    {
        return Result();
    }

    public bool get_IsBookmarked()
    {
        return Result();
    }

    public bool get_IsDecideButtonEnabled()
    {
        return Result();
    }

    public bool get_IsDetailInfoMode()
    {
        // cmp w8, #2
        return Result();
    }

    public bool get_IsLiveMusicDownloadButtonEnabled()
    {
        return Result();
    }

    public bool get_IsLockButtonEnabled()
    {
        return Result();
    }

    public bool get_IsReviewed()
    {
        return Result();
    }

    public bool get_IsShowBaseMusicScoreButton()
    {
        return Result();
    }

    public bool get_IsViewingBaseMusicScore()
    {
        return Result();
    }

    public int get_MusicId()
    {
        return Result();
    }

    public MusicScorePreviewInfoViewData get_PreviewInfoViewData()
    {
        return Result();
    }

    public bool get_ShowsBookMarkButton()
    {
        return Result();
    }

    public bool get_ShowsDeleteButton()
    {
        return Result();
    }

    public bool get_ShowsMusicScoreReviewButton()
    {
        return Result();
    }

    public void set_ChildMusicScoreAuthorName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_ChildMusicScoreTitle(string value)
    {
        TailCall(Unresolved);
    }

    public void set_CurrentViewType(MusicScoreInfo.ViewType value)
    {
        return;
    }

    public void set_DecideButtonWordingKey(string value)
    {
        TailCall(Unresolved);
    }

    public void set_IsBookMarkButtonVisible(bool value)
    {
        return;
    }

    public void set_IsBookmarked(bool value)
    {
        return;
    }

    public void set_IsDecideButtonEnabled(bool value)
    {
        return;
    }

    public void set_IsLiveMusicDownloadButtonEnabled(bool value)
    {
        return;
    }

    public void set_IsLockButtonEnabled(bool value)
    {
        return;
    }

    public void set_IsReviewed(bool value)
    {
        return;
    }

    public void set_IsShowBaseMusicScoreButton(bool value)
    {
        return;
    }

    public void set_IsViewingBaseMusicScore(bool value)
    {
        return;
    }

    private void set_MusicId(int value)
    {
        return;
    }

    public void set_ShowsBookMarkButton(bool value)
    {
        return;
    }

    public void set_ShowsDeleteButton(bool value)
    {
        return;
    }

    public void set_ShowsMusicScoreReviewButton(bool value)
    {
        return;
    }

}
