// Sekai.Mysekai.MysekaiMusicRecordModel
namespace Sekai.Mysekai;

class MysekaiMusicRecordModel
{
    public MysekaiMusicRecordModel(int mysekaiMusicRecordId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<MusicViewDataBase>(/* … */);
        Mysekai.MysekaiMusicRecordModel.SetupMasterData(/* … */);
        TailCall(Sekai.Mysekai.MysekaiMusicRecordModel.SetupUserData);
    }

    public MysekaiMusicRecordModel(int mysekaiMusicRecordId, int vocalId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<MusicViewDataBase>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        Mysekai.MysekaiMusicRecordModel.SetupMasterData(/* … */);
        Mysekai.MysekaiMusicRecordModel.SetupUserData(/* … */);
        return Result();
    }

    public bool ContainsWord(string word)
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        CP.Extensions.StringExtensions.RemoveSpace(/* … */);
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        CP.Extensions.StringExtensions.RemoveSpace(/* … */);
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return Result();

    B5:
        CP.Extensions.StringExtensions.RemoveSpace(/* … */);
        TailCall(Sekai.Extensions.StringExtensions.ContainsOptions);
    }

    private MasterMusicVocalModel GetDefaultMusicVocalModel(MasterMusicAllModel musicAllModel)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMusicRecordModel.<>c__DisplayClass70_0>(/* … */);
        if (x19 == 0) goto B12;
        _ = MasterMusicAllModel.ExistsMultipleMusicVocals;
        if ((w0 & (1UL << 0)) == 0) goto B9;
        Mysekai.MysekaiRecordSettingDataList.GetOrCreateSettingDataList(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.MysekaiRecordSettingDataList.GetOrCreateSettingData(/* … */);
        if (x0 == 0) goto B14;
        if (x20 == 0) goto B15;
        _ = MasterMusicAllModel.MusicVocals;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B10;
        return Result();

    B9:
        _ = MasterMusicAllModel.MusicVocals;
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        goto B11;

    B10:
        _ = MasterMusicAllModel.MusicVocals;
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);

    B11:
        return Result();

    B12:
        UnresolvedCall();
        goto B36;

    B13:
        UnresolvedCall();
        goto B36;

    B14:
        UnresolvedCall();
        goto B36;

    B15:
        UnresolvedCall();
        goto B36;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B35:
        UnresolvedCall();
        UnresolvedCall();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupMasterData(int mysekaiMusicRecordId)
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
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterMysekaiMusicRecord(/* … */);
        if (x0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        TailCall(Sekai.Mysekai.MysekaiMusicRecordModel.SetupMusicSoundtrack);

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B27;
        _ = MasterMusicAllModel.Id;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B27;
        _ = ApplicationLocalSettings.DefaultMusicType;
        MusicViewDataBase.SetupData(/* … */);
        TailCall(Sekai.Mysekai.MysekaiMusicRecordModel.SetupMusic);

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B14;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B15;

    B14:

    B15:
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B17:
        if (w8 == 0) goto B25;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogError(/* … */);
        return;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B27:
        UnresolvedCall();
    }

    private void SetupMusic()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = MusicViewDataBase.MusicId;
        if (x20 == 0) goto B46;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x20 == 0) goto B46;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B46;
        _ = MasterMusicModel.Title;
        UnresolvedCall();
        _ = MasterMusicAllModel.ArtistName;
        UnresolvedCall();
        _ = MasterMusicAllModel.ExistsMultipleMusicVocals;
        Mysekai.MysekaiMusicRecordModel.GetDefaultMusicVocalModel(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B42;
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B50;
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B14:
        _ = MasterMusicAllModel.Id;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B16:
        if (w8 == 0) goto B25;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        CP.LogUtility.LogError(/* … */);

    B22:
        return;

    B50:
        _ = MasterMusicVocalModel.Id;
        goto B31;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        Mysekai.MysekaiMusicRecordModel.SetupMusicVocalInfo(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B37;
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B37:
        _ = MasterMusicVocalModel.Id;
        goto B41;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();

    B41:
        MusicViewDataBase.SetMasterMusicVocal(/* … */);

    B42:
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B46;
        _ = MasterMusicModel.Seq;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B46;
        _ = MasterMusicModel.Pronunciation;
        UnresolvedCall();
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B46;
        _ = MasterMusicModel.FillerSec;
        return;

    B46:
        UnresolvedCall();
    }

    private void SetupMusicSoundtrack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterMysekaiMusicRecord(/* … */);
        if (x0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterMusicSoundTrack(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterMusicSoundTrackCategory(/* … */);
        if (x0 == 0) goto B11;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleNames.GetMysekaiMusicRecordSoundtrackJacketName(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void SetupMusicVocalInfo(int vocalId)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B20;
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

    B20:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMusicRecordModel.<>c__DisplayClass71_0>(/* … */);
        if (x20 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = MusicViewDataBase.MusicId;
        if (x21 == 0) goto B17;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x21 == 0) goto B17;
        _ = MasterMusicAllModel.MusicVocals;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B16;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        MusicUtility.GetVocalText(/* … */);
        UnresolvedCall();
        _ = MasterMusicVocalModel.AssetBundleName;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetLiveMusicName(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        MusicUtility.GetJacketVariableResourceInfo(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterMusicAssetVariant(/* … */);
        if (x0 == 0) goto B14;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B15;

    B14:

    B15:

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void SetupUserData()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x20 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x8, #0
        if (x8 == 0) goto B7;
        goto B7;

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public ValueTuple<string, string> get_BGMResourceInfo()
    {
        return Result();
    }

    public bool get_ExistsMultipleMusicVocals()
    {
        return Result();
    }

    public float get_FillerSec()
    {
        return Result();
    }

    public bool get_InPossession()
    {
        return Result();
    }

    public bool get_IsMusicAssetVariant()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        return Result();
    }

    public bool get_IsSettingBGM()
    {
        return Result();
    }

    public bool get_IsSoundTrack()
    {
        // cmp w8, #1
        return Result();
    }

    public ValueTuple<string, string> get_JacketResourceInfo()
    {
        return Result();
    }

    public string get_MusicArtistName()
    {
        return Result();
    }

    public Nullable<int> get_MusicAssetVariantId()
    {
        return Result();
    }

    public string get_MusicTitle()
    {
        return Result();
    }

    public MysekaiMusicTrackType get_MusicTrackType()
    {
        return Result();
    }

    public Nullable<int> get_MusicVocalId()
    {
        return Result();
    }

    public string get_MusicVocalName()
    {
        return Result();
    }

    public long get_ObtainedAt()
    {
        return Result();
    }

    public string get_Pronunciation()
    {
        return Result();
    }

    public string get_RecordTitle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        TailCall(System.String.Format);
    }

    public int get_Seq()
    {
        return Result();
    }

    private void set_BGMResourceInfo(ValueTuple<string, string> value)
    {
        TailCall(Unresolved);
    }

    private void set_ExistsMultipleMusicVocals(bool value)
    {
        return;
    }

    private void set_FillerSec(float value)
    {
        return;
    }

    private void set_InPossession(bool value)
    {
        return;
    }

    public void set_IsSettingBGM(bool value)
    {
        return;
    }

    private void set_JacketResourceInfo(ValueTuple<string, string> value)
    {
        TailCall(Unresolved);
    }

    private void set_MusicArtistName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_MusicAssetVariantId(Nullable<int> value)
    {
        return;
    }

    private void set_MusicTitle(string value)
    {
        TailCall(Unresolved);
    }

    private void set_MusicTrackType(MysekaiMusicTrackType value)
    {
        return;
    }

    private void set_MusicVocalId(Nullable<int> value)
    {
        return;
    }

    private void set_MusicVocalName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_ObtainedAt(long value)
    {
        return;
    }

    private void set_Pronunciation(string value)
    {
        TailCall(Unresolved);
    }

    private void set_Seq(int value)
    {
        return;
    }

}
