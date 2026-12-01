// Sekai.ScreenLayerFreeLiveCellPhone.MusicSelectData
namespace Sekai;

class ScreenLayerFreeLiveCellPhone.MusicSelectData
{
    public MusicSelectData(int musicId, int vocalId, MusicDifficulty difficulty, MusicSelectSortType sortType, bool shouldShowShuffleButton, bool enabledShuffle)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (w25 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x21 == 0) goto B7;

    B5:
        UnresolvedCall();
        // cmp w22, #4
        return Result();

    B6:
        if (x21 != 0) goto B5;

    B7:
        UnresolvedCall();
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

    public void Update(int musicId, int vocalId, MusicDifficulty difficulty, MusicSelectSortType sortType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x20 == 0) goto B7;

    B5:
        UnresolvedCall();
        // cmp w19, #4
        return;

    B6:
        if (x20 != 0) goto B5;

    B7:
        UnresolvedCall();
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
