// Sekai.Result.RankLivePointResult.TierResult
namespace Sekai.Result;

class RankLivePointResult.TierResult
{
    public TierResult(UserRankMatchPutResponseJson json)
    {
        if (x1 == 0) goto B4;
        RankMatchUtility.GetMasterRankMatchTier(/* … */);
        UnresolvedCall();
        RankMatchUtility.GetMasterRankMatchTier(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B4;
        // cmp w10, w11
        // cmp w8, w9
        return Result();

    B4:
        UnresolvedCall();
    }

    public void ChangeBeforePoint(int point)
    {
        return;
    }

    public bool IsNotDemotionRank()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterRankMatchTiersByGradeId(/* … */);
        if (w8 == 0) goto B10;
        if (x21 == 0) goto B11;

    B6:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B14;

    B7:
        // cmp w8, w0
        if (ArmCondition.NE) goto B9;
        if (w8 == 0) goto B15;

    B9:
        return Result();

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B7;

    B14:
        UnresolvedCall();

    B15:
        return Result();
    }

    public MasterRankMatchTier get_After()
    {
        return Result();
    }

    public int get_AfterPoint()
    {
        return Result();
    }

    public MasterRankMatchTier get_Before()
    {
        return Result();
    }

    public int get_BeforePoint()
    {
        return Result();
    }

    public bool get_IsChangeClass()
    {
        return Result();
    }

    public bool get_IsChangeGrade()
    {
        return Result();
    }

    private void set_BeforePoint(int value)
    {
        return;
    }

}
