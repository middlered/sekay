// Sekai.RankLive.RankLiveLocalCache
namespace Sekai.RankLive;

class RankLiveLocalCache
{
    public RankLiveLocalCache()
    {
        TailCall(System.Object..ctor);
    }

    public static void DeleteCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        RankMatchUtility.GetUserRankMatchSeasonInSession(/* … */);
        if (x0 == 0) goto B8;
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B8:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        goto B5;
    }

    public void FlushPenaltyInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        RankMatchUtility.GetUserRankMatchSeasonInSession(/* … */);
        if (x0 == 0) goto B4;
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return;

    B4:
        return;
    }

    public static RankLiveLocalCache LoadFromStorage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x0 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B2;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);

    B9:
        UnresolvedCall();
        return Result();
    }

    public static void SaveToStorage(RankLiveLocalCache data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public bool get_ExistsSeasonInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B6:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0
        return Result();
    }

    public string get_LiveTopReportTypeWording()
    {
        TailCall(Sekai.RankMatchUtility.ReportTypeWording);
    }

    public bool get_NoRecord()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B6:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0
        return Result();
    }

    public string get_ReportTypeWording()
    {
        TailCall(Sekai.RankMatchUtility.ReportTypeWording);
    }

    public int get_SeasonId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B6:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
