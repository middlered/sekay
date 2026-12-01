// Sekai.MultiPlayCommonLiveClearData
namespace Sekai;

class MultiPlayCommonLiveClearData
{
    public MultiPlayCommonLiveClearData(MultiLivePartyInfo bootPartyInfo, PutUserLiveResultResponce responce, bool enableAce)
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
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B36;
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B22;
        goto B26;

    B28:
        UnresolvedCall();

    B29:
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        // cmp x27, w0, sxtw
        if (ArmCondition.GE) goto B22;

    B26:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B36;
        // cmp x27, x9
        if (ArmCondition.HS) goto B23;
        if (x24 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B34;
        if (x24 == 0) goto B29;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B29;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Enum.ToString(/* … */);
        if (x24 == 0) goto B36;
        UnresolvedCall();
        goto B29;

    B34:
        UnresolvedCall();
        CallConstructor<UserMultiLiveClearScoreResponse>(/* … */);
        System.Int64.TryParse(/* … */);
        if (x26 == 0) goto B36;
        // cmp w0, #0
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (x25 != 0) goto B28;

    B36:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CheerfulCarnival.PutUserLiveResultResponce.ScoreRank;
        _ = CheerfulCarnival.PutUserLiveResultResponce.MultiScoreRank;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B23:
        UnresolvedCall();
    }

    public MultiPlayCommonLiveClearData(RankLiveBootData bootData, RankLiveResultData resultData, RankLiveResultResponse responseData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UserMultiLiveClearScoreResponse>(/* … */);
        if (x22 == 0) goto B8;
        if (x20 == 0) goto B8;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = RankLive.RankLiveResultResponse.ScoreRank;
        _ = RankLive.RankLiveResultResponse.ScoreRank;
        return Result();

    B8:
        UnresolvedCall();
    }

    public MultiPlayCommonLiveClearData(UserMultiLiveClearResponse response)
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B29;
        UnresolvedCall();

    B6:
        if (x1 == 0) goto B9;
        if (x0 == 0) goto B29;
        UnresolvedCall();

    B9:
        if (x1 == 0) goto B12;
        if (x0 == 0) goto B29;
        UnresolvedCall();

    B12:
        if (x1 == 0) goto B15;
        if (x0 == 0) goto B29;
        UnresolvedCall();

    B15:
        if (x1 == 0) goto B18;
        if (x0 == 0) goto B29;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B29;
        goto B21;

    B30:
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B29;

    B21:
        // cmp w22, w8
        if (ArmCondition.GE) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B29;
        if (x23 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Enum.ToString(/* … */);
        if (x23 != 0) goto B30;

    B29:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UserMultiLiveClearResponse.ScoreRank;
        _ = UserMultiLiveClearResponse.MultiScoreRank;
        UnresolvedCall();
        return Result();
    }

    public int get_AfterEventItemQuantity()
    {
        return Result();
    }

    public int get_AfterEventPoint()
    {
        return Result();
    }

    public List<UserMultiLiveClearScoreResponse> get_AllUserScores()
    {
        return Result();
    }

    public int get_BeforeEventItemQuantity()
    {
        return Result();
    }

    public int get_BeforeEventPoint()
    {
        return Result();
    }

    public MasterBoost get_Boost()
    {
        return Result();
    }

    public DeckCardUpdateExpResult[] get_DeckCardExpResults()
    {
        return Result();
    }

    public bool get_EnableAce()
    {
        return Result();
    }

    public bool get_IsInvalidLive()
    {
        return Result();
    }

    public UserLivePoint get_LivePoint()
    {
        return Result();
    }

    public ScoreRankType get_MultiScoreRank()
    {
        return Result();
    }

    public UserMusicAchievement[] get_NewMusicAchievements()
    {
        return Result();
    }

    public UserResource[] get_PlayerRankRewards()
    {
        return Result();
    }

    public ScoreRankType get_ScoreRank()
    {
        return Result();
    }

    public UserResource[] get_ScoreRankRewards()
    {
        return Result();
    }

    public UserResource[] get_SuperFeverRewards()
    {
        return Result();
    }

    public int get_TotalScore()
    {
        return Result();
    }

    public UnitUpdateExpResult[] get_UnitExpResults()
    {
        return Result();
    }

    public UserDeck get_UserDeck()
    {
        return Result();
    }

    public UpdateExpResult get_UserExpResult()
    {
        return Result();
    }

    public UserBondsUpdateExpResult[] get_bondExpResults()
    {
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
