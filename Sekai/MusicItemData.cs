// Sekai.MusicItemData
namespace Sekai;

class MusicItemData
{
    public MusicItemData(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B37;
        UnresolvedCall();
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B37;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x24 == 0) goto B37;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicUtility.GetMasterMusicVocal(/* … */);
        if (x8 == 0) goto B37;
        if (w8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (w8 == 0) goto B15;
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 == 0) goto B16;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 != 0) goto B17;
        goto B37;

    B40:
        if (x0 == 0) goto B37;

    B41:
        _ = MasterMusicVocalModel.Id;
        goto B43;

    B15:
        UnresolvedCall();
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 != 0) goto B13;

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B37;

    B17:
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (w8 == 0) goto B21;
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        goto B24;

    B21:
        UnresolvedCall();
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B26:
        if (x22 == 0) goto B37;
        // cmp w24, w8
        if (ArmCondition.NE) goto B49;

    B24:
        if (x8 == 0) goto B37;

    B43:
        MusicItemData.ChangeMusicVocal(/* … */);
        _ = MasterMusicAll.ArtistName;
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        MusicUtility.GetCreatorInfoStr(/* … */);
        UnresolvedCall();
        MusicUtility.GetVocalText(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B37;
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        TimeUtility.TimestampToDateTime(/* … */);
        if (x8 == 0) goto B37;
        TimeUtility.IsPassedCurrentTime(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterMusicCollaboration(/* … */);
        UnresolvedCall();
        MusicItemData.CheckReleasedMusic(/* … */);
        TailCall(Sekai.MusicItemData.InitializePlayLevelTable);

    B49:
        if (x23 != 0) goto B41;

    B37:
        UnresolvedCall();
    }

    public void ChangeMusicVocal(DefaultMusicType musicType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (w8 == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        return;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        MusicUtility.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B11;
        _ = MasterMusicVocalModel.Id;
        TailCall(Sekai.MusicItemData.ChangeMusicVocal);

    B11:
        UnresolvedCall();
    }

    public void ChangeMusicVocal(int vocalId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicVocalModel>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void CheckReleasedMusic()
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        UserDataManager.GetUserMusicVocals(/* … */);
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B8;
        if (x0 == 0) goto B10;
        _ = MasterMusicVocalModel.SpecialSeasonId;
        // cmp w0, #1
        if (ArmCondition.LT) goto B9;

    B8:

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public bool ExistsDifficulty(MusicDifficulty difficultyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool GetIsPlus(MusicDifficulty difficultyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public int GetPlayLevel(MusicDifficulty difficultyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B5;
        return Result();

    B5:
        if (w20 == 0) goto B7;
        return Result();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B19;
        UnresolvedCall();
        if (x19 == 0) goto B19;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B12:
        if (w8 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B15:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B20;
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InitializePlayLevelTable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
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

    B21:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        MusicUtility.MusicDifficultySize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        goto B25;

    B24:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B18;

    B25:
        // cmp w24, w9
        if (ArmCondition.GE) goto B31;
        if (x22 == 0) goto B18;
        _ = MasterMusicDifficulty.MusicDifficulty;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B15;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x8 != 0) goto B25;
        goto B18;

    B15:
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 != 0) goto B24;

    B18:
        UnresolvedCall();

    B31:
        return;
    }

    public bool IsReleased()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x8, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    public void UpdateVocalName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (w20 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicVocalModel>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicUtility.GetVocalText(/* … */);
        TailCall(Unresolved);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public string get_CreatorName()
    {
        return Result();
    }

    public bool get_IsCollaboration()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_IsPublished()
    {
        return Result();
    }

    public bool get_IsReleasedMusic()
    {
        return Result();
    }

    public MasterMusicCollaboration get_MasterMusicCollaboration()
    {
        return Result();
    }

    public MasterMusic get_MusicData()
    {
        return Result();
    }

    public int get_MusicId()
    {
        return Result();
    }

    public MusicSettingData get_MusicSettingData()
    {
        return Result();
    }

    public DateTime get_PublishTime()
    {
        return Result();
    }

    public MasterMusicVocalModel get_VocalData()
    {
        return Result();
    }

    public string get_VocalName()
    {
        return Result();
    }

    private void set_CreatorName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_IsPublished(bool value)
    {
        return;
    }

    private void set_IsReleasedMusic(bool value)
    {
        return;
    }

    private void set_MasterMusicCollaboration(MasterMusicCollaboration value)
    {
        TailCall(Unresolved);
    }

    private void set_MusicData(MasterMusic value)
    {
        TailCall(Unresolved);
    }

    private void set_MusicId(int value)
    {
        return;
    }

    private void set_MusicSettingData(MusicSettingData value)
    {
        TailCall(Unresolved);
    }

    private void set_PublishTime(DateTime value)
    {
        return;
    }

    private void set_VocalData(MasterMusicVocalModel value)
    {
        TailCall(Unresolved);
    }

    private void set_VocalName(string value)
    {
        TailCall(Unresolved);
    }

}
