// Sekai.RankMatchUtility
namespace Sekai;

class RankMatchUtility
{
    public static int CalcTimestampToTotalSeconds(long currentAt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = System.DateTime.Hour;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp w19, w20
        _ = System.DateTime.Minute;
        _ = System.DateTime.Second;
        return Result();

    B10:
        UnresolvedCall();
    }

    public static int DecideMusicDifficultyId(int myTier, int opponentTier, MasterRankMatchSeason season, bool isPlacement)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterRankMatchTierByTier(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterRankMatchTierByTier(/* … */);
        // cmp x22, #0
        // ccmp x0, #0, #4, ne
        if (ArmCondition.NE) goto B6;
        return Result();

    B6:
        if (x20 == 0) goto B22;
        RankMatchUtility.GetMasterPlayableLevels(/* … */);
        RankMatchUtility.GetMasterPlayableLevels(/* … */);
        RankMatchUtility.SelectPlayableMusicDifficultyIds(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B10;
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B10:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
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
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B22:
        UnresolvedCall();
    }

    public static void ExecuteReportPenaltyApiAndForget(int penaltyCount = 0, string liveId = "", long penaltyJudgeStartAt = 0)
    {
        // Generated implementations: 1, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<>c__DisplayClass64_0>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        RankMatchUtility.GetMasterRankMatchSeasonInSession(/* … */);
        if (x0 == 0) goto B11;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B16;

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B12;
        if (w8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B16:
        UnresolvedCall();
        CallConstructor<RankLive.ReportRankLivePenaltyAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public static void ExecuteReportPenaltyApiForLive(string liveId, long penaltyJudgeStartAt, Action onSuccess, bool allowThrough = false)
    {
        TailCall(Sekai.RankMatchUtility.ExecuteReportPenaltyApiInternal);
    }

    public static void ExecuteReportPenaltyApiForMatching(int penaltyCount, long penaltyJudgeStartAt, Action onSuccess, bool allowThrough = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.RankMatchUtility.ExecuteReportPenaltyApiInternal);
    }

    private static void ExecuteReportPenaltyApiInternal(int penaltyCount, string liveId, Action onSuccess, bool allowThrough, long penaltyJudgeStartAt)
    {
        // Generated implementations: 1, 56 bytes total.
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

    B26:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<>c__DisplayClass74_0>(/* … */);
        if (x22 == 0) goto B18;
        UnresolvedCall();
        RankMatchUtility.GetMasterRankMatchSeasonInSession(/* … */);
        if (x0 == 0) goto B6;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B22;

    B6:
        if (x8 == 0) goto B17;
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
        if (x0 == 0) goto B18;
        if (w8 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B22:
        UnresolvedCall();
        CallConstructor<RankLive.ReportRankLivePenaltyAPI>(/* … */);
        // cmp w19, #0
        _ = APIExecutor.Instance;
        if (w9 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;
        goto B17;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B25:
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B18;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public static string GetAssetFileName(bool doneSpecialTraining)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #0
        return Result();
    }

    public static string GetCardCutOutAssetBundleName(in RankLivePlayerInfoPayload playerInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B6;
        TailCall(Sekai.AssetBundleNames.GetMemberCutOutName);

    B6:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetMemberCutOutName);

    B7:
        UnresolvedCall();
    }

    public static int GetClassCountOf(MasterRankMatchTier masterTier)
    {
        // Generated implementations: 2, 604 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B30;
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

    B30:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<>c__DisplayClass54_0>(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        _ = MasterDataManager.GetMasterRankMatchTierAll;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;
        if (x21 == 0) goto B9;

    B6:
        if (x20 != 0) goto B12;
        goto B26;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B26;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if (x9 == 0) goto B26;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B23;
        // cmp w8, w9
        if (ArmCondition.LT) goto B14;

    B23:
        goto B25;

    B24:

    B25:
        return Result();

    B26:
        UnresolvedCall();
    }

    public static string GetCorrespondWordingKey(NotFixReason notFixReason)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        // cmp w19, #1
        if (ArmCondition.GT) goto B23;
        if (w19 == 0) goto B4;
        // cmp w19, #1
        if (ArmCondition.NE) goto B5;
        return Result();

    B23:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B4;
        // cmp w19, #3
        if (ArmCondition.NE) goto B5;
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B7:
        if (w8 == 0) goto B17;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;
    }

    public static MasterRankMatchPenalty.RankMatchPenaltyType GetCurrentPenaltyType()
    {
        RankMatchUtility.GetUserRankMatchSeasonInSession(/* … */);
        if (x0 == 0) goto B4;
        if (w0 == 0) goto B4;
        RankMatchUtility.GetMasterRankMatchPenalty(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterRankMatchPenalty.get_PenaltyType);

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    private static bool GetDifficultyByPlayLevel(in MasterMusicDifficultyValueModel difficulty, int fromLevel, int toLevel, long currentTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B7;
        if (w9 == 0) goto B13;
        MusicUtility.IsValidRandomPickMusic(/* … */);
        if (w0 == 0) goto B7;

    B6:
        // cmp w8, w20
        // ccmp w8, w19, #0, ge

    B7:
        return Result();

    B13:
        UnresolvedCall();
        MusicUtility.IsValidRandomPickMusic(/* … */);
        if (w0 != 0) goto B6;
        goto B7;

    B10:
        UnresolvedCall();
    }

    public static EventUtility.EventState GetEventState(MasterRankMatchSeason master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (w8 == 0) goto B8;
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x9, x0
        if (ArmCondition.LE) goto B9;
        goto B14;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x9, x0
        if (ArmCondition.GT) goto B14;

    B9:
        // cmp x0, x8
        if (ArmCondition.GE) goto B14;
        return Result();

    B14:
        // cmp x0, x9
        // ccmp x8, x0, #0, lt
        // cmp x0, x9
        if (ArmCondition.GE) goto B16;
        return Result();

    B16:
        // cmp x0, x8
        return Result();
    }

    public static string GetJwtEncodedScore(in IngameResultJson result)
    {
        // Generated implementations: 2, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        RankLive.IngameResultJson.EnumerateParameterForJwt(/* … */);
        if (w8 == 0) goto B12;
        if (x20 == 0) goto B13;

    B5:
        if (w8 == 0) goto B16;

    B6:
        if (x21 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        TailCall(CP.JWTSerializer.Encode);

    B12:
        UnresolvedCall();
        if (x20 != 0) goto B5;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B16:
        UnresolvedCall();
        goto B6;

    B17:
        UnresolvedCall();
    }

    public static long GetLatestLocalCachePenaltyJudgeStartAt()
    {
        RankLive.RankLiveLocalCache.LoadFromStorage(/* … */);
        if (x0 == 0) goto B3;
        if (w8 == 0) goto B4;

    B3:
        return Result();

    B4:
        return Result();
    }

    public static RankLiveLocalCache.ReportType GetLatestLocalCachePenaltyReportType()
    {
        RankLive.RankLiveLocalCache.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;

    B2:
        return Result();
    }

    public static RankLiveLocalCache.ReportType GetLiveTopDialogReportType()
    {
        RankLive.RankLiveLocalCache.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public static MasterRankMatchSeasonTierMusicPlayLevels GetMasterPlayableLevels(int seasonId, int tierId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterRankMatchSeasonTierPlayLevel(/* … */);
        if (x0 == 0) goto B20;
        return Result();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B17:
        UnresolvedCall();
    }

    public static MasterRankMatchBonusPointCondition GetMasterRankMatchBonusPointCondition(MasterRankMatchBonusPointCondition.RankMatchBonusPointConditionType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<>c__DisplayClass8_0>(/* … */);
        if (x20 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = MasterDataManager.GetMasterRankMatchBonusPointConditionAll;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    public static MasterRankMatchBonusPointCondition GetMasterRankMatchBonusPointCondition(MasterRankMatchBonusPointCondition.RankMatchCalcType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<>c__DisplayClass7_0>(/* … */);
        if (x20 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = MasterDataManager.GetMasterRankMatchBonusPointConditionAll;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    public static MasterRankMatchBonusPointCondition GetMasterRankMatchBonusPointCondition(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        _ = MasterDataManager.GetMasterRankMatchBonusPointConditionAll;
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    public static MasterRankMatchClass GetMasterRankMatchClass(MasterRankMatchTier tier)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterDataManager.GetMasterRankMatchClass);

    B5:
        UnresolvedCall();
    }

    public static MasterRankMatchGrade GetMasterRankMatchGrade(MasterRankMatchTier tier)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterDataManager.GetMasterRankMatchGrade);

    B5:
        UnresolvedCall();
    }

    public static MasterRankMatchGrade GetMasterRankMatchGrade(int gradeId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterRankMatchGrade);

    B4:
        UnresolvedCall();
    }

    public static MasterRankMatchPenalty GetMasterRankMatchPenalty(int penaltyCount)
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
        if (x0 == 0) goto B29;
        _ = MasterDataManager.GetMasterRankMatchPenaltyAll;
        if (x0 == 0) goto B29;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B28;
        // cmp w8, w19
        if (ArmCondition.NE) goto B6;
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B22;

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B18:
        if (w8 == 0) goto B25;

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B20:
        if (w8 == 0) goto B37;

    B36:
        CP.LogUtility.LogError(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B37:
        UnresolvedCall();
        goto B36;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterRankMatchPlacement GetMasterRankMatchPlacement(MasterRankMatchPlacement.RankMatchPlacementConditionType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<>c__DisplayClass4_0>(/* … */);
        if (x20 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = MasterDataManager.GetMasterRankMatchPlacementAll;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    public static MasterRankMatchPlacement GetMasterRankMatchPlacement(MasterRankMatchPlacement.RankMatchTierBehaviorType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<>c__DisplayClass5_0>(/* … */);
        if (x20 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = MasterDataManager.GetMasterRankMatchPlacementAll;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    public static MasterRankMatchSeason GetMasterRankMatchSeason(int seasonId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterRankMatchSeason);

    B4:
        UnresolvedCall();
    }

    public static MasterRankMatchSeason GetMasterRankMatchSeasonImmediatelyBefore()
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
        if (x0 == 0) goto B30;
        _ = MasterDataManager.GetMasterRankMatchSeasonAll;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        // cmp x8, x20
        if (ArmCondition.GT) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        goto B5;

    B26:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B28;

    B27:

    B28:
        return Result();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterRankMatchSeason GetMasterRankMatchSeasonInSession()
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
        if (x0 == 0) goto B40;
        _ = MasterDataManager.GetMasterRankMatchSeasonAll;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B52:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B37;
        // cmp x8, x19
        if (ArmCondition.GT) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B54:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B38;
        // cmp x19, x8
        if (ArmCondition.GE) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B30:
        goto B35;

    B31:
        goto B36;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();

    B35:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B36:
        return Result();

    B37:
        UnresolvedCall();
        goto B39;

    B38:
        UnresolvedCall();

    B39:

    B40:
        UnresolvedCall();
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B36;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterRankMatchSeason GetMasterRankMatchSeasonLast()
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
        if (x0 == 0) goto B20;
        _ = MasterDataManager.GetMasterRankMatchSeasonAll;
        if (x0 == 0) goto B17;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x20 == 0) goto B19;
        // cmp x8, x0
        // cmp x25, x8
        // tst w9, w10
        goto B6;

    B16:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B18;

    B17:

    B18:
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterRankMatchTier GetMasterRankMatchTier(int tierId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterRankMatchTier);

    B4:
        UnresolvedCall();
    }

    public static MasterRankMatchTierBonusPoint GetMasterRankMatchTierBonusPoint(int tierId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        _ = MasterDataManager.MasterRankMatchTierBonusPoints;
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        _ = MasterDataManager.MasterRankMatchTierBonusPoints;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static MasterReleaseCondition GetMasterReleaseCondition(MasterRankMatchSeason season)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterDataManager.GetMasterReleaseCondition);

    B5:
        UnresolvedCall();
    }

    public static ValueTuple<int, int> GetMatchingScaleLimit(int myTier, int maxScaleSize)
    {
        // Generated implementations: 2, 48 bytes total.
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
        if (x0 == 0) goto B20;
        _ = MasterDataManager.GetMasterRankMatchTierAll;
        if (x0 == 0) goto B20;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B7;
        if (x22 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x22 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Min<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        _ = MasterDataManager.GetMasterRankMatchTierAll;
        if (x0 == 0) goto B20;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x1 != 0) goto B25;
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, w21
        // cmp w9, w0
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B20:
        UnresolvedCall();
    }

    public static MasterRankMatchTier GetMyMasterRankMatchTier(int seasonId)
    {
        // Generated implementations: 1, 36 bytes total.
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

    B54:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<>c__DisplayClass30_0>(/* … */);
        if (x19 == 0) goto B36;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        if (x20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B41;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterRankMatchTier(/* … */);
        if (x0 == 0) goto B43;
        return Result();

    B9:
        if (x8 == 0) goto B50;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B11:
        if (w8 == 0) goto B28;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        goto B26;

    B41:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B51;
        if ((w8 & (1UL << 0)) == 0) goto B52;

    B20:
        if (w8 == 0) goto B53;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        goto B26;

    B43:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B45:
        if (w8 == 0) goto B34;

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:

    B26:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B52:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B45;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B46;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B47;
        goto B48;

    B36:
        UnresolvedCall();
    }

    public static int GetMyTier(int seasonId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B40;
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

    B40:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<>c__DisplayClass29_0>(/* … */);
        if (x19 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterRankMatchTier(/* … */);
        if (x0 == 0) goto B28;
        return Result();

    B26:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B11:
        if (w8 == 0) goto B18;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        goto B35;

    B28:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B30:
        if (w8 == 0) goto B39;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:

    B35:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B22:
        UnresolvedCall();
    }

    public static DateTime GetPlayableEndTimeOf(MasterRankMatchSeason season)
    {
        if (x0 == 0) goto B2;

    B2:
        return Result();
    }

    public static List<MasterRankMatchClass> GetRankMatchClassesOf(MasterRankMatchGrade grade)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        _ = MasterDataManager.GetMasterRankMatchTierAll;
        if (x0 == 0) goto B41;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        _ = MasterDataManager.GetMasterRankMatchTierAll;
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B31;

    B8:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B42;
        // cmp w22, w8
        if (ArmCondition.NE) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B43;
        _ = MasterDataManager.GetMasterRankMatchClassAll;
        if ((w9 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B73:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B45;
        if (x21 == 0) goto B44;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B46;
        UnresolvedCall();
        goto B8;

    B31:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B47;

    B32:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        if (w8 == 0) goto B37;
        if (x20 == 0) goto B38;

    B35:
        if (x19 == 0) goto B41;

    B36:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        return Result();

    B37:
        UnresolvedCall();
        if (x20 != 0) goto B35;

    B38:
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B36;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        goto B53;

    B43:
        UnresolvedCall();
        goto B53;

    B44:
        UnresolvedCall();
        goto B53;

    B45:
        UnresolvedCall();
        goto B53;

    B46:
        UnresolvedCall();
        goto B53;

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B53:
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int GetRemainRequiredMatchingCountFinishPlacement(UserRankMatchSeason userSeason)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B47;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B47:
        goto B44;

    B48:
        goto B22;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B22:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B27:
        if ((w9 & (1UL << 0)) == 0) goto B41;

    B52:
        if ((w9 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B54:
        if ((w9 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B52;

    B41:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();

    B44:
        return Result();

    B45:
        UnresolvedCall();
    }

    public static RankMatchUtility.SeasonJoinStatusType GetSeasonJoinStatusOf(MasterRankMatchSeason masterSeason)
    {
        if (x0 == 0) goto B6;
        RankMatchUtility.TryGetUserRankMatchSeason(/* … */);
        if (w0 == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B4:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        if (ArmCondition.LE) goto B10;
        goto B15;

    B6:
        UnresolvedCall();

    B7:
        return Result();

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        if (ArmCondition.GT) goto B15;

    B10:
        // cmp x0, x8
        if (ArmCondition.GE) goto B15;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B20;

    B13:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        if (ArmCondition.LE) goto B21;
        goto B24;

    B15:
        if (x0 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        RankMatchUtility.GetRemainRequiredMatchingCountFinishPlacement(/* … */);
        // cmp w0, #0
        if (ArmCondition.LE) goto B11;

    B18:
        return Result();

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        if (ArmCondition.GT) goto B24;

    B21:
        // cmp x0, x8
        if (ArmCondition.GE) goto B24;
        RankMatchUtility.GetRemainRequiredMatchingCountFinishPlacement(/* … */);
        // cmp w0, #0
        if (ArmCondition.LE) goto B24;
        return Result();

    B24:
        return Result();

    B25:
        UnresolvedCall();
    }

    public static RankMatchUtility.SeasonJoinStatusType GetSeasonJoinStatusOf(MasterRankMatchSeason masterSeason, UserRankMatchSeason userSeason)
    {
        if (x1 == 0) goto B8;
        // cmp w8, #0
        if (ArmCondition.LE) goto B9;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B27;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        if (ArmCondition.GT) goto B27;
        // cmp x0, x8
        if (ArmCondition.GE) goto B27;
        RankMatchUtility.GetRemainRequiredMatchingCountFinishPlacement(/* … */);
        // cmp w0, #0
        if (ArmCondition.LE) goto B27;

    B16:
        return Result();

    B8:
        return Result();

    B27:
        return Result();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B20;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x9, x8
        if (ArmCondition.GT) goto B16;
        // cmp x8, x9
        if (ArmCondition.LT) goto B2;
        goto B16;

    B20:
        return Result();
    }

    public static int GetUserRankMatchSeasonBonusPoint(MasterRankMatchSeason season)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<>c__DisplayClass15_0>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static int GetUserRankMatchSeasonBonusPoint(int rankMatchSeasonId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<>c__DisplayClass16_0>(/* … */);
        if (x20 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x19 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static int GetUserRankMatchSeasonBonusPointInSession()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x19 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterRankMatchSeason(/* … */);
        if (x0 == 0) goto B15;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (w0 != 0) goto B14;
        // cmp w20, w8
        if (ArmCondition.LT) goto B17;

    B13:
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public static UserRankMatchSeason GetUserRankMatchSeasonInSession()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x21 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        goto B7;

    B6:
        // cmp w22, w8
        if (ArmCondition.GE) goto B15;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TimeUtility.GetCurrentTimestamp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B17;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterRankMatchSeason(/* … */);
        if (x0 == 0) goto B17;
        // cmp x8, x20
        if (ArmCondition.GT) goto B6;
        // cmp x20, x8
        if (ArmCondition.GE) goto B6;
        goto B16;

    B15:

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    public static UserRankMatchSeason GetUserRankMatchSeasonLast()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x21 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TimeUtility.GetCurrentTimestamp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x27 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterRankMatchSeason(/* … */);
        if (x0 == 0) goto B15;
        // cmp x8, x20
        // cmp x23, x8
        // tst w9, w10
        // cmp w22, w8
        if (ArmCondition.LT) goto B6;
        goto B14;

    B13:

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public static UserRankMatchSeason[] GetUserRankMatchSeasonNotInSession()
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
        if (x0 == 0) goto B35;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B19;
        RankMatchUtility.GetMasterRankMatchSeasonLast(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;
        if (x8 == 0) goto B44;
        goto B8;

    B39:
        // cmp w25, w8
        if (ArmCondition.GE) goto B33;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B35;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterRankMatchSeason(/* … */);
        if (x0 == 0) goto B35;
        if (w9 == 0) goto B42;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;
        goto B15;

    B42:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;

    B15:
        RankMatchUtility.GetRemainRequiredMatchingCountFinishPlacement(/* … */);
        // cmp w0, #0
        if (ArmCondition.GT) goto B39;
        // cmp x20, x22
        if (ArmCondition.EQ) goto B39;
        // cmp w8, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        goto B39;

    B19:
        return Result();

    B44:
        goto B22;

    B45:
        // cmp w25, w8
        if (ArmCondition.GE) goto B33;

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B35;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterRankMatchSeason(/* … */);
        if (x0 == 0) goto B35;
        if (w9 == 0) goto B48;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;
        goto B29;

    B48:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;

    B29:
        RankMatchUtility.GetRemainRequiredMatchingCountFinishPlacement(/* … */);
        // cmp w0, #0
        if (ArmCondition.GT) goto B45;
        // cmp x20, x22
        if (ArmCondition.EQ) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B45;
        goto B35;

    B33:
        if (x0 == 0) goto B35;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B35:
        UnresolvedCall();
    }

    public static bool IsAnyPlayable(int seasonId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B32;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;

    B6:
        MasterDataManager.GetMasterRankMatchSeason(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B30;
        if (w8 == 0) goto B12;
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        // ccmp x0, x9, #0, le
        if (ArmCondition.LT) goto B13;
        goto B30;

    B12:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        // ccmp x0, x9, #0, le
        if (ArmCondition.GE) goto B30;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = System.DateTime.TimeOfDay;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = System.TimeSpan.TotalSeconds;
        // fcmp d0, d1
        if (x23 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;

    B22:
        if (x21 == 0) goto B32;
        if (x0 == 0) goto B32;
        _ = MasterRankMatchSeasonPlayableTime.TimeData.TotalSeconds;
        if (x0 == 0) goto B32;
        _ = MasterRankMatchSeasonPlayableTime.TimeData.TotalSeconds;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        TimeUtility.IsWithinTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        // cmp w24, w8
        if (ArmCondition.LT) goto B22;
        goto B31;

    B30:

    B31:
        return Result();

    B32:
        UnresolvedCall();
    }

    public static bool IsBestGrade(MasterRankMatchGrade grade)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        _ = MasterDataManager.GetMasterRankMatchGradeAll;
        if (x0 == 0) goto B7;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w19, w0
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static bool IsBestGrade(MasterRankMatchTier tier)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterRankMatchGrade(/* … */);
        if (x0 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        _ = MasterDataManager.GetMasterRankMatchGradeAll;
        if (x0 == 0) goto B11;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w19, w0
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public static bool IsCurrentlyPlayableInSession()
    {
        RankMatchUtility.GetMasterRankMatchSeasonInSession(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.RankMatchUtility.IsAnyPlayable);

    B2:
        return Result();
    }

    public static bool NeedReport(MatchMakeDefine.DisconnectReason reason)
    {
        // cmp w0, #1
        return Result();
    }

    public static bool NeedToShowWarnPopup(MasterRankMatchPenalty.RankMatchPenaltyType currentPenaltyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        RankLive.RankLiveLocalCache.LoadFromStorage(/* … */);
        RankMatchUtility.GetUserRankMatchSeasonInSession(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, #2
        if (ArmCondition.HS) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (x21 != 0) goto B29;
        goto B36;

    B8:
        // cmp w20, #1
        if (ArmCondition.NE) goto B28;
        if (x0 == 0) goto B39;
        _ = RankLive.RankLiveLocalCache.NoRecord;
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B11:

    B12:
        if (x21 != 0) goto B29;
        goto B36;

    B14:
        if (x21 == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B56;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B56;

    B19:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w9
        if (ArmCondition.NE) goto B28;
        if (x21 == 0) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w9
        if (ArmCondition.LT) goto B11;

    B28:
        if (x21 == 0) goto B36;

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

    B36:
        if (x19 != 0) goto B38;
        return Result();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        goto B42;

    B40:
        UnresolvedCall();
        goto B42;

    B41:
        UnresolvedCall();

    B42:
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;

    B50:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B29;
        goto B36;

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static APIErrorHandleActionAssign PlacementAPIErrorHandler(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        // Generated implementations: 1, 196 bytes total.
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
        if (x20 == 0) goto B15;
        if (x8 == 0) goto B34;
        // cmp w8, #0x199
        if (ArmCondition.NE) goto B14;
        if (x19 == 0) goto B34;
        if (x8 == 0) goto B34;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B14;
        if (w8 == 0) goto B28;
        if (x20 == 0) goto B29;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B11:
        if (w8 == 0) goto B33;

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B34;

    B36:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B15:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B21:
        if (w8 == 0) goto B18;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogError(/* … */);

    B14:
        return Result();

    B28:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B33:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B36;

    B34:
        UnresolvedCall();
    }

    public static bool PlayableTimeWithIn(long currentAt, MasterRankMatchSeasonPlayableTime playableTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.TimestampToDateTime(/* … */);
        RankMatchUtility.CalcTimestampToTotalSeconds(/* … */);
        if (x0 == 0) goto B11;
        _ = MasterRankMatchSeasonPlayableTime.TimeData.TotalSeconds;
        // cmp x0, x20
        if (ArmCondition.LE) goto B9;
        return Result();

    B8:
        return Result();

    B9:
        if (x0 == 0) goto B11;
        _ = MasterRankMatchSeasonPlayableTime.TimeData.TotalSeconds;
        // cmp x0, x20
        return Result();

    B11:
        UnresolvedCall();
    }

    public static string ReportTypeWording(RankLiveLocalCache.ReportType lastReportType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        // cmp w8, #0
        return Result();
    }

    public static void ResetLocalCachePenaltyCount()
    {
        RankLive.RankLiveLocalCache.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.RankLive.RankLiveLocalCache.SaveToStorage);

    B2:
        UnresolvedCall();
    }

    public static UniTask<ValueTuple<bool, UserRankMatchSeason>> SafePostPlacementAPIAsync(MasterRankMatchSeason masterSeason, Action Interruption)
    {
        // Async MoveNext: 1656 bytes, 82 blocks, 28 conditional branches.
        // Async call: CP.API.APIUtility.SetErrorHandlingMessageChangeHandler x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APICoreParam.ApiErrorHandlingMessageChangeHandler..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.RankLive.RankLivePlacementAPI..ctor x1
        // Async call: Sekai.RankMatchUtility.TryGetUserRankMatchSeason x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 4, 1792 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static IEnumerable<MasterMusicDifficultyValueModel> SelectPlayableMusicDifficulties(int fromPlayLevel, int toPlayLevel, int fromPlayLevelForAppend, int toPlayLevelForAppend, bool isPlacement)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<SelectPlayableMusicDifficulties>d__26>(/* … */);
        if (x24 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    public static IEnumerable<MasterMusicDifficultyValueModel> SelectPlayableMusicDifficulties(MasterRankMatchSeasonTierMusicPlayLevels playLevels, bool isPlacement)
    {
        if (x0 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<SelectPlayableMusicDifficulties>d__26>(/* … */);
        if (x20 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private static IEnumerable<int> SelectPlayableMusicDifficultyIds(MasterRankMatchSeasonTierMusicPlayLevels myPlayableLevel, MasterRankMatchSeasonTierMusicPlayLevels opponentPlayableLevel, bool isPlacement)
    {
        if (x0 == 0) goto B6;
        if (x1 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<SelectPlayableMusicDifficultyIds>d__27>(/* … */);
        if (x20 == 0) goto B6;
        // cmp w27, w28
        // cmp w25, w26
        // cmp w23, w24
        // cmp w21, w22
        return Result();

    B6:
        UnresolvedCall();
    }

    private static IEnumerable<int> SelectPlayableMusicDifficultyIds(int fromPlayLevel, int toPlayLevel, int fromPlayLevelForAppend, int toPlayLevelForAppend, bool isPlacement)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<SelectPlayableMusicDifficultyIds>d__27>(/* … */);
        if (x24 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    public static void SelfDisconnectBeforeLiveStart(MatchingState matchingState, bool isReport = false, Action onClick, DisplayLayerType layerType = (DisplayLayerType)4)
    {
        // Async MoveNext: 1592 bytes, 77 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.Common1ButtonDialog.SetWordingText x1
        // Async call: Sekai.RankMatchUtility.ExecuteReportPenaltyApiForMatching x1
        // Async call: Sekai.RankMatchUtility.GetLatestLocalCachePenaltyJudgeStartAt x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x2
        // Generated implementations: 5, 1816 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public static void ShowBannedPlayDialog(Action onClickOk)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void ShowInternetNotReachableDialog(MatchingState stateMachine)
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<>c__DisplayClass58_0>(/* … */);
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B9:
        UnresolvedCall();
    }

    public static void ShowNotStartSeasonDialog(Action onOk)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<>c__DisplayClass59_0>(/* … */);
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B9:
        UnresolvedCall();
    }

    public static void ShowOnlyHarassmentDialog(Action onOk)
    {
        // Generated implementations: 1, 196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<>c__DisplayClass80_0>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public static void ShowPlayLimitedByTimeDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        RankMatchUtility.GetUserRankMatchSeasonInSession(/* … */);
        if (x0 == 0) goto B9;
        if (x19 == 0) goto B10;

    B8:
        return;

    B9:
        if (x19 != 0) goto B8;

    B10:
        UnresolvedCall();
    }

    public static void ShowResultDisconnectDialog(bool isReport, long penaltyJudgeStartAt, Action onClickOk, DisplayLayerType layerType = (DisplayLayerType)4)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<>c__DisplayClass63_0>(/* … */);
        if (x23 == 0) goto B11;
        UnresolvedCall();
        if (w21 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        RankMatchUtility.ExecuteReportPenaltyApiAndForget(/* … */);

    B7:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B11;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public static void ShowWarnPenaltyDialog(Action onClick, bool isLiveTop = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        RankLive.RankLiveLocalCache.LoadFromStorage(/* … */);
        if (w8 == 0) goto B6;

    B2:
        _ = ScreenManager.Instance;
        if ((w20 & (1UL << 0)) == 0) goto B7;

    B3:
        if (x22 == 0) goto B11;
        _ = RankLive.RankLiveLocalCache.LiveTopReportTypeWording;
        goto B9;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        RankLive.RankLiveLocalCache.LoadFromStorage(/* … */);
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if ((w20 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x22 == 0) goto B11;
        _ = RankLive.RankLiveLocalCache.ReportTypeWording;

    B9:
        if (x21 == 0) goto B11;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public static bool TryGetLatestLocalCachePenaltyReportSeasonId(out int seasonId)
    {
        RankLive.RankLiveLocalCache.LoadFromStorage(/* … */);
        if (x0 == 0) goto B5;
        _ = RankLive.RankLiveLocalCache.SeasonId;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterRankMatchSeason(/* … */);
        // cmp x0, #0

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool TryGetLatestResultIfInvalidLive(out UserRankMatchResult result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x0 == 0) goto B17;
        _ = RankLive.UserRankMatchResult.Status;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B16;
        if (x0 == 0) goto B17;
        _ = RankLive.UserRankMatchResult.Status;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B16;
        if (x0 == 0) goto B17;
        _ = RankLive.UserRankMatchResult.Status;
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B17;
        RankMatchUtility.GetMasterRankMatchSeason(/* … */);
        if (x0 == 0) goto B16;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    public static bool TryGetLatestResultIfStausFinish(out UserRankMatchResult result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B5;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        if (x0 == 0) goto B8;
        _ = RankLive.UserRankMatchResult.Status;
        // cmp w0, #2
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool TryGetPlayableTimeOf(long currentAt, MasterRankMatchSeason season, out MasterRankMatchSeasonPlayableTime playableTime)
    {
        UnresolvedCall();
        if (x21 == 0) goto B27;
        RankMatchUtility.CalcTimestampToTotalSeconds(/* … */);
        if (x21 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;

    B4:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = MasterRankMatchSeasonPlayableTime.TimeData.TotalSeconds;
        // cmp x0, x23
        if (ArmCondition.GT) goto B24;
        // cmp w22, w8
        if (ArmCondition.LT) goto B4;

    B23:
        if (x8 == 0) goto B13;

    B10:
        return Result();

    B24:
        // cmp w22, w8
        if (ArmCondition.HS) goto B18;
        UnresolvedCall();
        if (x8 != 0) goto B10;

    B13:
        if (x8 == 0) goto B27;
        if (w8 == 0) goto B18;
        UnresolvedCall();
        // cmp x8, #0
        return Result();

    B27:
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    public static bool TryGetUserRankMatchSeason(MasterRankMatchSeason season, out UserRankMatchSeason userRankMatchSeason)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.RankMatchUtility.TryGetUserRankMatchSeason);

    B5:
        UnresolvedCall();
        return Result();
    }

    public static bool TryGetUserRankMatchSeason(int seasonId, out UserRankMatchSeason userRankMatchSeason)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<RankMatchUtility.<>c__DisplayClass19_0>(/* … */);
        if (x21 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp x8, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    public static void UpdateLiveTopDialogReportType(RankLiveLocalCache.ReportType reportType)
    {
        RankLive.RankLiveLocalCache.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.RankLive.RankLiveLocalCache.SaveToStorage);

    B2:
        UnresolvedCall();
    }

    public static void UpdateLocalCachePenaltyReport(RankLiveLocalCache.ReportType reportType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        RankLive.RankLiveLocalCache.LoadFromStorage(/* … */);
        if (x0 == 0) goto B12;
        if (w20 == 0) goto B7;
        if (w8 == 0) goto B17;
        _ = System.DateTime.Now;
        if (w9 == 0) goto B18;

    B15:
        TimeUtility.DateTimeToTimestamp(/* … */);

    B7:
        _ = RankLive.RankLiveLocalCache.ExistsSeasonInfo;
        if ((w0 & (1UL << 0)) != 0) goto B16;
        RankLive.RankLiveLocalCache.FlushPenaltyInfo(/* … */);

    B16:
        TailCall(Sekai.RankLive.RankLiveLocalCache.SaveToStorage);

    B17:
        UnresolvedCall();
        _ = System.DateTime.Now;
        if (w9 != 0) goto B15;

    B18:
        UnresolvedCall();
        goto B15;

    B12:
        UnresolvedCall();
    }

    public static bool get_AlreadyReleased()
    {
        RankMatchUtility.GetMasterRankMatchSeasonInSession(/* … */);
        if (x0 == 0) goto B2;
        return Result();

    B2:
        RankMatchUtility.GetMasterRankMatchSeasonImmediatelyBefore(/* … */);
        // cmp x0, #0
        return Result();
    }

    // Generated implementations without a unique parent method: 27.
}
