// Sekai.ScreenLayerFreeLiveCellPhone.MusicSelectData
namespace Sekai;

class ScreenLayerFreeLiveCellPhone.MusicSelectData
{
    public MusicSelectData(int musicId, int vocalId, MusicDifficulty difficulty, MusicSelectSortType sortType, bool shouldShowShuffleButton, bool enabledShuffle, Dictionary<MusicDifficulty, UserCustomMusicScorePublishedResponse> selectedCustomMusicScoreDic, Dictionary<MusicDifficulty, List<UserCustomMusicScorePublishedResponse>> selectableCustomMusicScoreListDic)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        CallConstructor<System.Object>(/* … */);
        if (w26 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x19 == 0) goto B7;

    B12:
        UnresolvedCall();
        // cmp w23, #4
        UnresolvedCall();
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        goto B16;

    B14:
        if (x19 != 0) goto B12;

    B7:
        UnresolvedCall();

    B15:

    B16:
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool EnabledChangeVocal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        _ = MasterMusicAllModel.Id;
        if (w9 == 0) goto B14;
        MusicUtility.HasSpecifiedMusic(/* … */);
        if (w0 == 0) goto B15;

    B5:
        if (x0 == 0) goto B9;
        TailCall(Sekai.MasterMusicAllModel.get_ExistsMultipleMusicVocals);

    B14:
        UnresolvedCall();
        MusicUtility.HasSpecifiedMusic(/* … */);
        if (w0 != 0) goto B5;

    B15:
        return Result();

    B9:
        UnresolvedCall();
    }

    public void Update(int musicId, int vocalId, MusicDifficulty difficulty, MusicSelectSortType sortType, Dictionary<MusicDifficulty, UserCustomMusicScorePublishedResponse> selectedCustomMusicScoreDic, Dictionary<MusicDifficulty, List<UserCustomMusicScorePublishedResponse>> selectableCustomMusicScoreListDic)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x20 == 0) goto B7;

    B11:
        UnresolvedCall();
        // cmp w22, #4
        UnresolvedCall();
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        goto B14;

    B6:
        if (x20 != 0) goto B11;

    B7:
        UnresolvedCall();

    B13:

    B14:
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

    public MusicDifficulty get_Difficulty()
    {
        return Result();
    }

    public bool get_EnabledShuffle()
    {
        return Result();
    }

    public MasterMusicAllModel get_MusicAllModel()
    {
        return Result();
    }

    public Dictionary<MusicDifficulty, List<UserCustomMusicScorePublishedResponse>> get_SelectableCustomMusicScoreListDic()
    {
        return Result();
    }

    public Dictionary<MusicDifficulty, UserCustomMusicScorePublishedResponse> get_SelectedCustomMusicScoreDic()
    {
        return Result();
    }

    public UserCustomMusicScorePublishedResponse get_SelectedMusicScore()
    {
        return Result();
    }

    public bool get_ShouldShowHighScoreBadge()
    {
        return Result();
    }

    public bool get_ShouldShowShuffleButton()
    {
        return Result();
    }

    public int get_VocalId()
    {
        return Result();
    }

    private void set_Difficulty(MusicDifficulty value)
    {
        return;
    }

    private void set_EnabledShuffle(bool value)
    {
        return;
    }

    private void set_MusicAllModel(MasterMusicAllModel value)
    {
        TailCall(Unresolved);
    }

    private void set_SelectableCustomMusicScoreListDic(Dictionary<MusicDifficulty, List<UserCustomMusicScorePublishedResponse>> value)
    {
        TailCall(Unresolved);
    }

    private void set_SelectedCustomMusicScoreDic(Dictionary<MusicDifficulty, UserCustomMusicScorePublishedResponse> value)
    {
        TailCall(Unresolved);
    }

    private void set_SelectedMusicScore(UserCustomMusicScorePublishedResponse value)
    {
        TailCall(Unresolved);
    }

    private void set_ShouldShowHighScoreBadge(bool value)
    {
        return;
    }

    private void set_ShouldShowShuffleButton(bool value)
    {
        return;
    }

    private void set_VocalId(int value)
    {
        return;
    }

}
