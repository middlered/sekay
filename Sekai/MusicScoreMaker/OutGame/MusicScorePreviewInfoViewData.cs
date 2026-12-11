// Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScorePreviewInfoViewData
{
    public MusicScorePreviewInfoViewData()
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.ApplyEmpty);
    }

    public void AddCurrentMusicTime(float time)
    {
        return;
    }

    public void Apply(MusicScoreData musicScoreData)
    {
        // Generated implementations: 3, 380 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B26;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.<>c__DisplayClass65_0>(/* … */);
        if (x20 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterMusicAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterCustomMusicScoreTags(/* … */);
        if (x22 == 0) goto B25;
        UnresolvedCall();
        if (x23 != 0) goto B13;
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B9:
        if (w8 == 0) goto B23;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        MusicUtility.GetJacketResourceInfo(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B25;
        if (x8 == 0) goto B25;
        UnresolvedCall();
        _ = MasterMusicAll.ArtistName;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B20:
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.ApplyEmpty);

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B25:
        UnresolvedCall();
    }

    public void ApplyEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B6:
        if (w8 == 0) goto B12;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        return;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    public void ApplyViewType(MusicScoreInfo.ViewType viewType)
    {
        return;
    }

    public void SetCurrentMusicTime(float currentTime)
    {
        return;
    }

    public void SetMusicScoreData(MusicScoreMakerData musicScoreData)
    {
        TailCall(Unresolved);
    }

    public void SetPlaying(bool isPlaying)
    {
        return;
    }

    public float get_CurrentMusicTimeSec()
    {
        return Result();
    }

    public string get_HeaderMusicTitle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        TailCall(System.String.Concat);
    }

    public bool get_IsEmpty()
    {
        return Result();
    }

    public bool get_IsPlaying()
    {
        return Result();
    }

    public string get_MusicArtistName()
    {
        return Result();
    }

    public ValueTuple<string, string> get_MusicJacketResourceInfo()
    {
        return Result();
    }

    public MusicScoreMakerData get_MusicScoreData()
    {
        return Result();
    }

    public string get_MusicTitle()
    {
        return Result();
    }

    public float get_PreviewStartTimeSec()
    {
        return Result();
    }

    public string get_ScoreComment()
    {
        return Result();
    }

    public MusicDifficulty get_ScoreDifficulty()
    {
        return Result();
    }

    public string get_ScoreId()
    {
        return Result();
    }

    public bool get_ShowDetailButton()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool get_ShowTag()
    {
        // cmp w8, #1
        return Result();
    }

    public bool get_ShowsComment()
    {
        // cmp w8, #1
        return Result();
    }

    public bool get_ShowsMusicArtistName()
    {
        // cmp w8, #2
        return Result();
    }

    public bool get_ShowsMusicJacket()
    {
        // cmp w8, #2
        return Result();
    }

    public bool get_ShowsMusicTitle()
    {
        // cmp w8, #2
        return Result();
    }

    public string[] get_TagNames()
    {
        return Result();
    }

    private void set_CurrentMusicTimeSec(float value)
    {
        return;
    }

    private void set_IsEmpty(bool value)
    {
        return;
    }

    private void set_IsPlaying(bool value)
    {
        return;
    }

    private void set_MusicArtistName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_MusicJacketResourceInfo(ValueTuple<string, string> value)
    {
        TailCall(Unresolved);
    }

    private void set_MusicScoreData(MusicScoreMakerData value)
    {
        TailCall(Unresolved);
    }

    private void set_MusicTitle(string value)
    {
        TailCall(Unresolved);
    }

    private void set_PreviewStartTimeSec(float value)
    {
        return;
    }

    private void set_ScoreComment(string value)
    {
        TailCall(Unresolved);
    }

    private void set_ScoreDifficulty(MusicDifficulty value)
    {
        return;
    }

    private void set_ScoreId(string value)
    {
        TailCall(Unresolved);
    }

    private void set_TagNames(string[] value)
    {
        TailCall(Unresolved);
    }

}
