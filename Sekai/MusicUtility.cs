// Sekai.MusicUtility
namespace Sekai;

class MusicUtility
{
    static MusicUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterConfigToString(/* … */);
        if (x0 == 0) goto B18;
        System.String.Split(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B9;

    B8:
        // cmp x21, x8
        if (ArmCondition.GE) goto B17;

    B9:
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B14;
        if (x8 == 0) goto B18;
        // cmp x21, x9
        if (ArmCondition.HS) goto B16;
        // cmp x21, x8
        if (ArmCondition.LT) goto B9;
        goto B17;

    B14:
        if (x8 == 0) goto B18;
        // cmp x21, x9
        if (ArmCondition.LO) goto B8;

    B16:
        UnresolvedCall();

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    private static void AssortMyListMusic(CategoryTabType type, Dictionary<int, MusicViewDataBase> musicAllCellDataListMap, MusicDifficulty difficultyType, LiveType liveType, bool isCustomRoom, ref List<int> tempTags, Dictionary<int, MusicSelectMusicCustomScoreData> musicCustomScoreDataDic)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        // cmp w25, #0xf
        if (ArmCondition.EQ) goto B25;
        if (w8 == 0) goto B6;
        MusicUtility.GetMyList(/* … */);
        if (x0 != 0) goto B29;
        goto B25;

    B6:
        UnresolvedCall();
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B25;

    B29:
        if (x28 == 0) goto B26;
        // cmp w8, #1
        if (x24 == 0) goto B24;
        if (ArmCondition.LT) goto B25;
        goto B14;

    B32:
        if (x0 == 0) goto B26;
        UnresolvedCall();

    B33:
        // cmp x19, x8
        if (ArmCondition.GE) goto B25;

    B14:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B26;
        // cmp x9, x8
        if (ArmCondition.NE) goto B21;
        _ = Mysekai.MysekaiMusicRecordModel.IsSoundTrack;
        if (w0 == 0) goto B21;
        // cmp w25, #0x11
        if (ArmCondition.EQ) goto B32;
        if (w25 == 0) goto B32;
        goto B33;

    B21:
        _ = MusicViewDataBase.IsPublished;
        if (w0 == 0) goto B33;
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        if (w8 == 0) goto B42;
        MusicUtility.HasSelectableCustomScore(/* … */);
        if (w0 != 0) goto B32;
        goto B33;

    B42:
        UnresolvedCall();
        MusicUtility.HasSelectableCustomScore(/* … */);
        if (w0 != 0) goto B32;
        goto B33;

    B24:
        if (ArmCondition.GE) goto B26;

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    private static void AssortTournamentMusic(Dictionary<int, MusicViewDataBase> musicAllCellDataListMap, MusicDifficulty difficultyType, ref List<int> tempTags)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B37;
        goto B22;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;

    B37:
        MasterDataManager.GetMasterMusicTags(/* … */);
        PreliminaryTournamentUtility.GetSpecifiedMusicIds(/* … */);
        if (x22 == 0) goto B22;
        if (x19 == 0) goto B23;
        if (x0 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        goto B13;

    B33:
        // cmp w26, w8
        if (ArmCondition.GE) goto B30;

    B13:
        if (x21 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B22;
        _ = MusicViewDataBase.IsPublished;
        if (w0 == 0) goto B33;
        // cmp x9, x8
        if (ArmCondition.NE) goto B20;
        _ = Mysekai.MysekaiMusicRecordModel.IsSoundTrack;
        if ((w0 & (1UL << 0)) != 0) goto B33;

    B20:
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if (w0 == 0) goto B33;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        goto B33;

    B23:
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        UnresolvedCall();

    B25:
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;

    B27:
        if (x8 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        // cmp w20, w8
        if (ArmCondition.LT) goto B27;

    B30:
        return;

    B22:
        UnresolvedCall();
    }

    private static void AssortUseCategoryMusic(CategoryTabType category, Dictionary<int, MusicViewDataBase> musicAllCellDataListMap, MusicDifficulty difficultyType, LiveType liveType, bool isCustomRoom, ref List<int> tempTags, Dictionary<int, MusicSelectMusicCustomScoreData> musicCustomScoreDataDic)
    {
        // Generated implementations: 1, 88 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicUtility.GetMusicTagByCategoryType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B90;
        MasterDataManager.GetMasterMusicTags(/* … */);
        if (x21 == 0) goto B90;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B103;
        if ((w9 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B83:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B84;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B84:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        _ = Mysekai.MysekaiMusicRecordModel.IsSoundTrack;
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B24;
        if (w26 != 0) goto B101;
        goto B33;

    B24:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        _ = MasterDataManager.MasterMysekaiMusicRecordCategories;
        if (w8 != 0) goto B98;
        UnresolvedCall();

    B98:
        if (x28 != 0) goto B100;
        if (w9 != 0) goto B99;
        UnresolvedCall();

    B99:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B100:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w26 == 0) goto B33;

    B101:
        // cmp w26, #0x11
        if (ArmCondition.NE) goto B7;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B37;
        goto B102;

    B85:
        if ((w9 & (1UL << 0)) != 0) goto B102;

    B37:
        UnresolvedCall();

    B102:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B65;
        UnresolvedCall();
        goto B7;

    B103:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B104:
        // cmp w26, #0x11
        if (ArmCondition.NE) goto B105;

    B42:
        return;

    B105:
        if (x25 == 0) goto B90;
        // cmp w26, #0x10
        if (ArmCondition.NE) goto B54;
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;
        goto B108;

    B56:
        UnresolvedCall();

    B107:
        // cmp w23, w8
        if (ArmCondition.GE) goto B42;

    B108:
        if (x27 == 0) goto B90;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B107;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B90;
        _ = MusicViewDataBase.IsPublished;
        if (w0 == 0) goto B107;
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if (x0 != 0) goto B56;

    B90:
        UnresolvedCall();

    B54:
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;
        goto B112;

    B111:
        // cmp w23, w8
        if (ArmCondition.GE) goto B42;

    B112:
        if (x27 == 0) goto B90;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B111;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B90;
        _ = MusicViewDataBase.IsPublished;
        if (w0 == 0) goto B111;
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B119;
        if (w8 == 0) goto B118;
        MusicUtility.HasSelectableCustomScore(/* … */);
        if (w0 == 0) goto B111;
        goto B119;

    B118:
        UnresolvedCall();
        MusicUtility.HasSelectableCustomScore(/* … */);
        if (w0 == 0) goto B111;

    B119:
        if (x0 == 0) goto B90;
        UnresolvedCall();
        goto B111;

    B65:
        UnresolvedCall();
        goto B67;

    B66:
        UnresolvedCall();

    B67:
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;
        goto B120;

    B120:
        // cmp w1, #1
        if (ArmCondition.NE) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x27 == 0) goto B104;
        UnresolvedCall();

    B82:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void AssortVocaloidMusic(Dictionary<int, MusicViewDataBase> musicAllCellDataListMap, MusicDifficulty difficultyType, LiveType liveType, bool isCustomRoom, ref List<int> tempTags, Dictionary<int, MusicSelectMusicCustomScoreData> musicCustomScoreDataDic)
    {
        if ((w8 & (1UL << 0)) == 0) goto B46;
        if (w8 == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B36;

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;

    B6:
        MasterDataManager.GetMasterMusicTags(/* … */);
        if (x0 == 0) goto B36;
        // cmp w8, #1
        if (x24 == 0) goto B33;
        if (ArmCondition.LT) goto B34;
        goto B39;

    B10:
        UnresolvedCall();

    B49:
        // cmp w28, w8
        if (ArmCondition.GE) goto B34;

    B39:
        if (x19 == 0) goto B36;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B49;
        if (x0 == 0) goto B36;
        // cmp x9, x8
        if (ArmCondition.NE) goto B18;
        _ = Mysekai.MysekaiMusicRecordModel.IsSoundTrack;
        if ((w0 & (1UL << 0)) != 0) goto B49;
        if (x0 == 0) goto B36;

    B18:
        _ = MusicViewDataBase.IsPublished;
        if (w0 == 0) goto B49;
        if (x0 == 0) goto B36;
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (w8 == 0) goto B55;
        MusicUtility.HasSelectableCustomScore(/* … */);
        if (w0 == 0) goto B49;
        goto B21;

    B55:
        UnresolvedCall();
        MusicUtility.HasSelectableCustomScore(/* … */);
        if (w0 == 0) goto B49;

    B21:
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = MasterMusicAllModel.IsForVirtualSinger;
        if (w0 == 0) goto B49;
        if (x0 != 0) goto B10;
        goto B36;

    B33:
        if (ArmCondition.GE) goto B35;

    B34:
        return;

    B35:

    B36:
        UnresolvedCall();
    }

    public static bool CanSwitchToWatchableMvVocal(MasterMusicAllModel musicAll, int currentVocalId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B48;
        _ = MasterMusicAllModel.MusicVocals;
        if (x0 == 0) goto B48;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B11;
        goto B44;

    B10:
        CallIndirect(x9);
        if (x0 == 0) goto B44;

    B11:
        goto B13;

    B12:
        if (x21 == 0) goto B44;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x22 == 0) goto B46;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B45;
        _ = MasterMusicVocalModel.Id;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B12;
        _ = MasterMusicAllModel.Id;
        _ = MasterMusicVocalModel.Id;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        MusicUtility.HasAnyWatchableMv(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (x20 != 0) goto B35;
        goto B42;

    B34:
        if (x20 == 0) goto B42;

    B35:
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);

    B42:
        if (x19 != 0) goto B49;
        return Result();

    B44:
        UnresolvedCall();
        goto B47;

    B45:
        UnresolvedCall();
        goto B47;

    B46:
        UnresolvedCall();

    B47:

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B35;
        goto B42;

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool CheckAnyUserMusicAllPerfect(UserMusicResult[] results)
    {
        if (x0 == 0) goto B8;
        // cmp w9, #1
        if (ArmCondition.LT) goto B7;
        goto B4;

    B3:
        if (ArmCondition.EQ) goto B7;

    B4:
        if (x10 == 0) goto B3;
        if ((w10 & (1UL << 0)) == 0) goto B3;
        return Result();

    B7:

    B8:
        return Result();
    }

    public static bool CheckAnyUserMusicAllPerfect(int musicId, string difficulty)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B8;
        goto B25;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;

    B8:
        UserDataManager.GetUserMusicResult(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        UserDataManager.GetUserMusicResult(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B25;
        if (x21 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B14:
        if (w8 == 0) goto B26;
        UnresolvedCall();
        if (x19 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B26;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        goto B31;

    B20:
        if (ArmCondition.EQ) goto B24;

    B31:
        if (x9 == 0) goto B20;
        if ((w9 & (1UL << 0)) == 0) goto B20;
        return Result();

    B24:
        return Result();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool CheckAnyUserMusicClear(UserMusicResult[] results)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        goto B6;

    B5:
        // cmp x20, w8, sxtw
        if (ArmCondition.GE) goto B9;

    B6:
        if (x9 == 0) goto B5;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        goto B5;

    B9:
        return Result();

    B10:
        return Result();
    }

    public static bool CheckAnyUserMusicClear(int musicId, string difficulty)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B8;
        goto B28;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;

    B8:
        UserDataManager.GetUserMusicResult(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        UserDataManager.GetUserMusicResult(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B28;
        if (x21 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B14:
        if (w8 == 0) goto B29;
        UnresolvedCall();
        if (x22 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B29;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        goto B24;

    B33:
        // cmp x21, w8, sxtw
        if (ArmCondition.GE) goto B26;

    B24:
        if (x9 == 0) goto B33;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        goto B33;

    B26:
        return Result();

    B27:
        return Result();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool CheckAnyUserMusicFullCombo(UserMusicResult[] results)
    {
        if (x0 == 0) goto B8;
        // cmp w9, #1
        if (ArmCondition.LT) goto B7;
        goto B4;

    B3:
        if (ArmCondition.EQ) goto B7;

    B4:
        if (x10 == 0) goto B3;
        if ((w10 & (1UL << 0)) == 0) goto B3;
        return Result();

    B7:

    B8:
        return Result();
    }

    public static bool CheckAnyUserMusicFullCombo(int musicId, string difficulty)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B8;
        goto B25;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;

    B8:
        UserDataManager.GetUserMusicResult(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        UserDataManager.GetUserMusicResult(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B25;
        if (x21 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B14:
        if (w8 == 0) goto B26;
        UnresolvedCall();
        if (x19 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B26;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        goto B31;

    B20:
        if (ArmCondition.EQ) goto B24;

    B31:
        if (x9 == 0) goto B20;
        if ((w9 & (1UL << 0)) == 0) goto B20;
        return Result();

    B24:
        return Result();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool CheckChangedVocal(int musicId)
    {
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B3;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x0 == 0) goto B3;
        // cmp w8, #0
        return Result();

    B3:
        UnresolvedCall();
    }

    public static bool CheckDifferentDefaultMusic(DefaultMusicType defaultMusicType)
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        _ = ApplicationLocalSettings.DefaultMusicType;
        // cmp w0, w19
        return Result();

    B2:
        UnresolvedCall();
    }

    public static bool CheckLimitedTimeMusicExpiredAndShowDialog(int musicId, Action onExpired)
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
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterLimitedTimeMusic(/* … */);
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B8;
        TimeUtility.GetCurrentTimestamp(/* … */);
        TimeUtility.IsWithinTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B6:

    B7:
        return Result();

    B8:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        TimeUtility.IsWithinTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B14:
        return Result();

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B16:
        if (x19 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B19:
        UnresolvedCall();
    }

    public static string ConvertNamesTextToMultiLineText(string namesStr)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x21 == 0) goto B21;
        System.String.IndexOf(/* … */);
        // cmp w0, #0
        System.String.Split(/* … */);
        if (x0 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B24;
        if (w8 == 0) goto B9;

    B6:
        // cmp w8, #1
        if (ArmCondition.GE) goto B10;
        goto B17;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B10:
        if (x19 == 0) goto B29;
        // fcmp s1, s0
        System.Text.StringBuilder.Append(/* … */);
        System.Text.StringBuilder.Append(/* … */);
        // cmp w8, #2
        if (ArmCondition.LT) goto B18;

    B26:
        // cmp x22, x24
        if (ArmCondition.NE) goto B27;
        _ = System.Text.StringBuilder.Length;
        System.Text.StringBuilder.Remove(/* … */);
        System.Text.StringBuilder.AppendLine(/* … */);
        System.Text.StringBuilder.Append(/* … */);

    B27:
        // cmp x24, w8, uxtw
        if (ArmCondition.HS) goto B20;
        System.Text.StringBuilder.Append(/* … */);
        System.Text.StringBuilder.Append(/* … */);
        // cmp x24, w8, sxtw
        if (ArmCondition.LT) goto B26;

    B17:
        if (x19 == 0) goto B21;

    B18:
        _ = System.Text.StringBuilder.Length;
        System.Text.StringBuilder.Remove(/* … */);
        TailJumpIndirect(x2);

    B29:
        // tst x8, #0x7fffffff
        if (ArmCondition.NE) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    private static List<int> CreateLimitedMusic(Dictionary<int, MusicViewDataBase> musicViewDataMap, MusicDifficulty difficultyType)
    {
        // Generated implementations: 2, 160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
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

    B19:
        UnresolvedCall();
        CallConstructor<MusicUtility.<>c__DisplayClass111_0>(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterMusicTags(/* … */);
        UnresolvedCall();
        CallConstructor<Service.LimitedTimeMusicService>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x20 != 0) goto B17;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;
        return Result();

    B15:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    private static int[] CreateLimitedTermMusicIds(Dictionary<int, MusicViewDataBase> musicViewDataMap, MusicDifficulty difficultyType, MasterSpecialSeason specialSeason)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicUtility.CreateLimitedMusic(/* … */);
        MusicUtility.CreateSpecialSeasonMusicIds(/* … */);
        if (x21 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B6:
        UnresolvedCall();
    }

    public static MusicPlayRecordData CreateMusicPlayRecordData(string playType, int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicPlayRecordData>(/* … */);
        if (x21 == 0) goto B4;
        MusicPlayRecordData.Setup(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static List<MusicItemData> CreateMusicVideoItemDataList(Dictionary<int, MusicViewDataBase> allMusicViewDataBases, CategoryTabType tag, MusicVideoFilterKey filterKey)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        MusicUtility.GetMusicIds(/* … */);
        if (x0 == 0) goto B33;
        // cmp w8, #1
        if (x20 == 0) goto B31;
        if (ArmCondition.LT) goto B32;
        goto B9;

    B8:
        // cmp x26, x8
        if (ArmCondition.GE) goto B32;

    B9:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B33;
        if (w8 == 0) goto B40;
        MusicUtility.HasAnyMV(/* … */);
        if (w0 == 0) goto B8;
        goto B23;

    B40:
        UnresolvedCall();
        MusicUtility.HasAnyMV(/* … */);
        if (w0 == 0) goto B8;

    B23:
        if (w8 == 0) goto B26;
        MusicUtility.IsTargetMusicItem(/* … */);
        if (w0 == 0) goto B8;
        goto B27;

    B26:
        UnresolvedCall();
        MusicUtility.IsTargetMusicItem(/* … */);
        if (w0 == 0) goto B8;

    B27:
        UnresolvedCall();
        CallConstructor<MusicItemData>(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        MusicUtility.ForceUpdateAprilFoolVocalIdIfNeeded(/* … */);
        if (x21 == 0) goto B33;
        UnresolvedCall();
        goto B8;

    B31:
        if (ArmCondition.GE) goto B33;

    B32:
        return Result();

    B33:
        UnresolvedCall();
    }

    public static List<MusicItemData> CreateMyListCellDataList(Dictionary<int, MusicViewDataBase> allMusicViewDataBases, Dictionary<int, MasterMusicAll> masterMusicAllMap, string playType, CategoryTabType type, MusicSelectClearFilterType clearFilter, MusicSelectMusicFilterType musicFilter, MusicSelectMVFilterType[] unCheckedFilterMVTypes, LiveType liveType, MusicDifficulty difficulty = (MusicDifficulty)1, bool isCustomRoom = false)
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        MusicUtility.GetMusicIds(/* … */);
        if (x0 == 0) goto B21;
        // cmp w8, #1
        if (x23 == 0) goto B18;
        if (ArmCondition.LT) goto B19;
        goto B11;

    B25:
        // cmp x21, x8
        if (ArmCondition.GE) goto B19;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B25;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        MusicUtility.IsTargetMusicItem(/* … */);
        if (w0 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<MyListCellData>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicUtility.ForceUpdateAprilFoolVocalIdIfNeeded(/* … */);
        if (x25 == 0) goto B21;
        UnresolvedCall();
        goto B25;

    B18:
        if (ArmCondition.GE) goto B20;

    B19:
        return Result();

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        UnresolvedCall();
    }

    private static List<int> CreateSpecialSeasonMusicIds(Dictionary<int, MusicViewDataBase> musicViewDataMap, MusicDifficulty difficultyType, MasterSpecialSeason specialSeason)
    {
        // Generated implementations: 3, 296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B37;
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
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<MusicUtility.<>c__DisplayClass113_0>(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetSpecialSeasonMusicVocals(/* … */);
        if (x0 == 0) goto B13;
        if (w9 == 0) goto B27;
        if (x20 != 0) goto B31;
        goto B28;

    B27:
        UnresolvedCall();
        if (x20 != 0) goto B31;

    B28:
        if (w10 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B14;

    B13:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B14:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterMusicTags(/* … */);
        if (x0 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B33;
        if (x1 != 0) goto B36;
        goto B34;

    B33:
        UnresolvedCall();
        if (x1 != 0) goto B36;

    B34:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B25:
        UnresolvedCall();
    }

    public static UniTask<bool> ExcuteMusicVideoAPI(int musicId, int vocalId, string status, MusicCategory musicCategory)
    {
        // Async MoveNext: 1296 bytes, 59 blocks, 21 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.PostUserMusicVideoAPI..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1432 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static bool ExistOriginalJacket(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B12;
        // cmp w21, w22
        if (ArmCondition.GE) goto B11;
        if (w9 != 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B12;

    B9:
        // cmp w21, w9
        if (ArmCondition.HS) goto B13;
        // cmp w9, w19
        if (ArmCondition.NE) goto B3;

    B11:
        // cmp w21, w22
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public static bool ExistsMyList(int listNo)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B6;

    B3:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        MusicUtility.GetMyList(/* … */);
        if (x0 != 0) goto B3;

    B6:
        return Result();
    }

    public static int FindFirstWatchableMvVocalId(MasterMusicAllModel musicAll)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B46;
        _ = MasterMusicAllModel.MusicVocals;
        if (x0 == 0) goto B46;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x9);

    B11:
        if (x20 == 0) goto B42;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if (x20 == 0) goto B43;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        _ = MasterMusicAllModel.Id;
        if (x20 == 0) goto B44;
        _ = MasterMusicVocalModel.Id;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        MusicUtility.HasAnyWatchableMv(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        _ = MasterMusicVocalModel.Id;
        if (x21 != 0) goto B33;
        goto B40;

    B32:
        if (x21 == 0) goto B40;

    B33:
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);

    B40:
        if (x19 != 0) goto B47;
        return Result();

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B33;
        goto B40;

    B58:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void ForceUpdateAprilFoolVocalIdIfNeeded(ref MusicItemData result)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if (w0 != 0) goto B6;

    B28:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if (w0 == 0) goto B28;

    B6:
        if (x8 == 0) goto B22;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        SpecialSeasonUtility.GetAprilFoolVocalId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;
        if (x8 == 0) goto B22;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        SpecialSeasonUtility.GetCurrentSpecialSeasonMusicVocal(/* … */);
        if (x0 == 0) goto B17;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        if (x8 == 0) goto B22;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        SpecialSeasonUtility.SetAprilFoolVocalId(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B22;
        MusicItemData.ChangeMusicVocal(/* … */);
        if (x0 == 0) goto B22;
        MusicItemData.UpdateVocalName(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    public static string FormatPlayLevel(int playLevel, bool isPlus, float plusSizeRate = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) == 0) goto B25;
        // fcmp s8, s0
        if (ArmCondition.GE) goto B26;
        if (w8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B6:
        if (w8 == 0) goto B36;

    B7:
        _ = System.Globalization.CultureInfo.InvariantCulture;
        System.Single.ToString(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = System.Globalization.CultureInfo.InvariantCulture;
        System.Single.ToString(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B39;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B14:
        if (w8 == 0) goto B37;
        UnresolvedCall();
        if (x22 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B37;
        UnresolvedCall();
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B20:
        // cmp w8, #2
        if (ArmCondition.LS) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B23:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B37;
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B33;

    B25:
        System.Int32.ToString(/* … */);
        goto B33;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = System.Globalization.CultureInfo.InvariantCulture;
        System.Single.ToString(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);

    B33:
        return Result();

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B36:
        UnresolvedCall();
        goto B7;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    public static string FormatPlayLevelWithPlusFontSize(int playLevel, bool isPlus, float plusFontSize, float digitFontSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) == 0) goto B24;
        if (w8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B5:
        if (w8 == 0) goto B28;

    B6:
        _ = System.Globalization.CultureInfo.InvariantCulture;
        System.Single.ToString(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = System.Globalization.CultureInfo.InvariantCulture;
        System.Single.ToString(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B31;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B13:
        if (w8 == 0) goto B29;
        UnresolvedCall();
        if (x22 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B16:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B29;
        UnresolvedCall();
        if (x20 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B19:
        // cmp w8, #2
        if (ArmCondition.LS) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B22:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B29;
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B25;

    B24:
        System.Int32.ToString(/* … */);

    B25:
        return Result();

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B28:
        UnresolvedCall();
        goto B6;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

    public static MusicClearStatus GetBetterClearStatus(int[] clearStatuses)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        if (x19 == 0) goto B10;

    B12:
        // cmp w9, #1
        if (ArmCondition.LT) goto B11;

    B5:
        // cmp w10, w0
        // cmp w0, #4
        if (ArmCondition.EQ) goto B7;
        if (ArmCondition.NE) goto B5;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        if (x19 != 0) goto B12;

    B10:
        UnresolvedCall();

    B11:
        return Result();
    }

    public static int GetBetterClearStatusInt(int[] clearStatuses)
    {
        if (x0 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        // cmp w10, w0
        // cmp w0, #4
        if (ArmCondition.EQ) goto B5;
        if (ArmCondition.NE) goto B3;

    B5:
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static CategoryTabType GetCategoryTypeByUnitType(UnitType musicTag)
    {
        // cmp w0, #8
        if (ArmCondition.HS) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MusicClearStatus GetClearStatus(MasterMusicAllModel musicAllModel, MusicDifficulty musicDifficulty)
    {
        // Generated implementations: 1, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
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

    B25:
        UnresolvedCall();
        CallConstructor<MusicUtility.<>c__DisplayClass27_0>(/* … */);
        if (x21 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        MasterMusicAllModel.ExistDifficulty(/* … */);
        if (w0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B9:
        return Result();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B12:
        if (w8 == 0) goto B21;

    B13:
        if (x19 == 0) goto B22;

    B24:
        // cmp w9, #1
        if (ArmCondition.LT) goto B23;

    B16:
        // cmp w10, w0
        // cmp w0, #4
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B16;
        goto B9;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B21:
        UnresolvedCall();
        if (x19 != 0) goto B24;

    B22:
        UnresolvedCall();

    B23:
        return Result();
    }

    public static MusicClearStatus GetClearStatusFromPlayResult(string playResult)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        System.String.op_Equality(/* … */);
        return Result();
    }

    public static int GetClearStatusInt(UserMusicResult userMusicResult)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        return Result();

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B7;
        return Result();

    B7:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        return Result();

    B9:
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        return Result();

    B10:
        UnresolvedCall();
    }

    public static string GetClearStatusSpriteName(string playResult, bool allPerfectFlag, bool fullComboFlag)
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
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B6;
        // cmp w20, #0
        // cmp w19, #0
        return Result();

    B6:
        return Result();
    }

    public static string GetCreatorInfoStr(string artistName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        // cmp w0, #0
        TailCall(System.String.Format);
    }

    public static int GetCurrentVocalId(MasterMusicAllModel musicAll)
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
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x19 == 0) goto B36;
        _ = MasterMusicAllModel.Id;
        if (x20 == 0) goto B36;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicUtility.GetDefaultVocal(/* … */);
        if (x21 == 0) goto B36;
        if (w8 == 0) goto B21;
        if (w8 == 0) goto B12;
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 == 0) goto B13;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B14;
        goto B36;

    B12:
        UnresolvedCall();
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 != 0) goto B10;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;

    B14:
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (w8 == 0) goto B17;
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        goto B20;

    B17:
        UnresolvedCall();
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B18:
        if (x22 == 0) goto B36;
        // cmp w24, w8
        if (ArmCondition.NE) goto B21;

    B20:
        return Result();

    B21:
        if (x20 == 0) goto B36;
        _ = MasterMusicVocalModel.Id;
        if (w0 == 0) goto B24;
        TailCall(Sekai.MasterMusicVocalModel.get_Id);

    B24:
        _ = MasterMusicAllModel.MusicVocals;
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B26;
        _ = MasterMusicVocalModel.Id;
        return Result();

    B26:
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B32:
        if (w8 == 0) goto B29;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B36:
        UnresolvedCall();
    }

    public static string GetCustomMusicScorePlayResult(int life, bool fullPerfectFlg, bool fullComboFlg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #0
        // cmp w20, #0
        // cmp w19, #1
        return Result();
    }

    public static MasterMusicVocalModel GetDefaultVocal(MasterMusicAllModel musicAll)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<MusicUtility.<>c__DisplayClass62_0>(/* … */);
        if (x19 == 0) goto B9;
        _ = MasterMusicAllModel.Id;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicUtility.GetDefaultVocalType(/* … */);
        if (x20 == 0) goto B9;
        _ = MasterMusicAllModel.MusicVocals;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        return Result();

    B8:
        _ = MasterMusicAllModel.MusicVocals;
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static int GetDefaultVocalIfChanged(int vocalId, MasterMusicAllModel musicAll)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        MusicUtility.GetDefaultVocal(/* … */);
        if (x21 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        MusicUtility.GetDefaultVocal(/* … */);
        if (x21 == 0) goto B12;

    B6:
        _ = MasterMusicAllModel.Id;
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B12;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x0 == 0) goto B12;
        if (x20 == 0) goto B11;
        if (w8 == 0) goto B11;
        TailCall(Sekai.MasterMusicVocalModel.get_Id);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public static MusicVocalType GetDefaultVocalType(MasterMusicAllModel masterMusic, int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B33;
        MusicSettingDataList.LoadFromStorage(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B31;
        _ = ApplicationLocalSettings.DefaultMusicType;
        // cmp w0, #0
        if (x21 == 0) goto B31;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x0 == 0) goto B31;
        if (w8 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (w8 == 0) goto B15;
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 == 0) goto B16;

    B10:
        if (w8 == 0) goto B17;

    B11:
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        goto B36;

    B33:

    B13:
        return Result();

    B15:
        UnresolvedCall();
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 != 0) goto B10;

    B16:
        if (w8 != 0) goto B11;

    B17:
        UnresolvedCall();
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;

    B18:
        if (x20 == 0) goto B20;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B21;

    B20:

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        // cmp w22, w21
        if (ArmCondition.NE) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B36:
        if (x20 == 0) goto B13;
        _ = MasterMusicVocal.MusicVocalType;
        return Result();

    B31:
        UnresolvedCall();
    }

    public static string GetDifficultyString(MusicDifficulty difficultyType)
    {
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
        // cmp w19, #2
        if (ArmCondition.LE) goto B25;
        // cmp w19, #4
        if (ArmCondition.GT) goto B29;
        // cmp w19, #3
        if (ArmCondition.EQ) goto B15;
        // cmp w19, #4
        if (ArmCondition.NE) goto B5;
        return Result();

    B25:
        if (w19 == 0) goto B4;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B14;
        // cmp w19, #2
        if (ArmCondition.NE) goto B5;
        return Result();

    B29:
        // cmp w19, #5
        if (ArmCondition.EQ) goto B16;
        // cmp w19, #6
        if (ArmCondition.NE) goto B5;
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B17;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B8:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CP.LogUtility.LogError(/* … */);

    B14:
        return Result();

    B15:
        return Result();

    B16:
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int GetDisplayIndexByMusicDifficulty(MusicDifficulty difficulty)
    {
        return Result();
    }

    public static ValueTuple<string, string> GetJacketResourceDefault(MasterMusicAll musicAll)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMusicJacketName(/* … */);
        if (x8 == 0) goto B8;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public static ValueTuple<string, string> GetJacketResourceInfo(MasterMusicAllModel musicAll)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x19 == 0) goto B21;
        _ = MasterMusicAllModel.Id;
        if (x20 == 0) goto B21;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x0 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.CheckExistMasterMusicAssetVariant(/* … */);
        if (w0 == 0) goto B27;
        if (w20 == 0) goto B34;
        if (w9 != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        MusicUtility.GetJacketVariableResourceInfo(/* … */);
        return Result();

    B27:
        if (w9 == 0) goto B30;
        TailCall(Sekai.MusicUtility.GetJacketResourceDefault);

    B34:
        UnresolvedCall();
        CallConstructor<MusicUtility.<>c__DisplayClass66_0>(/* … */);
        _ = MasterMusicAllModel.Id;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        MusicUtility.GetDefaultVocalType(/* … */);
        if (x20 == 0) goto B21;
        _ = MasterMusicAllModel.MusicVocals;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B31;
        _ = MasterMusicVocalModel.Id;
        if (w9 != 0) goto B26;
        goto B25;

    B30:
        UnresolvedCall();
        TailCall(Sekai.MusicUtility.GetJacketResourceDefault);

    B31:
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        MusicUtility.GetJacketResourceDefault(/* … */);
        return Result();

    B21:
        UnresolvedCall();
    }

    public static ValueTuple<string, string> GetJacketVariableResourceInfo(MasterMusicAll musicAll, int vocalId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMusicAssetVariant(/* … */);
        if (x19 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (w9 == 0) goto B15;
        AssetBundleNames.GetMusicJacketName(/* … */);
        if (x20 == 0) goto B9;

    B7:
        goto B11;

    B15:
        UnresolvedCall();
        AssetBundleNames.GetMusicJacketName(/* … */);
        if (x20 != 0) goto B7;

    B9:
        if (x8 == 0) goto B12;

    B11:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public static MusicDifficulty GetLastLiveDifficulty(MasterMusicAllModel masterMusicAll)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x20 == 0) goto B7;
        if (x8 == 0) goto B7;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        Multiplay.MultiLiveUtility.GetLiveTypeEnum(/* … */);
        if (x21 == 0) goto B7;
        _ = ApplicationLocalSettings.DefaultMusicType;
        UnresolvedCall();
        CallConstructor<MusicViewDataBase>(/* … */);
        if (x22 == 0) goto B7;
        MusicViewDataBase.IsReleased(/* … */);
        // cmp w23, #5
        // cmp w8, #0
        return Result();

    B7:
        UnresolvedCall();
    }

    public static MasterMusicAll GetMasterMusicAllAt(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterMusicAll);

    B4:
        UnresolvedCall();
    }

    public static MasterMusicAll GetMasterMusicAllByMusicDifficultyId(int musicDifficultyId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B23;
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

    B23:
        UnresolvedCall();
        CallConstructor<MusicUtility.<>c__DisplayClass50_0>(/* … */);
        if (x20 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterMusicDifficultyAll(/* … */);
        if (x0 == 0) goto B20;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterMusicAll(/* … */);
        return Result();

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B20:
        UnresolvedCall();
    }

    public static MasterMusicDifficulty GetMasterMusicDifficulty(int musicDifficultyId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterMusicDifficulty);

    B4:
        UnresolvedCall();
    }

    public static MasterMusicDifficulty GetMasterMusicDifficulty(int musicId, MusicDifficulty musicDifficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<MusicUtility.<>c__DisplayClass49_0>(/* … */);
        if (x21 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterMusicDifficultyAll(/* … */);
        if (x0 == 0) goto B6;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static MasterMusicVocalModel GetMasterMusicVocal(MasterMusicAllModel musicAll)
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<MusicUtility.<>c__DisplayClass53_0>(/* … */);
        if (x20 == 0) goto B22;
        _ = MasterMusicAllModel.MusicVocals;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B22;
        _ = MasterMusicModel.Id;
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B22;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x21 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B21;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        MusicUtility.GetDefaultVocalType(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B21;
        // cmp w8, #2
        if (ArmCondition.NE) goto B20;
        if (w8 == 0) goto B26;
        if (x1 == 0) goto B16;

    B25:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B21;

    B20:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B21:
        return Result();

    B26:
        UnresolvedCall();
        if (x1 != 0) goto B25;

    B16:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B21;
        goto B20;

    B22:
        UnresolvedCall();
    }

    public static MasterMusicVocalModel GetMasterMusicVocal(MasterMusicAllModel musicAll, DefaultMusicType defaultMusicType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B54;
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

    B54:
        // cmp w19, #1
        if (ArmCondition.EQ) goto B58;
        if (w19 != 0) goto B12;
        if (x0 == 0) goto B51;
        _ = MasterMusicAllModel.MusicVocals;
        if (w8 == 0) goto B20;
        if (x20 != 0) goto B24;
        goto B21;

    B58:
        if (x0 == 0) goto B51;
        _ = MasterMusicAllModel.MusicVocals;
        if (w8 == 0) goto B60;
        if (x20 != 0) goto B64;
        goto B61;

    B12:
        return Result();

    B20:
        UnresolvedCall();
        if (x20 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B27;
        if (x20 != 0) goto B31;
        goto B28;

    B27:
        UnresolvedCall();
        if (x20 != 0) goto B31;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B34;
        if (x20 != 0) goto B50;
        goto B35;

    B34:
        UnresolvedCall();
        if (x20 != 0) goto B50;

    B35:
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B49;

    B60:
        UnresolvedCall();
        if (x20 != 0) goto B64;

    B61:
        if (w9 != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B64:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B67;
        if (x20 != 0) goto B38;
        goto B68;

    B67:
        UnresolvedCall();
        if (x20 != 0) goto B38;

    B68:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B41;
        if (x20 != 0) goto B50;
        goto B42;

    B41:
        UnresolvedCall();
        if (x20 != 0) goto B50;

    B42:
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B49:
        UnresolvedCall();

    B50:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B51:
        UnresolvedCall();
    }

    public static MasterMusicVocalModel GetMasterMusicVocal(int masterMusicAllId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicSettingDataList.LoadFromStorage(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x21 == 0) goto B23;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x21 == 0) goto B23;
        if (w8 == 0) goto B19;
        if (w8 == 0) goto B10;
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 == 0) goto B11;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B12;
        goto B23;

    B10:
        UnresolvedCall();
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 != 0) goto B8;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;

    B12:
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (w8 == 0) goto B15;
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B18;

    B15:
        UnresolvedCall();
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B16:
        if (x21 == 0) goto B23;
        // cmp w23, w8
        if (ArmCondition.NE) goto B19;

    B18:
        UnresolvedCall();
        CallConstructor<MasterMusicVocalModel>(/* … */);
        return Result();

    B19:
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x19 == 0) goto B23;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(Sekai.MusicUtility.GetMasterMusicVocal);

    B23:
        UnresolvedCall();
    }

    public static MusicDifficulty GetMultiLiveAvailableDifficulty(MasterMusicAllModel masterMusicAll, MusicDifficulty lastSelectedMusicDifficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        Multiplay.MultiLiveUtility.GetLiveTypeEnum(/* … */);
        if (x21 == 0) goto B11;
        _ = ApplicationLocalSettings.DefaultMusicType;
        UnresolvedCall();
        CallConstructor<MusicViewDataBase>(/* … */);
        // cmp w19, #5
        if (ArmCondition.EQ) goto B9;
        // cmp w19, #6
        if (ArmCondition.NE) goto B8;
        if (x20 == 0) goto B11;
        _ = MasterMusicAllModel.ExistsAppend;
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B8:
        return Result();

    B9:
        if (x21 == 0) goto B11;
        MusicViewDataBase.IsReleased(/* … */);
        // cmp w0, #0
        return Result();

    B11:
        UnresolvedCall();
    }

    public static MusicDifficulty GetMusicDifficultyByDisplayIndex(int index)
    {
        return Result();
    }

    public static int[] GetMusicIds(Dictionary<int, MusicViewDataBase> allMusicViewDataBases, CategoryTabType categoryTabType, MusicDifficulty difficultyType, DefaultMusicType defaultMusicType = (DefaultMusicType)0, LiveType liveType = (LiveType)5, bool isCustomRoom = false, Dictionary<int, MusicSelectMusicCustomScoreData> musicCustomScoreDataDic)
    {
        // Generated implementations: 3, 624 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B88;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B88:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B61;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B61;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B68:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B60;
        MusicViewDataBase.SetMasterMusicVocal(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B89:
        // cmp w23, #0x10
        if (ArmCondition.NE) goto B20;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        MusicUtility.CreateLimitedTermMusicIds(/* … */);
        goto B97;

    B20:
        if (w8 == 0) goto B70;
        if (x1 != 0) goto B72;
        goto B24;

    B70:
        UnresolvedCall();
        if (x1 != 0) goto B72;

    B24:
        if (w9 != 0) goto B71;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B72:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B91;
        if (x25 == 0) goto B33;

    B29:
        if (w8 == 0) goto B74;

    B73:
        if (x2 != 0) goto B76;
        goto B37;

    B91:
        UnresolvedCall();
        if (x25 != 0) goto B29;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B73;

    B74:
        UnresolvedCall();
        if (x2 != 0) goto B76;

    B37:
        if (w9 != 0) goto B75;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B76:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B79;
        MusicUtility.IsMyListCategoryType(/* … */);
        if (w8 == 0) goto B93;

    B78:
        if (w9 != 0) goto B92;
        UnresolvedCall();

    B92:
        MusicUtility.AssortMyListMusic(/* … */);
        goto B57;

    B79:
        UnresolvedCall();
        MusicUtility.IsMyListCategoryType(/* … */);
        if (w8 != 0) goto B78;

    B93:
        // cmp w23, #1
        if (ArmCondition.EQ) goto B81;
        // cmp w23, #8
        if (ArmCondition.NE) goto B82;
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        MusicUtility.AssortTournamentMusic(/* … */);
        goto B57;

    B81:
        if (w9 != 0) goto B95;
        UnresolvedCall();

    B95:
        MusicUtility.AssortVocaloidMusic(/* … */);
        goto B57;

    B82:
        if (w9 != 0) goto B96;
        UnresolvedCall();

    B96:
        MusicUtility.AssortUseCategoryMusic(/* … */);

    B57:
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);

    B97:
        return Result();

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        goto B83;
        goto B83;
        goto B83;

    B83:
        // cmp w1, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x25 == 0) goto B89;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MusicTag GetMusicTagByCategoryType(CategoryTabType categoryTabType)
    {
        // cmp w0, #0x12
        if (ArmCondition.HS) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MusicTag GetMusicTagByUnitType(UnitType unitType)
    {
        // cmp w0, #8
        if (ArmCondition.HS) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int[] GetMusicVideoIds(Dictionary<int, MusicViewDataBase> allMusicViewDataBases, CategoryTabType categoryTabType, DefaultMusicType defaultMusicType = (DefaultMusicType)0)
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B33;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        MusicViewDataBase.SetMasterMusicVocal(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B32;
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        _ = Mysekai.MysekaiMusicRecordModel.IsSoundTrack;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        goto B5;

    B16:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        if (w8 == 0) goto B22;
        MusicUtility.IsMyListCategoryType(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B19:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        MusicUtility.AssortMyListMusic(/* … */);
        goto B30;

    B22:
        UnresolvedCall();
        MusicUtility.IsMyListCategoryType(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B23:
        // cmp w20, #1
        if (ArmCondition.NE) goto B27;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        MusicUtility.AssortVocaloidMusic(/* … */);
        goto B30;

    B27:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        MusicUtility.AssortUseCategoryMusic(/* … */);

    B30:
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UserMusicMyList GetMyList(int listNum)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x20 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B7:
        if (x0 == 0) goto B12;
        // cmp w10, w19
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B10:

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public static MasterPlayLevelScore GetPlayLevelScore(MasterMusicAllModel musicAllModel, string liveType)
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        if (x0 == 0) goto B19;
        _ = MasterMusicAllModel.MusicDifficulties;
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x21 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B19;
        _ = MasterMusicDifficultyModel.PlayLevel;
        if (x20 == 0) goto B19;
        MasterDataManager.GetMasterPlayLevelScore(/* … */);
        return Result();

    B19:
        UnresolvedCall();
    }

    public static float GetPlusLiftSize(float digitFontSize)
    {
        return Result();
    }

    public static MasterMusicAssetVariant GetPublishedVocalSpecificVariant(int musicId, int musicVocalId, MusicCategory category)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B55;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B55;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TimeUtility.GetCurrentTimestamp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        MasterDataManager.GetMusicCategoryEntries(/* … */);
        if (x0 == 0) goto B61;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B17;
        goto B56;

    B16:
        CallIndirect(x9);
        if (x0 == 0) goto B56;

    B17:
        goto B19;

    B18:
        if (x22 == 0) goto B56;

    B19:
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x22 == 0) goto B57;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x22 == 0) goto B58;
        // cmp x8, #0
        // ccmp x8, x21, #4, ne
        if (ArmCondition.GT) goto B18;
        if (w8 == 0) goto B18;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, w19
        if ((w8 & (1UL << 0)) == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x23 == 0) goto B59;
        MasterDataManager.GetMasterMusicAssetVariant(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, w20
        if (ArmCondition.NE) goto B18;
        if (x20 != 0) goto B47;
        goto B54;

    B46:
        if (x20 == 0) goto B54;

    B47:
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);

    B54:
        if (x19 != 0) goto B62;

    B55:
        return Result();

    B56:
        UnresolvedCall();
        goto B60;

    B57:
        UnresolvedCall();
        goto B60;

    B58:
        UnresolvedCall();
        goto B60;

    B59:
        UnresolvedCall();

    B60:

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B47;
        goto B54;

    B77:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int GetScoreRankInt(int score, MasterPlayLevelScore masterPlayLevelScore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        // cmp w8, w19
        if (ArmCondition.LE) goto B15;
        // cmp w8, w19
        if (ArmCondition.LE) goto B16;
        // cmp w8, w19
        if (ArmCondition.LE) goto B21;
        // cmp w8, w19
        return Result();

    B7:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B9:
        if (w8 == 0) goto B19;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B15:
        return Result();

    B16:
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B21:
        return Result();
    }

    public static int GetScoreRankInt(int score, int playLevel, string liveType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterPlayLevelScore(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.MusicUtility.GetScoreRankInt);

    B6:
        UnresolvedCall();
    }

    public static string GetScoreRankStr(ScoreRankType scoreRankType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        // cmp w19, #1
        if (ArmCondition.LE) goto B23;
        // cmp w19, #2
        if (ArmCondition.EQ) goto B26;
        // cmp w19, #3
        if (ArmCondition.EQ) goto B4;
        // cmp w19, #4
        if (ArmCondition.NE) goto B5;
        return Result();

    B23:
        if (w19 == 0) goto B14;
        // cmp w19, #1
        if (ArmCondition.NE) goto B5;
        return Result();

    B26:
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B8:
        if (w8 == 0) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);

    B14:
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetScoreRankStr(int score, MasterPlayLevelScore masterPlayLevelScore)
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
        if (x20 == 0) goto B7;
        // cmp w8, w19
        if (ArmCondition.LE) goto B15;
        // cmp w8, w19
        if (ArmCondition.LE) goto B16;
        // cmp w8, w19
        if (ArmCondition.LE) goto B21;
        // cmp w8, w19
        return Result();

    B7:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B9:
        if (w8 == 0) goto B19;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B15:
        return Result();

    B16:
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B21:
        return Result();
    }

    public static string GetScoreRankStr(int score, int playLevel, string liveType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterPlayLevelScore(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.MusicUtility.GetScoreRankStr);

    B6:
        UnresolvedCall();
    }

    public static string GetTechnicalScoreRankStr(int score, LiveBootDataBase liveBootData)
    {
        // Generated implementations: 2, 336 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Live.MusicScoreFactory.Create(/* … */);
        if (x0 == 0) goto B27;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetTechnicalScore(/* … */);
        if (x0 == 0) goto B27;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        // fcmp s0, s8
        if (ArmCondition.LS) goto B21;
        if (w9 == 0) goto B22;
        // fcmp s0, s8
        if (ArmCondition.LS) goto B23;

    B16:
        if (w9 == 0) goto B24;
        // fcmp s0, s8
        if (ArmCondition.LS) goto B25;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        // fcmp s0, s8
        goto B26;

    B21:
        goto B26;

    B22:
        UnresolvedCall();
        // fcmp s0, s8
        if (ArmCondition.HI) goto B16;

    B23:
        goto B26;

    B24:
        UnresolvedCall();
        // fcmp s0, s8
        if (ArmCondition.HI) goto B18;

    B25:

    B26:
        return Result();

    B27:
        UnresolvedCall();
    }

    public static UserMusicResult GetUserMusicResult(int musicId, string difficulty, string playType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UserDataManager.GetUserMusicResult);

    B4:
        UnresolvedCall();
    }

    public static int GetValidMusicVocalCount(MasterMusicAllModel masterMusicAll)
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
        if (x19 == 0) goto B83;
        _ = MasterMusicAllModel.MusicVocals;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B82;
        if (w8 == 0) goto B13;
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 == 0) goto B14;

    B6:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        _ = MasterMusicAllModel.MusicVocals;
        if (x0 == 0) goto B83;

    B77:
        if (x9 == 0) goto B78;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B84;
        if (ArmCondition.NE) goto B9;

    B78:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B85;

    B18:
        goto B21;

    B19:

    B20:
        if (x20 == 0) goto B50;

    B21:
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B65;
        if (x20 == 0) goto B51;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if (x0 == 0) goto B53;
        _ = MasterMusicVocalModel.SpecialSeasonId;
        // cmp w0, #1
        if (ArmCondition.LT) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();

    B79:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        _ = MasterMusicVocalModel.SpecialSeasonId;
        if ((w9 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B80:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        // cmp w21, w20
        if (ArmCondition.NE) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B19;

    B82:
        goto B74;

    B13:
        UnresolvedCall();
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 != 0) goto B6;

    B14:
        _ = MasterMusicAllModel.MusicVocals;
        if (x0 != 0) goto B77;

    B83:
        UnresolvedCall();

    B84:
        CallIndirect(x9);
        if (x0 != 0) goto B18;

    B85:

    B50:
        UnresolvedCall();
        goto B54;

    B51:
        UnresolvedCall();
        goto B54;

    B53:
        UnresolvedCall();

    B54:
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;

    B86:
        // cmp w1, #1
        if (ArmCondition.NE) goto B89;
        UnresolvedCall();
        UnresolvedCall();

    B65:
        if (x20 == 0) goto B73;
        if (x9 == 0) goto B70;

    B68:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B71;
        if (ArmCondition.NE) goto B68;

    B70:
        UnresolvedCall();
        goto B72;

    B71:

    B72:
        CallIndirect(x8);

    B73:
        if (x0 != 0) goto B88;

    B74:
        return Result();

    B88:
        UnresolvedCall();

    B89:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetVocalInfoStr(MasterMusicVocalModel masterVocal, bool addVo = true)
    {
        // Generated implementations: 1, 28 bytes total.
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
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x19 == 0) goto B86;
        if (w8 == 0) goto B7;
        if (x23 == 0) goto B8;

    B5:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B108;
        goto B86;

    B7:
        UnresolvedCall();
        if (x23 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B86;

    B108:
        if (x9 == 0) goto B109;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B109:
        UnresolvedCall();
        goto B110;

    B16:

    B110:
        CallIndirect(x9);

    B18:
        if (x22 == 0) goto B78;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x22 == 0) goto B79;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B80;
        if (w8 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.NE) goto B39;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = MasterMusicVocalCharacterModel.CharacterId;
        if (x23 == 0) goto B82;
        MasterDataManager.GetMasterOutsideCharacter(/* … */);
        if (x0 == 0) goto B39;
        if (x2 != 0) goto B40;

    B39:

    B40:
        if (x21 != 0) goto B45;
        goto B81;

    B42:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = MasterMusicVocalCharacterModel.CharacterId;
        if (x23 == 0) goto B83;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B84;
        _ = MasterGameCharacter.FullName;
        if (x21 == 0) goto B81;

    B45:
        System.Text.StringBuilder.AppendFormat(/* … */);
        goto B18;

    B46:
        if (x23 == 0) goto B54;

    B47:
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);

    B54:
        if (x22 != 0) goto B87;
        // cmp w24, #0xb
        if (ArmCondition.EQ) goto B57;
        if (w24 != 0) goto B73;

    B57:
        if (x21 == 0) goto B86;
        CallIndirect(x9);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B68;
        if (x8 == 0) goto B74;
        if ((w8 & (1UL << 0)) == 0) goto B75;

    B61:
        if (w8 == 0) goto B76;

    B62:
        if ((w8 & (1UL << 0)) != 0) goto B64;

    B63:
        UnresolvedCall();

    B64:
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        CP.LogUtility.LogError(/* … */);
        if (w20 != 0) goto B70;
        goto B73;

    B68:
        if (x22 == 0) goto B86;
        System.String.Substring(/* … */);
        if (w20 == 0) goto B73;

    B70:
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        // cmp w19, #4
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);

    B73:
        return Result();

    B74:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B61;

    B75:
        UnresolvedCall();
        if (w8 != 0) goto B62;

    B76:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B63;
        goto B64;

    B78:
        UnresolvedCall();
        goto B85;

    B79:
        UnresolvedCall();
        goto B85;

    B80:
        UnresolvedCall();
        goto B85;

    B81:
        UnresolvedCall();
        goto B85;

    B82:
        UnresolvedCall();
        goto B85;

    B83:
        UnresolvedCall();
        goto B85;

    B84:
        UnresolvedCall();

    B85:

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
        goto B111;
        goto B111;
        goto B111;
        goto B111;
        goto B111;
        goto B111;
        goto B111;
        goto B111;
        goto B111;
        goto B111;
        goto B111;
        goto B111;
        goto B111;
        goto B111;
        goto B111;
        goto B111;

    B111:
        // cmp w1, #1
        if (ArmCondition.NE) goto B113;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B47;
        goto B54;

    B113:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetVocalOrHyphenText(MasterMusicVocalModel masterVocal, bool addVo = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w8, #4
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.WordingManager.Get);

    B7:
        if (w8 == 0) goto B9;
        TailCall(Sekai.MusicUtility.GetVocalInfoStr);

    B9:
        UnresolvedCall();
        TailCall(Sekai.MusicUtility.GetVocalInfoStr);

    B10:
        UnresolvedCall();
    }

    public static string GetVocalText(MasterMusicVocalModel masterVocal, bool addVo = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w8, #4
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.WordingManager.Get);

    B7:
        if (w8 == 0) goto B9;
        TailCall(Sekai.MusicUtility.GetVocalInfoStr);

    B9:
        UnresolvedCall();
        TailCall(Sekai.MusicUtility.GetVocalInfoStr);

    B10:
        UnresolvedCall();
    }

    public static void GetWatchableMvCategories(int musicId, int musicVocalId, List<MusicCategory> result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B13;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        if (w8 == 0) goto B14;

    B7:
        MusicUtility.HasCommonMusicCategory(/* … */);
        if (w0 != 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        MusicUtility.HasWatchable2DMv(/* … */);
        if (w0 != 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        MusicUtility.HasCommonMusicCategory(/* … */);
        if (w0 != 0) goto B19;

    B12:
        return;

    B13:
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        MusicUtility.HasCommonMusicCategory(/* … */);
        if (w0 == 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        MusicUtility.HasWatchable2DMv(/* … */);
        if (w0 == 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        MusicUtility.HasCommonMusicCategory(/* … */);
        if (w0 == 0) goto B12;

    B19:
        UnresolvedCall();
        return;

    B20:
        UnresolvedCall();
    }

    public static bool HasAny2DMV(MasterMusicAllModel musicAll)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        MusicUtility.HasMusicCategoryOf(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        MusicUtility.HasMusicCategoryOf(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x19 == 0) goto B11;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B11;
        _ = MasterMusicModel.Id;
        if (w9 == 0) goto B10;
        TailCall(Sekai.MusicUtility.HasAnyVocalSpecific2DMV);

    B10:
        UnresolvedCall();
        TailCall(Sekai.MusicUtility.HasAnyVocalSpecific2DMV);

    B11:
        UnresolvedCall();
    }

    private static bool HasAnyCommonMv(int musicId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        MusicUtility.HasCommonMusicCategory(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        MusicUtility.HasCommonMusicCategory(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        MusicUtility.HasCommonMusicCategory(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        MusicUtility.HasCommonMusicCategory(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (w8 == 0) goto B12;
        TailCall(Sekai.MusicUtility.HasCommonMusicCategory);

    B12:
        UnresolvedCall();
        TailCall(Sekai.MusicUtility.HasCommonMusicCategory);
    }

    public static bool HasAnyMV(MasterMusicAllModel musicAll)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        MusicUtility.HasMusicCategoryOf(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        MusicUtility.HasMusicCategoryOf(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        MusicUtility.HasMusicCategoryOf(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        MusicUtility.HasMusicCategoryOf(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (w8 == 0) goto B12;
        TailCall(Sekai.MusicUtility.HasAny2DMV);

    B12:
        UnresolvedCall();
        TailCall(Sekai.MusicUtility.HasAny2DMV);
    }

    public static bool HasAnyVocalSpecific2DMV(int musicId)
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
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        goto B52;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TimeUtility.GetCurrentTimestamp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        MasterDataManager.GetMusicCategoryEntries(/* … */);
        if (x0 == 0) goto B57;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B17;
        goto B53;

    B16:
        CallIndirect(x9);
        if (x0 == 0) goto B53;

    B17:
        goto B19;

    B18:
        if (x20 == 0) goto B53;

    B19:
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x21 == 0) goto B55;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x21 == 0) goto B54;
        // cmp x8, #0
        // ccmp x8, x19, #4, ne
        if (ArmCondition.GT) goto B18;
        if (w8 == 0) goto B18;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #1
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (x21 != 0) goto B44;
        goto B51;

    B43:
        if (x21 == 0) goto B51;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);

    B51:
        if (x19 != 0) goto B58;

    B52:
        return Result();

    B53:
        UnresolvedCall();
        goto B56;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B44;
        goto B51;

    B69:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasAnyVocalSpecificMusicCategoryRecord(int musicId, MusicCategory category)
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
        if (w9 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        goto B47;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        MasterDataManager.GetMusicCategoryEntries(/* … */);
        if (x0 == 0) goto B52;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B15;
        goto B48;

    B14:
        CallIndirect(x9);
        if (x0 == 0) goto B48;

    B15:
        goto B17;

    B16:
        if (x20 == 0) goto B48;

    B17:
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if (x21 == 0) goto B49;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        if (x0 == 0) goto B50;
        if (w8 == 0) goto B16;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, w19
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (x21 != 0) goto B39;
        goto B46;

    B38:
        if (x21 == 0) goto B46;

    B39:
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);

    B46:
        if (x19 != 0) goto B53;

    B47:
        return Result();

    B48:
        UnresolvedCall();
        goto B51;

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B39;
        goto B46;

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasAnyWatchableMv(int musicId, int musicVocalId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        MusicUtility.HasAnyCommonMv(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        MusicUtility.HasAnyCommonMv(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B8:
        if (w8 == 0) goto B15;

    B9:
        MusicUtility.GetPublishedVocalSpecificVariant(/* … */);
        if (x0 == 0) goto B16;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        UserDataManager.GetUserMusicVocals(/* … */);
        if (w9 == 0) goto B17;
        TailCall(Sekai.MusicUtility.IsOwnedMusicVocal);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B15:
        UnresolvedCall();
        MusicUtility.GetPublishedVocalSpecificVariant(/* … */);
        if (x0 != 0) goto B10;

    B16:
        return Result();

    B17:
        UnresolvedCall();
        TailCall(Sekai.MusicUtility.IsOwnedMusicVocal);

    B18:
        UnresolvedCall();
    }

    public static bool HasCommonMusicCategory(int musicId, MusicCategory category)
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
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        goto B52;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TimeUtility.GetCurrentTimestamp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        MasterDataManager.GetMusicCategoryEntries(/* … */);
        if (x0 == 0) goto B57;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B17;
        goto B53;

    B16:
        CallIndirect(x9);
        if (x0 == 0) goto B53;

    B17:
        goto B19;

    B18:
        if (x21 == 0) goto B53;

    B19:
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x22 == 0) goto B54;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x22 == 0) goto B55;
        // cmp x8, #0
        // ccmp x8, x20, #4, ne
        if (ArmCondition.GT) goto B18;
        if (w8 != 0) goto B18;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, w19
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (x20 != 0) goto B44;
        goto B51;

    B43:
        if (x20 == 0) goto B51;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);

    B51:
        if (x19 != 0) goto B58;

    B52:
        return Result();

    B53:
        UnresolvedCall();
        goto B56;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B44;
        goto B51;

    B69:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasMusicCategoryOf(MasterMusicAllModel master, MusicCategory category)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<MusicUtility.<>c__DisplayClass72_0>(/* … */);
        if (x21 == 0) goto B6;
        if (x19 == 0) goto B6;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    private static bool HasSelectableCustomScore(Dictionary<int, MusicSelectMusicCustomScoreData> musicCustomScoreDataDic, int musicId, MusicDifficulty difficultyType, LiveType liveType, bool isCustomRoom)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        // cmp w20, #0

    B10:
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public static bool HasSpecifiedMusic(int musicId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<MusicUtility.<>c__DisplayClass97_0>(/* … */);
        if (x20 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    public static bool HasVocalSpecificMusicCategory(int musicId, int musicVocalId, MusicCategory category)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicUtility.GetPublishedVocalSpecificVariant(/* … */);
        // cmp x0, #0
        return Result();
    }

    public static bool HasWatchable2DMv(int musicId, int musicVocalId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        MusicUtility.HasCommonMusicCategory(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        MusicUtility.HasCommonMusicCategory(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B8:
        if (w8 == 0) goto B12;

    B9:
        MusicUtility.GetPublishedVocalSpecificVariant(/* … */);
        // cmp x0, #0
        return Result();

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        goto B9;
    }

    public static bool HaveTags(MasterMusicTag[] masterMusicTags, MasterMusicAllModel masterMusic)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<MusicUtility.<>c__DisplayClass39_0>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Array.Exists<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    public static bool IsMyListCategoryType(CategoryTabType type)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<MusicUtility.<>c__DisplayClass106_0>(/* … */);
        if (x20 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    public static bool IsOwnedMusicVocal(IReadOnlyList<UserMusicVocal> userMusicVocals, int musicVocalId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B38;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B10:
        if (x20 == 0) goto B39;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x21 == 0) goto B40;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B41;
        // cmp w8, w19
        if (ArmCondition.NE) goto B10;
        if (x21 != 0) goto B30;
        goto B37;

    B29:
        if (x21 == 0) goto B37;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);

    B37:
        if (x19 != 0) goto B43;

    B38:
        return Result();

    B39:
        UnresolvedCall();
        goto B42;

    B40:
        UnresolvedCall();
        goto B42;

    B41:
        UnresolvedCall();

    B42:

    B43:
        UnresolvedCall();
        goto B47;
        goto B47;
        goto B47;
        goto B47;

    B47:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B30;
        goto B37;

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool IsPublishedMusicCategory(MasterMusicCategory category, long currentTimestamp)
    {
        if (x0 == 0) goto B2;
        // cmp x8, #0
        // ccmp x8, x1, #4, ne
        return Result();

    B2:
        UnresolvedCall();
    }

    public static bool IsTargetMVFilterType(MasterMusicAllModel musicAll, MusicSelectMVFilterType[] unCheckedFilterMVTypes)
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B112;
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

    B112:
        UnresolvedCall();
        CallConstructor<MusicUtility.<>c__DisplayClass121_0>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B68;
        UnresolvedCall();
        if (x21 == 0) goto B44;
        if (w9 == 0) goto B96;

    B92:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B97;

    B93:
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B8;
        goto B68;

    B44:
        if (x8 == 0) goto B60;
        if ((w8 & (1UL << 0)) == 0) goto B61;

    B46:
        if (w8 == 0) goto B62;

    B47:
        if ((w8 & (1UL << 0)) != 0) goto B95;

    B6:
        UnresolvedCall();

    B95:
        if (w9 != 0) goto B92;

    B96:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B93;

    B97:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B68;

    B8:
        System.Array.GetEnumerator(/* … */);
        if (x0 == 0) goto B64;
        goto B11;

    B10:
        if (x23 == 0) goto B64;

    B11:
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (x23 == 0) goto B67;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B66;
        // cmp x8, x9
        if (ArmCondition.NE) goto B65;
        UnresolvedCall();
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B10;
        // cmp w23, #1
        if (ArmCondition.GT) goto B105;
        if (w23 == 0) goto B31;
        // cmp w23, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B72;
        UnresolvedCall();
        goto B10;

    B105:
        // cmp w23, #2
        if (ArmCondition.EQ) goto B33;
        // cmp w23, #3
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B69;
        UnresolvedCall();
        goto B10;

    B31:
        if (x0 == 0) goto B71;
        UnresolvedCall();
        goto B10;

    B33:
        if (x0 == 0) goto B70;
        UnresolvedCall();
        goto B10;

    B37:

    B38:
        UnresolvedCall();
        if (x0 == 0) goto B53;
        if (x9 == 0) goto B36;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B41;

    B36:
        UnresolvedCall();
        goto B108;

    B51:

    B108:
        CallIndirect(x9);

    B53:
        if (x21 != 0) goto B74;
        // cmp w19, #0xa
        if (ArmCondition.EQ) goto B56;
        if (w19 != 0) goto B59;

    B56:
        if (x0 == 0) goto B68;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B68;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);

    B59:
        return Result();

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B61:
        UnresolvedCall();
        if (w8 != 0) goto B47;

    B62:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B95;

    B64:
        UnresolvedCall();
        goto B73;

    B65:
        UnresolvedCall();
        goto B73;

    B66:
        UnresolvedCall();
        goto B73;

    B67:
        UnresolvedCall();
        goto B73;

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B73;

    B70:
        UnresolvedCall();
        goto B73;

    B71:
        UnresolvedCall();
        goto B73;

    B72:
        UnresolvedCall();

    B73:

    B74:
        UnresolvedCall();
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;

    B109:
        // cmp w1, #1
        if (ArmCondition.NE) goto B111;
        UnresolvedCall();
        UnresolvedCall();
        goto B38;

    B111:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsTargetMusicItem(MasterMusicAllModel musicAll, MusicVideoFilterKey filterKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        // cmp w19, #1
        if (ArmCondition.GT) goto B28;
        if (w19 == 0) goto B34;
        // cmp w19, #1
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B18;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B18;
        if (x0 == 0) goto B18;
        goto B38;

    B28:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B35;
        // cmp w19, #3
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B18;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B18;
        if (x0 == 0) goto B18;
        goto B38;

    B34:

    B4:
        return Result();

    B35:
        if (x0 == 0) goto B18;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B18;
        if (x0 == 0) goto B18;

    B38:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        return Result();

    B18:
        UnresolvedCall();
    }

    public static bool IsTargetMusicItem(MasterMusicAllModel musicAll, string playType, MusicDifficulty difficulty, MusicSelectClearFilterType clearFilter, MusicSelectMusicFilterType musicFilter, MusicSelectMVFilterType[] unCheckedFilterMVTypes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        // cmp w24, #2
        if (ArmCondition.GT) goto B53;
        // cmp w24, #1
        if (ArmCondition.EQ) goto B57;
        // cmp w24, #2
        if (ArmCondition.NE) goto B36;
        if (x19 == 0) goto B49;
        _ = MasterMusicAllModel.Id;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<MusicPlayRecordData>(/* … */);
        if (x25 == 0) goto B49;
        MusicPlayRecordData.Setup(/* … */);
        MusicPlayRecordData.GetClearStatus(/* … */);
        // cmp w0, #3
        if (ArmCondition.GE) goto B27;
        goto B36;

    B53:
        // cmp w24, #3
        if (ArmCondition.EQ) goto B20;
        // cmp w24, #4
        if (ArmCondition.NE) goto B36;
        if (x19 == 0) goto B49;
        _ = MasterMusicAllModel.Id;
        if (w8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B31:
        UnresolvedCall();
        CallConstructor<MusicPlayRecordData>(/* … */);
        if (x25 != 0) goto B35;
        goto B49;

    B57:
        if (x19 == 0) goto B49;
        _ = MasterMusicAllModel.Id;
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<MusicPlayRecordData>(/* … */);
        if (x25 == 0) goto B49;
        MusicPlayRecordData.Setup(/* … */);
        MusicPlayRecordData.GetClearStatus(/* … */);
        // cmp w0, #1
        if (ArmCondition.LE) goto B36;

    B27:
        goto B48;

    B20:
        if (x19 == 0) goto B49;
        _ = MasterMusicAllModel.Id;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<MusicPlayRecordData>(/* … */);
        if (x24 == 0) goto B49;
        MusicPlayRecordData.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B27;
        goto B36;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B34:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicPlayRecordData>(/* … */);
        if (x25 == 0) goto B49;

    B35:
        MusicPlayRecordData.Setup(/* … */);
        MusicPlayRecordData.GetClearStatus(/* … */);
        // cmp w0, #4
        if (ArmCondition.GE) goto B27;

    B36:
        if (w8 == 0) goto B39;
        MusicUtility.IsTargetMVFilterType(/* … */);
        if (w0 != 0) goto B40;
        goto B48;

    B39:
        UnresolvedCall();
        MusicUtility.IsTargetMVFilterType(/* … */);
        if (w0 == 0) goto B48;

    B40:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B45;
        // cmp w20, #1
        if (ArmCondition.NE) goto B47;
        if (x19 == 0) goto B49;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B49;
        TailCall(Sekai.MasterMusicModel.get_IsNewlyWrittenMusic);

    B45:
        if (x19 == 0) goto B49;
        TailCall(Sekai.MasterMusicAllModel.get_ExistsAppend);

    B47:

    B48:
        return Result();

    B49:
        UnresolvedCall();
    }

    public static bool IsValidRandomPickMusic(MasterMusicAll musicAll, long currentTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (w8 == 0) goto B7;
        TimeUtility.IsPassedTime(/* … */);
        if (w0 != 0) goto B21;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        TimeUtility.IsPassedTime(/* … */);
        if (w0 == 0) goto B6;

    B21:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterLimitedTimeMusic(/* … */);
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        TimeUtility.IsWithinTime(/* … */);
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterCollaborationMode(/* … */);
        // cmp x0, #0
        return Result();

    B18:
        return Result();

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    public static int MusicDifficultySize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B17;

    B14:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B18;

    B15:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B19;

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        return Result();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B17:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B15;

    B18:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B7;

    B19:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public static CategoryTabType MyListIndexToCategoryType(int index)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, w19
        if (ArmCondition.LE) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Linq.Enumerable.ElementAt<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, w19
        if (ArmCondition.GT) goto B3;

    B8:
        return Result();
    }

    public static bool RequiresAnotherVocalPurchaseForMv(MasterMusicAllModel musicAll)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicUtility.TryGetRequiredAnotherVocalForMv(/* … */);
        return Result();
    }

    public static MasterMusicAssetVariant ResolveMv2dVariant(int musicId, int musicVocalId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w19 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w19 == 0) goto B12;

    B6:
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (w8 == 0) goto B13;
        MusicUtility.HasAnyVocalSpecificMusicCategoryRecord(/* … */);
        if (w0 == 0) goto B14;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(Sekai.MusicUtility.GetPublishedVocalSpecificVariant);

    B12:
        return Result();

    B13:
        UnresolvedCall();
        MusicUtility.HasAnyVocalSpecificMusicCategoryRecord(/* … */);
        if (w0 != 0) goto B9;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.MasterDataManager.GetMasterMusicAssetVariant);

    B16:
        UnresolvedCall();
    }

    public static void SafeAddScreenLayerMusicSelectBackground(MasterMusicAllModel musicAllModel, MasterMusicDifficulty musicDifficulty)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B15;
        ScreenLayerMusicSelectBackground.ChangeJacket(/* … */);
        ScreenLayerMusicSelectBackground.ShowDifficulty(/* … */);
        if (x19 == 0) goto B15;
        _ = MasterMusicDifficulty.MusicDifficulty;
        TailCall(Sekai.ScreenLayerMusicSelectBackground.ChangeDifficulty);

    B15:
        UnresolvedCall();
    }

    public static void SafeRemoveScreenLayerMusicSelectBackground()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public static ScoreRank ScoreRankStrToEnum(string scoreRankStr)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return Result();

    B10:
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        return Result();
    }

    private static bool ShouldShowLimitedMusic(Dictionary<int, MusicViewDataBase> musicViewDataMap, LimitedTimeMusicService service, int musicId, MusicDifficulty difficultyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B9;
        _ = MusicViewDataBase.IsPublished;
        if (w0 == 0) goto B8;
        if (x19 == 0) goto B9;
        Service.LimitedTimeMusicService.ExistsOpenedLimitedTimeMusic(/* … */);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static void SortMusicItemDataList(MusicVideoSortKey sortKey, ref List<MusicItemData> result)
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
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B39;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B19;
        if (w20 != 0) goto B3;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x21 != 0) goto B13;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x21 != 0) goto B51;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B57;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x21 != 0) goto B25;
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x21 != 0) goto B38;
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        goto B52;

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x21 != 0) goto B45;
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        if (x21 != 0) goto B31;
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        if (x21 != 0) goto B51;
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B57:
        UnresolvedCall();

    B51:

    B52:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public static void SortMusicItemDataList(string playType, MusicSelectSortType sortKey, MusicDifficulty difficulty, ref List<MusicItemData> result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B111;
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

    B111:
        UnresolvedCall();
        CallConstructor<MusicUtility.<>c__DisplayClass122_0>(/* … */);
        if (x20 == 0) goto B74;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;

    B4:
        return;

    B75:
        // cmp w21, #1
        if (ArmCondition.LE) goto B85;
        // cmp w21, #2
        if (ArmCondition.EQ) goto B19;
        // cmp w21, #3
        if (ArmCondition.EQ) goto B39;
        // cmp w21, #4
        if (ArmCondition.NE) goto B4;
        if (w8 != 0) goto B81;
        UnresolvedCall();

    B81:
        if (x22 != 0) goto B45;
        if (w9 != 0) goto B84;
        UnresolvedCall();

    B84:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B73;

    B85:
        if (w21 == 0) goto B46;
        // cmp w21, #1
        if (ArmCondition.NE) goto B4;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x21 != 0) goto B13;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B88;
        UnresolvedCall();

    B88:
        if (x20 != 0) goto B91;
        if (w9 != 0) goto B90;
        UnresolvedCall();

    B90:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B91:
        goto B73;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x21 != 0) goto B25;
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x21 != 0) goto B31;
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x21 != 0) goto B93;
        if (w9 != 0) goto B92;
        UnresolvedCall();

    B92:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B93:
        goto B73;

    B39:
        if (w8 != 0) goto B94;
        UnresolvedCall();

    B94:
        if (x1 != 0) goto B112;
        if (w9 != 0) goto B95;
        UnresolvedCall();

    B95:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B112:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B98;
        UnresolvedCall();

    B98:
        if (x1 != 0) goto B101;
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B101:
        goto B71;

    B46:
        if (w8 != 0) goto B102;
        UnresolvedCall();

    B102:
        if (x1 != 0) goto B104;
        if (w9 != 0) goto B103;
        UnresolvedCall();

    B103:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B104:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B106;
        UnresolvedCall();

    B106:
        if (x1 != 0) goto B109;
        if (w9 != 0) goto B108;
        UnresolvedCall();

    B108:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B109:

    B71:

    B73:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B74:
        UnresolvedCall();
    }

    private static string ToTagNumber(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.Globalization.CultureInfo.InvariantCulture;
        System.Single.ToString(/* … */);
        return Result();
    }

    public static bool TryGetMusicVideoCharacterTable(MasterMusicAll music, out Dictionary<DefaultMusicType, List<MasterMusicVideoCharacter>> table)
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        _ = MasterMusicVideoCharacter.DefaultMusicType;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B12:
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B16;
        UnresolvedCall();
        if (x0 != 0) goto B6;

    B16:
        UnresolvedCall();

    B17:
        goto B19;

    B18:

    B19:
        return Result();
    }

    public static bool TryGetMusicVideoCharactersFrom(MasterMusicAll music, DefaultMusicType musicType, out List<MasterMusicVideoCharacter> videoCharacters)
    {
        // Generated implementations: 1, 40 bytes total.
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B5;
        MusicUtility.TryGetMusicVideoCharacterTable(/* … */);
        if (w0 != 0) goto B6;
        goto B25;

    B5:
        UnresolvedCall();
        MusicUtility.TryGetMusicVideoCharacterTable(/* … */);
        if (w0 == 0) goto B25;

    B6:
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (w20 == 0) goto B13;
        // cmp w20, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        goto B25;

    B13:
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B25;

    B15:
        if (w8 == 0) goto B19;
        if (x21 == 0) goto B20;

    B17:
        if (x20 != 0) goto B23;
        goto B26;

    B19:
        UnresolvedCall();
        if (x21 != 0) goto B17;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B26;

    B23:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (x8 == 0) goto B26;
        // cmp w8, #0

    B25:
        return Result();

    B26:
        UnresolvedCall();
    }

    public static bool TryGetRequiredAnotherVocalForMv(MasterMusicAllModel musicAll, out int musicVocalId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B66;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B66;
        _ = MasterMusicModel.Id;
        if (w8 == 0) goto B7;
        MusicUtility.HasAnyCommonMv(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B60;

    B7:
        UnresolvedCall();
        MusicUtility.HasAnyCommonMv(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B60;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        UserDataManager.GetUserMusicVocals(/* … */);
        _ = MasterMusicAllModel.MusicVocals;
        if (x0 == 0) goto B66;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x9);

    B17:
        if (x24 == 0) goto B62;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if (x24 == 0) goto B63;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if (x0 == 0) goto B64;
        _ = MasterMusicVocalModel.Id;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        MusicUtility.GetPublishedVocalSpecificVariant(/* … */);
        if (x0 == 0) goto B17;
        _ = MasterMusicVocalModel.Id;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        MusicUtility.IsOwnedMusicVocal(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B47;
        if (w20 != 0) goto B17;
        _ = MasterMusicVocalModel.Id;
        goto B17;

    B45:
        if (x22 != 0) goto B48;
        goto B55;

    B47:
        if (x22 == 0) goto B55;

    B48:
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);

    B55:
        if (x21 != 0) goto B67;
        // cmp w19, #7
        if (ArmCondition.EQ) goto B58;
        if (w19 != 0) goto B60;

    B58:
        if (w20 == 0) goto B60;
        goto B61;

    B60:

    B61:
        return Result();

    B62:
        UnresolvedCall();
        goto B65;

    B63:
        UnresolvedCall();
        goto B65;

    B64:
        UnresolvedCall();

    B65:

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        goto B77;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;

    B76:

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B48;
        goto B55;

    B81:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 31.
}
