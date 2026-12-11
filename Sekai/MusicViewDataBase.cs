// Sekai.MusicViewDataBase
namespace Sekai;

class MusicViewDataBase
{
    static MusicViewDataBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.Enum.GetValues(/* … */);
        System.Linq.Enumerable.Cast<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public MusicViewDataBase()
    {
        TailCall(System.Object..ctor);
    }

    public MusicViewDataBase(MasterMusicAllModel masterMusicAll, DefaultMusicType defaultMusicType)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B2;
        _ = MasterMusicAllModel.Id;
        TailCall(Sekai.MusicViewDataBase.SetupData);

    B2:
        UnresolvedCall();
    }

    public MusicViewDataBase(MasterMusicAllModel masterMusicAll, MusicPlayType playType, LiveType liveType, DefaultMusicType defaultMusicType)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B2;
        _ = MasterMusicAllModel.Id;
        TailCall(Sekai.MusicViewDataBase.SetupData);

    B2:
        UnresolvedCall();
    }

    public MusicViewDataBase(int musicId, MusicPlayType playType, LiveType liveType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B5;
        _ = ApplicationLocalSettings.DefaultMusicType;
        TailCall(Sekai.MusicViewDataBase.SetupData);

    B5:
        UnresolvedCall();
    }

    public bool ExistsDifficulty(MusicDifficulty difficultyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B5;
        MusicViewDataBase.GetPlayLevel(/* … */);
        // cmp w0, #0

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool ExistsUserMusic()
    {
        // cmp x8, #0
        return Result();
    }

    public MusicClearStatus GetClearStatus(MusicDifficulty difficultyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B5;
        return Result();

    B5:
        if (w19 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B18;
        _ = MasterMusicAllModel.Id;
        UnresolvedCall();
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B11:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    public int GetHighScore(MusicDifficulty difficultyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B5;
        return Result();

    B5:
        if (w19 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B18;
        _ = MasterMusicAllModel.Id;
        UnresolvedCall();
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B11:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool GetIsPlus(MusicDifficulty difficultyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B5;
        return Result();

    B5:
        return Result();
    }

    public MasterReleaseCondition GetMasterReleaseCondition()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B18;
        if (w10 == 0) goto B17;
        if ((w9 & (1UL << 0)) == 0) goto B17;
        return Result();

    B16:

    B17:
        return Result();

    B18:
        if ((w9 & (1UL << 0)) == 0) goto B11;
        return Result();

    B11:
        return Result();

    B12:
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

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B5;
        return Result();

    B5:
        if (w19 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B18;
        _ = MasterMusicAllModel.Id;
        UnresolvedCall();
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B11:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    public MusicDifficulty GetSelectedCellTournamentMusicDifficulty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;

    B4:
        _ = MasterMusicAllModel.MusicDifficulties;
        if (x0 == 0) goto B23;
        if (x9 == 0) goto B37;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B7;

    B37:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w20, w0
        if (ArmCondition.LT) goto B12;
        goto B24;

    B38:
        CallIndirect(x9);
        // cmp w20, w0
        if (ArmCondition.GE) goto B24;

    B12:
        if (x0 == 0) goto B23;
        _ = MasterMusicAllModel.MusicDifficulties;
        if (x0 == 0) goto B23;
        if (x9 == 0) goto B40;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B16;

    B40:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B21;
        goto B23;

    B41:
        CallIndirect(x9);
        if (x0 == 0) goto B23;

    B21:
        _ = MasterMusicDifficultyModel.Id;
        PreliminaryTournamentUtility.IsSpecifiedMusicDifficultyId(/* … */);
        if (w0 != 0) goto B30;
        if (x0 != 0) goto B4;

    B23:
        UnresolvedCall();

    B24:
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B26:
        if (w8 == 0) goto B33;

    B27:
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B28:
        if (w8 == 0) goto B43;

    B42:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B30:
        return Result();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B42;

    B43:
        UnresolvedCall();
        goto B42;
    }

    private bool IsClear(int clearStatus)
    {
        // cmp w1, #1
        return Result();
    }

    public bool IsReleased(MusicDifficulty difficultyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w8 == 0) goto B5;

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool IsTargetClearFilterType(MusicDifficulty difficultyType, MusicSelectClearFilterType clearFilterType)
    {
        // cmp w2, #1
        if (ArmCondition.LE) goto B13;
        // cmp w2, #2
        if (ArmCondition.EQ) goto B16;
        // cmp w2, #3
        if (ArmCondition.EQ) goto B17;
        // cmp w2, #4
        if (ArmCondition.NE) goto B2;
        MusicViewDataBase.GetClearStatus(/* … */);
        // cmp w0, #4

    B2:
        return Result();

    B13:
        if (w2 == 0) goto B18;
        // cmp w2, #1
        if (ArmCondition.NE) goto B2;
        MusicViewDataBase.GetClearStatus(/* … */);
        // cmp w0, #1
        return Result();

    B16:
        MusicViewDataBase.GetClearStatus(/* … */);
        // cmp w0, #3
        return Result();

    B17:
        return Result();

    B18:
        return Result();
    }

    public bool IsTargetMVFilterType(MasterMusicAllModel musicAll, MusicSelectMVFilterType[] unCheckedFilterMVTypes)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (x20 == 0) goto B6;

    B2:
        if (w8 == 0) goto B12;

    B3:
        if (x23 != 0) goto B13;
        goto B41;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B2;

    B6:
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B8:
        if (w8 == 0) goto B39;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B3;

    B12:
        UnresolvedCall();
        if (x23 == 0) goto B41;

    B13:
        // cmp w8, #0
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;
        goto B55;

    B15:
        // cmp x25, x8
        if (ArmCondition.GE) goto B36;

    B55:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x25, x8
        if (ArmCondition.HS) goto B42;
        if (x21 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.GT) goto B49;
        if (w8 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B41;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B36;

    B49:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B29;
        // cmp w8, #3
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B41;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B41;
        _ = MasterMusicModel.HasAnyMusicVideo;
        if (w0 != 0) goto B15;
        goto B36;

    B25:
        if (x0 == 0) goto B41;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B36;

    B29:
        if (x0 == 0) goto B41;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B36:
        return Result();

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
    }

    public bool SetMasterMusicVocal(int vocalId)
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
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B50;
        UnresolvedCall();
        if (x0 == 0) goto B107;
        goto B6;

    B5:
        if (x0 == 0) goto B107;

    B6:
        _ = MasterMusicAllModel.MusicVocals;
        if (x0 == 0) goto B107;
        if (x9 == 0) goto B111;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B112;
        if (ArmCondition.NE) goto B9;

    B111:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w22, w0
        if (ArmCondition.LT) goto B14;
        goto B25;

    B112:
        CallIndirect(x9);
        // cmp w22, w0
        if (ArmCondition.GE) goto B25;

    B14:
        if (x0 == 0) goto B107;
        _ = MasterMusicAllModel.MusicVocals;
        if (x0 == 0) goto B107;
        if (x9 == 0) goto B114;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B115;
        if (ArmCondition.NE) goto B18;

    B114:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B23;
        goto B107;

    B115:
        CallIndirect(x9);
        if (x0 == 0) goto B107;

    B23:
        _ = MasterMusicVocalModel.Id;
        // cmp w0, w21
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        goto B5;

    B25:
        // cmp x8, #0
        if (x8 != 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B107;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B107;
        _ = MasterMusicModel.Id;
        UnresolvedCall();
        if (x23 == 0) goto B107;
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B109;

    B31:
        if (w8 == 0) goto B108;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B109;

    B34:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B108;
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B107;
        _ = MasterMusicAllModel.MusicVocals;
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B86;

    B39:
        if (x9 == 0) goto B41;
        if (w9 != 0) goto B42;

    B41:
        // cmp w9, #4
        if (ArmCondition.NE) goto B58;

    B42:
        UnresolvedCall();
        if (x8 == 0) goto B74;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B107;
        if (x0 == 0) goto B107;
        UserDataManager.GetUserMusicVocals(/* … */);
        if (x0 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B49;

    B47:
        if (x0 == 0) goto B107;
        _ = MasterMusicVocalModel.SpecialSeasonId;
        // cmp w0, #1
        if (ArmCondition.LT) goto B98;

    B49:
        goto B97;

    B50:
        if (x8 == 0) goto B70;
        if ((w8 & (1UL << 0)) == 0) goto B71;

    B52:
        if (w8 == 0) goto B72;

    B53:
        if ((w8 & (1UL << 0)) != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        if (w8 != 0) goto B117;
        UnresolvedCall();

    B117:
        goto B96;

    B58:
        UnresolvedCall();
        if (x0 == 0) goto B107;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B107;
        _ = MasterMusicModel.Id;
        UnresolvedCall();
        if (x20 == 0) goto B107;
        if (x0 == 0) goto B63;
        UnresolvedCall();
        if (x0 == 0) goto B109;

    B63:
        if (w8 == 0) goto B108;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B66;
        UnresolvedCall();
        if (x0 == 0) goto B109;

    B66:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B108;
        UnresolvedCall();
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        goto B95;

    B70:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B52;

    B71:
        UnresolvedCall();
        if (w8 != 0) goto B53;

    B72:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B54;
        goto B55;

    B74:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B107;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B107;
        _ = MasterMusicModel.ReleaseConditionId;
        if (x20 == 0) goto B107;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B97;
        UnresolvedCall();
        if (x0 == 0) goto B107;
        _ = MasterMusicAllModel.Id;
        UnresolvedCall();
        if (x20 == 0) goto B107;
        if (x0 == 0) goto B82;
        UnresolvedCall();
        if (x0 == 0) goto B109;

    B82:
        if (w8 == 0) goto B108;
        UnresolvedCall();
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        goto B95;

    B86:
        UnresolvedCall();
        if (x0 == 0) goto B107;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B107;
        _ = MasterMusicModel.Id;
        UnresolvedCall();
        if (x20 == 0) goto B107;
        if (x0 == 0) goto B91;
        UnresolvedCall();
        if (x0 == 0) goto B109;

    B91:
        if (w8 == 0) goto B108;
        UnresolvedCall();
        if (w8 != 0) goto B94;
        UnresolvedCall();

    B94:

    B95:

    B96:
        CP.LogUtility.LogError(/* … */);

    B97:
        return Result();

    B98:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B107;
        _ = MasterMusicVocalModel.ReleaseConditionId;
        if (x21 == 0) goto B107;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B97;
        UnresolvedCall();
        if (x0 == 0) goto B107;
        _ = MasterMusicAllModel.Id;
        UnresolvedCall();
        if (x21 == 0) goto B107;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B107;
        _ = MasterMusicVocalModel.Id;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B106;
        UnresolvedCall();

    B106:
        goto B96;

    B107:
        UnresolvedCall();

    B108:
        UnresolvedCall();

    B109:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetMasterMusicVocal(DefaultMusicType defaultMusicType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B28;
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B11;
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 == 0) goto B12;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 != 0) goto B13;
        goto B28;

    B22:
        if (w8 != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        MusicUtility.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B27;
        _ = MasterMusicVocalModel.Id;
        goto B26;

    B11:
        UnresolvedCall();
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 != 0) goto B9;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B28;

    B13:
        if (x0 == 0) goto B28;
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
        if (x21 == 0) goto B28;
        // cmp w23, w8
        if (ArmCondition.NE) goto B34;

    B20:
        if (x8 == 0) goto B28;

    B26:
        MusicViewDataBase.SetMasterMusicVocal(/* … */);

    B27:
        return;

    B34:
        if (w9 != 0) goto B31;
        goto B29;

    B28:
        UnresolvedCall();
    }

    private void SetupAprilFool()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if (w0 != 0) goto B6;

    B29:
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
        if (w0 == 0) goto B29;

    B6:
        if (x0 == 0) goto B27;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B27;
        _ = MasterMusicModel.Id;
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        SpecialSeasonUtility.GetAprilFoolVocalId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;
        if (x8 == 0) goto B27;
        if (w9 == 0) goto B36;
        SpecialSeasonUtility.GetCurrentSpecialSeasonMusicVocal(/* … */);
        if (x0 != 0) goto B18;
        goto B23;

    B36:
        UnresolvedCall();
        SpecialSeasonUtility.GetCurrentSpecialSeasonMusicVocal(/* … */);
        if (x0 == 0) goto B23;

    B18:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x0 == 0) goto B27;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B27;
        _ = MasterMusicModel.Id;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        SpecialSeasonUtility.SetAprilFoolVocalId(/* … */);

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B29;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        MusicViewDataBase.SetMasterMusicVocal(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    private void SetupClearStatus(MusicDifficulty musicDifficulty, MusicClearStatus clearStatus, int highScore, bool isReleasedDifficulty)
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
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B6;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B8;

    B6:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B8:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B12;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B14;

    B12:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B14:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B18;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B18:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    public void SetupData(DefaultMusicType defaultMusicType)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        _ = MasterMusicAllModel.MusicDifficulties;
        if (x0 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B275;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B275;
        _ = MasterMusicModel.MusicCollaborationId;
        if (x19 == 0) goto B275;
        MasterDataManager.GetMasterMusicCollaboration(/* … */);
        UnresolvedCall();
        MusicViewDataBase.SetupUserData(/* … */);
        if (x0 == 0) goto B275;
        _ = MasterMusicAllModel.ArtistName;
        if (w9 != 0) goto B263;
        UnresolvedCall();

    B263:
        MusicUtility.GetCreatorInfoStr(/* … */);
        UnresolvedCall();
        MusicViewDataBase.SetMasterMusicVocal(/* … */);
        MusicViewDataBase.SetupAprilFool(/* … */);
        MusicUtility.MusicDifficultySize(/* … */);
        MusicViewDataBase.SetupPlayLevelTable(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B195;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B275;
        if (x0 == 0) goto B275;
        UserDataManager.GetUserMusicResults(/* … */);
        if (x0 == 0) goto B266;
        goto B267;

    B21:
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B23:
        if (w8 == 0) goto B39;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        TailCall(CP.LogUtility.LogError);

    B29:
        UnresolvedCall();
        if (x0 == 0) goto B275;
        _ = MasterMusicAllModel.Id;
        UnresolvedCall();
        if (x19 == 0) goto B275;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B212;

    B33:
        if (w8 == 0) goto B211;
        UnresolvedCall();
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CP.LogUtility.LogError(/* … */);
        goto B195;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B266:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x27 == 0) goto B275;

    B267:
        if (x9 == 0) goto B268;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B274;
        if (ArmCondition.NE) goto B44;

    B268:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B275;

    B269:
        if (x9 == 0) goto B273;

    B271:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B271;

    B273:
        UnresolvedCall();
        goto B276;

    B274:
        CallIndirect(x8);
        if (x0 != 0) goto B269;

    B275:
        UnresolvedCall();

    B47:

    B276:
        CallIndirect(x9);
        goto B50;

    B49:
        MusicViewDataBase.SetupClearStatus(/* … */);

    B50:
        if (x19 == 0) goto B199;
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B183;
        if (x19 == 0) goto B206;
        if (x9 == 0) goto B63;

    B61:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B64;
        if (ArmCondition.NE) goto B61;

    B63:
        UnresolvedCall();
        goto B65;

    B64:

    B65:
        CallIndirect(x8);
        if (x9 == 0) goto B69;

    B67:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B70;
        if (ArmCondition.NE) goto B67;

    B69:
        UnresolvedCall();
        goto B71;

    B70:

    B71:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B200;
        // cmp w8, #1
        if (x26 == 0) goto B201;
        if (ArmCondition.LT) goto B90;

    B75:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        MusicUtility.GetClearStatusInt(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B205;
        if (w8 == 0) goto B214;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B216;
        MusicUtility.GetBetterClearStatus(/* … */);
        if (x28 == 0) goto B218;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B83;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B83:
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B196;
        if (w8 == 0) goto B197;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B198;
        if (w8 != 0) goto B88;
        UnresolvedCall();

    B88:
        MusicUtility.GetBetterClearStatusInt(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w8, w23
        // cmp w27, w8
        if (ArmCondition.LT) goto B75;
        goto B277;

    B90:

    B277:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B92:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B146;
        if ((w9 & (1UL << 0)) != 0) goto B279;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B97;
        goto B98;

    B279:
        if ((w9 & (1UL << 0)) != 0) goto B98;

    B97:
        UnresolvedCall();

    B98:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B280;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B102;
        goto B103;

    B280:
        if ((w9 & (1UL << 0)) != 0) goto B103;

    B102:
        UnresolvedCall();

    B103:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B152;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B112;
        if ((w9 & (1UL << 0)) != 0) goto B281;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B109;
        goto B110;

    B281:
        if ((w9 & (1UL << 0)) != 0) goto B110;

    B109:
        UnresolvedCall();

    B110:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B155;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B112:
        if ((w9 & (1UL << 0)) != 0) goto B282;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B116;
        goto B117;

    B282:
        if ((w9 & (1UL << 0)) != 0) goto B117;

    B116:
        UnresolvedCall();

    B117:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B153;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B151;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B123;
        if ((w9 & (1UL << 0)) != 0) goto B283;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B127;
        goto B128;

    B123:
        if ((w9 & (1UL << 0)) != 0) goto B284;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B133;
        goto B134;

    B283:
        if ((w9 & (1UL << 0)) != 0) goto B128;

    B127:
        UnresolvedCall();

    B128:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B157;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B285;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B139;
        goto B140;

    B284:
        if ((w9 & (1UL << 0)) != 0) goto B134;

    B133:
        UnresolvedCall();

    B134:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B158;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B286;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B143;
        goto B144;

    B285:
        if ((w9 & (1UL << 0)) != 0) goto B140;

    B139:
        UnresolvedCall();

    B140:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B154;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B92;

    B286:
        if ((w9 & (1UL << 0)) != 0) goto B144;

    B143:
        UnresolvedCall();

    B144:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B156;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B92;

    B146:

    B287:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B207;
        // cmp w21, #0xf
        if (ArmCondition.EQ) goto B49;
        if (w21 == 0) goto B49;
        goto B184;

    B151:
        UnresolvedCall();
        goto B293;

    B152:
        UnresolvedCall();
        goto B293;

    B153:
        UnresolvedCall();
        goto B293;

    B154:
        UnresolvedCall();
        goto B293;

    B155:
        UnresolvedCall();
        goto B293;

    B156:
        UnresolvedCall();
        goto B293;

    B157:
        UnresolvedCall();
        goto B293;

    B158:
        UnresolvedCall();
        goto B293;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;
        goto B288;

    B288:
        // cmp w1, #1
        if (ArmCondition.NE) goto B290;
        UnresolvedCall();
        UnresolvedCall();
        goto B287;

    B183:

    B184:
        if (x19 == 0) goto B192;

    B185:
        if (x9 == 0) goto B189;

    B187:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B190;
        if (ArmCondition.NE) goto B187;

    B189:
        UnresolvedCall();
        goto B191;

    B190:

    B191:
        CallIndirect(x8);

    B192:
        if (x0 != 0) goto B210;
        // cmp w8, #0x10
        if (ArmCondition.NE) goto B195;
        MusicViewDataBase.SetupSRankScore(/* … */);

    B195:
        return;

    B290:

    B291:
        UnresolvedCall();

    B292:
        goto B304;

    B196:
        UnresolvedCall();
        goto B293;

    B197:
        UnresolvedCall();
        goto B293;

    B198:
        UnresolvedCall();
        goto B293;

    B199:
        UnresolvedCall();
        goto B293;

    B200:
        UnresolvedCall();
        goto B293;

    B201:
        if (ArmCondition.LT) goto B209;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B204;
        UnresolvedCall();

    B204:
        MusicUtility.GetClearStatusInt(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B213;

    B205:
        UnresolvedCall();
        goto B293;

    B206:
        UnresolvedCall();
        goto B293;

    B207:
        UnresolvedCall();
        goto B293;

    B209:
        UnresolvedCall();
        goto B293;

    B210:
        UnresolvedCall();

    B211:
        UnresolvedCall();

    B212:
        UnresolvedCall();
        UnresolvedCall();

    B213:
        if (w8 != 0) goto B215;

    B214:
        UnresolvedCall();
        goto B293;

    B215:
        // cmp w8, #1
        if (ArmCondition.NE) goto B217;

    B216:
        UnresolvedCall();
        goto B293;

    B217:
        MusicUtility.GetBetterClearStatus(/* … */);
        if (x19 != 0) goto B219;

    B218:
        UnresolvedCall();
        goto B293;

    B219:
        UnresolvedCall();

    B293:
        goto B291;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B303;

    B303:
        goto B292;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;
        goto B304;

    B304:
        // cmp w1, #1
        if (ArmCondition.NE) goto B306;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 != 0) goto B185;
        goto B192;

    B306:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupData(MusicPlayType playType, LiveType liveType, DefaultMusicType defaultMusicType)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        _ = MasterMusicAllModel.MusicDifficulties;
        if (x0 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B264;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B264;
        _ = MasterMusicModel.MusicCollaborationId;
        if (x19 == 0) goto B264;
        MasterDataManager.GetMasterMusicCollaboration(/* … */);
        UnresolvedCall();
        MusicViewDataBase.SetupUserData(/* … */);
        if (x0 == 0) goto B264;
        _ = MasterMusicAllModel.ArtistName;
        if (w9 != 0) goto B253;
        UnresolvedCall();

    B253:
        MusicUtility.GetCreatorInfoStr(/* … */);
        UnresolvedCall();
        MusicViewDataBase.SetMasterMusicVocal(/* … */);
        MusicViewDataBase.SetupAprilFool(/* … */);
        MusicUtility.MusicDifficultySize(/* … */);
        MusicViewDataBase.SetupPlayLevelTable(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B195;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B264;
        if (x0 == 0) goto B264;
        UserDataManager.GetUserMusicResults(/* … */);
        if (x0 == 0) goto B14;
        goto B256;

    B21:
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B23:
        if (w8 == 0) goto B39;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        TailCall(CP.LogUtility.LogError);

    B29:
        UnresolvedCall();
        if (x0 == 0) goto B264;
        _ = MasterMusicAllModel.Id;
        UnresolvedCall();
        if (x19 == 0) goto B264;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B213;

    B33:
        if (w8 == 0) goto B211;
        UnresolvedCall();
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CP.LogUtility.LogError(/* … */);
        goto B195;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x27 == 0) goto B264;

    B256:
        if (x9 == 0) goto B257;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B263;
        if (ArmCondition.NE) goto B44;

    B257:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B264;

    B258:
        if (x9 == 0) goto B262;

    B260:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B260;

    B262:
        UnresolvedCall();
        goto B265;

    B263:
        CallIndirect(x8);
        if (x0 != 0) goto B258;

    B264:
        UnresolvedCall();

    B47:

    B265:
        CallIndirect(x9);

    B49:
        if (x19 == 0) goto B204;
        if (x9 == 0) goto B54;

    B52:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B55;
        if (ArmCondition.NE) goto B52;

    B54:
        UnresolvedCall();
        goto B56;

    B55:

    B56:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B183;
        if (x19 == 0) goto B205;
        if (x9 == 0) goto B62;

    B60:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B60;

    B62:
        UnresolvedCall();
        goto B64;

    B63:

    B64:
        CallIndirect(x8);
        if (x9 == 0) goto B68;

    B66:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B66;

    B68:
        UnresolvedCall();
        goto B70;

    B69:

    B70:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B206;
        // cmp w8, #1
        if (ArmCondition.LT) goto B91;
        goto B75;

    B73:
        // cmp w8, w9

    B74:
        // cmp w27, w8
        if (ArmCondition.GE) goto B92;

    B75:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        MusicUtility.GetClearStatusInt(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B198;
        if (w8 == 0) goto B197;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B199;
        MusicUtility.GetBetterClearStatus(/* … */);
        if (x28 == 0) goto B196;
        System.Enum.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B74;
        if (x25 == 0) goto B202;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B85;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B85:
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B201;
        if (w8 == 0) goto B203;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B200;
        if (w8 != 0) goto B90;
        UnresolvedCall();

    B90:
        MusicUtility.GetBetterClearStatusInt(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B73;

    B91:

    B92:
        if (x25 == 0) goto B207;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B94:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B148;
        if ((w9 & (1UL << 0)) != 0) goto B266;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B99;
        goto B100;

    B266:
        if ((w9 & (1UL << 0)) != 0) goto B100;

    B99:
        UnresolvedCall();

    B100:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B267;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B104;
        goto B105;

    B267:
        if ((w9 & (1UL << 0)) != 0) goto B105;

    B104:
        UnresolvedCall();

    B105:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B152;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B114;
        if ((w9 & (1UL << 0)) != 0) goto B268;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B111;
        goto B112;

    B268:
        if ((w9 & (1UL << 0)) != 0) goto B112;

    B111:
        UnresolvedCall();

    B112:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B155;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B114:
        if ((w9 & (1UL << 0)) != 0) goto B269;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B118;
        goto B119;

    B269:
        if ((w9 & (1UL << 0)) != 0) goto B119;

    B118:
        UnresolvedCall();

    B119:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B153;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B151;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B125;
        if ((w9 & (1UL << 0)) != 0) goto B270;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B129;
        goto B130;

    B125:
        if ((w9 & (1UL << 0)) != 0) goto B271;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B135;
        goto B136;

    B270:
        if ((w9 & (1UL << 0)) != 0) goto B130;

    B129:
        UnresolvedCall();

    B130:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B157;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B272;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B141;
        goto B142;

    B271:
        if ((w9 & (1UL << 0)) != 0) goto B136;

    B135:
        UnresolvedCall();

    B136:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B158;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B273;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B145;
        goto B146;

    B272:
        if ((w9 & (1UL << 0)) != 0) goto B142;

    B141:
        UnresolvedCall();

    B142:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B154;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B94;

    B273:
        if ((w9 & (1UL << 0)) != 0) goto B146;

    B145:
        UnresolvedCall();

    B146:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B156;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B94;

    B148:

    B149:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B208;
        MusicViewDataBase.SetupClearStatus(/* … */);
        goto B49;

    B151:
        UnresolvedCall();
        goto B209;

    B152:
        UnresolvedCall();
        goto B209;

    B153:
        UnresolvedCall();
        goto B209;

    B154:
        UnresolvedCall();
        goto B209;

    B155:
        UnresolvedCall();
        goto B209;

    B156:
        UnresolvedCall();
        goto B209;

    B157:
        UnresolvedCall();
        goto B209;

    B158:
        UnresolvedCall();
        goto B209;
        goto B181;
        goto B181;
        goto B181;
        goto B181;
        goto B181;
        goto B181;
        goto B181;
        goto B181;
        goto B181;
        goto B181;
        goto B181;
        goto B181;
        goto B181;
        goto B181;
        goto B181;
        goto B181;
        goto B181;
        goto B181;
        goto B181;
        goto B181;
        goto B181;
        goto B181;

    B181:
        // cmp w25, #1
        if (ArmCondition.NE) goto B214;
        UnresolvedCall();
        UnresolvedCall();
        goto B149;

    B183:
        if (x19 == 0) goto B191;

    B184:
        if (x9 == 0) goto B188;

    B186:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B189;
        if (ArmCondition.NE) goto B186;

    B188:
        UnresolvedCall();
        goto B190;

    B189:

    B190:
        CallIndirect(x8);

    B191:
        if (x0 != 0) goto B210;
        // cmp w20, #0x11
        if (ArmCondition.EQ) goto B194;
        if (w20 != 0) goto B195;

    B194:
        MusicViewDataBase.SetupSRankScore(/* … */);

    B195:
        return;

    B196:
        UnresolvedCall();
        goto B209;

    B197:
        UnresolvedCall();
        goto B209;

    B198:
        UnresolvedCall();
        goto B209;

    B199:
        UnresolvedCall();
        goto B209;

    B200:
        UnresolvedCall();
        goto B209;

    B201:
        UnresolvedCall();
        goto B209;

    B202:
        UnresolvedCall();
        goto B209;

    B203:
        UnresolvedCall();
        goto B209;

    B204:
        UnresolvedCall();
        goto B209;

    B205:
        UnresolvedCall();
        goto B209;

    B206:
        UnresolvedCall();
        goto B209;

    B207:
        UnresolvedCall();
        goto B209;

    B208:
        UnresolvedCall();

    B209:

    B210:
        UnresolvedCall();

    B211:
        UnresolvedCall();

    B213:
        UnresolvedCall();
        UnresolvedCall();

    B214:
        UnresolvedCall();
        goto B246;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;
        goto B245;

    B245:

    B246:
        // cmp w25, #1
        if (ArmCondition.NE) goto B250;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 != 0) goto B184;
        goto B191;

    B250:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupPlayLevelTable(int validDifficultyCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B43;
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

    B43:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        goto B5;

    B45:
        if (x0 == 0) goto B29;

    B5:
        _ = MasterMusicAllModel.MusicDifficulties;
        if (x0 == 0) goto B29;
        if (x9 == 0) goto B46;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B8;

    B46:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w22, w0
        if (ArmCondition.LT) goto B13;
        goto B28;

    B47:
        CallIndirect(x9);
        // cmp w22, w0
        if (ArmCondition.GE) goto B28;

    B13:
        if (x0 == 0) goto B29;
        _ = MasterMusicAllModel.MusicDifficulties;
        if (x0 == 0) goto B29;
        if (x9 == 0) goto B36;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B17;

    B36:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B49;
        goto B29;

    B37:
        CallIndirect(x9);
        if (x0 == 0) goto B29;

    B49:
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        _ = MasterMusicDifficultyModel.PlayLevel;
        if (w25 == 0) goto B54;
        if (x24 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B45;

    B54:
        if (x24 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B45;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    private void SetupSRankScore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        _ = MasterMusicAllModel.MusicAchievements;
        if (x0 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        goto B23;

    B22:

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B25;

    B23:
        if (x25 == 0) goto B19;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x9 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        goto B14;

    B13:
        if (ArmCondition.EQ) goto B6;

    B14:
        if (x10 == 0) goto B19;
        // cmp w11, w12
        if (ArmCondition.NE) goto B13;
        // cmp w11, w10
        if (ArmCondition.NE) goto B13;
        goto B22;

    B25:
        return;

    B19:
        UnresolvedCall();
    }

    private void SetupUserData()
    {
        // Generated implementations: 1, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B8;
        _ = MasterMusicModel.Id;
        if (x20 == 0) goto B8;
        UserDataManager.GetMusicAchievementsOf(/* … */);
        UnresolvedCall();
        return;

    B8:
        UnresolvedCall();
    }

    public void UpdateTypes(MusicPlayType playType, LiveType liveType)
    {
        return;
    }

    public void UpdateTypes(MusicPlayType playType, LiveType liveType, DefaultMusicType defaultMusicType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        MusicViewDataBase.SetMasterMusicVocal(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Debug.Log);
    }

    private Dictionary<MusicDifficulty, MusicClearStatus> get_ClearStatusTable()
    {
        return Result();
    }

    public string get_CreatorName()
    {
        return Result();
    }

    public DefaultMusicType get_DefaultMusicType()
    {
        return Result();
    }

    private Dictionary<MusicDifficulty, int> get_HighScoreTable()
    {
        return Result();
    }

    public bool get_IsCollaboration()
    {
        // cmp x8, #0
        return Result();
    }

    private Dictionary<MusicDifficulty, bool> get_IsPlusTable()
    {
        return Result();
    }

    public bool get_IsPublished()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B8;
        _ = MasterMusicModel.PublishedAt;

    B10:
        if (w9 == 0) goto B12;
        TailCall(Sekai.TimeUtility.IsPassedCurrentTime);

    B12:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.IsPassedCurrentTime);

    B8:
        UnresolvedCall();
    }

    public bool get_IsReleasedMusic()
    {
        return Result();
    }

    public LiveType get_LiveType()
    {
        return Result();
    }

    public MasterMusicAllModel get_MasterMusicAll()
    {
        return Result();
    }

    public MasterMusicCollaboration get_MasterMusicCollaboration()
    {
        return Result();
    }

    public MasterMusicVocalModel get_MasterMusicVocal()
    {
        return Result();
    }

    public MasterReleaseCondition get_MasterReleaseConditionDifficultyMaster()
    {
        return Result();
    }

    public MasterReleaseCondition get_MasterReleaseConditionMusic()
    {
        return Result();
    }

    public int get_MusicId()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MasterMusicAllModel.get_Id);

    B2:
        return Result();
    }

    public bool get_NotScoreS()
    {
        return Result();
    }

    private Dictionary<MusicDifficulty, int> get_PlayLevelTable()
    {
        return Result();
    }

    public MusicPlayType get_PlayType()
    {
        return Result();
    }

    private Dictionary<string, Dictionary<MusicDifficulty, int>> get_PlayTypeClearStatusTable()
    {
        return Result();
    }

    public long get_PublishedAt()
    {
        if (x0 == 0) goto B3;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterMusicModel.get_PublishedAt);

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    private Dictionary<MusicDifficulty, bool> get_ReleasedTable()
    {
        return Result();
    }

    public int get_SelectedId()
    {
        return Result();
    }

    public UserMusic get_UserMusic()
    {
        return Result();
    }

    public UserMusicAchievement[] get_UserMusicAchievements()
    {
        return Result();
    }

    public string get_VocalName()
    {
        return Result();
    }

    private void set_ClearStatusTable(Dictionary<MusicDifficulty, MusicClearStatus> value)
    {
        TailCall(Unresolved);
    }

    private void set_CreatorName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_DefaultMusicType(DefaultMusicType value)
    {
        return;
    }

    private void set_HighScoreTable(Dictionary<MusicDifficulty, int> value)
    {
        TailCall(Unresolved);
    }

    private void set_IsPlusTable(Dictionary<MusicDifficulty, bool> value)
    {
        TailCall(Unresolved);
    }

    private void set_IsReleasedMusic(bool value)
    {
        return;
    }

    private void set_LiveType(LiveType value)
    {
        return;
    }

    protected void set_MasterMusicAll(MasterMusicAllModel value)
    {
        TailCall(Unresolved);
    }

    private void set_MasterMusicCollaboration(MasterMusicCollaboration value)
    {
        TailCall(Unresolved);
    }

    private void set_MasterMusicVocal(MasterMusicVocalModel value)
    {
        TailCall(Unresolved);
    }

    private void set_MasterReleaseConditionDifficultyMaster(MasterReleaseCondition value)
    {
        TailCall(Unresolved);
    }

    private void set_MasterReleaseConditionMusic(MasterReleaseCondition value)
    {
        TailCall(Unresolved);
    }

    private void set_NotScoreS(bool value)
    {
        return;
    }

    private void set_PlayLevelTable(Dictionary<MusicDifficulty, int> value)
    {
        TailCall(Unresolved);
    }

    private void set_PlayType(MusicPlayType value)
    {
        return;
    }

    private void set_PlayTypeClearStatusTable(Dictionary<string, Dictionary<MusicDifficulty, int>> value)
    {
        TailCall(Unresolved);
    }

    private void set_ReleasedTable(Dictionary<MusicDifficulty, bool> value)
    {
        TailCall(Unresolved);
    }

    protected void set_SelectedId(int value)
    {
        return;
    }

    private void set_UserMusic(UserMusic value)
    {
        TailCall(Unresolved);
    }

    private void set_UserMusicAchievements(UserMusicAchievement[] value)
    {
        TailCall(Unresolved);
    }

    private void set_VocalName(string value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 1.
}
