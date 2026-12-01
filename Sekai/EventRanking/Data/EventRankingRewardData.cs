// Sekai.EventRanking.Data.EventRankingRewardData
namespace Sekai.EventRanking.Data;

class EventRankingRewardData
{
    public EventRankingRewardData(int eventId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<Service.EventRankingRewardConditionService>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public List<EventRankingRewardData.Setting> Create(int eventId, int rank, Nullable<int> gameCharacterId)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B27;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        EventRanking.Data.EventRankingRewardData.GetRankingRewardSettingData(/* … */);
        UnresolvedCall();

    B10:
        return Result();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B27;
        MasterDataManager.GetWorldBloomChapterRankingRewardRangesByGameCharacterIdAndEventId(/* … */);
        if (x0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B30:
        if (x23 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        EventRanking.Data.EventRankingRewardData.CreateResource(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B33;
        if (x23 != 0) goto B24;
        goto B34;

    B33:
        UnresolvedCall();
        if (x23 != 0) goto B24;

    B34:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.IntExtensions.IsBetWeen<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w9, w8
        if (x0 == 0) goto B27;
        UnresolvedCall();
        // cmp w25, w8
        if (ArmCondition.LT) goto B30;
        goto B10;

    B27:
        UnresolvedCall();
    }

    public List<EventRankingRewardData.Setting.ResourceData> CreateResource(List<EventRankingRewardData.Setting.RankingReward> rewards, bool isWorldBloomChapter)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        if (ArmCondition.GE) goto B25;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B5;
        MasterResourceBox.IsExistDetails(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x27 == 0) goto B24;
        // cmp w8, #1
        if (x19 == 0) goto B4;
        if (ArmCondition.LT) goto B5;

    B18:
        if (x8 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.LT) goto B18;
        goto B5;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        goto B28;

    B24:
        UnresolvedCall();
        goto B28;

    B25:
        if (x8 != 0) goto B27;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private EventRankingRewardData.Setting CreateSetting(EventRankingRewardRange range, int rank)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        EventRanking.Data.EventRankingRewardData.GetRewards(/* … */);
        EventRanking.Data.EventRankingRewardData.CreateResource(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x23 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.IntExtensions.IsBetWeen<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, w9
        return Result();

    B10:
        UnresolvedCall();
    }

    private List<EventRankingRewardData.Setting> GetRankingRewardSettingData(int rank)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    public UniTask GetRewardConditionAsync(CancellationToken token)
    {
        // Async MoveNext: 844 bytes, 41 blocks, 15 conditional branches.
        // Async call: Sekai.Service.EventRankingRewardConditionService.Execute x1
        // Generated implementations: 2, 856 bytes total.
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

    private List<EventRankingRewardData.Setting.RankingReward> GetRewards(EventRankingRewardRange range)
    {
        // Generated implementations: 1, 32 bytes total.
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
        if (x20 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
    }

    private bool IsRewardConditionValid(EventRankingReward reward)
    {
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B9;
        // cmn w9, #1
        if (ArmCondition.EQ) goto B7;
        if (x1 == 0) goto B9;
        // cmn w10, #1
        if (ArmCondition.EQ) goto B7;
        // cmp w10, w9
        if (ArmCondition.NE) goto B8;
        // cmp w9, w8
        return Result();

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

}
