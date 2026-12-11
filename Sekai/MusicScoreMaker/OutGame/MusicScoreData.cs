// Sekai.MusicScoreMaker.OutGame.MusicScoreData
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScoreData
{
    public MusicScoreData(string id, long authorId, string authorName, int musicId, int playLevel, MusicDifficulty difficulty, string title, string musicScorePath, float previewStartTimeSec, string description, int[] tagIdArray, int reviewCount, int playCount, float fullComboRate, bool isBookmarked, bool isReviewed, bool isReviewAllowed, MusicClearStatus clearStatus, string baseMusicScoreId, bool isDerivativeAllowed, long publishedAt, bool isOfficial, bool isPlus = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B5;
        // cmp x8, x9
        return Result();

    B5:
        UnresolvedCall();
    }

    public string GetDisplayAuthorName()
    {
        TailCall(Sekai.Utility.UserDataUtility.GetDisplayUserName);
    }

    public void SetIsBookmarked(bool isBookmarked)
    {
        return;
    }

    public void SetIsReviewed(bool isReviewed)
    {
        return;
    }

    public long get_AuthorId()
    {
        return Result();
    }

    public string get_AuthorName()
    {
        return Result();
    }

    public string get_BaseMusicScoreId()
    {
        return Result();
    }

    public MusicClearStatus get_ClearStatus()
    {
        return Result();
    }

    public string get_Description()
    {
        return Result();
    }

    public MusicDifficulty get_Difficulty()
    {
        return Result();
    }

    public float get_FullComboRate()
    {
        return Result();
    }

    public bool get_HasBaseMusicScore()
    {
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public string get_Id()
    {
        return Result();
    }

    public bool get_IsBookmarked()
    {
        return Result();
    }

    public bool get_IsDerivativeAllowed()
    {
        return Result();
    }

    public bool get_IsMyMusicScore()
    {
        return Result();
    }

    public bool get_IsOfficial()
    {
        return Result();
    }

    public bool get_IsPlus()
    {
        return Result();
    }

    public bool get_IsReviewAllowed()
    {
        return Result();
    }

    public bool get_IsReviewed()
    {
        return Result();
    }

    public int get_MusicId()
    {
        return Result();
    }

    public string get_MusicScorePath()
    {
        return Result();
    }

    public int get_PlayCount()
    {
        return Result();
    }

    public int get_PlayLevel()
    {
        return Result();
    }

    public float get_PreviewStartTimeSec()
    {
        return Result();
    }

    public long get_PublishedAt()
    {
        return Result();
    }

    public int get_ReviewCount()
    {
        return Result();
    }

    public int[] get_TagIdArray()
    {
        return Result();
    }

    public string get_Title()
    {
        return Result();
    }

    private void set_IsBookmarked(bool value)
    {
        return;
    }

    public void set_IsMyMusicScore(bool value)
    {
        return;
    }

    private void set_IsReviewed(bool value)
    {
        return;
    }

    private void set_ReviewCount(int value)
    {
        return;
    }

}
