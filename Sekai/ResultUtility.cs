// Sekai.ResultUtility
namespace Sekai;

class ResultUtility
{
    public static ScoreRank CalcScoreRank(int score, LiveBootDataBase bootData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 != 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x20 == 0) goto B15;

    B5:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B11;
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        MusicUtility.GetScoreRankStr(/* … */);
        if (w9 == 0) goto B19;

    B17:
        TailCall(Sekai.MusicUtility.ScoreRankStrToEnum);

    B11:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        MusicUtility.GetTechnicalScoreRankStr(/* … */);
        if (w9 != 0) goto B17;

    B19:
        UnresolvedCall();
        TailCall(Sekai.MusicUtility.ScoreRankStrToEnum);

    B15:
        UnresolvedCall();
    }

    private static bool CheckLiveClear(ScoreRankType type)
    {
        // cmp w0, #0
        return Result();
    }

    public static bool CheckLiveClear(ScoreRank rank)
    {
        // cmp w0, #4
        return Result();
    }

    public static UniTask CheckNewUserAchievements(int musicId, MusicDifficulty musicDifficulty, UserMusicAchievement[] newAchievements, UserMusicAchievement[] allAchievements)
    {
        // Async MoveNext: 2064 bytes, 114 blocks, 46 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.MusicAchievementsDialog.AddNewAchievements x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x2
        // Generated implementations: 5, 2108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static MasterLiveClearVoiceModel CreateLiveClearVoice(MasterGameCharacter gameCharacter, UnitType unitType, LiveClearVoiceType liveClearVoiceType)
    {
        // Generated implementations: 1, 8 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B30;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B30;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterLiveClearVoice(/* … */);
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B10;
        if (w19 == 0) goto B34;
        goto B41;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        goto B13;

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x1 != 0) goto B40;
        if (w10 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B40:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B41:
        UnresolvedCall();
        CallConstructor<MasterLiveClearVoiceModel>(/* … */);
        return Result();

    B30:
        UnresolvedCall();
    }

    public static LiveBootDataBase GetLastLiveBootData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B23;
        return Result();

    B6:
        if (x0 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B23;
        return Result();

    B10:
        if (x0 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B23;
        return Result();

    B14:
        if (x0 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B23;
        return Result();

    B18:
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        return Result();

    B22:
        return Result();

    B23:
        UnresolvedCall();
    }

    public static LiveClearVoiceType GetLiveClearVoiceType(ScoreRank scoreRank, bool isAllPerfect, bool isFullCombo)
    {
        // cmp w1, #0
        if ((w1 & (1UL << 0)) != 0) goto B3;
        if ((w2 & (1UL << 0)) != 0) goto B3;
        TailCall(Sekai.ResultUtility.GetLiveResult3DModelClearVoiceType);

    B3:
        return Result();
    }

    private static LiveClearVoiceType GetLiveResult3DModelClearVoiceType(ScoreRank scoreRank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #4
        if (ArmCondition.LO) goto B13;
        if (ArmCondition.EQ) goto B12;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B6:
        if (w8 == 0) goto B16;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);

    B12:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    public static int GetMusicAchievementRewardId(int masterMusicAchievementId, int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B12;
        if (x9 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B7:
        if (x10 == 0) goto B12;
        // cmp w11, w19
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B10:
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public static Color GetScoreRankColor(ScoreRank rank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        // cmp w19, #1
        if (ArmCondition.LE) goto B25;
        // cmp w19, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w19, #3
        if (ArmCondition.EQ) goto B10;
        // cmp w19, #4
        goto B4;

    B25:
        if (w19 == 0) goto B13;
        // cmp w19, #1
        if (ArmCondition.NE) goto B4;
        if (w8 != 0) goto B29;
        goto B5;

    B4:
        if (w8 != 0) goto B29;

    B5:
        UnresolvedCall();

    B29:
        return Result();

    B7:
        if (w8 != 0) goto B29;
        goto B5;

    B10:
        if (w8 != 0) goto B29;
        goto B5;

    B13:
        if (w8 != 0) goto B29;
        goto B5;
    }

    public static string GetScoreRankImageName(ScoreRank rank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B4;
        System.String.ToLower(/* … */);
        System.String.Format(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static string GetScoreRankLineImageName(ScoreRank rank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B4;
        System.String.ToLower(/* … */);
        System.String.Format(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static List<int> GetUnreadPlayedCutInVoiceGroupIds(IReadOnlyList<MasterInGameCutInCharactersModel> playedInGameCutIns, UserLiveCharacterArchiveVoiceModel userArchiveVoice)
    {
        // Generated implementations: 5, 612 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B107;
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

    B107:
        UnresolvedCall();
        CallConstructor<ResultUtility.<>c__DisplayClass10_0>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Enum.ToString(/* … */);
        if (x22 == 0) goto B122;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B122;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B122;
        MasterDataManager.GetMasterCharacterArchiveVoices(/* … */);
        if (x0 == 0) goto B121;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B109;
        if (x1 != 0) goto B112;
        goto B110;

    B109:
        UnresolvedCall();
        if (x1 != 0) goto B112;

    B110:
        if (w9 != 0) goto B111;
        UnresolvedCall();

    B111:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B112:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B18;
        if (x22 == 0) goto B115;

    B15:
        if (w8 == 0) goto B117;

    B113:
        if (x2 == 0) goto B118;

    B114:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B121;

    B28:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B122;

    B29:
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
        if (x0 == 0) goto B84;
        goto B40;

    B37:
        if (w8 == 0) goto B70;

    B38:
        CP.LogUtility.LogError(/* … */);

    B39:
        if (x21 == 0) goto B84;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B71;
        if (x21 == 0) goto B86;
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
        if (x0 == 0) goto B85;
        if (w8 == 0) goto B60;
        // cmn w9, #2
        if (ArmCondition.HS) goto B62;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B64;
        if ((w8 & (1UL << 0)) == 0) goto B65;
        goto B66;

    B60:
        ResultUtility.GetUnreadPlayedNormalCutInVoiceGroupIds(/* … */);
        if (x20 == 0) goto B87;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B39;

    B62:
        ResultUtility.GetUnreadPlayedPairCutInVoiceGroupIds(/* … */);
        if (x20 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B39;

    B64:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B66;

    B65:
        UnresolvedCall();

    B66:
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        goto B37;

    B70:
        UnresolvedCall();
        goto B38;

    B71:
        if (x21 == 0) goto B79;

    B72:
        if (x9 == 0) goto B76;

    B74:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B77;
        if (ArmCondition.NE) goto B74;

    B76:
        UnresolvedCall();
        goto B78;

    B18:
        UnresolvedCall();
        if (x22 != 0) goto B15;

    B115:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B113;

    B117:
        UnresolvedCall();
        if (x2 != 0) goto B114;

    B118:
        if (w9 != 0) goto B120;
        UnresolvedCall();

    B120:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B28;

    B121:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 != 0) goto B29;

    B122:
        UnresolvedCall();

    B77:

    B78:
        CallIndirect(x8);

    B79:
        if (x19 != 0) goto B91;
        // cmp w22, #0xd
        if (ArmCondition.EQ) goto B82;
        if (w22 != 0) goto B83;

    B82:
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B83:
        return Result();

    B84:
        UnresolvedCall();
        goto B89;

    B85:
        UnresolvedCall();
        goto B89;

    B86:
        UnresolvedCall();
        goto B89;

    B87:
        UnresolvedCall();
        goto B89;

    B88:
        UnresolvedCall();

    B89:

    B91:
        UnresolvedCall();
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;

    B123:
        // cmp w1, #1
        if (ArmCondition.NE) goto B125;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B72;
        goto B79;

    B125:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static List<int> GetUnreadPlayedNormalCutInVoiceGroupIds(UserLiveCharacterArchiveVoiceModel userArchiveVoice, MasterInGameCutInCharactersModel cutIn)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B16;
        _ = MasterInGameCutInCharactersModel.FirstCharacterArchiveVoiceId;
        UnresolvedCall();
        CallConstructor<MasterCharacterArchiveVoiceModel>(/* … */);
        if (x22 == 0) goto B16;
        _ = MasterCharacterArchiveVoiceModel.ExistsMaster;
        if (w0 == 0) goto B9;
        if (x19 == 0) goto B16;
        UserLiveCharacterArchiveVoiceModel.IsAlreadyRead(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        _ = MasterCharacterArchiveVoiceModel.GroupId;
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B9:
        _ = MasterInGameCutInCharactersModel.SecondCharacterArchiveVoiceId;
        UnresolvedCall();
        CallConstructor<MasterCharacterArchiveVoiceModel>(/* … */);
        if (x21 == 0) goto B16;
        _ = MasterCharacterArchiveVoiceModel.ExistsMaster;
        if (w0 == 0) goto B15;
        if (x19 == 0) goto B16;
        UserLiveCharacterArchiveVoiceModel.IsAlreadyRead(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        _ = MasterCharacterArchiveVoiceModel.GroupId;
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    private static List<int> GetUnreadPlayedPairCutInVoiceGroupIds(IReadOnlyDictionary<int, List<int>> archiveVoices, UserLiveCharacterArchiveVoiceModel userArchiveVoice, MasterInGameCutInCharactersModel cutIn)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B32;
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

    B32:
        UnresolvedCall();
        CallConstructor<ResultUtility.<>c__DisplayClass12_0>(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        if (x21 == 0) goto B31;
        _ = MasterInGameCutInCharactersModel.Id;
        if (x19 == 0) goto B31;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        _ = MasterInGameCutInCharactersModel.Id;
        if ((w22 & (1UL << 0)) == 0) goto B17;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B30;

    B17:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B19:
        if (w8 == 0) goto B27;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B29:

    B30:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B31:
        UnresolvedCall();
    }

    private static UserResource GetUserResourceReword(int resourceBoxId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B11;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w8 == 0) goto B15;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B11;
        if (w9 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);

    B15:
        return Result();

    B10:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public static UniTask<DialogBase> ShowBondsRankUpDialog(int characterId1, int characterId2, int beforeRank, int afterRank, Action onFinish)
    {
        // Async MoveNext: 1176 bytes, 59 blocks, 22 conditional branches.
        // Async call: Sekai.BondRankUpDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1296 bytes total.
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

    public static void ShowCharacterRankUpRewardDialog(int characterId, int currentRank, int afterRank, Action OnFinishedCharacterRankUpReward)
    {
        // Generated implementations: 2, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B142;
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

    B142:
        UnresolvedCall();
        CallConstructor<ResultUtility.<>c__DisplayClass18_0>(/* … */);
        if (x23 == 0) goto B100;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B100;
        MasterDataManager.GetMasterChallengeLiveSlotReleaseLevels(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B100;
        MasterDataManager.GetMasterCharacterRanks(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        if (x23 == 0) goto B10;

    B7:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B143;
        goto B100;

    B9:
        UnresolvedCall();
        if (x23 != 0) goto B7;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B100;

    B143:
        if (x9 == 0) goto B144;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B164;
        if (ArmCondition.NE) goto B15;

    B144:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B77;

    B145:

    B146:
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
        if ((w0 & (1UL << 0)) == 0) goto B162;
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
        if (x0 == 0) goto B95;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B146;
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 == 0) goto B99;
        UnresolvedCall();

    B38:
        if (x22 == 0) goto B97;
        // cmp w8, #1
        if (ArmCondition.LT) goto B151;
        goto B43;

    B41:
        if (ArmCondition.GE) goto B94;

    B42:
        // cmp x21, x8
        if (ArmCondition.GE) goto B151;

    B43:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B170;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B171;
        MasterResourceBox.IsExistDetails(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (x23 == 0) goto B92;
        // cmp w8, #1
        if (x20 == 0) goto B41;
        if (ArmCondition.LT) goto B42;

    B150:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        // cmp x19, x8
        if (ArmCondition.LT) goto B150;
        goto B42;

    B151:
        if (x22 == 0) goto B98;
        // cmp w8, #1
        if (ArmCondition.LT) goto B146;
        if (x20 == 0) goto B158;
        goto B156;

    B154:

    B155:
        // cmp w23, w8
        if (ArmCondition.GE) goto B146;

    B156:
        if (x9 == 0) goto B90;
        if (x19 == 0) goto B91;
        // cmp w9, #1
        if (ArmCondition.LT) goto B155;

    B62:
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B62;
        goto B154;

    B158:

    B159:
        if (x10 == 0) goto B90;
        if (x10 == 0) goto B91;
        // cmp w10, #0
        if (ArmCondition.GT) goto B93;
        // cmp w9, w8
        if (ArmCondition.LT) goto B159;
        goto B146;

    B162:
        if (x8 == 0) goto B166;

    B71:
        if (x9 == 0) goto B163;

    B73:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B165;
        if (ArmCondition.NE) goto B73;

    B163:
        UnresolvedCall();
        goto B79;

    B164:
        CallIndirect(x9);
        if (x0 != 0) goto B145;

    B77:
        UnresolvedCall();
        goto B141;

    B165:

    B79:
        CallIndirect(x8);

    B166:
        if (x22 != 0) goto B101;
        // cmp w19, #0xf
        if (ArmCondition.EQ) goto B83;
        if (w19 != 0) goto B87;

    B83:
        if (x20 == 0) goto B100;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (w9 != 0) goto B169;
        UnresolvedCall();

    B169:
        UIUtility.ShowRewardDialog(/* … */);

    B87:
        return;

    B170:
        UnresolvedCall();
        goto B141;

    B171:
        UnresolvedCall();
        goto B141;

    B90:
        UnresolvedCall();
        goto B141;

    B91:
        UnresolvedCall();
        goto B141;

    B92:
        UnresolvedCall();
        goto B141;

    B93:
        UnresolvedCall();
        goto B141;

    B94:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        goto B141;

    B95:
        UnresolvedCall();
        goto B141;

    B96:
        UnresolvedCall();
        goto B141;

    B97:
        UnresolvedCall();
        goto B141;

    B98:
        UnresolvedCall();
        goto B141;

    B99:
        UnresolvedCall();
        goto B141;

    B100:
        UnresolvedCall();

    B101:
        UnresolvedCall();
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;

    B125:
        // cmp w1, #1
        if (ArmCondition.NE) goto B174;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B71;
        goto B166;

    B174:
        goto B130;

    B130:
        if (x8 == 0) goto B175;
        if (x9 == 0) goto B135;

    B133:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B136;
        if (ArmCondition.NE) goto B133;

    B135:
        UnresolvedCall();
        goto B137;

    B136:

    B137:
        CallIndirect(x8);

    B175:
        if (x22 != 0) goto B140;
        UnresolvedCall();

    B140:
        UnresolvedCall();

    B141:
        UnresolvedCall();
    }

    public static DialogBase ShowDifficultyUnlockSubWindow(Action onFinish)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        UserDataManager.GetUnreadTopics(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B22:
        return Result();

    B4:
        if (x20 == 0) goto B18;
        if (w8 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterMusicDifficulty(/* … */);
        if (x0 == 0) goto B22;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B18;
        MusicDifficultyUnlockSubWindowDialog.Setup(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UIUtility.ExecuteTopicAPI(/* … */);
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public static void ShowMusicAchieveRewardDialog(UserMusicAchievement[] newUserMusicAchievements)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B19;
        // cmp w8, #1
        if (x20 == 0) goto B10;
        if (ArmCondition.LT) goto B26;
        goto B7;

    B23:
        // cmp w22, w8
        if (ArmCondition.GE) goto B15;

    B7:
        if (x8 == 0) goto B19;
        ResultUtility.GetMusicAchievementRewardId(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B23;
        ResultUtility.GetUserResourceReword(/* … */);
        UnresolvedCall();
        goto B23;

    B10:
        if (ArmCondition.LT) goto B19;

    B12:
        if (x8 == 0) goto B19;
        ResultUtility.GetMusicAchievementRewardId(/* … */);
        // cmn w0, #1
        if (ArmCondition.NE) goto B20;
        // cmp w22, w8
        if (ArmCondition.LT) goto B12;

    B15:
        if (x20 == 0) goto B19;

    B26:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        TailCall(Sekai.UIUtility.ShowRewardDialog);

    B19:
        UnresolvedCall();

    B20:
        ResultUtility.GetUserResourceReword(/* … */);
        UnresolvedCall();
    }

    public static void ShowNewReleaseConditionDialog(Action onFinished)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B120;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B119;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B116;
        goto B7;

    B126:
        // cmp x27, x8
        if (ArmCondition.GE) goto B116;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B120;
        MasterDataManager.GetMasterChallengeLiveCharacterMap(/* … */);
        if (x0 == 0) goto B120;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B120;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x23 == 0) goto B70;

    B11:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;
        if ((w9 & (1UL << 0)) != 0) goto B127;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B127:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B89;
        // cmp w8, w9
        if (ArmCondition.NE) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B80;
        UserDataManager.GetReleaseCondition(/* … */);
        if (x0 != 0) goto B23;
        if (x0 == 0) goto B82;
        UnresolvedCall();

    B23:
        if (x22 == 0) goto B81;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        MasterDataManager.GetMasterChallengeLiveDecks(/* … */);
        if (x0 == 0) goto B78;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x21 == 0) goto B40;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        if ((w9 & (1UL << 0)) != 0) goto B128;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B128:
        if ((w9 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B54;
        // cmp w8, w9
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        if (x22 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B29;

    B40:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B49;
        if ((w9 & (1UL << 0)) != 0) goto B129;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B129:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B54;
        // cmp w8, w9
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        goto B121;

    B49:

    B50:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B79;
        // cmp w24, #5
        if (ArmCondition.EQ) goto B11;
        if (w24 == 0) goto B11;
        goto B68;

    B54:
        UnresolvedCall();
        goto B121;

    B55:
        UnresolvedCall();
        goto B121;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        goto B50;

    B67:

    B68:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B130;
        goto B115;

    B70:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B83;
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 != 0) goto B115;

    B130:
        // cmp w24, #0xb
        if (ArmCondition.EQ) goto B126;
        if (w24 == 0) goto B126;
        goto B119;

    B75:

    B76:
        UnresolvedCall();
        goto B113;

    B77:
        UnresolvedCall();
        goto B121;

    B78:
        UnresolvedCall();
        goto B121;

    B79:
        UnresolvedCall();
        goto B121;

    B80:
        UnresolvedCall();
        goto B121;

    B81:
        UnresolvedCall();
        goto B121;

    B82:
        UnresolvedCall();
        goto B121;

    B83:
        if ((w9 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();
        goto B86;

    B85:

    B86:
        if ((w9 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();

    B88:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B90;

    B89:
        UnresolvedCall();
        goto B121;

    B90:
        UnresolvedCall();
        goto B121;
        goto B76;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;

    B112:

    B113:
        // cmp w1, #1
        if (ArmCondition.NE) goto B122;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B130;

    B115:
        UnresolvedCall();

    B116:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B120;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B120;
        UnresolvedCall();

    B119:
        return;

    B120:
        UnresolvedCall();

    B121:
        UnresolvedCall();

    B122:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static DialogBase ShowRankUpDialog(int beforeRank, int afterRank, int beforeBoost, int afterBoost, Action onFinish)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<ResultUtility.<>c__DisplayClass21_0>(/* … */);
        if (x23 == 0) goto B8;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.ShowDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B8;
        DialogBase.add_OnClose(/* … */);
        RankUpDialog.Setup(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

}
