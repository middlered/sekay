// Sekai.MasterMusicAllModel
namespace Sekai;

class MasterMusicAllModel
{
    public MasterMusicAllModel(MasterMusicAll masterMusicAll)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        MasterMusicAllModel.GetMasterCollaborationModeModel(/* … */);
        TailCall(Unresolved);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(UnityEngine.Debug.LogError);
    }

    public bool ContainsWord(string word)
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x22 != 0) goto B7;
        if (x8 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<MasterMusicModel>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B45;

    B7:
        if (x8 == 0) goto B45;
        CP.Extensions.StringExtensions.RemoveSpace(/* … */);
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return Result();

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x22 != 0) goto B15;
        if (x8 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<MasterMusicModel>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B45;

    B15:
        if (x8 == 0) goto B45;
        CP.Extensions.StringExtensions.RemoveSpace(/* … */);
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        return Result();

    B18:
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B22;
        MasterMusicArtist.ContainsWord(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        return Result();

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x22 != 0) goto B27;
        if (x8 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<MasterMusicModel>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B45;

    B27:
        if (x8 == 0) goto B45;
        CP.Extensions.StringExtensions.RemoveSpace(/* … */);
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        return Result();

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x22 != 0) goto B35;
        if (x8 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<MasterMusicModel>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B45;

    B35:
        if (x8 == 0) goto B45;
        CP.Extensions.StringExtensions.RemoveSpace(/* … */);
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        return Result();

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x22 != 0) goto B43;
        if (x8 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<MasterMusicModel>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B45;

    B43:
        if (x8 == 0) goto B45;
        CP.Extensions.StringExtensions.RemoveSpace(/* … */);
        TailCall(Sekai.Extensions.StringExtensions.ContainsOptions);

    B45:
        UnresolvedCall();
    }

    public bool ExistDifficulty(MusicDifficulty difficulty)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        _ = MasterMusicAllModel.MusicDifficulties;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public MusicDifficulty GetDefaultDifficulty()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        _ = MasterMusicAllModel.MusicDifficulties;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B10;
        return Result();

    B10:
        return Result();
    }

    public bool GetIsPlusByDifficulty(MusicDifficulty difficulty)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        _ = MasterMusicAllModel.MusicDifficulties;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B5;

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private MasterCollaborationModeModel GetMasterCollaborationModeModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterLimitedTimeMusic(/* … */);
        if (x0 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterCollaborationMode(/* … */);
        if (x0 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<MasterCollaborationModeModel>(/* … */);

    B19:
        return Result();

    B12:
        return Result();

    B14:
        UnresolvedCall();
    }

    public MasterMusicDifficultyModel GetMasterMusicDifficulty(MusicDifficulty difficulty)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        _ = MasterMusicAllModel.MusicDifficulties;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public MasterMusicVocalModel GetMusicVocalModel(int vocalId)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        _ = MasterMusicAllModel.MusicVocals;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public int GetPlayLevelByDifficulty(MusicDifficulty difficulty)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        _ = MasterMusicAllModel.MusicDifficulties;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B7;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public string get_ArtistName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public MasterCollaborationModeModel get_CollaborationMode()
    {
        return Result();
    }

    public bool get_ExistsAppend()
    {
        TailCall(Sekai.MasterMusicAllModel.ExistDifficulty);
    }

    public bool get_ExistsCollaborationMode()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_ExistsMultipleMusicVocals()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = MasterMusicAllModel.MusicVocals;
        if (x0 == 0) goto B10;
        if (x9 == 0) goto B15;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B15:
        UnresolvedCall();
        goto B16;

    B8:

    B16:
        CallIndirect(x9);
        // cmp w0, #1
        return Result();

    B10:
        UnresolvedCall();
    }

    public float get_FillerSec()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 != 0) goto B5;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<MasterMusicModel>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B7;

    B5:
        if (x8 == 0) goto B8;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public int get_Id()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool get_IsForVirtualSinger()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = MasterMusicAllModel.MusicVocals;
        if (x0 == 0) goto B6;
        if (w9 == 0) goto B7;
        if (x19 != 0) goto B11;
        goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (x19 != 0) goto B11;

    B8:
        if (w10 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>);
    }

    public bool get_IsLimitedTimeMusic()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MasterMusicAll get_MasterMusicAll()
    {
        return Result();
    }

    public MasterMusicModel get_Music()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B4;
        return Result();

    B4:
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<MasterMusicModel>(/* … */);
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    public MasterMusicAchievement[] get_MusicAchievements()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private MasterMusicArtist get_MusicArtist()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public IReadOnlyList<MasterMusicDifficultyModel> get_MusicDifficulties()
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B4;
        return Result();

    B4:
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B8;
        if (x21 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    public int get_MusicDifficultyCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = MasterMusicAllModel.MusicDifficulties;
        if (x0 == 0) goto B9;
        if (x9 == 0) goto B14;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B5;

    B14:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B15:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public IReadOnlyList<MasterMusicVideoCharacterModel> get_MusicVideoCharacters()
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B4;
        return Result();

    B4:
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B8;
        if (x21 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    public IReadOnlyList<MasterMusicVocalModel> get_MusicVocals()
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B4;
        return Result();

    B4:
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B8;
        if (x21 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

}
